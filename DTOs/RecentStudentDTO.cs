namespace UMS.DTOs
{
    public class RecentStudentDTO
    {
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public int EnrollmentNumber { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
