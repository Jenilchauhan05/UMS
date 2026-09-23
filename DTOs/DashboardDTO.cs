namespace UMS.DTOs
{
    public class DashboardDTO
    {
        public int TotalStudents { get; set; }
        public int TotalFaculties { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalCourses { get; set; }
        public int TotalSubjects { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalAttendanceLogs { get; set; }
        public int ScheduledExams { get; set; }
        public int RecordedResults { get; set; }

        public List<RecentStudentDTO> RecentAdmissions { get; set; } = new List<RecentStudentDTO>();
        public List<RecentFacultyDTO> RecentFaculties { get; set; } = new List<RecentFacultyDTO>();
        public List<RecentEnrollmentDTO> RecentEnrollments { get; set; } = new List<RecentEnrollmentDTO>();
        public List<UpcomingExamDTO> UpcomingExams { get; set; } = new List<UpcomingExamDTO>();
        public List<LowAttendanceStudentDTO> LowAttendanceAlerts { get; set; } = new List<LowAttendanceStudentDTO>();
    }
}
