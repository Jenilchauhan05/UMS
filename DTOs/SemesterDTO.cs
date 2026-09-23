namespace UMS.DTOs
{
    public class CreateSemesterDTO
    {
        public string CourseId { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public int SemesterNumber { get; set; }
    }
    public class UpdateSemesterDTO
    {
        public string CourseId { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public int SemesterNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
    public class ResponseSemesterDTO
    {
        public string SemesterId { get; set; } = string.Empty;
        public string CourseId { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public int SemesterNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
