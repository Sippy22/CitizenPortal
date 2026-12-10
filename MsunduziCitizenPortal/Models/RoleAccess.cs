using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Models;

namespace MsunduziCitizenPortal.Filters
{
    /// <summary>
    /// Role names, matching the Roles table.
    /// </summary>
    public static class Roles
    {
        public const string Citizen = "Citizen";
        public const string Admin = "Admin";
        public const string Employer = "Employer";
    }

    /// <summary>
    /// Only lets signed-in users with one of the given roles open an action.
    /// Usage: [RequireRole(Roles.Admin)]
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class RequireRoleAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string[] _roles;

        public RequireRoleAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public Task OnAuthorizationAsync(AuthorizationFilterContext context) =>
            RoleAccess.CheckAsync(context, _roles);
    }

    /// <summary>
    /// Registered for the whole app in Program.cs: protects the Admin and Employer areas,
    /// so a new page added to either area is protected automatically.
    /// </summary>
    public class AreaAccessFilter : IAsyncAuthorizationFilter
    {
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var area = context.RouteData.Values["area"]?.ToString();

            return area switch
            {
                "Admin" => RoleAccess.CheckAsync(context, Roles.Admin),
                "Employer" => RoleAccess.CheckAsync(context, Roles.Employer, Roles.Admin),
                _ => Task.CompletedTask
            };
        }
    }

    internal static class RoleAccess
    {
        public static async Task CheckAsync(AuthorizationFilterContext context, params string[] allowedRoles)
        {
            var http = context.HttpContext;
            var tempData = http.RequestServices
                .GetRequiredService<ITempDataDictionaryFactory>()
                .GetTempData(http);

            var userId = http.Session.GetInt32("UserId");
            if (userId == null)
            {
                // Not signed in: go to sign in, then come back here
                tempData["ErrorMessage"] = "Please sign in to continue.";
                var returnUrl = http.Request.Path + http.Request.QueryString;
                context.Result = new RedirectToActionResult("SignIn", "Users", new { area = "", returnUrl });
                return;
            }

            // Look the role up on every request, so a role change takes effect immediately
            var db = http.RequestServices.GetRequiredService<MsunduziCitizenPortalContext>();
            var roleName = await db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.Role.RoleName)
                .FirstOrDefaultAsync();

            if (roleName == null || !allowedRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase))
            {
                tempData["ErrorMessage"] = "You don't have access to that page.";
                context.Result = new RedirectToActionResult("Index", "Home", new { area = "" });
            }
        }
    }
}