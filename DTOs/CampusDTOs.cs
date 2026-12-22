namespace UMS.DTOs;

public abstract class AnnouncementDTO
{
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public string Type { get; set; } = "";
    public string TargetRole { get; set; } = "";
    public string? SemesterId { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
}
public sealed class CreateAnnouncementDTO : AnnouncementDTO { }
public sealed class UpdateAnnouncementDTO : AnnouncementDTO { }
public record ResponseAnnouncementDTO(int AnnouncementId, string Title, string Message, string Type,
    string TargetRole, string? SemesterId, int CreatedByUserId, DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt, bool IsActive, bool CanManage);

public abstract class TimetableDTO
{
    public string SemesterId { get; set; } = "";
    public string Division { get; set; } = "";
    public string SubjectId { get; set; } = "";
    public string FacultyId { get; set; } = "";
    public int DayOfWeek { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string Room { get; set; } = "";
}
public sealed class CreateTimetableDTO : TimetableDTO { }
public sealed class UpdateTimetableDTO : TimetableDTO { }
public record ResponseTimetableDTO(int TimetableId, string SemesterId, string Division,
    string SubjectId, string SubjectName, string FacultyId, string FacultyName,
    int DayOfWeek, TimeSpan StartTime, TimeSpan EndTime, string Room);
