using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Admin)]
    public class EventController : Controller
    {
        private readonly EventService _eventService;

        public EventController(EventService eventService)
        {
            _eventService = eventService;
        }

        public IActionResult Index()
        {
            return View(_eventService.GetAll());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event ev)
        {
            if (string.IsNullOrEmpty(ev.Title) || string.IsNullOrEmpty(ev.Description))
            {
                ViewBag.Error = "Title and Description are required.";
                return View(ev);
            }
            _eventService.Create(ev);
            TempData["Success"] = "Event created successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var ev = _eventService.GetById(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Event ev)
        {
            if (string.IsNullOrEmpty(ev.Title) || string.IsNullOrEmpty(ev.Description))
            {
                ViewBag.Error = "Title and Description are required.";
                return View(ev);
            }
            _eventService.Update(ev);
            TempData["Success"] = "Event updated successfully!";
            return RedirectToAction("Index");
        }

        [AuthorizeSession(UserRole.Admin)]
        public IActionResult Delete(int id)
        {
            var ev = _eventService.GetById(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Admin)]
        public IActionResult DeleteConfirmed(int id)
        {
            _eventService.Delete(id);
            TempData["Success"] = "Event deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
