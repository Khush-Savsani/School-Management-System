using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
    public class AttendanceController : Controller
    {
        private readonly AttendanceService _attendanceService;
        private readonly StudentService _studentService;
        private readonly ClassService _classService;

        public AttendanceController(AttendanceService attendanceService, StudentService studentService, ClassService classService)
        {
            _attendanceService = attendanceService;
            _studentService = studentService;
            _classService = classService;
        }

        public IActionResult Index(int? classId, DateTime? date)
        {
            var records = _attendanceService.GetAll();
            if (classId.HasValue && classId.Value > 0)
                records = records.Where(a => a.ClassId == classId.Value).ToList();
            if (date.HasValue)
                records = records.Where(a => a.Date.Date == date.Value.Date).ToList();

            ViewBag.Classes = _classService.GetAll();
            ViewBag.SelectedClassId = classId;
            ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd");
            return View(records);
        }

        public IActionResult Mark()
        {
            ViewBag.Classes = _classService.GetAll();
            return View(new AttendanceMarkViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LoadStudents(int classId, DateTime date)
        {
            var students = _studentService.GetByClassId(classId);
            var existingAttendance = _attendanceService.GetByClassAndDate(classId, date);

            var model = new AttendanceMarkViewModel
            {
                ClassId = classId,
                Date = date,
                Entries = students.Select(s =>
                {
                    var existing = existingAttendance.FirstOrDefault(a => a.StudentId == s.StudentId);
                    return new StudentAttendanceEntry
                    {
                        StudentId = s.StudentId,
                        StudentName = s.Name,
                        Status = existing?.Status ?? AttendanceStatus.Present
                    };
                }).ToList()
            };

            ViewBag.Classes = _classService.GetAll();
            return View("Mark", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAttendance(AttendanceMarkViewModel model)
        {
            if (model.Entries != null && model.Entries.Any())
            {
                var records = model.Entries.Select(e => new Attendance
                {
                    StudentId = e.StudentId,
                    Date = model.Date,
                    Status = e.Status
                }).ToList();

                _attendanceService.MarkAttendance(records);
                TempData["Success"] = "Attendance marked successfully!";
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var record = InMemoryDatabase.AttendanceRecords.FirstOrDefault(a => a.AttendanceId == id);
            if (record == null) return NotFound();
            record.StudentName = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == record.StudentId)?.Name;
            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Attendance attendance)
        {
            _attendanceService.Update(attendance);
            TempData["Success"] = "Attendance updated successfully!";
            return RedirectToAction("Index");
        }
    }
}
