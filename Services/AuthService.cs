using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class AuthService
    {
        /// <summary>
        /// Password prefix rules per role for security.
        /// Student: must start with "S"
        /// Teacher: must start with "T"
        /// Parent: must start with "P"
        /// Staff: must start with "St"
        /// Admin: must start with "A"
        /// </summary>
        public static string GetPasswordPrefix(UserRole role)
        {
            return role switch
            {
                UserRole.Student => "S",
                UserRole.Teacher => "T",
                UserRole.Parent => "P",
                UserRole.Admin => "A",
                _ => ""
            };
        }

        public static string GetPasswordRule(UserRole role)
        {
            return role switch
            {
                UserRole.Student => "Password must start with 'S' (e.g., Spassword123)",
                UserRole.Teacher => "Password must start with 'T' (e.g., Tpassword123)",
                UserRole.Parent => "Password must start with 'P' (e.g., Ppassword123)",
                UserRole.Admin => "Password must start with 'A' (e.g., Apassword123)",
                _ => ""
            };
        }

        public bool ValidatePasswordPrefix(string password, UserRole role)
        {
            var prefix = GetPasswordPrefix(role);
            return !string.IsNullOrEmpty(password) && password.StartsWith(prefix, StringComparison.Ordinal);
        }

        public User? Login(string username, string password)
        {
            var user = InMemoryDatabase.Users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            // Also validate password prefix matches the user's role
            if (user != null && !ValidatePasswordPrefix(password, user.Role))
                return null;

            return user;
        }

        public (bool Success, string ErrorMessage) Register(RegisterViewModel model)
        {
            // Check username uniqueness
            if (InMemoryDatabase.Users.Any(u => u.Username.Equals(model.Username, StringComparison.OrdinalIgnoreCase)))
                return (false, "Username already exists. Please choose a different username.");

            // Validate teacher fields
            if (model.Role == UserRole.Teacher)
            {
                if (string.IsNullOrEmpty(model.TeacherPhone))
                    return (false, "Phone number is required for teachers.");
                
                if (!System.Text.RegularExpressions.Regex.IsMatch(model.TeacherPhone, @"^\d{10}$"))
                    return (false, "Phone number must be exactly 10 digits.");
                
                if (string.IsNullOrEmpty(model.TeacherSubject))
                    return (false, "Subject is required for teachers.");
                
                if (string.IsNullOrEmpty(model.TeacherDepartment))
                    return (false, "Department is required for teachers.");
            }

            // Validate parent phone number
            if (model.Role == UserRole.Parent)
            {
                if (string.IsNullOrEmpty(model.ParentPhone))
                    return (false, "Phone number is required for parents.");
                
                if (!System.Text.RegularExpressions.Regex.IsMatch(model.ParentPhone, @"^\d{10}$"))
                    return (false, "Phone number must be exactly 10 digits.");
            }

            Student? verifiedStudent = null;

            if (model.Role == UserRole.Parent)
            {
                verifiedStudent = InMemoryDatabase.Students.FirstOrDefault(s => 
                    s.Name.Equals(model.ChildName, StringComparison.OrdinalIgnoreCase) && 
                    s.RollNo == model.ChildRollNo && 
                    s.EnrollmentNo == model.ChildEnrollmentNo);

                if (verifiedStudent == null)
                    return (false, "Child verification failed. Please check the student name, roll number, and enrollment number.");
            }

            var newId = InMemoryDatabase.Users.Any() ? InMemoryDatabase.Users.Max(u => u.UserId) + 1 : 1;
            var user = new User
            {
                UserId = newId,
                Username = model.Username,
                Password = model.Password,
                Email = model.Email,
                FullName = model.FullName,
                Role = model.Role
            };
            InMemoryDatabase.Users.Add(user);

            // Create role-specific record
            switch (model.Role)
            {
                case UserRole.Student:
                    var studentId = InMemoryDatabase.Students.Any() ? InMemoryDatabase.Students.Max(s => s.StudentId) + 1 : 1;
                    var enrollmentNo = $"230021714100{studentId:D2}";
                    var rollNo = $"R{studentId:D4}";
                    
                    // Create unlinked parent record for ParentName if provided
                    int? parentId = null;
                    if (!string.IsNullOrEmpty(model.ParentName))
                    {
                        parentId = InMemoryDatabase.Parents.Any() ? InMemoryDatabase.Parents.Max(p => p.ParentId) + 1 : 1;
                        InMemoryDatabase.Parents.Add(new Parent { ParentId = parentId.Value, Name = model.ParentName, Email = "pending@email.com", UserId = null });
                    }

                    InMemoryDatabase.Students.Add(new Student { 
                        StudentId = studentId, Name = model.FullName, Email = model.Email, 
                        Age = model.StudentAge ?? 15, ClassId = model.StudentClassId ?? 1, ParentId = parentId,
                        UserId = newId, RollNo = rollNo, EnrollmentNo = enrollmentNo 
                    });
                    break;
                case UserRole.Teacher:
                    var teacherId = InMemoryDatabase.Teachers.Any() ? InMemoryDatabase.Teachers.Max(t => t.TeacherId) + 1 : 1;
                    InMemoryDatabase.Teachers.Add(new Teacher { 
                        TeacherId = teacherId, 
                        Name = model.FullName, 
                        Email = model.Email, 
                        Phone = model.TeacherPhone ?? string.Empty,
                        Subject = model.TeacherSubject ?? "General", 
                        Department = model.TeacherDepartment ?? "General", 
                        UserId = newId 
                    });
                    break;
                case UserRole.Parent:
                    var newParentId = InMemoryDatabase.Parents.Any() ? InMemoryDatabase.Parents.Max(p => p.ParentId) + 1 : 1;
                    InMemoryDatabase.Parents.Add(new Parent { 
                        ParentId = newParentId, 
                        Name = model.FullName, 
                        Email = model.Email, 
                        Phone = model.ParentPhone ?? string.Empty,
                        UserId = newId 
                    });
                    
                    // Link to verified student
                    if (verifiedStudent != null)
                    {
                        verifiedStudent.ParentId = newParentId;
                    }
                    break;
            }

            return (true, string.Empty);
        }

        public User? GetUserById(int userId)
        {
            return InMemoryDatabase.Users.FirstOrDefault(u => u.UserId == userId);
        }

        public User? GetUserByUsername(string username)
        {
            return InMemoryDatabase.Users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }
}
