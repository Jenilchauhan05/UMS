namespace UMS.DTOs;

public class CreateServiceRequestDTO
{
    public string RequestType { get; set; } = "";
    public string Reason { get; set; } = "";
}

public class UpdateServiceRequestDTO
{
    public string Status { get; set; } = "";
    public string? Remarks { get; set; }
}

public record ResponseServiceRequestDTO(int RequestId, string StudentId, string StudentName,
    string RequestType, string Reason, string Status, string? Remarks, DateTimeOffset CreatedAt,
    DateTimeOffset? ReviewedAt, int? ReviewedByUserId);
