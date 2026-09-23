namespace UMS.DTOs
{
    public class CreateFacultyDTO
    {
        public int UserId { get; set; }
        public string SemesterId { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public string FacultyName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int Experience { get; set; }
        public string OfficeNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
    public class UpdateFacultyDTO
    {
        public int UserId { get; set; }
        public string SemesterId { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public string FacultyName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int Experience { get; set; }
        public string OfficeNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
    public class ResponseFacultyDTO
    {
        public string FacultyId { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string SemesterId { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public string FacultyCode { get; set; } = string.Empty;
        public string FacultyName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int Experience { get; set; }
        public string OfficeNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
}
