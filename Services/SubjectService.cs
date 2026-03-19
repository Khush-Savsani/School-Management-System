using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class SubjectService
    {
        public List<Subject> GetAll()
        {
            var subjects = InMemoryDatabase.Subjects.ToList();
            foreach (var s in subjects)
                s.ClassName = InMemoryDatabase.Classes.FirstOrDefault(c => c.ClassId == s.ClassId)?.ClassName;
            return subjects;
        }

        public List<Subject> GetByClassId(int classId) => InMemoryDatabase.Subjects.Where(s => s.ClassId == classId).ToList();
        public Subject? GetById(int id) => InMemoryDatabase.Subjects.FirstOrDefault(s => s.SubjectId == id);

        public void Create(Subject subject)
        {
            subject.SubjectId = InMemoryDatabase.Subjects.Any() ? InMemoryDatabase.Subjects.Max(s => s.SubjectId) + 1 : 1;
            InMemoryDatabase.Subjects.Add(subject);
        }

        public void Update(Subject subject)
        {
            var existing = InMemoryDatabase.Subjects.FirstOrDefault(s => s.SubjectId == subject.SubjectId);
            if (existing != null)
            {
                existing.SubjectName = subject.SubjectName;
                existing.ClassId = subject.ClassId;
            }
        }

        public void Delete(int id)
        {
            var subject = InMemoryDatabase.Subjects.FirstOrDefault(s => s.SubjectId == id);
            if (subject != null) InMemoryDatabase.Subjects.Remove(subject);
        }
    }
}
