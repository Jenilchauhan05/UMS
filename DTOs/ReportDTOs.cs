using System.ComponentModel.DataAnnotations;
using UMS.Common;

namespace UMS.DTOs;

public class ReportQuery : QueryParamsDTO
{
    public string? SemesterId { get; set; }
    public string? SubjectId { get; set; }
    public string? Division { get; set; }
    public int? ExamId { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    [Range(0, 100)] public decimal? BelowThreshold { get; set; }
    public string? Format { get; set; }
}

public class StudentReportDTO
{
    public int EnrollmentId { get; init; }
    public string StudentId { get; init; } = "";
    public int EnrollmentNumber { get; init; }
    public string StudentName { get; init; } = "";
    public string SemesterId { get; init; } = "";
    public string SemesterName { get; init; } = "";
    public string Division { get; init; } = "";
    public int RollNo { get; init; }
}

public class AttendanceReportDTO
{
    public int EnrollmentId { get; init; }
    public string StudentName { get; init; } = "";
    public string SemesterId { get; init; } = "";
    public string SubjectId { get; init; } = "";
    public string SubjectName { get; init; } = "";
    public int PresentLectures { get; init; }
    public int TotalLectures { get; init; }
    public decimal Percentage { get; init; }
}

public class ResultReportDTO
{
    public int MarksId { get; init; }
    public int EnrollmentId { get; init; }
    public string SemesterId { get; init; } = "";
    public string StudentName { get; init; } = "";
    public int ExamId { get; init; }
    public string ExamName { get; init; } = "";
    public string SubjectName { get; init; } = "";
    public int InternalMarks { get; init; }
    public int ExternalMarks { get; init; }
    public int TotalMarks { get; init; }
    public decimal Percentage { get; init; }
    public decimal ExamPercentage { get; init; }
}
