using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class SickLeave
    {
        public int LeaveId { get; set; }
        public int StudentId { get; set; }
        public int ParentId { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "End Date is required")]
        public DateTime EndDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Reason is required")]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        // Navigation helpers
        public string? StudentName { get; set; }
        public string? ParentName { get; set; }
        public string? ParentPhone { get; set; }
    }
}
