namespace SchoolManagementSystem.Models
{
    public class LoginViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        // Fields for Student Registration
        public int? StudentAge { get; set; }
        public int? StudentClassId { get; set; }
        public string? ParentName { get; set; }

        // Fields for Teacher Registration
        public string? TeacherSubject { get; set; }
        public string? TeacherDepartment { get; set; }
        public string? TeacherPhone { get; set; }

        // Fields for Parent Registration
        public string? ParentPhone { get; set; }
        public string? ChildName { get; set; }
        public string? ChildRollNo { get; set; }
        public string? ChildEnrollmentNo { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }
        public int TotalSubjects { get; set; }
        public int TotalParents { get; set; }
        public List<Announcement> RecentAnnouncements { get; set; } = new();
        public List<Event> UpcomingEvents { get; set; } = new();

        // Teacher-specific
        public List<ClassRoom> AssignedClasses { get; set; } = new();
        public List<Student> AssignedStudents { get; set; } = new();

        // Student-specific
        public Student? CurrentStudent { get; set; }
        public List<Subject> Subjects { get; set; } = new();
        public List<ExamResult> Results { get; set; } = new();
        public List<Attendance> AttendanceRecords { get; set; } = new();

        // Parent-specific
        public List<Student> Children { get; set; } = new();
    }

    public class ProfileViewModel
    {
        public User? User { get; set; }
        public Student? Student { get; set; }
        public Teacher? Teacher { get; set; }
        public Parent? Parent { get; set; }
    }

    public class AttendanceMarkViewModel
    {
        public int ClassId { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public List<StudentAttendanceEntry> Entries { get; set; } = new();
    }

    public class StudentAttendanceEntry
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    }

    public class ExamResultEntryViewModel
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; } = string.Empty;
        public List<StudentMarkEntry> Entries { get; set; } = new();
    }

    public class StudentMarkEntry
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int MarksObtained { get; set; }
        public int TotalMarks { get; set; } = 100;
    }
}
