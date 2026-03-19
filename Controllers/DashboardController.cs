using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession]
    public class DashboardController : Controller
    {
        private readonly StudentService _studentService;
        private readonly TeacherService _teacherService;
        private readonly ClassService _classService;
        private readonly SubjectService _subjectService;
        private readonly AttendanceService _attendanceService;
        private readonly ExamService _examService;
        private readonly AnnouncementService _announcementService;
        private readonly EventService _eventService;
        private readonly ParentService _parentService;

        public DashboardController(
            StudentService studentService, TeacherService teacherService,
            ClassService classService, SubjectService subjectService,
            AttendanceService attendanceService, ExamService examService,
            AnnouncementService announcementService, EventService eventService,
            ParentService parentService)
        {
            _studentService = studentService;
            _teacherService = teacherService;
            _classService = classService;
            _subjectService = subjectService;
            _attendanceService = attendanceService;
            _examService = examService;
            _announcementService = announcementService;
            _eventService = eventService;
            _parentService = parentService;
        }

        public IActionResult Index()
        {
            var role = Request.Cookies["UserRole"];
            return role switch
            {
                "Admin" => RedirectToAction("AdminDashboard"),
                "Teacher" => RedirectToAction("TeacherDashboard"),
                "Student" => RedirectToAction("StudentDashboard"),
                "Parent" => RedirectToAction("ParentDashboard"),
                _ => RedirectToAction("Login", "Account")
            };
        }

        [AuthorizeSession(UserRole.Admin)]
        public IActionResult AdminDashboard()
        {
            var model = new DashboardViewModel
            {
                TotalStudents = InMemoryDatabase.Students.Count,
                TotalTeachers = InMemoryDatabase.Teachers.Count,
                TotalClasses = InMemoryDatabase.Classes.Count,
                TotalSubjects = InMemoryDatabase.Subjects.Count,
                TotalParents = InMemoryDatabase.Parents.Count,
                RecentAnnouncements = _announcementService.GetRecent(5),
                UpcomingEvents = _eventService.GetUpcoming(5)
            };
            return View(model);
        }

        [AuthorizeSession(UserRole.Teacher)]
        public IActionResult TeacherDashboard()
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var teacher = _teacherService.GetByUserId(userId);

            var model = new DashboardViewModel
            {
                RecentAnnouncements = _announcementService.GetRecent(5),
                UpcomingEvents = _eventService.GetUpcoming(5)
            };

            if (teacher != null)
            {
                model.AssignedClasses = InMemoryDatabase.Classes.Where(c => c.TeacherId == teacher.TeacherId).ToList();
                var classIds = model.AssignedClasses.Select(c => c.ClassId).ToList();
                model.AssignedStudents = InMemoryDatabase.Students.Where(s => classIds.Contains(s.ClassId)).ToList();
            }

            return View(model);
        }

        [AuthorizeSession(UserRole.Student)]
        public IActionResult StudentDashboard()
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var student = _studentService.GetByUserId(userId);

            var model = new DashboardViewModel
            {
                CurrentStudent = student,
                RecentAnnouncements = _announcementService.GetRecent(5),
                UpcomingEvents = _eventService.GetUpcoming(5)
            };

            if (student != null)
            {
                model.Subjects = _subjectService.GetByClassId(student.ClassId);
                model.Results = _examService.GetResultsByStudentId(student.StudentId);
                model.AttendanceRecords = _attendanceService.GetByStudentId(student.StudentId);
            }

            return View(model);
        }

        [AuthorizeSession(UserRole.Parent)]
        public IActionResult ParentDashboard()
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var parent = _parentService.GetByUserId(userId);

            var model = new DashboardViewModel
            {
                RecentAnnouncements = _announcementService.GetRecent(5),
                UpcomingEvents = _eventService.GetUpcoming(5)
            };

            if (parent != null)
            {
                model.Children = _parentService.GetChildren(parent.ParentId);
            }

            return View(model);
        }
    }
}
