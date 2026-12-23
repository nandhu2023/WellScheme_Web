using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Serilog;
using TAHDCO.SessionExtensions;

namespace TAHDCO.Controllers
{
    // Used outside Development (Program.cs). In Development the Developer Exception Page shows the details.
    public class ErrorController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public ErrorController(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            _configuration = configuration;
        }

        [Route("error/404")]
        [Route("Error/PageNotFound")]
        public IActionResult PageNotFound()
        {
            Response.Clear();
            Response.StatusCode = StatusCodes.Status404NotFound;
            if (IsAjaxRequest()) { return StatusText(StatusCodes.Status404NotFound); }
            TempData["ErrorCode"] = "404";
            return View("_PageNotFoundError");
        }

        [Route("error/{code:int}")]
        [Route("Error/Index")]
        public IActionResult Index(int code = StatusCodes.Status200OK)
        {
            int effectiveCode = (code >= 100 && code <= 599) ? code : StatusCodes.Status200OK;
            Response.Clear();
            Response.StatusCode = effectiveCode;
            if (IsAjaxRequest()) { return StatusText(effectiveCode); }
            TempData["ErrorCode"] = effectiveCode.ToString();
            return View("_GenericError");
        }

        [Route("error/handle-exception")]
        [Route("Error/HandleException")]
        public IActionResult HandleException()
        {
            var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            Exception? ex = feature?.Error;
            string errorId = HttpContext.TraceIdentifier;
            string method = HttpContext.Request.Method;
            string path = feature?.Path ?? HttpContext.Request.Path.Value ?? string.Empty;

            if (ex != null)
            {
                Log.Error(ex, "Error {ErrorId} on {Method} {Path}: {Message}", errorId, method, path, ex.Message);
            }

            // Full exception text locally, for a Super Admin, and for everyone when appsettings.json has
            // "ErrorHandling": { "ShowDetails": true } (for troubleshooting a deployment; switch it off afterwards).
            // Otherwise only the Error ID is shown; the full details are always in the log under that ID.
            bool showDetails = _env.IsDevelopment()
                || _configuration.GetValue<bool>("ErrorHandling:ShowDetails")
                || IsSuperAdmin();
            string message = ex == null
                ? "No unhandled exception was captured for this request."
                : showDetails
                    ? ex.GetType().FullName + ": " + ex.Message
                    : "An unexpected error occurred. Please share the Error ID with the support team.";
            string details = ex != null && showDetails ? ex.ToString() : string.Empty;

            int statusCode = ex != null ? StatusCodes.Status500InternalServerError : StatusCodes.Status200OK;
            Response.StatusCode = statusCode;

            if (IsAjaxRequest())
            {
                return Content("Error ID: " + errorId + "\n" + method + " " + path + "\n\n" + (details.Length > 0 ? details : message),
                               "text/plain; charset=utf-8");
            }

            TempData["ErrorCode"] = statusCode.ToString();
            ViewData["ErrorId"] = errorId;
            ViewData["ErrorRequest"] = method + " " + path;
            ViewData["ErrorMessage"] = message;
            ViewData["ErrorDetails"] = details;
            return View("_GenericError");
        }

        [Route("error/AccessDenied")]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // jQuery AJAX sends X-Requested-With; other non-page requests do not accept text/html.
        private bool IsAjaxRequest()
        {
            string requestedWith = Request.Headers["X-Requested-With"].ToString();
            string accept = Request.Headers["Accept"].ToString();
            return string.Equals(requestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
                || !accept.Contains("text/html", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsSuperAdmin()
        {
            try { return HttpContext.Session.GetCurrentUser()?.IsSuperAdmin ?? false; }
            catch { return false; }
        }

        private ContentResult StatusText(int code)
        {
            var reExecute = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            string path = reExecute != null ? reExecute.OriginalPath + reExecute.OriginalQueryString : Request.Path.Value ?? string.Empty;
            return Content(code + " " + ReasonPhrases.GetReasonPhrase(code) + "\n" + Request.Method + " " + path, "text/plain; charset=utf-8");
        }
    }
}
