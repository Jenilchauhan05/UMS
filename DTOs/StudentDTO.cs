namespace UMS.DTOs
{
    public class CreateStudentDTO : StudentProfileFieldsDTO
    {
        public int UserId { get; set; }
        public int EnrollmentNumber { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
    public class UpdateStudentDTO : StudentProfileFieldsDTO
    {
        public int UserId { get; set; }
        public int EnrollmentNumber { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
    public class ResponseStudentDTO
    {
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? BloodGroup { get; set; }
        public string? Address { get; set; }
        public string? FatherName { get; set; }
        public string? FatherPhone { get; set; }
        public string? MotherName { get; set; }
        public string? MotherPhone { get; set; }
        public string? Status { get; set; }
        public decimal? OverallPercentage { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public int EnrollmentNumber { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
}
