using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class ParentService
    {
        public List<Parent> GetAll() => InMemoryDatabase.Parents.ToList();
        public Parent? GetById(int id) => InMemoryDatabase.Parents.FirstOrDefault(p => p.ParentId == id);
        public Parent? GetByUserId(int userId) => InMemoryDatabase.Parents.FirstOrDefault(p => p.UserId == userId);

        public List<Student> GetChildren(int parentId)
        {
            var children = InMemoryDatabase.Students.Where(s => s.ParentId == parentId).ToList();
            foreach (var c in children)
                c.ClassName = InMemoryDatabase.Classes.FirstOrDefault(cl => cl.ClassId == c.ClassId)?.ClassName;
            return children;
        }
    }
}
