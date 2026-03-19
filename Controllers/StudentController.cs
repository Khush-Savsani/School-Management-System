using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
    public class StudentController : Controller
    {
        private readonly StudentService _studentService;
        private readonly ClassService _classService;
        private readonly ParentService _parentService;

        public StudentController(StudentService studentService, ClassService classService, ParentService parentService)
        {
            _studentService = studentService;
            _classService = classService;
            _parentService = parentService;
        }

        public IActionResult Index(string? search, int? classId, int page = 1)
        {
            var students = _studentService.Search(search, classId);
            int pageSize = 10;
            int totalPages = (int)Math.Ceiling(students.Count / (double)pageSize);
            page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

            ViewBag.Search = search;
            ViewBag.ClassId = classId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Classes = _classService.GetAll();

            return View(students.Skip((page - 1) * pageSize).Take(pageSize).ToList());
        }

        public IActionResult Details(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [AuthorizeSession(UserRole.Admin)]
        public IActionResult Create()
        {
            ViewBag.Classes = _classService.GetAll();
            ViewBag.Parents = _parentService.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Admin)]
        public IActionResult Create(Student student)
        {
            if (string.IsNullOrEmpty(student.Name) || string.IsNullOrEmpty(student.Email))
            {
                ViewBag.Classes = _classService.GetAll();
                ViewBag.Parents = _parentService.GetAll();
                ViewBag.Error = "Name and Email are required.";
                return View(student);
            }
            _studentService.Create(student);
            TempData["Success"] = "Student created successfully!";
            return RedirectToAction("Index");
        }

        [AuthorizeSession(UserRole.Admin)]
        public IActionResult Edit(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null) return NotFound();
            ViewBag.Classes = _classService.GetAll();
            ViewBag.Parents = _parentService.GetAll();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Admin)]
        public IActionResult Edit(Student student)
        {
            if (string.IsNullOrEmpty(student.Name) || string.IsNullOrEmpty(student.Email))
            {
                ViewBag.Classes = _classService.GetAll();
                ViewBag.Parents = _parentService.GetAll();
                ViewBag.Error = "Name and Email are required.";
                return View(student);
            }
            _studentService.Update(student);
            TempData["Success"] = "Student updated successfully!";
            return RedirectToAction("Index");
        }

        [AuthorizeSession(UserRole.Admin)]
        public IActionResult Delete(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Admin)]
        public IActionResult DeleteConfirmed(int id)
        {
            _studentService.Delete(id);
            TempData["Success"] = "Student deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
