using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Data
{
    public static class InMemoryDatabase
    {
        public static List<User> Users = new List<User>();
        public static List<Student> Students = new List<Student>();
        public static List<Teacher> Teachers = new List<Teacher>();
        public static List<Parent> Parents = new List<Parent>();
        public static List<ClassRoom> Classes = new List<ClassRoom>();
        public static List<Subject> Subjects = new List<Subject>();
        public static List<Attendance> AttendanceRecords = new List<Attendance>();
        public static List<Exam> Exams = new List<Exam>();
        public static List<ExamResult> ExamResults = new List<ExamResult>();
        public static List<Announcement> Announcements = new List<Announcement>();
        public static List<Event> Events = new List<Event>();
        public static List<SickLeave> SickLeaves = new List<SickLeave>();

        public static void SeedData()
        {
            // ===== USERS =====
            Users.AddRange(new List<User>
            {
                new User { UserId = 1, Username = "admin", Password = "Aadmin123", Email = "admin@school.com", FullName = "System Admin", Role = UserRole.Admin },
                new User { UserId = 2, Username = "teacher1", Password = "Tteacher123", Email = "john.smith@school.com", FullName = "John Smith", Role = UserRole.Teacher },
                new User { UserId = 3, Username = "teacher2", Password = "Tteacher123", Email = "jane.doe@school.com", FullName = "Jane Doe", Role = UserRole.Teacher },
                new User { UserId = 4, Username = "student1", Password = "Sstudent123", Email = "alice@school.com", FullName = "Alice Johnson", Role = UserRole.Student },
                new User { UserId = 5, Username = "student2", Password = "Sstudent123", Email = "bob@school.com", FullName = "Bob Williams", Role = UserRole.Student },
                new User { UserId = 6, Username = "parent1", Password = "Pparent123", Email = "mrjohnson@email.com", FullName = "Robert Johnson", Role = UserRole.Parent },
                new User { UserId = 7, Username = "parent2", Password = "Pparent123", Email = "mrwilliams@email.com", FullName = "David Williams", Role = UserRole.Parent },
                new User { UserId = 9, Username = "student3", Password = "Sstudent123", Email = "charlie@school.com", FullName = "Charlie Brown", Role = UserRole.Student },
                new User { UserId = 10, Username = "student4", Password = "Sstudent123", Email = "diana@school.com", FullName = "Diana Prince", Role = UserRole.Student },
            });

            // ===== PARENTS =====
            Parents.AddRange(new List<Parent>
            {
                new Parent { ParentId = 1, Name = "Robert Johnson", Email = "mrjohnson@email.com", Phone = "555-0101", UserId = 6 },
                new Parent { ParentId = 2, Name = "David Williams", Email = "mrwilliams@email.com", Phone = "555-0102", UserId = 7 },
            });

            // ===== CLASSES =====
            Classes.AddRange(new List<ClassRoom>
            {
                new ClassRoom { ClassId = 1, ClassName = "Class 10-A", TeacherId = 1 },
                new ClassRoom { ClassId = 2, ClassName = "Class 10-B", TeacherId = 2 },
                new ClassRoom { ClassId = 3, ClassName = "Class 9-A", TeacherId = 1 },
                new ClassRoom { ClassId = 4, ClassName = "Class 9-B", TeacherId = 2 },
            });

            // ===== TEACHERS =====
            Teachers.AddRange(new List<Teacher>
            {
                new Teacher { TeacherId = 1, Name = "John Smith", Email = "john.smith@school.com", Phone = "555-0201", Subject = "Mathematics", Department = "Science", ClassId = 1, UserId = 2 },
                new Teacher { TeacherId = 2, Name = "Jane Doe", Email = "jane.doe@school.com", Phone = "555-0202", Subject = "English", Department = "Arts", ClassId = 2, UserId = 3 },
            });

            // ===== STUDENTS =====
            Students.AddRange(new List<Student>
            {
                new Student { StudentId = 1, Name = "Alice Johnson", Email = "alice@school.com", Age = 16, ParentId = 1, ClassId = 1, UserId = 4, RollNo = "R0001", EnrollmentNo = "23002171410001" },
                new Student { StudentId = 2, Name = "Bob Williams", Email = "bob@school.com", Age = 15, ParentId = 2, ClassId = 1, UserId = 5, RollNo = "R0002", EnrollmentNo = "23002171410002" },
                new Student { StudentId = 3, Name = "Charlie Brown", Email = "charlie@school.com", Age = 16, ParentId = 1, ClassId = 2, UserId = 9, RollNo = "R0003", EnrollmentNo = "23002171410003" },
                new Student { StudentId = 4, Name = "Diana Prince", Email = "diana@school.com", Age = 15, ParentId = 2, ClassId = 2, UserId = 10, RollNo = "R0004", EnrollmentNo = "23002171410004" },
            });

            // ===== SUBJECTS =====
            Subjects.AddRange(new List<Subject>
            {
                new Subject { SubjectId = 1, SubjectName = "Mathematics", ClassId = 1 },
                new Subject { SubjectId = 2, SubjectName = "English", ClassId = 1 },
                new Subject { SubjectId = 3, SubjectName = "Science", ClassId = 1 },
                new Subject { SubjectId = 4, SubjectName = "Mathematics", ClassId = 2 },
                new Subject { SubjectId = 5, SubjectName = "English", ClassId = 2 },
                new Subject { SubjectId = 6, SubjectName = "History", ClassId = 2 },
            });

            // ===== ATTENDANCE =====
            AttendanceRecords.AddRange(new List<Attendance>
            {
                new Attendance { AttendanceId = 1, StudentId = 1, Date = DateTime.Today.AddDays(-2), Status = AttendanceStatus.Present },
                new Attendance { AttendanceId = 2, StudentId = 2, Date = DateTime.Today.AddDays(-2), Status = AttendanceStatus.Present },
                new Attendance { AttendanceId = 3, StudentId = 3, Date = DateTime.Today.AddDays(-2), Status = AttendanceStatus.Absent },
                new Attendance { AttendanceId = 4, StudentId = 4, Date = DateTime.Today.AddDays(-2), Status = AttendanceStatus.Late },
                new Attendance { AttendanceId = 5, StudentId = 1, Date = DateTime.Today.AddDays(-1), Status = AttendanceStatus.Present },
                new Attendance { AttendanceId = 6, StudentId = 2, Date = DateTime.Today.AddDays(-1), Status = AttendanceStatus.Absent },
                new Attendance { AttendanceId = 7, StudentId = 3, Date = DateTime.Today.AddDays(-1), Status = AttendanceStatus.Present },
                new Attendance { AttendanceId = 8, StudentId = 4, Date = DateTime.Today.AddDays(-1), Status = AttendanceStatus.Present },
            });

            // ===== EXAMS =====
            Exams.AddRange(new List<Exam>
            {
                new Exam { ExamId = 1, ExamName = "Mid-Term Math", SubjectId = 1, ClassId = 1, Date = DateTime.Today.AddDays(-10) },
                new Exam { ExamId = 2, ExamName = "Mid-Term English", SubjectId = 2, ClassId = 1, Date = DateTime.Today.AddDays(-9) },
                new Exam { ExamId = 3, ExamName = "Mid-Term Math", SubjectId = 4, ClassId = 2, Date = DateTime.Today.AddDays(-8) },
            });

            // ===== EXAM RESULTS =====
            ExamResults.AddRange(new List<ExamResult>
            {
                new ExamResult { ResultId = 1, ExamId = 1, StudentId = 1, MarksObtained = 85, TotalMarks = 100 },
                new ExamResult { ResultId = 2, ExamId = 1, StudentId = 2, MarksObtained = 72, TotalMarks = 100 },
                new ExamResult { ResultId = 3, ExamId = 2, StudentId = 1, MarksObtained = 90, TotalMarks = 100 },
                new ExamResult { ResultId = 4, ExamId = 2, StudentId = 2, MarksObtained = 68, TotalMarks = 100 },
                new ExamResult { ResultId = 5, ExamId = 3, StudentId = 3, MarksObtained = 78, TotalMarks = 100 },
                new ExamResult { ResultId = 6, ExamId = 3, StudentId = 4, MarksObtained = 92, TotalMarks = 100 },
            });

            // ===== ANNOUNCEMENTS =====
            Announcements.AddRange(new List<Announcement>
            {
                new Announcement { AnnouncementId = 1, Title = "Welcome to New Academic Year", Content = "We are pleased to welcome all students and staff to the new academic year 2026. Let's make it a great one!", Date = DateTime.Today.AddDays(-5), CreatedBy = "admin" },
                new Announcement { AnnouncementId = 2, Title = "Parent-Teacher Meeting", Content = "A parent-teacher meeting is scheduled for next Friday. All parents are requested to attend.", Date = DateTime.Today.AddDays(-2), CreatedBy = "admin" },
                new Announcement { AnnouncementId = 3, Title = "Science Fair Coming Soon", Content = "Annual science fair will be held on March 25th. Students interested in participating should register by March 18th.", Date = DateTime.Today.AddDays(-1), CreatedBy = "teacher1" },
            });

            // ===== EVENTS =====
            Events.AddRange(new List<Event>
            {
                new Event { EventId = 1, Title = "Annual Sports Day", Description = "Join us for a full day of sports competitions and fun activities.", Date = DateTime.Today.AddDays(15), Location = "School Ground" },
                new Event { EventId = 2, Title = "Science Exhibition", Description = "Students will showcase their science projects.", Date = DateTime.Today.AddDays(25), Location = "School Auditorium" },
                new Event { EventId = 3, Title = "Cultural Festival", Description = "Annual cultural festival with music, dance, and drama.", Date = DateTime.Today.AddDays(35), Location = "School Auditorium" },
            });
        }
    }
}
