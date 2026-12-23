using DAL;
using Model.BeneficiaryConsole;
using System.Globalization;
using Utils;

namespace BAL
{
    public sealed class ScheduleRecipientTarget
    {
        public int? OfficerUserId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public sealed class ReportScheduleBAL
    {
        private readonly ReportScheduleDAL _dal;
        private readonly BeneficiaryConsoleBAL _consoleBal;
        private static readonly TimeSpan IstOffset = TimeSpan.FromHours(5.5);

        public ReportScheduleBAL(string connectionString, BeneficiaryConsoleBAL consoleBal)
        {
            _dal = new ReportScheduleDAL(connectionString);
            _consoleBal = consoleBal;
        }

        public void EnsureSchema() => _dal.EnsureSchema();

        public List<ReportScheduleDto> GetSchedules() => _dal.GetSchedules();

        public ReportScheduleDto? GetScheduleById(int id) => _dal.GetScheduleById(id);

        public ReportScheduleLookupsDto GetLookups(ConsoleOfficerScope adminScope)
        {
            var filterOpts = _consoleBal.GetFilterOptions(adminScope);
            return new ReportScheduleLookupsDto
            {
                Roles = _dal.GetRoles(),
                Officers = _dal.GetActiveOfficers(),
                SummaryReports = _consoleBal.GetSummaryReportCatalogue(),
                Districts = filterOpts.Districts,
                Schemes = filterOpts.Schemes,
                ApplicationStatuses = filterOpts.ApplicationStatuses
            };
        }

        public int SaveSchedule(ReportScheduleSaveRequest req, int userId)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                throw new ArgumentException("Schedule name is required.");

            DateTime nextRunUtc = ComputeNextRunUtc(
                req.Frequency,
                req.RunTimeIst,
                req.DayOfWeek,
                req.DayOfMonth,
                req.IntervalMinutes,
                DateTime.UtcNow);

            return _dal.SaveSchedule(req, userId, nextRunUtc);
        }

        public void SetEnabled(int id, bool enabled, int userId)
        {
            var existing = _dal.GetScheduleById(id) ?? throw new ArgumentException("Schedule not found.");
            DateTime nextRunUtc = ComputeNextRunUtc(
                existing.Frequency,
                existing.RunTimeIst,
                existing.DayOfWeek,
                existing.DayOfMonth,
                existing.IntervalMinutes,
                DateTime.UtcNow);
            _dal.SetEnabled(id, enabled, nextRunUtc, userId);
        }

        public void DeleteSchedule(int id, int userId) => _dal.DeleteSchedule(id, userId);

        public List<ReportScheduleDto> ClaimDueSchedules(DateTime utcNow) => _dal.ClaimDueSchedules(utcNow);

        public void MarkRunning(int id) => _dal.MarkRunning(id);

        public void UpdateRunOutcome(int id, ReportScheduleDto schedule, bool advanceNextRun, string status, string message)
        {
            DateTime nowUtc = DateTime.UtcNow;
            DateTime? nextRunUtc = advanceNextRun
                ? ComputeNextRunUtc(schedule.Frequency, schedule.RunTimeIst, schedule.DayOfWeek, schedule.DayOfMonth, schedule.IntervalMinutes, nowUtc)
                : null;

            _dal.UpdateRunOutcome(id, nextRunUtc, status, message, nowUtc);
        }

        public void InsertLog(
            int scheduleId,
            string runBatchId,
            int? officerUserId,
            string recipientEmail,
            string format,
            string attachmentFileName,
            int rowCount,
            string status,
            string? errorMessage)
            => _dal.InsertLog(scheduleId, runBatchId, officerUserId, recipientEmail, format, attachmentFileName, rowCount, status, errorMessage);

        public List<ReportScheduleLogDto> GetLogs(int scheduleId, int limit = 100) => _dal.GetLogs(scheduleId, limit);

        public List<ScheduleRecipientTarget> ResolveRecipients(ReportScheduleDto schedule)
        {
            var targets = new Dictionary<string, ScheduleRecipientTarget>(StringComparer.OrdinalIgnoreCase);

            if (string.Equals(schedule.RecipientMode, "ByRole", StringComparison.OrdinalIgnoreCase) && schedule.RoleIds.Count > 0)
            {
                foreach (var o in _dal.GetActiveOfficers(roleIds: schedule.RoleIds))
                {
                    targets.TryAdd(o.Email, new ScheduleRecipientTarget
                    {
                        OfficerUserId = o.UserId,
                        DisplayName = string.IsNullOrWhiteSpace(o.FullName) ? o.Email : o.FullName,
                        Email = o.Email
                    });
                }
            }
            else if (string.Equals(schedule.RecipientMode, "SpecificUsers", StringComparison.OrdinalIgnoreCase) && schedule.UserIds.Count > 0)
            {
                foreach (var o in _dal.GetActiveOfficers(userIds: schedule.UserIds))
                {
                    targets.TryAdd(o.Email, new ScheduleRecipientTarget
                    {
                        OfficerUserId = o.UserId,
                        DisplayName = string.IsNullOrWhiteSpace(o.FullName) ? o.Email : o.FullName,
                        Email = o.Email
                    });
                }
            }

            if (!string.IsNullOrWhiteSpace(schedule.AdditionalEmailsCsv))
            {
                var extras = schedule.AdditionalEmailsCsv
                    .Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(e => e.Trim())
                    .Where(e => e.Contains('@'));

                foreach (string email in extras)
                {
                    targets.TryAdd(email, new ScheduleRecipientTarget
                    {
                        OfficerUserId = null,
                        DisplayName = email,
                        Email = email
                    });
                }
            }

            return targets.Values.ToList();
        }

        public static (string? FromDate, string? ToDate, int? FinancialYear, string WindowLabel) ResolveDateWindow(string? mode)
        {
            DateTime todayIst = IstDateHelper.TodayIst();
            switch ((mode ?? "all").ToLowerInvariant())
            {
                case "yesterday":
                {
                    var y = todayIst.AddDays(-1);
                    string s = y.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                    return (s, s, null, $"Yesterday ({IstDateHelper.FormatDisplayDate(y)})");
                }
                case "last_7_days":
                {
                    var f = todayIst.AddDays(-6);
                    return (f.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), todayIst.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), null, "Last 7 days");
                }
                case "last_30_days":
                {
                    var f = todayIst.AddDays(-29);
                    return (f.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), todayIst.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), null, "Last 30 days");
                }
                case "current_fy":
                {
                    int fy = IstDateHelper.GetFinancialYearOpeningYear(todayIst);
                    return (null, null, fy, $"FY {IstDateHelper.FormatFinancialYearLabel(fy)}");
                }
                default:
                    return (null, null, null, "All dates");
            }
        }

        public static DateTime ComputeNextRunUtc(
            string frequency,
            string? runTimeIst,
            int? dayOfWeek,
            int? dayOfMonth,
            int? intervalMinutes,
            DateTime fromUtc)
        {
            DateTime nowIst = fromUtc.Add(IstOffset);

            if (string.Equals(frequency, "IntervalMinutes", StringComparison.OrdinalIgnoreCase))
            {
                int mins = Math.Clamp(intervalMinutes ?? 60, 1, 10080);
                return fromUtc.AddMinutes(mins);
            }

            (int hour, int minute) = ParseTime(runTimeIst);

            if (string.Equals(frequency, "Weekly", StringComparison.OrdinalIgnoreCase))
            {
                int targetDow = Math.Clamp(dayOfWeek ?? 1, 0, 6);
                int daysAhead = (targetDow - (int)nowIst.DayOfWeek + 7) % 7;
                var candidate = nowIst.Date.AddDays(daysAhead).AddHours(hour).AddMinutes(minute);
                if (candidate <= nowIst)
                    candidate = candidate.AddDays(7);
                return DateTime.SpecifyKind(candidate.Subtract(IstOffset), DateTimeKind.Utc);
            }

            if (string.Equals(frequency, "Monthly", StringComparison.OrdinalIgnoreCase))
            {
                int targetDom = dayOfMonth ?? 1;
                var monthStart = new DateTime(nowIst.Year, nowIst.Month, 1);
                DateTime PickDay(DateTime ms)
                {
                    int daysInMonth = DateTime.DaysInMonth(ms.Year, ms.Month);
                    int actualDay = targetDom <= 0 ? daysInMonth : Math.Min(targetDom, daysInMonth);
                    return new DateTime(ms.Year, ms.Month, actualDay, hour, minute, 0);
                }

                var candidate = PickDay(monthStart);
                if (candidate <= nowIst)
                    candidate = PickDay(monthStart.AddMonths(1));

                return DateTime.SpecifyKind(candidate.Subtract(IstOffset), DateTimeKind.Utc);
            }

            // Default: Daily
            var dailyCandidate = nowIst.Date.AddHours(hour).AddMinutes(minute);
            if (dailyCandidate <= nowIst)
                dailyCandidate = dailyCandidate.AddDays(1);
            return DateTime.SpecifyKind(dailyCandidate.Subtract(IstOffset), DateTimeKind.Utc);
        }

        private static (int Hour, int Minute) ParseTime(string? hhmm)
        {
            if (!string.IsNullOrWhiteSpace(hhmm) &&
                TimeSpan.TryParseExact(hhmm.Trim(), new[] { @"hh\:mm", @"h\:mm" }, CultureInfo.InvariantCulture, out var ts))
            {
                return (Math.Clamp(ts.Hours, 0, 23), Math.Clamp(ts.Minutes, 0, 59));
            }
            return (8, 0);
        }
    }
}
