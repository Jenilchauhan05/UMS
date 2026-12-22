using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class Feedback
{
    public int FeedbackId { get; set; }
    public string StudentId { get; set; } = "";
    public Student Student { get; set; } = null!;
    public string FacultyId { get; set; } = "";
    public Faculty Faculty { get; set; } = null!;
    public string SubjectId { get; set; } = "";
    public Subject Subject { get; set; } = null!;
    public string SemesterId { get; set; } = "";
    public int Rating { get; set; }
    [MaxLength(500)] public string? Comment { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
