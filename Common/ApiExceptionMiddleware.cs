namespace UMS.Common;

public sealed class ApiExceptionMiddleware(RequestDelegate next, IWebHostEnvironment env,
    ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception) when (!context.Response.HasStarted && !context.RequestAborted.IsCancellationRequested)
        {
            logger.LogError("Unhandled {Type} for request {Id}", exception.GetType().Name, context.TraceIdentifier);
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ApiResponse<object>
            {
                Success = false, Message = "An unexpected server error occurred.", Data = null,
                Errors = env.IsDevelopment() ? new { type = exception.GetType().Name, traceId = context.TraceIdentifier } : null
            });
        }
    }
}
