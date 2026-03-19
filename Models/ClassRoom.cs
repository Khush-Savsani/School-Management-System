using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class ClassRoom
    {
        public int ClassId { get; set; }

        [Required(ErrorMessage = "Class name is required")]
        [StringLength(50)]
        public string ClassName { get; set; } = string.Empty;

        public int? TeacherId { get; set; }
        public string? TeacherName { get; set; }
    }
}
