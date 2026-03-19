using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public enum AttendanceStatus
    {
        Present,
        Absent,
        Late
    }

    public class Attendance
    {
        public int AttendanceId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        public AttendanceStatus Status { get; set; }

        public string? StudentName { get; set; }
        public int? ClassId { get; set; }
    }
}
