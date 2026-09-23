namespace UMS.DTOs
{
    public class CreateSubjectDTO
    {
        public string SemesterId { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
        public int Credits { get; set; }
    }
    public class UpdateSubjectDTO
    {
        public string SemesterId { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
        public int Credits { get; set; }
        public bool IsActive { get; set; } = true;
    }
    public class ResponseSubjectDTO
    {
        public string SubjectId { get; set; } = string.Empty;
        public string SemesterId { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
        public int Credits { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
