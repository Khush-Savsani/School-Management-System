using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class AnnouncementService
    {
        public List<Announcement> GetAll() => InMemoryDatabase.Announcements.OrderByDescending(a => a.Date).ToList();
        public Announcement? GetById(int id) => InMemoryDatabase.Announcements.FirstOrDefault(a => a.AnnouncementId == id);
        public List<Announcement> GetRecent(int count = 5) => InMemoryDatabase.Announcements.OrderByDescending(a => a.Date).Take(count).ToList();

        public void Create(Announcement announcement)
        {
            announcement.AnnouncementId = InMemoryDatabase.Announcements.Any() ? InMemoryDatabase.Announcements.Max(a => a.AnnouncementId) + 1 : 1;
            InMemoryDatabase.Announcements.Add(announcement);
        }

        public void Update(Announcement announcement)
        {
            var existing = InMemoryDatabase.Announcements.FirstOrDefault(a => a.AnnouncementId == announcement.AnnouncementId);
            if (existing != null)
            {
                existing.Title = announcement.Title;
                existing.Content = announcement.Content;
                existing.Date = announcement.Date;
            }
        }

        public void Delete(int id)
        {
            var announcement = InMemoryDatabase.Announcements.FirstOrDefault(a => a.AnnouncementId == id);
            if (announcement != null) InMemoryDatabase.Announcements.Remove(announcement);
        }
    }
}
