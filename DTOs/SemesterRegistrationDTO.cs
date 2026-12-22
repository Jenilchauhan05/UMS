namespace UMS.DTOs;

public sealed class CreateSemesterRegistrationDTO
{
    public string SemesterId { get; set; } = "";
    public string AcademicYear { get; set; } = "";
}

public sealed class UpdateSemesterRegistrationDTO
{
    public string Status { get; set; } = "";
    public string? Division { get; set; }
    public string? Remarks { get; set; }
}

public record RegistrationTermDTO(string SemesterId, string SemesterName, int SemesterNumber, string CourseId);
public record ResponseSemesterRegistrationDTO(int RegistrationId, string StudentId, string StudentName,
    string SemesterId, string SemesterName, string AcademicYear, string Status, DateTimeOffset RequestedAt,
    DateTimeOffset? ReviewedAt, int? ReviewedByUserId, string? Remarks);
public record RegistrationStatusDTO(RegistrationTermDTO? CurrentSemester, RegistrationTermDTO? NextSemester,
    string? CurrentAcademicYear, bool CanRegister, List<ResponseSemesterRegistrationDTO> Registrations);
