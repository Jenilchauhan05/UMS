namespace UMS.DTOs
{
    public class CreateMarksDTO
    {
        public int EnrollmentId { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        public int ExamId { get; set; }
        public int InternalMarks { get; set; }
        public int ExternalMarks { get; set; }
    }
    public class UpdateMarksDTO
    {
        public int EnrollmentId { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        public int ExamId { get; set; }
        public int InternalMarks { get; set; }
        public int ExternalMarks { get; set; }
    }
    public class ResponseMarksDTO
    {
        public int MarksId { get; set; }
        public int TotalMarks => InternalMarks + ExternalMarks;
        public decimal Percentage => 100m * TotalMarks / 100m;
        public int EnrollmentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string SubjectId { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public int ExamId { get; set; }
        public string ExamName { get; set; } = string.Empty;
        public int InternalMarks { get; set; }
        public int ExternalMarks { get; set; }
    }
}
