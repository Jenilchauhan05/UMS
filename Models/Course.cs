using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Course
    {
        [Key]
        public string CourseId { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Semester> Semesters { get; set; } = new List<Semester>();
    }
}
