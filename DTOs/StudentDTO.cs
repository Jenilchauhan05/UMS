namespace UMS.DTOs
{
    public class CreateStudentDTO
    {
        public int UserId { get; set; }
        public int EnrollmentNumber { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
    public class UpdateStudentDTO
    {
        public int UserId { get; set; }
        public int EnrollmentNumber { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
    public class ResponseStudentDTO
    {
        public string StudentId { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public int EnrollmentNumber { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
}
