using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TAHDCO.SessionExtensions;

namespace TAHDCO.CustomeAttribute
{
    /// <summary>
    /// Enforces active session authentication and view/report privilege for Beneficiary Console routes.
    /// Returns 401/403 for API calls and redirects for page requests.
    /// </summary>
    public sealed class ConsolePrivilegeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;
            string? userName = http.Session.GetString("UserName");
            bool isApi = http.Request.Path.StartsWithSegments("/BeneficiaryConsole/Api", StringComparison.OrdinalIgnoreCase)
                || string.Equals(http.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
                || http.Request.Headers["Accept"].Any(a => a != null && a.Contains("application/json", StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(userName))
            {
                context.Result = isApi
                    ? new UnauthorizedObjectResult(new { error = "Session expired. Please sign in again." })
                    : new RedirectResult("/Home/Index");
                return;
            }

            var user = http.Session.GetCurrentUser();
            bool hasPrivilege = user.UserId > 0 && (
                user.IsSuperAdmin
                || (user.Privillage != null && user.Privillage.Any(p => p.CanView))
            );

            if (!hasPrivilege)
            {
                context.Result = isApi
                    ? new ObjectResult(new { error = "You do not have permission to access the Beneficiary Console." }) { StatusCode = StatusCodes.Status403Forbidden }
                    : new RedirectResult("/error/AccessDenied");
            }
        }
    }
}
