using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string RollNo { get; set; } = string.Empty;
        public string EnrollmentNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required")]
        [Range(3, 25, ErrorMessage = "Age must be between 3 and 25")]
        public int Age { get; set; }

        public int? ParentId { get; set; }

        [Required(ErrorMessage = "Class is required")]
        public int ClassId { get; set; }

        // Navigation helpers
        public string? ClassName { get; set; }
        public string? ParentName { get; set; }
        public int? UserId { get; set; }
    }
}
