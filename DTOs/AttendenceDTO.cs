namespace UMS.DTOs
{
    public class CreateAttendenceDTO
    {
        public int EnrollmentId { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        public int PresentLectures { get; set; }
        public int TotalLectures { get; set; }
    }
    public class UpdateAttendenceDTO
    {
        public int EnrollmentId { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        public int PresentLectures { get; set; }
        public int TotalLectures { get; set; }
    }
    public class ResponseAttendenceDTO
    {
        public int AttendanceId { get; set; }
        public int EnrollmentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string SubjectId { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public int PresentLectures { get; set; }
        public int TotalLectures { get; set; }
    }
}
