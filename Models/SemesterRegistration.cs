using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class SemesterRegistration
{
    [Key] public int RegistrationId { get; set; }
    public string StudentId { get; set; } = "";
    public Student Student { get; set; } = null!;
    public string SemesterId { get; set; } = "";
    public Semester Semester { get; set; } = null!;
    [MaxLength(9)] public string AcademicYear { get; set; } = "";
    [ConcurrencyCheck, MaxLength(10)] public string Status { get; set; } = "Pending";
    public DateTimeOffset RequestedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReviewedAt { get; set; }
    public int? ReviewedByUserId { get; set; }
    [MaxLength(1000)] public string? Remarks { get; set; }
}
