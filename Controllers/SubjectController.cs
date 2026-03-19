using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Admin)]
    public class SubjectController : Controller
    {
        private readonly SubjectService _subjectService;
        private readonly ClassService _classService;

        public SubjectController(SubjectService subjectService, ClassService classService)
        {
            _subjectService = subjectService;
            _classService = classService;
        }

        public IActionResult Index()
        {
            return View(_subjectService.GetAll());
        }

        public IActionResult Create()
        {
            ViewBag.Classes = _classService.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Subject subject)
        {
            if (string.IsNullOrEmpty(subject.SubjectName))
            {
                ViewBag.Classes = _classService.GetAll();
                ViewBag.Error = "Subject name is required.";
                return View(subject);
            }
            _subjectService.Create(subject);
            TempData["Success"] = "Subject created successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var subject = _subjectService.GetById(id);
            if (subject == null) return NotFound();
            ViewBag.Classes = _classService.GetAll();
            return View(subject);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Subject subject)
        {
            if (string.IsNullOrEmpty(subject.SubjectName))
            {
                ViewBag.Classes = _classService.GetAll();
                ViewBag.Error = "Subject name is required.";
                return View(subject);
            }
            _subjectService.Update(subject);
            TempData["Success"] = "Subject updated successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var subject = _subjectService.GetById(id);
            if (subject == null) return NotFound();
            return View(subject);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _subjectService.Delete(id);
            TempData["Success"] = "Subject deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
