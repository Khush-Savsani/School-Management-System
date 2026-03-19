using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class ClassService
    {
        public List<ClassRoom> GetAll()
        {
            var classes = InMemoryDatabase.Classes.ToList();
            foreach (var c in classes)
                c.TeacherName = InMemoryDatabase.Teachers.FirstOrDefault(t => t.TeacherId == c.TeacherId)?.Name;
            return classes;
        }

        public ClassRoom? GetById(int id) => InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == id);

        public void Create(ClassRoom classRoom)
        {
            classRoom.ClassId = InMemoryDatabase.Classes.Any() ? InMemoryDatabase.Classes.Max(c => c.ClassId) + 1 : 1;
            InMemoryDatabase.Classes.Add(classRoom);
        }

        public void Update(ClassRoom classRoom)
        {
            var existing = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == classRoom.ClassId);
            if (existing != null)
            {
                existing.ClassName = classRoom.ClassName;
                existing.TeacherId = classRoom.TeacherId;
            }
        }

        public void Delete(int id)
        {
            var classRoom = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == id);
            if (classRoom != null) InMemoryDatabase.Classes.Remove(classRoom);
        }
    }
}
