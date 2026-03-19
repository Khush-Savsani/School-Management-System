using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Filters
{
    /// <summary>
    /// Custom authorization filter that checks session for logged-in user and validates role.
    /// Usage: [AuthorizeSession] or [AuthorizeSession(UserRole.Admin, UserRole.Teacher)]
    /// </summary>
    public class AuthorizeSessionAttribute : ActionFilterAttribute
    {
        private readonly UserRole[] _allowedRoles;

        public AuthorizeSessionAttribute(params UserRole[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Request.Cookies["UserId"];
            var userRole = context.HttpContext.Request.Cookies["UserRole"];

            // Check if user is logged in
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // Check role-based authorization if roles are specified
            if (_allowedRoles.Length > 0)
            {
                if (Enum.TryParse<UserRole>(userRole, out var role))
                {
                    if (!_allowedRoles.Contains(role))
                    {
                        context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                        return;
                    }
                }
                else
                {
                    context.Result = new RedirectToActionResult("Login", "Account", null);
                    return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
}
