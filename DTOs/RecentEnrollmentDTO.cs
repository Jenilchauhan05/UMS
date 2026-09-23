namespace UMS.DTOs
{
    public class RecentEnrollmentDTO
    {
        public int EnrollmentId { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public bool status { get; set; } = true;
        public DateTime AdmissionDate { get; set; } = DateTime.Now;
    }
}
