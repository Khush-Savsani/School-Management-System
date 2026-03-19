using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
    public class ExamController : Controller
    {
        private readonly ExamService _examService;
        private readonly SubjectService _subjectService;
        private readonly ClassService _classService;
        private readonly StudentService _studentService;

        public ExamController(ExamService examService, SubjectService subjectService, ClassService classService, StudentService studentService)
        {
            _examService = examService;
            _subjectService = subjectService;
            _classService = classService;
            _studentService = studentService;
        }

        public IActionResult Index()
        {
            return View(_examService.GetAll());
        }

        [AuthorizeSession(UserRole.Teacher)]
        public IActionResult Create()
        {
            ViewBag.Subjects = _subjectService.GetAll();
            ViewBag.Classes = _classService.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Teacher)]
        public IActionResult Create(Exam exam)
        {
            if (string.IsNullOrEmpty(exam.ExamName))
            {
                ViewBag.Subjects = _subjectService.GetAll();
                ViewBag.Classes = _classService.GetAll();
                ViewBag.Error = "Exam name is required.";
                return View(exam);
            }
            _examService.Create(exam);
            TempData["Success"] = "Exam created successfully!";
            return RedirectToAction("Index");
        }

        [AuthorizeSession(UserRole.Teacher)]
        public IActionResult AddMarks(int id)
        {
            var exam = _examService.GetById(id);
            if (exam == null) return NotFound();

            var students = _studentService.GetByClassId(exam.ClassId);
            var existingResults = _examService.GetResultsByExamId(id);

            var model = new ExamResultEntryViewModel
            {
                ExamId = id,
                ExamName = exam.ExamName,
                Entries = students.Select(s =>
                {
                    var existing = existingResults.FirstOrDefault(r => r.StudentId == s.StudentId);
                    return new StudentMarkEntry
                    {
                        StudentId = s.StudentId,
                        StudentName = s.Name,
                        MarksObtained = existing?.MarksObtained ?? 0,
                        TotalMarks = existing?.TotalMarks ?? 100
                    };
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeSession(UserRole.Teacher)]
        public IActionResult AddMarks(ExamResultEntryViewModel model)
        {
            if (model.Entries != null && model.Entries.Any())
            {
                var results = model.Entries.Select(e => new ExamResult
                {
                    ExamId = model.ExamId,
                    StudentId = e.StudentId,
                    MarksObtained = e.MarksObtained,
                    TotalMarks = e.TotalMarks
                }).ToList();

                _examService.AddResults(results);
                TempData["Success"] = "Marks saved successfully!";
            }
            return RedirectToAction("Results", new { id = model.ExamId });
        }

        [AuthorizeSession(UserRole.Teacher)]
        public IActionResult Results(int id)
        {
            var exam = _examService.GetById(id);
            if (exam == null) return NotFound();

            ViewBag.ExamName = exam.ExamName;
            ViewBag.ExamId = id;
            return View(_examService.GetResultsByExamId(id));
        }
    }
}
