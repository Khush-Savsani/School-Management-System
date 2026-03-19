using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Teacher)]
    public class TeacherController : Controller
    {
        private readonly TeacherService _teacherService;
        private readonly ClassService _classService;

        public TeacherController(TeacherService teacherService, ClassService classService)
        {
            _teacherService = teacherService;
            _classService = classService;
        }

        public IActionResult Index()
        {
            ViewBag.Classes = _classService.GetAll();
            return View(_teacherService.GetAll());
        }

        public IActionResult Details(int id)
        {
            var teacher = _teacherService.GetById(id);
            if (teacher == null) return NotFound();
            return View(teacher);
        }

        public IActionResult Create()
        {
            ViewBag.Classes = _classService.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Teacher teacher)
        {
            if (string.IsNullOrEmpty(teacher.Name) || string.IsNullOrEmpty(teacher.Email))
            {
                ViewBag.Classes = _classService.GetAll();
                ViewBag.Error = "Name and Email are required.";
                return View(teacher);
            }
            _teacherService.Create(teacher);
            TempData["Success"] = "Teacher created successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var teacher = _teacherService.GetById(id);
            if (teacher == null) return NotFound();
            ViewBag.Classes = _classService.GetAll();
            return View(teacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Teacher teacher)
        {
            if (string.IsNullOrEmpty(teacher.Name) || string.IsNullOrEmpty(teacher.Email))
            {
                ViewBag.Classes = _classService.GetAll();
                ViewBag.Error = "Name and Email are required.";
                return View(teacher);
            }
            _teacherService.Update(teacher);
            TempData["Success"] = "Teacher updated successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var teacher = _teacherService.GetById(id);
            if (teacher == null) return NotFound();
            return View(teacher);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _teacherService.Delete(id);
            TempData["Success"] = "Teacher deleted successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult SickLeaves()
        {
            var leaves = InMemoryDatabase.SickLeaves.Where(l => l.Status == "Pending").ToList();
            
            // Populate student and parent information
            foreach(var leave in leaves)
            {
                var student = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == leave.StudentId);
                if (student != null) 
                {
                    leave.StudentName = student.Name;
                }

                var parent = InMemoryDatabase.Parents.FirstOrDefault(p => p.ParentId == leave.ParentId);
                if (parent != null) 
                {
                    leave.ParentName = parent.Name;
                    leave.ParentPhone = parent.Phone;
                }
            }

            return View(leaves);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveLeave(int leaveId)
        {
            var leave = InMemoryDatabase.SickLeaves.FirstOrDefault(l => l.LeaveId == leaveId);
            if (leave != null)
            {
                leave.Status = "Approved";
                TempData["Success"] = "Sick leave approved successfully!";
            }
            else
            {
                TempData["Error"] = "Leave not found!";
            }
            
            return RedirectToAction("SickLeaves");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectLeave(int leaveId)
        {
            var leave = InMemoryDatabase.SickLeaves.FirstOrDefault(l => l.LeaveId == leaveId);
            if (leave != null)
            {
                leave.Status = "Rejected";
                TempData["Success"] = "Sick leave rejected successfully!";
            }
            else
            {
                TempData["Error"] = "Leave not found!";
            }
            
            return RedirectToAction("SickLeaves");
        }
    }
}
