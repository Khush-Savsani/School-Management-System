using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Subject name is required")]
        [StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        public int ClassId { get; set; }
        public string? ClassName { get; set; }
    }
}
