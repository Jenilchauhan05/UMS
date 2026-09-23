namespace UMS.DTOs
{
    public class RecentFacultyDTO
    {
        public string FacultyId { get; set; } = string.Empty;
        public string FacultyName { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
