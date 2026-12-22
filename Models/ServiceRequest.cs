using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class ServiceRequest
{
    [Key] public int RequestId { get; set; }
    public string StudentId { get; set; } = "";
    public Student Student { get; set; } = null!;
    [MaxLength(40)] public string RequestType { get; set; } = "";
    [MaxLength(500)] public string Reason { get; set; } = "";
    [MaxLength(10), ConcurrencyCheck] public string Status { get; set; } = "Pending";
    public string? Remarks { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReviewedAt { get; set; }
    public int? ReviewedByUserId { get; set; }
}
