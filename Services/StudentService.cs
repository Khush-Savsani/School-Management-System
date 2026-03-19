using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class StudentService
    {
        public List<Student> GetAll()
        {
            var students = InMemoryDatabase.Students.ToList();
            foreach (var s in students)
            {
                s.ClassName = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == s.ClassId)?.ClassName;
                s.ParentName = InMemoryDatabase.Parents.FirstOrDefault(p => p.ParentId == s.ParentId)?.Name;
            }
            return students;
        }

        public Student? GetById(int id)
        {
            var s = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == id);
            if (s != null)
            {
                s.ClassName = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == s.ClassId)?.ClassName;
                s.ParentName = InMemoryDatabase.Parents.FirstOrDefault(p => p.ParentId == s.ParentId)?.Name;
            }
            return s;
        }

        public Student? GetByUserId(int userId)
        {
            return InMemoryDatabase.Students.FirstOrDefault(s => s.UserId == userId);
        }

        public List<Student> GetByClassId(int classId)
        {
            return InMemoryDatabase.Students.Where(s => s.ClassId == classId).ToList();
        }

        public List<Student> Search(string? searchTerm, int? classId)
        {
            var query = InMemoryDatabase.Students.AsEnumerable();
            if (!string.IsNullOrEmpty(searchTerm))
                query = query.Where(s => s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || s.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            if (classId.HasValue && classId.Value > 0)
                query = query.Where(s => s.ClassId == classId.Value);

            var students = query.ToList();
            foreach (var s in students)
            {
                s.ClassName = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == s.ClassId)?.ClassName;
                s.ParentName = InMemoryDatabase.Parents.FirstOrDefault(p => p.ParentId == s.ParentId)?.Name;
            }
            return students;
        }

        public void Create(Student student)
        {
            student.StudentId = InMemoryDatabase.Students.Any() ? InMemoryDatabase.Students.Max(s => s.StudentId) + 1 : 1;
            InMemoryDatabase.Students.Add(student);
        }

        public void Update(Student student)
        {
            var existing = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == student.StudentId);
            if (existing != null)
            {
                existing.Name = student.Name;
                existing.Email = student.Email;
                existing.Age = student.Age;
                existing.ParentId = student.ParentId;
                existing.ClassId = student.ClassId;
            }
        }

        public void Delete(int id)
        {
            var student = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
                InMemoryDatabase.Students.Remove(student);
        }
    }
}
