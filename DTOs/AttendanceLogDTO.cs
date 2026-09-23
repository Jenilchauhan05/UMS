namespace UMS.DTOs
{
    public class ResponseAttendanceLogDTO
    {
        public int AttendanceLogId { get; set; }
        public int EnrollmentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string SubjectId { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public DateTime AttendanceDate { get; set; } = DateTime.Today;
        public bool IsPresent { get; set; }
    }
    public class MarkAttendanceDTO
    {
        public string SubjectId { get; set; } = string.Empty;
        public DateTime AttendanceDate { get; set; } = DateTime.Today;
        public List<StudentAttendanceEntryDTO> Entries { get; set; } = new List<StudentAttendanceEntryDTO>();
    }
    public class StudentAttendanceEntryDTO
    {
        public int EnrollmentId { get; set; }
        public bool IsPresent { get; set; }
    }
    public class UpdateAttendanceLogDTO
    {
        public bool IsPresent { get; set; }
    }
}
