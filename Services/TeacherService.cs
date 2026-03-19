using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class TeacherService
    {
        public List<Teacher> GetAll()
        {
            var teachers = InMemoryDatabase.Teachers.ToList();
            foreach (var t in teachers)
                t.ClassName = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == t.ClassId)?.ClassName;
            return teachers;
        }

        public Teacher? GetById(int id) => InMemoryDatabase.Teachers.FirstOrDefault(t => t.TeacherId == id);
        public Teacher? GetByUserId(int userId) => InMemoryDatabase.Teachers.FirstOrDefault(t => t.UserId == userId);

        public void Create(Teacher teacher)
        {
            teacher.TeacherId = InMemoryDatabase.Teachers.Any() ? InMemoryDatabase.Teachers.Max(t => t.TeacherId) + 1 : 1;
            InMemoryDatabase.Teachers.Add(teacher);
        }

        public void Update(Teacher teacher)
        {
            var existing = InMemoryDatabase.Teachers.FirstOrDefault(t => t.TeacherId == teacher.TeacherId);
            if (existing != null)
            {
                existing.Name = teacher.Name;
                existing.Email = teacher.Email;
                existing.Phone = teacher.Phone;
                existing.Subject = teacher.Subject;
                existing.Department = teacher.Department;
                existing.ClassId = teacher.ClassId;
            }
        }

        public void Delete(int id)
        {
            var teacher = InMemoryDatabase.Teachers.FirstOrDefault(t => t.TeacherId == id);
            if (teacher != null) InMemoryDatabase.Teachers.Remove(teacher);
        }
    }
}
