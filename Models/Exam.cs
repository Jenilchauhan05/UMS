using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UMS.Models
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }
        public string SemesterId { get; set; } = string.Empty;
        [ForeignKey("SemesterId")]
        public Semester? Semester { get; set; }
        public string ExamName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; } = DateTime.Now;
        public string ExamType { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Marks>? Marks { get; set; } = new List<Marks>();
    }
}
