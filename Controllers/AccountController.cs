using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            if (Request.Cookies["UserId"] != null)
                return RedirectToAction("Index", "Dashboard");
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                ViewBag.Error = "Username and Password are required.";
                return View(model);
            }

            var user = _authService.Login(model.Username, model.Password);
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password. Make sure your password starts with the correct role prefix.";
                return View(model);
            }

            // Set cookies
            Response.Cookies.Append("UserId", user.UserId.ToString(), new CookieOptions { HttpOnly = true });
            Response.Cookies.Append("Username", user.Username, new CookieOptions { HttpOnly = true });
            Response.Cookies.Append("FullName", user.FullName, new CookieOptions { HttpOnly = true });
            Response.Cookies.Append("UserRole", user.Role.ToString(), new CookieOptions { HttpOnly = true });

            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            ViewBag.Classes = SchoolManagementSystem.Data.InMemoryDatabase.Classes;
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            ViewBag.Classes = SchoolManagementSystem.Data.InMemoryDatabase.Classes;

            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password) ||
                string.IsNullOrEmpty(model.FullName) || string.IsNullOrEmpty(model.Email))
            {
                ViewBag.Error = "All fields are required.";
                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View(model);
            }

            // Validate role-based password prefix
            if (!_authService.ValidatePasswordPrefix(model.Password, model.Role))
            {
                ViewBag.Error = AuthService.GetPasswordRule(model.Role);
                return View(model);
            }

            if (model.Password.Length < 6)
            {
                ViewBag.Error = "Password must be at least 6 characters long.";
                return View(model);
            }

            var result = _authService.Register(model);
            if (!result.Success)
            {
                ViewBag.Error = result.ErrorMessage;
                return View(model);
            }

            // Auto-login after registration: set cookies and redirect to dashboard
            var user = _authService.GetUserByUsername(model.Username);
            if (user != null)
            {
                Response.Cookies.Append("UserId", user.UserId.ToString(), new CookieOptions { HttpOnly = true });
                Response.Cookies.Append("Username", user.Username, new CookieOptions { HttpOnly = true });
                Response.Cookies.Append("FullName", user.FullName, new CookieOptions { HttpOnly = true });
                Response.Cookies.Append("UserRole", user.Role.ToString(), new CookieOptions { HttpOnly = true });
            }

            TempData["Success"] = "Registration successful! Welcome to School Management System.";
            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("Username");
            Response.Cookies.Delete("FullName");
            Response.Cookies.Delete("UserRole");
            return RedirectToAction("Login");
        }

        // GET: /Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
