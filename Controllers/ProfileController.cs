using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Filters;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    [AuthorizeSession]
    public class ProfileController : Controller
    {
        private readonly AuthService _authService;

        public ProfileController(AuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Index()
        {
            var userId = int.Parse(Request.Cookies["UserId"]!);
            var user = _authService.GetUserById(userId);
            if (user == null) return RedirectToAction("Login", "Account");

            var model = new ProfileViewModel { User = user };

            switch (user.Role)
            {
                case UserRole.Student:
                    model.Student = InMemoryDatabase.Students.FirstOrDefault(s => s.UserId == userId);
                    break;
                case UserRole.Teacher:
                    model.Teacher = InMemoryDatabase.Teachers.FirstOrDefault(t => t.UserId == userId);
                    break;
                case UserRole.Parent:
                    model.Parent = InMemoryDatabase.Parents.FirstOrDefault(p => p.UserId == userId);
                    break;
            }

            return View(model);
        }
    }
}
