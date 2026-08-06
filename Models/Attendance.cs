using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }
        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment? Enrollment { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }
        public int PresentLectures { get; set; }
        public int TotalLectures { get; set; }

    }
}
