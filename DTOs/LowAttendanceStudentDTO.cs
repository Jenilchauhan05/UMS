namespace UMS.DTOs
{
    public class LowAttendanceStudentDTO
    {
        public int AttendanceId { get; set; }
        public int EnrollmentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public int PresentLectures { get; set; }
        public int TotalLectures { get; set; }
        public double AttendancePercentage { get; set; }
    }
}
