using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Marks
    {
        [Key]
        public int MarksId { get; set; }
        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment? Enrollment { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }
        public int ExamId { get; set; }
        [ForeignKey("ExamId")]
        public Exam? Exam { get; set; }
        public int InternalMarks { get; set; }
        public int ExternalMarks { get; set; }
    }
}
