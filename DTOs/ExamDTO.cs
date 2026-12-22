namespace UMS.DTOs
{
    public class CreateExamDTO
    {
        public string SemesterId { get; set; } = string.Empty;
        public string ExamName { get; set; } = string.Empty;
        public DateTime? ExamDate { get; set; }
        public string ExamType { get; set; } = string.Empty;
    }
    public class UpdateExamDTO
    {
        public string SemesterId { get; set; } = string.Empty;
        public string ExamName { get; set; } = string.Empty;
        public DateTime? ExamDate { get; set; }
        public string ExamType { get; set; } = string.Empty;
    }
    public class ResponseExamDTO
    {
        public int ExamId { get; set; }
        public string SemesterId { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public string ExamName { get; set; } = string.Empty;
        public DateTime? ExamDate { get; set; }
        public string ExamType { get; set; } = string.Empty;
    }
}
