using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Student
    {
        [Key]
        public string StudentId { get; set; } = string.Empty;
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
        public int EnrollmentNo { get; set; } 
        public string StudentName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        [MaxLength(30)] public string? Gender { get; set; }
        [MaxLength(10)] public string? BloodGroup { get; set; }
        [MaxLength(300)] public string? Address { get; set; }
        [MaxLength(100)] public string? FatherName { get; set; }
        [MaxLength(10)] public string? FatherPhone { get; set; }
        [MaxLength(100)] public string? MotherName { get; set; }
        [MaxLength(10)] public string? MotherPhone { get; set; }
        [MaxLength(20)] public string Status { get; set; } = "On Roll";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
