using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Semester
    {
        [Key]
        public string SemesterId { get; set; } = string.Empty;
        public string CourseId { get; set; } = string.Empty;
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public int SemesterNumber { get; set; } 
        public bool IsActive { get; set; } = true;
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public ICollection<Faculty> Faculties { get; set; } = new List<Faculty>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
