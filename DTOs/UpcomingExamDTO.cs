namespace UMS.DTOs
{
    public class UpcomingExamDTO
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; } = string.Empty;
        public string ExamType { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; } = DateTime.Now;
    }
}
