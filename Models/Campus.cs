using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class Announcement
{
    public int AnnouncementId { get; set; }
    [MaxLength(150)] public string Title { get; set; } = "";
    [MaxLength(2000)] public string Message { get; set; } = "";
    [MaxLength(20)] public string Type { get; set; } = "";
    [MaxLength(10)] public string TargetRole { get; set; } = "";
    public string? SemesterId { get; set; }
    public int CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
}

public class Timetable
{
    public int TimetableId { get; set; }
    public string SemesterId { get; set; } = "";
    [MaxLength(30)] public string Division { get; set; } = "";
    public string SubjectId { get; set; } = "";
    public Subject Subject { get; set; } = null!;
    public string FacultyId { get; set; } = "";
    public Faculty Faculty { get; set; } = null!;
    public int DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    [MaxLength(80)] public string Room { get; set; } = "";
}

