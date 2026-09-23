using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Subject
    {
        [Key]

        public string SubjectId { get; set; } = string.Empty;
        public string SemesterId { get; set; } = string.Empty;
        [ForeignKey("SemesterId")]
        public Semester? Semester { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
        public int Credits { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Attendance>? Attendances { get; set; } = new List<Attendance>();
        public ICollection<Marks>? Marks { get; set; } = new List<Marks>();
        public ICollection<AttendanceLog>? AttendanceLogs { get; set; } = new List<AttendanceLog>();
    }
}
