using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class AttendanceLog
    {
        [Key]
        public int AttendanceLogId { get; set; }
        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment? Enrollment { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }
        public DateTime AttendanceDate { get; set; } = DateTime.Today;
        public bool IsPresent { get; set; }
    }
}
