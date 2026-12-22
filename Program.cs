using Scalar.AspNetCore;
using UMS.Data;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using UMS.Filters;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using UMS.Services;
using UMS.Common;

namespace UMS
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            if (builder.Environment.IsDevelopment() && string.IsNullOrEmpty(builder.Configuration["Seed:AdminPassword"]))
            {
                // PhysicalFileProvider can exclude dotfiles. Read only the local bootstrap key.
                var path = Path.Combine(builder.Environment.ContentRootPath, ".ums-seed.local");
                if (File.Exists(path))
                {
                    using var stream = File.OpenRead(path);
                    using var seed = System.Text.Json.JsonDocument.Parse(stream);
                    builder.Configuration["Seed:AdminPassword"] =
                        seed.RootElement.GetProperty("Seed").GetProperty("AdminPassword").GetString();
                }
            }
            // Deployment settings and user secrets take precedence over the development fallback.
            if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(builder.Configuration["JwtSettings:SecretKey"]))
            {
                var keyPath = Path.Combine(builder.Environment.ContentRootPath, ".ums-jwt.local");
                if (File.Exists(keyPath))
                    builder.Configuration["JwtSettings:SecretKey"] = File.ReadAllText(keyPath).Trim();
            }
            var signingKey = builder.Configuration["JwtSettings:SecretKey"];
            if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
                throw new InvalidOperationException("Configure JwtSettings:SecretKey with at least 32 random bytes.");

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
                options.Filters.Add<ResponseWrapperFilter>();
            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? ["http://localhost:5173"];
            var allowedOrigins = origins.Select(origin => origin.Trim().TrimEnd('/')).Distinct().ToArray();
            if (allowedOrigins.Any(origin => !Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                || (uri.Scheme != "https" && uri.Scheme != "http") || origin != uri.GetLeftPart(UriPartial.Authority)
                || !string.IsNullOrEmpty(uri.UserInfo)))
                throw new InvalidOperationException("Cors:AllowedOrigins must contain explicit HTTP(S) origins.");

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            builder.Services.AddOpenApi();

            builder.Services.AddValidatorsFromAssemblyContaining<Program>();

            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<PortalService>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
                    ValidAudience = builder.Configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(signingKey))
                };
            });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference("/");
            }

            app.UseMiddleware<ApiExceptionMiddleware>();
            app.UseStatusCodePages(async status =>
            {
                var response = status.HttpContext.Response;
                if (response.StatusCode is 401 or 403)
                    await response.WriteAsJsonAsync(new ApiResponse<object>
                    {
                        Success = false,
                        Message = response.StatusCode == 401 ? "Authentication required." : "Access denied."
                    });
            });
            app.UseHttpsRedirection();

            app.UseCors("Frontend");

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            await using (var scope = app.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await StartupSeeder.SeedAsync(db, app.Configuration);
            }
            await app.RunAsync();
        }
    }
}
