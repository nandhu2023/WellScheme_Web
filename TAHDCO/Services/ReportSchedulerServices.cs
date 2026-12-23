using BAL;
using Model.BeneficiaryConsole;
using Serilog;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using Utils;

namespace TAHDCO.Services
{
    public sealed class ReportSchedulerExecutionService
    {
        private readonly ReportScheduleBAL _scheduleBal;
        private readonly BeneficiaryConsoleBAL _consoleBal;
        private readonly ConsoleExcelExportService _excelService;
        private readonly ConsolePdfExportService _pdfService;

        public ReportSchedulerExecutionService(
            ReportScheduleBAL scheduleBal,
            BeneficiaryConsoleBAL consoleBal,
            ConsoleExcelExportService excelService,
            ConsolePdfExportService pdfService)
        {
            _scheduleBal = scheduleBal;
            _consoleBal = consoleBal;
            _excelService = excelService;
            _pdfService = pdfService;
        }

        public async Task<(int Sent, int Failed, int Skipped, string Summary)> ExecuteScheduleAsync(
            ReportScheduleDto schedule,
            bool advanceNextRun,
            CancellationToken ct = default)
        {
            string batchId = Guid.NewGuid().ToString("N")[..12];
            int sent = 0, failed = 0, skipped = 0;

            try
            {
                var recipients = _scheduleBal.ResolveRecipients(schedule);
                if (recipients.Count == 0)
                {
                    const string noRecMsg = "No valid email recipients configured.";
                    _scheduleBal.UpdateRunOutcome(schedule.Id, schedule, advanceNextRun, "Failed", noRecMsg);
                    return (0, 0, 0, noRecMsg);
                }

                // Group recipients by effective officer scope so identical scopes build report once
                var scopeCache = new Dictionary<string, (ConsoleOfficerScope Scope, BuiltReportPayload Payload)>();

                foreach (var target in recipients)
                {
                    ct.ThrowIfCancellationRequested();
                    ConsoleOfficerScope effectiveScope = (schedule.RespectOfficerScope && target.OfficerUserId.HasValue)
                        ? _consoleBal.GetOfficerScope(target.OfficerUserId.Value)
                        : CreateUnrestrictedScope();

                    string scopeKey = BuildScopeKey(effectiveScope);
                    if (!scopeCache.TryGetValue(scopeKey, out var bundle))
                    {
                        var payload = await BuildReportPayloadAsync(schedule, effectiveScope, ct);
                        bundle = (effectiveScope, payload);
                        scopeCache[scopeKey] = bundle;
                    }

                    var report = bundle.Payload;

                    if (schedule.SkipIfEmpty && report.RowCount == 0)
                    {
                        skipped++;
                        _scheduleBal.InsertLog(
                            schedule.Id,
                            batchId,
                            target.OfficerUserId,
                            target.Email,
                            schedule.AttachmentFormat,
                            string.Empty,
                            0,
                            "SkippedEmpty",
                            "Skipped because SkipIfEmpty is enabled and 0 rows matched.");
                        continue;
                    }

                    var (ok, err) = await SendReportEmailAsync(schedule, target, report, ct);
                    string fileNames = string.Join(", ", report.Attachments.Select(a => a.FileName));
                    if (ok)
                    {
                        sent++;
                        _scheduleBal.InsertLog(
                            schedule.Id,
                            batchId,
                            target.OfficerUserId,
                            target.Email,
                            schedule.AttachmentFormat,
                            fileNames,
                            report.RowCount,
                            "Sent",
                            null);
                    }
                    else
                    {
                        failed++;
                        _scheduleBal.InsertLog(
                            schedule.Id,
                            batchId,
                            target.OfficerUserId,
                            target.Email,
                            schedule.AttachmentFormat,
                            fileNames,
                            report.RowCount,
                            "Failed",
                            err);
                    }
                }

                string finalStatus = failed == 0
                    ? "Success"
                    : (sent > 0 ? "PartialFailure" : "Failed");
                string msg = $"Sent: {sent}, Skipped: {skipped}, Failed: {failed}";
                _scheduleBal.UpdateRunOutcome(schedule.Id, schedule, advanceNextRun, finalStatus, msg);
                return (sent, failed, skipped, msg);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Scheduled report execution failed for schedule {ScheduleId} ({Name})", schedule.Id, schedule.Name);
                _scheduleBal.UpdateRunOutcome(schedule.Id, schedule, advanceNextRun, "Failed", ex.Message);
                return (sent, failed + 1, skipped, ex.Message);
            }
        }

        private async Task<BuiltReportPayload> BuildReportPayloadAsync(
            ReportScheduleDto schedule,
            ConsoleOfficerScope scope,
            CancellationToken ct)
        {
            var (fromDate, toDate, fy, windowLabel) = ReportScheduleBAL.ResolveDateWindow(schedule.DateWindowMode);
            string stamp = IstDateHelper.NowIst().ToString("yyyyMMdd-HHmm");
            string safeSlug = SanitizeSlug(schedule.Name, "scheduled-report");

            string title;
            List<string> notes = new()
            {
                $"Schedule: {schedule.Name}",
                $"Period: {windowLabel}",
                BuildScopeNote(scope)
            };
            List<string> columns;
            List<IReadOnlyList<string>> rows;

            if (string.Equals(schedule.ReportKind, "scheme_detail", StringComparison.OrdinalIgnoreCase))
            {
                var req = new DetailedReportRequest
                {
                    ReportKind = "schemes",
                    Districts = schedule.Filters?.Districts,
                    SchemeIds = schedule.Filters?.SchemeIds,
                    ApplicationStatuses = schedule.Filters?.ApplicationStatuses,
                    FinancialYears = fy.HasValue ? new List<int> { fy.Value } : null,
                    FromDate = fromDate,
                    ToDate = toDate,
                    SortColumn = "created",
                    SortDirection = "desc"
                };

                var data = _consoleBal.GetDetailedSchemeReport(req, scope, forExport: true);
                title = $"{schedule.Name} (Scheme Details Report)";
                columns = new List<string>
                {
                    "Application No.", "Scheme Name", "Scheme Status", "Beneficiary Name",
                    "Mobile", "Aadhaar", "District", "Created Date", "Scheme Cost"
                };
                rows = data.Items.Select(x => (IReadOnlyList<string>)new List<string>
                {
                    x.ApplicationNumber, x.SchemeName, x.SchemeStatus, x.MemberName,
                    x.Mobile, x.Aadhaar, x.District, x.CreatedDateDisplay, x.SchemeCostDisplay
                }).ToList();
            }
            else if (string.Equals(schedule.ReportKind, "summary", StringComparison.OrdinalIgnoreCase))
            {
                var req = new SummaryReportRunRequest
                {
                    ReportKey = string.IsNullOrWhiteSpace(schedule.SummaryReportKey) ? "district_counts" : schedule.SummaryReportKey!,
                    FinancialYear = fy,
                    FromDate = fromDate,
                    ToDate = toDate,
                    Membership = string.IsNullOrWhiteSpace(schedule.Filters?.Membership) ? "active" : schedule.Filters!.Membership,
                    Districts = schedule.Filters?.Districts
                };

                var data = await _consoleBal.RunSummaryReportAsync(req, scope, bypassWait: true);
                title = $"{data.Title} ({schedule.Name})";
                notes.Add(data.PeriodBasis);
                notes.Add(data.Footnote);
                columns = data.Columns;
                rows = data.Rows.Select(r => (IReadOnlyList<string>)r).ToList();
            }
            else
            {
                var req = new DetailedReportRequest
                {
                    ReportKind = "members",
                    Districts = schedule.Filters?.Districts,
                    ApplicationStatuses = schedule.Filters?.ApplicationStatuses,
                    DuplicateFilter = string.IsNullOrWhiteSpace(schedule.Filters?.DuplicateFilter) ? "all" : schedule.Filters!.DuplicateFilter,
                    MissingFilter = string.IsNullOrWhiteSpace(schedule.Filters?.MissingFilter) ? "any" : schedule.Filters!.MissingFilter,
                    FinancialYears = fy.HasValue ? new List<int> { fy.Value } : null,
                    FromDate = fromDate,
                    ToDate = toDate,
                    SortColumn = "created",
                    SortDirection = "desc"
                };

                var data = _consoleBal.GetDetailedMemberReport(req, scope, forExport: true);
                title = $"{schedule.Name} (Beneficiary Details Report)";
                columns = new List<string>
                {
                    "Application No.", "Beneficiary Name", "Mobile", "Aadhaar", "District",
                    "Status", "Caste", "Local Body Area", data.LocalBodyHeading, "Created Date"
                };
                rows = data.Items.Select(x => (IReadOnlyList<string>)new List<string>
                {
                    x.ApplicationNumber, x.MemberName, x.Mobile, x.Aadhaar, x.District,
                    x.ApplicationStatus, x.Caste, x.LocalBodyArea, x.LocalBodyName, x.CreatedDateDisplay
                }).ToList();
            }

            var attachments = new List<ReportAttachment>();
            string fmt = (schedule.AttachmentFormat ?? "Excel").Trim();
            bool wantExcel = fmt.Equals("Excel", StringComparison.OrdinalIgnoreCase) || fmt.Equals("Both", StringComparison.OrdinalIgnoreCase);
            bool wantPdf = fmt.Equals("Pdf", StringComparison.OrdinalIgnoreCase) || fmt.Equals("Both", StringComparison.OrdinalIgnoreCase);
            if (!wantExcel && !wantPdf) wantExcel = true;

            if (wantExcel)
            {
                byte[] xlsx = await _excelService.BuildWorkbookAsync(title, notes, columns, rows, ct);
                attachments.Add(new ReportAttachment(
                    $"{safeSlug}-{stamp}.xlsx",
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    xlsx));
            }

            if (wantPdf)
            {
                byte[] pdf = await _pdfService.BuildPdfAsync(title, notes, columns, rows, ct);
                attachments.Add(new ReportAttachment(
                    $"{safeSlug}-{stamp}.pdf",
                    MediaTypeNames.Application.Pdf,
                    pdf));
            }

            return new BuiltReportPayload(title, windowLabel, rows.Count, attachments);
        }

        private static async Task<(bool Ok, string? Error)> SendReportEmailAsync(
            ReportScheduleDto schedule,
            ScheduleRecipientTarget target,
            BuiltReportPayload payload,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(Mail._SmtpServer) || string.IsNullOrWhiteSpace(Mail._From))
            {
                return (false, "SMTP settings (EmailConfig:CommonMailConfig) are not configured.");
            }

            try
            {
                using var client = new SmtpClient(Mail._SmtpServer, Mail._Port)
                {
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    EnableSsl = Mail._SSL,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(Mail._Email, Mail._Password),
                    Timeout = 30000
                };

                using var msg = new MailMessage
                {
                    From = new MailAddress(Mail._From),
                    Subject = $"[Scheduled Report] {payload.Title} - {IstDateHelper.FormatDisplayDate(IstDateHelper.TodayIst())}",
                    IsBodyHtml = true,
                    Body = BuildHtmlBody(schedule, target, payload)
                };
                msg.To.Add(target.Email);

                var streams = new List<MemoryStream>();
                try
                {
                    foreach (var att in payload.Attachments)
                    {
                        var ms = new MemoryStream(att.Content, writable: false);
                        streams.Add(ms);
                        msg.Attachments.Add(new Attachment(ms, att.FileName, att.ContentType));
                    }

                    await client.SendMailAsync(msg, ct);
                    return (true, null);
                }
                finally
                {
                    foreach (var ms in streams) ms.Dispose();
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private static string BuildHtmlBody(ReportScheduleDto schedule, ScheduleRecipientTarget target, BuiltReportPayload payload)
        {
            string greeting = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(target.DisplayName) ? "Officer" : target.DisplayName);
            string title = WebUtility.HtmlEncode(payload.Title);
            string period = WebUtility.HtmlEncode(payload.WindowLabel);
            string generated = WebUtility.HtmlEncode(IstDateHelper.FormatExportTimestampIst());
            string scopeText = schedule.RespectOfficerScope && target.OfficerUserId.HasValue
                ? "Filtered to your assigned district and scheme scope."
                : "Generated using schedule filter configuration.";

            var sb = new StringBuilder();
            sb.Append("<div style=\"font-family:Segoe UI,Arial,sans-serif;font-size:14px;color:#1e293b;line-height:1.5;\">");
            sb.Append($"<p>Dear {greeting},</p>");
            sb.Append($"<p>Please find attached your scheduled report: <strong>{title}</strong>.</p>");
            sb.Append("<table style=\"border-collapse:collapse;margin:12px 0;font-size:13px;\">");
            sb.Append($"<tr><td style=\"padding:4px 12px 4px 0;color:#64748b;\">Period</td><td style=\"padding:4px 0;\"><strong>{period}</strong></td></tr>");
            sb.Append($"<tr><td style=\"padding:4px 12px 4px 0;color:#64748b;\">Matching Records</td><td style=\"padding:4px 0;\"><strong>{payload.RowCount:N0}</strong></td></tr>");
            sb.Append($"<tr><td style=\"padding:4px 12px 4px 0;color:#64748b;\">Format</td><td style=\"padding:4px 0;\">{WebUtility.HtmlEncode(schedule.AttachmentFormat)}</td></tr>");
            sb.Append($"<tr><td style=\"padding:4px 12px 4px 0;color:#64748b;\">Scope</td><td style=\"padding:4px 0;\">{WebUtility.HtmlEncode(scopeText)}</td></tr>");
            sb.Append($"<tr><td style=\"padding:4px 12px 4px 0;color:#64748b;\">Generated</td><td style=\"padding:4px 0;\">{generated}</td></tr>");
            sb.Append("</table>");
            sb.Append("<p style=\"font-size:12px;color:#64748b;\">This is an automated report generated by the Beneficiary Console Scheduler.</p>");
            sb.Append("</div>");
            return sb.ToString();
        }

        private static ConsoleOfficerScope CreateUnrestrictedScope() => new()
        {
            UserId = 1,
            IsSuperAdmin = true,
            IsUnrestrictedDistricts = true,
            IsUnrestrictedSchemes = true,
            IncludeUnassignedDistrictRecords = true
        };

        private static string BuildScopeKey(ConsoleOfficerScope s)
        {
            if (s.IsUnrestrictedDistricts && s.IsUnrestrictedSchemes)
                return $"all:{s.IncludeUnassignedDistrictRecords}";
            string d = s.IsUnrestrictedDistricts ? "*" : string.Join(",", s.DistrictIds.OrderBy(x => x));
            string sc = s.IsUnrestrictedSchemes ? "*" : string.Join(",", s.SchemeIds.OrderBy(x => x));
            return $"d={d}|s={sc}|u={s.IncludeUnassignedDistrictRecords}";
        }

        private static string BuildScopeNote(ConsoleOfficerScope s)
        {
            string d = s.IsUnrestrictedDistricts ? "All districts" : $"{s.DistrictIds.Count} assigned district(s)";
            string sc = s.IsUnrestrictedSchemes ? "All schemes" : $"{s.SchemeIds.Count} assigned scheme(s)";
            return $"Scope: {d}, {sc}";
        }

        private static string SanitizeSlug(string? input, string fallback)
        {
            if (string.IsNullOrWhiteSpace(input)) return fallback;
            var chars = input.Trim().ToLowerInvariant()
                .Select(c => char.IsLetterOrDigit(c) ? c : '-')
                .ToArray();
            string cleaned = new string(chars);
            while (cleaned.Contains("--")) cleaned = cleaned.Replace("--", "-");
            cleaned = cleaned.Trim('-');
            return string.IsNullOrEmpty(cleaned) ? fallback : (cleaned.Length > 50 ? cleaned[..50] : cleaned);
        }

        private sealed record ReportAttachment(string FileName, string ContentType, byte[] Content);
        private sealed record BuiltReportPayload(string Title, string WindowLabel, int RowCount, List<ReportAttachment> Attachments);
    }

    public sealed class ReportSchedulerHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ReportSchedulerOptions _options;
        private readonly SemaphoreSlim _tickLock = new(1, 1);

        public ReportSchedulerHostedService(IServiceScopeFactory scopeFactory, ReportSchedulerOptions options)
        {
            _scopeFactory = scopeFactory;
            _options = options;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                using var initScope = _scopeFactory.CreateScope();
                var scheduleBal = initScope.ServiceProvider.GetRequiredService<ReportScheduleBAL>();
                scheduleBal.EnsureSchema();
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Could not verify report scheduler schema at startup; will retry on timer tick.");
            }

            if (!_options.Enabled)
            {
                Log.Information("ReportSchedulerHostedService is disabled by configuration.");
                return;
            }

            int pollSec = Math.Clamp(_options.PollIntervalSeconds, 15, 3600);
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(pollSec));

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessDueSchedulesAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error in ReportSchedulerHostedService cycle.");
                }

                try
                {
                    if (!await timer.WaitForNextTickAsync(stoppingToken))
                        break;
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async Task ProcessDueSchedulesAsync(CancellationToken ct)
        {
            if (!await _tickLock.WaitAsync(0, ct))
                return;

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var scheduleBal = scope.ServiceProvider.GetRequiredService<ReportScheduleBAL>();
                var executor = scope.ServiceProvider.GetRequiredService<ReportSchedulerExecutionService>();

                var dueList = scheduleBal.ClaimDueSchedules(DateTime.UtcNow);
                foreach (var sched in dueList)
                {
                    if (ct.IsCancellationRequested) break;
                    await executor.ExecuteScheduleAsync(sched, advanceNextRun: true, ct);
                }
            }
            finally
            {
                _tickLock.Release();
            }
        }
    }
}
