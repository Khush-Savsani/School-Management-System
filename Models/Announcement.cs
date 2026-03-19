using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Announcement
    {
        public int AnnouncementId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is required")]
        public string Content { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public string CreatedBy { get; set; } = string.Empty;
    }
}
