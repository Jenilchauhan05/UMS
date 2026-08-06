using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Department
    {
        [Key]
        public string DepartmentId { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
