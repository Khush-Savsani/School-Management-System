using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Parent)]
    public class ParentController : Controller
    {
        private readonly ParentService _parentService;
        private readonly AttendanceService _attendanceService;
        private readonly ExamService _examService;
        private readonly AnnouncementService _announcementService;

        public ParentController(ParentService parentService, AttendanceService attendanceService, ExamService examService, AnnouncementService announcementService)
        {
            _parentService = parentService;
            _attendanceService = attendanceService;
            _examService = examService;
            _announcementService = announcementService;
        }

        public IActionResult Index()
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var parent = _parentService.GetByUserId(userId);
            if (parent == null) return NotFound();

            var children = _parentService.GetChildren(parent.ParentId);
            return View(children);
        }

        public IActionResult ChildDetails(int id)
        {
            var student = new StudentService().GetById(id);
            if (student == null) return NotFound();

            ViewBag.Attendance = _attendanceService.GetByStudentId(id);
            ViewBag.Results = _examService.GetResultsByStudentId(id);
            ViewBag.Announcements = _announcementService.GetRecent(5);
            return View(student);
        }

        public IActionResult SickLeaves()
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var parent = _parentService.GetByUserId(userId);
            if (parent == null) return NotFound();

            var leaves = InMemoryDatabase.SickLeaves.Where(l => l.ParentId == parent.ParentId).ToList();
            
            // Populate student names
            foreach(var leave in leaves)
            {
                var student = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == leave.StudentId);
                if (student != null) leave.StudentName = student.Name;
            }

            return View(leaves);
        }

        public IActionResult ApplyLeave()
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var parent = _parentService.GetByUserId(userId);
            if (parent == null) return NotFound();

            ViewBag.Children = _parentService.GetChildren(parent.ParentId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyLeave(SickLeave model)
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var parent = _parentService.GetByUserId(userId);
            if (parent == null) return NotFound();

            if (model.StartDate > model.EndDate)
            {
                ViewBag.Error = "End Date cannot be before Start Date.";
                ViewBag.Children = _parentService.GetChildren(parent.ParentId);
                return View(model);
            }

            model.LeaveId = InMemoryDatabase.SickLeaves.Any() ? InMemoryDatabase.SickLeaves.Max(l => l.LeaveId) + 1 : 1;
            model.ParentId = parent.ParentId;
            model.Status = "Pending";

            InMemoryDatabase.SickLeaves.Add(model);
            TempData["Success"] = "Sick leave application submitted successfully!";
            
            return RedirectToAction("SickLeaves");
        }
    }
}
