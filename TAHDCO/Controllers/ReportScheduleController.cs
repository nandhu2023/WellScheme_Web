using BAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Model.BeneficiaryConsole;
using Serilog;
using System.Text.Json;
using System.Text.Json.Serialization;
using TAHDCO.Services;
using TAHDCO.SessionExtensions;

namespace TAHDCO.Controllers
{
    public class ReportScheduleController : Controller
    {
        private readonly ReportScheduleBAL _scheduleBal;
        private readonly BeneficiaryConsoleBAL _consoleBal;
        private readonly ReportSchedulerExecutionService _executor;

        private static readonly JsonSerializerOptions CamelJsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public ReportScheduleController(
            ReportScheduleBAL scheduleBal,
            BeneficiaryConsoleBAL consoleBal,
            ReportSchedulerExecutionService executor)
        {
            _scheduleBal = scheduleBal;
            _consoleBal = consoleBal;
            _executor = executor;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;
            string? userName = http.Session.GetString("UserName");
            bool isApi = http.Request.Path.StartsWithSegments("/ReportSchedule/Api", StringComparison.OrdinalIgnoreCase)
                || string.Equals(http.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(userName))
            {
                context.Result = isApi
                    ? new UnauthorizedObjectResult(new { error = "Session expired. Please sign in again." })
                    : new RedirectResult("/Home/Index");
                return;
            }

            var user = http.Session.GetCurrentUser();
            if (user.UserId <= 0 || !user.IsSuperAdmin)
            {
                context.Result = isApi
                    ? new ObjectResult(new { error = "SuperAdmin access is required to manage scheduled reports." }) { StatusCode = StatusCodes.Status403Forbidden }
                    : new RedirectResult("/error/AccessDenied");
                return;
            }

            base.OnActionExecuting(context);
        }

        private int CurrentUserId()
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
            if (userId <= 0)
                userId = HttpContext.Session.GetCurrentUser().UserId;
            return userId;
        }

        private IActionResult CamelJson(object? payload, int statusCode = StatusCodes.Status200OK)
            => new ContentResult
            {
                StatusCode = statusCode,
                ContentType = "application/json; charset=utf-8",
                Content = JsonSerializer.Serialize(payload, CamelJsonOptions)
            };

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("/ReportSchedule/Api/List")]
        public IActionResult List()
        {
            try
            {
                _scheduleBal.EnsureSchema();
                var scope = _consoleBal.GetOfficerScope(CurrentUserId());
                return CamelJson(new
                {
                    schedules = _scheduleBal.GetSchedules(),
                    lookups = _scheduleBal.GetLookups(scope)
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load scheduled reports.");
                return CamelJson(new { error = "Could not load scheduled reports." }, 500);
            }
        }

        [HttpPost("/ReportSchedule/Api/Save")]
        public IActionResult Save([FromBody] ReportScheduleSaveRequest? req)
        {
            try
            {
                if (req == null) return CamelJson(new { error = "Invalid schedule payload." }, 400);
                _scheduleBal.EnsureSchema();
                int id = _scheduleBal.SaveSchedule(req, CurrentUserId());
                return CamelJson(new { id, schedule = _scheduleBal.GetScheduleById(id) });
            }
            catch (ArgumentException ex)
            {
                return CamelJson(new { error = ex.Message }, 400);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save report schedule.");
                return CamelJson(new { error = "Could not save schedule. " + ex.Message }, 500);
            }
        }

        [HttpPost("/ReportSchedule/Api/Toggle/{id:int}")]
        public IActionResult Toggle(int id, [FromBody] ToggleBody? body)
        {
            try
            {
                bool enabled = body?.IsEnabled ?? true;
                _scheduleBal.SetEnabled(id, enabled, CurrentUserId());
                return CamelJson(new { ok = true, schedule = _scheduleBal.GetScheduleById(id) });
            }
            catch (ArgumentException ex)
            {
                return CamelJson(new { error = ex.Message }, 404);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to toggle schedule {Id}", id);
                return CamelJson(new { error = "Could not update schedule status." }, 500);
            }
        }

        [HttpDelete("/ReportSchedule/Api/Delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _scheduleBal.DeleteSchedule(id, CurrentUserId());
                return CamelJson(new { ok = true });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to delete schedule {Id}", id);
                return CamelJson(new { error = "Could not delete schedule." }, 500);
            }
        }

        [HttpPost("/ReportSchedule/Api/RunNow/{id:int}")]
        public async Task<IActionResult> RunNow(int id, CancellationToken ct)
        {
            try
            {
                var schedule = _scheduleBal.GetScheduleById(id);
                if (schedule == null)
                    return CamelJson(new { error = "Schedule not found." }, 404);

                if (string.Equals(schedule.LastStatus, "Running", StringComparison.OrdinalIgnoreCase))
                    return CamelJson(new { error = "This schedule is already running." }, 409);

                _scheduleBal.MarkRunning(id);
                var (sent, failed, skipped, summary) = await _executor.ExecuteScheduleAsync(schedule, advanceNextRun: false, ct);
                return CamelJson(new
                {
                    ok = failed == 0,
                    sent,
                    failed,
                    skipped,
                    summary,
                    schedule = _scheduleBal.GetScheduleById(id)
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed manual RunNow for schedule {Id}", id);
                return CamelJson(new { error = "Execution failed: " + ex.Message }, 500);
            }
        }

        [HttpGet("/ReportSchedule/Api/Logs/{id:int}")]
        public IActionResult Logs(int id)
        {
            try
            {
                return CamelJson(new { logs = _scheduleBal.GetLogs(id, 100) });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load logs for schedule {Id}", id);
                return CamelJson(new { error = "Could not load delivery logs." }, 500);
            }
        }

        public sealed class ToggleBody
        {
            public bool IsEnabled { get; set; }
        }
    }
}
