namespace UMS.DTOs;

public record StudentProfileDTO(string StudentId, string StudentName, int EnrollmentNumber, string Phone,
    string Photo, int? EnrollmentId, string? SemesterId, string? SemesterName, string? Division, int? RollNo)
{
    public DateTime? DateOfBirth { get; init; }
    public string? Gender { get; init; }
    public string? BloodGroup { get; init; }
    public string? Address { get; init; }
    public string? FatherName { get; init; }
    public string? FatherPhone { get; init; }
    public string? MotherName { get; init; }
    public string? MotherPhone { get; init; }
    public string? Status { get; init; }
    public string? DepartmentName { get; init; }
    public string? CourseName { get; init; }
}
public record ProfileDTO(int UserId, string Email, string Role, StudentProfileDTO? Student, ResponseFacultyDTO? Faculty);
public record PortalExamDTO(int ExamId, string ExamName, string ExamType, DateTime ExamDate, string SemesterId);
public record AssignedSubjectDTO(string SubjectId, string SubjectCode, string SubjectName)
{
    public int Credits { get; init; }
}
public record SessionDTO(DateTime AttendanceDate, string SubjectId, string SubjectName, int Present, int Total);
public record SubjectAttendanceDTO(string SubjectId, string SubjectName, int PresentLectures, int TotalLectures)
{
    public decimal Percentage => Rate(PresentLectures, TotalLectures);
    public static decimal Rate(int present, int total) => total == 0 ? 0 : Math.Round(100m * present / total, 2);
}
public record FacultyDashboardDTO(List<AssignedSubjectDTO> AssignedSubjects, int StudentCount,
    List<PortalExamDTO> UpcomingExams, List<SessionDTO> RecentAttendanceSessions, decimal AverageAttendance);
public record StudentDashboardDTO(StudentProfileDTO Profile, decimal OverallAttendance,
    List<SubjectAttendanceDTO> SubjectAttendance, List<PortalExamDTO> UpcomingExams,
    List<ResponseMarksDTO> MarksHistory, List<ResponseAttendanceLogDTO> RecentAttendanceLogs)
{
    public decimal? OverallPercentage => MarksHistory.Count == 0 ? null :
        Math.Round(MarksHistory.Average(m => m.Percentage), 2, MidpointRounding.AwayFromZero);
}
