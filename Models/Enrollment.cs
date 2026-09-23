using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }
        public string StudentId { get; set; } = string.Empty;
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }
        public string SemesterId { get; set; } = string.Empty;
        [ForeignKey("SemesterId")]
        public Semester? Semester { get; set; }
        public string AcademicYear { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; } = DateTime.Now;
        public bool Status { get; set; } = true;
        public string Division { get; set; } = string.Empty;
        public int RollNo { get; set; }
        public ICollection<Attendance>? Attendances { get; set; } = new List<Attendance>();
        public ICollection<Marks>? Marks { get; set; } = new List<Marks>();
        public ICollection<AttendanceLog>? AttendanceLogs { get; set; } = new List<AttendanceLog>();
    }
}
