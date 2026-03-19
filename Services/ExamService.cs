using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class ExamService
    {
        public List<Exam> GetAll()
        {
            var exams = InMemoryDatabase.Exams.ToList();
            foreach (var e in exams)
            {
                e.SubjectName = InMemoryDatabase.Subjects.FirstOrDefault(s => s.SubjectId == e.SubjectId)?.SubjectName;
                e.ClassName = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == e.ClassId)?.ClassName;
            }
            return exams;
        }

        public Exam? GetById(int id) => InMemoryDatabase.Exams.FirstOrDefault(e => e.ExamId == id);

        public void Create(Exam exam)
        {
            exam.ExamId = InMemoryDatabase.Exams.Any() ? InMemoryDatabase.Exams.Max(e => e.ExamId) + 1 : 1;
            InMemoryDatabase.Exams.Add(exam);
        }

        public List<ExamResult> GetResultsByExamId(int examId)
        {
            var results = InMemoryDatabase.ExamResults.Where(r => r.ExamId == examId).ToList();
            foreach (var r in results)
            {
                r.StudentName = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == r.StudentId)?.Name;
                var exam = InMemoryDatabase.Exams.FirstOrDefault(e => e.ExamId == r.ExamId);
                r.ExamName = exam?.ExamName;
                r.SubjectName = InMemoryDatabase.Subjects.FirstOrDefault(s => s.SubjectId == exam?.SubjectId)?.SubjectName;
            }
            return results;
        }

        public List<ExamResult> GetResultsByStudentId(int studentId)
        {
            var results = InMemoryDatabase.ExamResults.Where(r => r.StudentId == studentId).ToList();
            foreach (var r in results)
            {
                var exam = InMemoryDatabase.Exams.FirstOrDefault(e => e.ExamId == r.ExamId);
                r.ExamName = exam?.ExamName;
                r.SubjectName = InMemoryDatabase.Subjects.FirstOrDefault(s => s.SubjectId == exam?.SubjectId)?.SubjectName;
            }
            return results;
        }

        public void AddResults(List<ExamResult> results)
        {
            foreach (var result in results)
            {
                var existing = InMemoryDatabase.ExamResults.FirstOrDefault(r => r.ExamId == result.ExamId && r.StudentId == result.StudentId);
                if (existing != null)
                {
                    existing.MarksObtained = result.MarksObtained;
                    existing.TotalMarks = result.TotalMarks;
                }
                else
                {
                    result.ResultId = InMemoryDatabase.ExamResults.Any() ? InMemoryDatabase.ExamResults.Max(r => r.ResultId) + 1 : 1;
                    InMemoryDatabase.ExamResults.Add(result);
                }
            }
        }
    }
}
