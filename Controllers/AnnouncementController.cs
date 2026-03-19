using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Admin, UserRole.Teacher, UserRole.Student)]
    public class AnnouncementController : Controller
    {
        private readonly AnnouncementService _announcementService;

        public AnnouncementController(AnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }

        public IActionResult Index()
        {
            return View(_announcementService.GetAll());
        }

        [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
        public IActionResult Create(Announcement announcement)
        {
            if (string.IsNullOrEmpty(announcement.Title) || string.IsNullOrEmpty(announcement.Content))
            {
                ViewBag.Error = "Title and Content are required.";
                return View(announcement);
            }
            announcement.CreatedBy = Request.Cookies["Username"] ?? "Unknown";
            _announcementService.Create(announcement);
            TempData["Success"] = "Announcement created successfully!";
            return RedirectToAction("Index");
        }

        [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
        public IActionResult Edit(int id)
        {
            var announcement = _announcementService.GetById(id);
            if (announcement == null) return NotFound();
            return View(announcement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
        public IActionResult Edit(Announcement announcement)
        {
            if (string.IsNullOrEmpty(announcement.Title) || string.IsNullOrEmpty(announcement.Content))
            {
                ViewBag.Error = "Title and Content are required.";
                return View(announcement);
            }
            _announcementService.Update(announcement);
            TempData["Success"] = "Announcement updated successfully!";
            return RedirectToAction("Index");
        }

        [AuthorizeSession(UserRole.Admin)]
        public IActionResult Delete(int id)
        {
            var announcement = _announcementService.GetById(id);
            if (announcement == null) return NotFound();
            return View(announcement);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Admin)]
        public IActionResult DeleteConfirmed(int id)
        {
            _announcementService.Delete(id);
            TempData["Success"] = "Announcement deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
