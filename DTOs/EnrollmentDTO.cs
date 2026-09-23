namespace UMS.DTOs
{
    public class CreateEnrollmentDTO
    {
        public string StudentId { get; set; } = string.Empty;
        public string SemesterId { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public int RollNo { get; set; }
    }
    public class UpdateEnrollmentDTO
    {
        public string StudentId { get; set; } = string.Empty;
        public string SemesterId { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public bool Status { get; set; } = true;
        public string Division { get; set; } = string.Empty;
        public int RollNo { get; set; }
    }
    public class ResponseEnrollmentDTO
    {
        public int EnrollmentId { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string SemesterId { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public bool Status { get; set; } = true;
        public string Division { get; set; } = string.Empty;
        public int RollNo { get; set; }
    }
}
