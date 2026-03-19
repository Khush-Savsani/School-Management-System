using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Admin)]
    public class ClassController : Controller
    {
        private readonly ClassService _classService;
        private readonly TeacherService _teacherService;
        private readonly StudentService _studentService;

        public ClassController(ClassService classService, TeacherService teacherService, StudentService studentService)
        {
            _classService = classService;
            _teacherService = teacherService;
            _studentService = studentService;
        }

        public IActionResult Index()
        {
            return View(_classService.GetAll());
        }

        public IActionResult Details(int id)
        {
            var classRoom = _classService.GetById(id);
            if (classRoom == null) return NotFound();
            ViewBag.Students = _studentService.GetByClassId(id);
            ViewBag.TeacherName = classRoom.TeacherId.HasValue
                ? _teacherService.GetById(classRoom.TeacherId.Value)?.Name
                : "Not Assigned";
            return View(classRoom);
        }

        public IActionResult Create()
        {
            ViewBag.Teachers = _teacherService.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ClassRoom classRoom)
        {
            if (string.IsNullOrEmpty(classRoom.ClassName))
            {
                ViewBag.Teachers = _teacherService.GetAll();
                ViewBag.Error = "Class name is required.";
                return View(classRoom);
            }
            _classService.Create(classRoom);
            TempData["Success"] = "Class created successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var classRoom = _classService.GetById(id);
            if (classRoom == null) return NotFound();
            ViewBag.Teachers = _teacherService.GetAll();
            return View(classRoom);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClassRoom classRoom)
        {
            if (string.IsNullOrEmpty(classRoom.ClassName))
            {
                ViewBag.Teachers = _teacherService.GetAll();
                ViewBag.Error = "Class name is required.";
                return View(classRoom);
            }
            _classService.Update(classRoom);
            TempData["Success"] = "Class updated successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var classRoom = _classService.GetById(id);
            if (classRoom == null) return NotFound();
            return View(classRoom);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _classService.Delete(id);
            TempData["Success"] = "Class deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
