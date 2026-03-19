using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class AttendanceService
    {
        public List<Attendance> GetAll()
        {
            var records = InMemoryDatabase.AttendanceRecords.ToList();
            foreach (var a in records)
            {
                var student = InMemoryDatabase.Students.FirstOrDefault(s => s.StudentId == a.StudentId);
                a.StudentName = student?.Name;
                a.ClassId = student?.ClassId;
            }
            return records;
        }

        public List<Attendance> GetByStudentId(int studentId)
        {
            return InMemoryDatabase.AttendanceRecords.Where(a => a.StudentId == studentId).OrderByDescending(a => a.Date).ToList();
        }

        public List<Attendance> GetByClassAndDate(int classId, DateTime date)
        {
            var studentIds = InMemoryDatabase.Students.Where(s => s.ClassId == classId).Select(s => s.StudentId).ToList();
            return InMemoryDatabase.AttendanceRecords.Where(a => studentIds.Contains(a.StudentId) && a.Date.Date == date.Date).ToList();
        }

        public void MarkAttendance(List<Attendance> records)
        {
            foreach (var record in records)
            {
                // Remove existing attendance for the same student and date
                var existing = InMemoryDatabase.AttendanceRecords.FirstOrDefault(a => a.StudentId == record.StudentId && a.Date.Date == record.Date.Date);
                if (existing != null) InMemoryDatabase.AttendanceRecords.Remove(existing);

                record.AttendanceId = InMemoryDatabase.AttendanceRecords.Any() ? InMemoryDatabase.AttendanceRecords.Max(a => a.AttendanceId) + 1 : 1;
                InMemoryDatabase.AttendanceRecords.Add(record);
            }
        }

        public void Update(Attendance attendance)
        {
            var existing = InMemoryDatabase.AttendanceRecords.FirstOrDefault(a => a.AttendanceId == attendance.AttendanceId);
            if (existing != null)
            {
                existing.Status = attendance.Status;
                existing.Date = attendance.Date;
            }
        }
    }
}
