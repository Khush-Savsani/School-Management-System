using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Exam
    {
        public int ExamId { get; set; }

        [Required(ErrorMessage = "Exam name is required")]
        [StringLength(100)]
        public string ExamName { get; set; } = string.Empty;

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public string? SubjectName { get; set; }
        public string? ClassName { get; set; }
    }

    public class ExamResult
    {
        public int ResultId { get; set; }

        [Required]
        public int ExamId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Marks obtained is required")]
        [Range(0, 100)]
        public int MarksObtained { get; set; }

        [Required(ErrorMessage = "Total marks is required")]
        [Range(1, 100)]
        public int TotalMarks { get; set; } = 100;

        public string? StudentName { get; set; }
        public string? ExamName { get; set; }
        public string? SubjectName { get; set; }
    }
}
