using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.DTOs;
using UMS.Services;
using UMS.Data;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class MeController(PortalService portal, AppDbContext db, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<ProfileDTO>> Profile()
    {
        var profile = await portal.ProfileAsync();
        return profile == null ? Unauthorized() : Ok(profile);
    }

    [Authorize(Roles = "Student")]
    [HttpPatch("profile")]
    public async Task<ActionResult<ProfileDTO>> UpdateProfile(UpdateMyProfileDTO dto, CancellationToken cancellationToken)
    {
        var id = await currentUser.GetStudentIdAsync();
        if (id == null) return NotFound("No active student profile is linked to this account.");
        var userId = currentUser.GetUserId();
        var student = await db.Students.SingleOrDefaultAsync(
            s => s.StudentId == id && s.UserId == userId, cancellationToken);
        if (student == null) return NotFound("Student profile not found.");

        dto.ApplyContacts(student);
        if (dto.Phone != null) student.Phone = dto.Phone;
        await db.SaveChangesAsync(cancellationToken);
        return await Profile();
    }

    [Authorize(Roles = "Student,Faculty")]
    [HttpPut("profile/photo")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadPhoto(IFormFile photo, CancellationToken cancellationToken)
    {
        if (photo.Length is <= 0 or > 5 * 1024 * 1024)
            return BadRequest("Choose an image up to 5 MB.");

        // Never accept a target ID. Resolve the active account and role from this request.
        var role = User.IsInRole("Student") ? "Student" : "Faculty";
        var actor = db.ActorId;
        if (!await db.Users.AnyAsync(u => u.UserId == actor && u.IsActive &&
            u.Role!.RoleName == role, cancellationToken)) return Forbid();

        var student = role == "Student" ? await db.Students
            .SingleOrDefaultAsync(s => s.UserId == actor, cancellationToken) : null;
        var faculty = role == "Faculty" ? await db.Faculties
            .SingleOrDefaultAsync(f => f.UserId == actor, cancellationToken) : null;
        if (student == null && faculty == null) return NotFound("Your profile is not linked yet.");

        string dataUrl;
        try
        {
            await using var stream = photo.OpenReadStream();
            var format = await Image.DetectFormatAsync(stream, cancellationToken);
            if (format.Name is not ("JPEG" or "PNG" or "Webp" or "WEBP"))
                return BadRequest("Choose a JPEG, PNG or WebP image.");
            stream.Position = 0;
            var options = new DecoderOptions { MaxFrames = 1 };
            var info = await Image.IdentifyAsync(options, stream, cancellationToken);
            if ((long)info.Width * info.Height > 16_000_000 || info.Width > 8192 || info.Height > 8192)
                return BadRequest("Select a photo under 16 megapixels.");
            stream.Position = 0;
            using var image = await Image.LoadAsync(options, stream, cancellationToken);
            image.Mutate(x => x.AutoOrient().Resize(new ResizeOptions
            {
                Size = new Size(256, 256), Mode = ResizeMode.Crop, Position = AnchorPositionMode.Center
            }).BackgroundColor(Color.White));
            using var output = new MemoryStream();
            await image.SaveAsJpegAsync(output, new JpegEncoder { Quality = 85, SkipMetadata = true }, cancellationToken);
            dataUrl = "data:image/jpeg;base64," + Convert.ToBase64String(output.ToArray());
        }
        catch (Exception ex) when (ex is UnknownImageFormatException or InvalidImageContentException
            or NotSupportedException or ArgumentException or EndOfStreamException)
        {
            return BadRequest("The image could not be read. Choose another JPEG, PNG or WebP file.");
        }

        if (student != null) student.Photo = dataUrl;
        else faculty!.Photo = dataUrl;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { Photo = dataUrl });
    }
}
