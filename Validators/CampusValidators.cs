using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators;

public abstract class AnnouncementValidator<T> : AbstractValidator<T> where T : AnnouncementDTO
{
    protected AnnouncementValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150)
            .Must(t => t?.Trim().Length >= 3).WithMessage("Enter at least 3 characters.");
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Type).Must(t => t is "Notification" or "Circular" or "Announcement")
            .WithMessage("Choose Notification, Circular or Announcement.");
        RuleFor(x => x.TargetRole).Must(r => r is "All" or "Student" or "Faculty")
            .WithMessage("Choose All, Student or Faculty.");
        RuleFor(x => x.ExpiresAt).Must(t => t == null || t > DateTimeOffset.UtcNow)
            .WithMessage("Expiry must be in the future.");
    }
}
public sealed class CreateAnnouncementValidator : AnnouncementValidator<CreateAnnouncementDTO> { }
public sealed class UpdateAnnouncementValidator : AnnouncementValidator<UpdateAnnouncementDTO> { }

public abstract class TimetableValidator<T> : AbstractValidator<T> where T : TimetableDTO
{
    protected TimetableValidator()
    {
        RuleFor(x => x.SemesterId).NotEmpty();
        RuleFor(x => x.Division).NotEmpty().MaximumLength(30);
        RuleFor(x => x.SubjectId).NotEmpty();
        RuleFor(x => x.FacultyId).NotEmpty();
        RuleFor(x => x.DayOfWeek).InclusiveBetween(1, 7);
        RuleFor(x => x.Room).NotEmpty().MaximumLength(80);
        RuleFor(x => x.StartTime).NotNull().Must(IsClockTime).WithMessage("Enter a valid start time.");
        RuleFor(x => x.EndTime).NotNull().Must(IsClockTime).WithMessage("Enter a valid end time.")
            .Must((x, end) => end > x.StartTime).WithMessage("End time must be later than start time.");
    }

    private static bool IsClockTime(TimeSpan? time) => time >= TimeSpan.Zero && time < TimeSpan.FromDays(1);
}
public sealed class CreateTimetableValidator : TimetableValidator<CreateTimetableDTO> { }
public sealed class UpdateTimetableValidator : TimetableValidator<UpdateTimetableDTO> { }
