using BAL;
using Microsoft.AspNetCore.Mvc;
using Model;
using Model.BeneficiaryConsole;
using Serilog;
using System.Text.Json;
using System.Text.Json.Serialization;
using TAHDCO.CustomeAttribute;
using TAHDCO.Services;
using TAHDCO.SessionExtensions;
using Utils;

namespace TAHDCO.Controllers
{
    [ConsolePrivilege]
    public class BeneficiaryConsoleController : Controller
    {
        private readonly BeneficiaryConsoleBAL _consoleBal;
        private readonly ConsoleExcelExportService _excelService;
        private readonly IConfiguration _config;

        private static readonly JsonSerializerOptions CamelJsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public BeneficiaryConsoleController(
            BeneficiaryConsoleBAL consoleBal,
            ConsoleExcelExportService excelService,
            IConfiguration config)
        {
            _consoleBal = consoleBal;
            _excelService = excelService;
            _config = config;
        }

        private ConsoleOfficerScope GetCurrentScope()
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
            if (userId <= 0)
                userId = HttpContext.Session.GetCurrentUser().UserId;
            return _consoleBal.GetOfficerScope(userId);
        }

        private IActionResult CamelJson(object? payload, int statusCode = StatusCodes.Status200OK)
            => new ContentResult
            {
                StatusCode = statusCode,
                ContentType = "application/json; charset=utf-8",
                Content = JsonSerializer.Serialize(payload, CamelJsonOptions)
            };

        [HttpGet]
        public IActionResult Index() => RedirectToAction(nameof(Directory));

        [HttpGet]
        public IActionResult Directory() => View();

        [HttpGet]
        public IActionResult Profile(int id, string? from = null, string? fromLabel = null)
        {
            ViewBag.MasterId = id;
            ViewBag.FromUrl = !string.IsNullOrWhiteSpace(from) && from.StartsWith("/", StringComparison.Ordinal) && !from.StartsWith("//", StringComparison.Ordinal)
                ? from
                : Url.Action(nameof(Directory), "BeneficiaryConsole");
            ViewBag.FromLabel = string.IsNullOrWhiteSpace(fromLabel) ? "Beneficiary Directory" : fromLabel;
            return View();
        }

        [HttpGet]
        public IActionResult Schemes() => View();

        [HttpGet]
        public IActionResult SchemeDetail(int id)
        {
            ViewBag.SchemeId = id;
            return View();
        }

        [HttpGet]
        public IActionResult Reports(string tab = "summary")
        {
            ViewBag.InitialTab = tab;
            return View();
        }

        [HttpGet("/BeneficiaryConsole/Api/FilterOptions")]
        public IActionResult GetFilterOptions()
        {
            try
            {
                var scope = GetCurrentScope();
                return CamelJson(_consoleBal.GetFilterOptions(scope));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load Beneficiary Console filter options.");
                return CamelJson(new { error = "The filter options could not be read." }, 500);
            }
        }

        [HttpGet("/BeneficiaryConsole/Api/LocalBodyCascade")]
        public IActionResult GetLocalBodyCascade([FromQuery] string? districts, [FromQuery] string? area, [FromQuery] string? blockIds)
        {
            try
            {
                var scope = GetCurrentScope();
                var distList = string.IsNullOrWhiteSpace(districts)
                    ? null
                    : districts.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                var blkList = string.IsNullOrWhiteSpace(blockIds)
                    ? null
                    : blockIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => int.TryParse(s, out int v) ? v : 0).Where(v => v > 0).ToList();

                return CamelJson(_consoleBal.GetLocalBodyCascade(scope, distList, area, blkList));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load local body cascade.");
                return CamelJson(new { error = "The local body options could not be loaded." }, 500);
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Directory/Search")]
        public IActionResult SearchDirectory([FromBody] DirectorySearchRequest? req)
        {
            try
            {
                var scope = GetCurrentScope();
                return CamelJson(_consoleBal.SearchDirectory(req ?? new DirectorySearchRequest(), scope));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Beneficiary directory search failed.");
                return CamelJson(new { error = "The member directory could not be read." }, 500);
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Directory/MultiSearch")]
        public IActionResult MultiSearch([FromBody] MultiSearchBody? body)
        {
            try
            {
                var scope = GetCurrentScope();
                return CamelJson(_consoleBal.SearchMultiValues(body?.Query ?? "", body?.StatusFilter ?? "all", scope));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Beneficiary multi-value search failed.");
                return CamelJson(new { error = "The search could not be completed. Please try again." }, 500);
            }
        }

        [HttpGet("/BeneficiaryConsole/Api/Profile/{id:int}")]
        public IActionResult GetProfileData(int id)
        {
            try
            {
                var scope = GetCurrentScope();
                var profile = _consoleBal.GetProfile(id, scope);
                if (profile == null)
                    return CamelJson(new { error = "No member has that record id." }, 404);

                return CamelJson(profile);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to read beneficiary profile {MasterId}.", id);
                return CamelJson(new { error = "The member record could not be read." }, 500);
            }
        }

        [HttpGet("/BeneficiaryConsole/Api/Duplicates/{id:int}")]
        public IActionResult GetDuplicates(int id)
        {
            try
            {
                var scope = GetCurrentScope();
                return CamelJson(_consoleBal.GetDuplicatePanel(id, scope));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load duplicate panel for {MasterId}.", id);
                return CamelJson(new { error = "The duplicate details could not be loaded. Please try again." }, 500);
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Schemes/Catalogue")]
        public async Task<IActionResult> GetSchemeCatalogue([FromBody] SchemeCatalogueRequestBody? body)
        {
            try
            {
                var filter = body?.Filter ?? new SchemeCatalogueFilterRequest();
                if (!IstDateHelper.TryParseInputDate(filter.FromDate, out var fromDt, out var fromErr))
                    return CamelJson(new { error = fromErr }, 400);
                if (!IstDateHelper.TryParseInputDate(filter.ToDate, out var toDt, out var toErr))
                    return CamelJson(new { error = toErr }, 400);
                if (fromDt != default && toDt != default && fromDt > toDt)
                    return CamelJson(new { error = "The From date is after the To date." }, 400);

                var scope = GetCurrentScope();
                var result = await _consoleBal.GetSchemeCatalogueAsync(scope, filter, body?.JobId);
                return CamelJson(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load scheme catalogue.");
                return CamelJson(new { error = "The scheme catalogue could not be read." }, 500);
            }
        }

        [HttpGet("/BeneficiaryConsole/Api/Schemes/{schemeId:int}/CommunityCosts")]
        public IActionResult GetCommunityCosts(int schemeId)
        {
            try
            {
                return CamelJson(_consoleBal.GetCommunitySubsidyMatrix(schemeId));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load community costs for scheme {SchemeId}.", schemeId);
                return CamelJson(new { error = "The community costs could not be read just now." }, 500);
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Schemes/{schemeId:int}/Members")]
        public IActionResult GetSchemeMembers(int schemeId, [FromBody] SchemeDrillDownRequest? req)
        {
            try
            {
                req ??= new SchemeDrillDownRequest();
                req.SchemeId = schemeId;
                var scope = GetCurrentScope();
                return CamelJson(_consoleBal.GetSchemeDrillDown(req, scope));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load scheme drill-down for scheme {SchemeId}.", schemeId);
                return CamelJson(new { error = "These members could not be read." }, 500);
            }
        }

        [HttpGet("/BeneficiaryConsole/Api/Reports/SummaryCatalogue")]
        public IActionResult GetSummaryCatalogue()
            => CamelJson(_consoleBal.GetSummaryReportCatalogue());

        [HttpPost("/BeneficiaryConsole/Api/Reports/SummaryRun")]
        public async Task<IActionResult> RunSummaryReport([FromBody] SummaryRunBody? body)
        {
            try
            {
                var req = body?.Request ?? new SummaryReportRunRequest();
                if (!IstDateHelper.TryParseInputDate(req.FromDate, out var fromDt, out var fromErr))
                    return CamelJson(new { error = fromErr }, 400);
                if (!IstDateHelper.TryParseInputDate(req.ToDate, out var toDt, out var toErr))
                    return CamelJson(new { error = toErr }, 400);
                if (fromDt != default && toDt != default && fromDt > toDt)
                    return CamelJson(new { error = "The From date is after the To date." }, 400);

                var scope = GetCurrentScope();
                var result = await _consoleBal.RunSummaryReportAsync(req, scope, body?.JobId);
                return CamelJson(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to run summary report.");
                return CamelJson(new { error = "The report could not be produced just now. Please try again." }, 500);
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Reports/Detail")]
        public IActionResult RunDetailedReport([FromBody] DetailedReportRequest? req)
        {
            try
            {
                req ??= new DetailedReportRequest();
                if (!IstDateHelper.TryParseInputDate(req.FromDate, out var fromDt, out var fromErr))
                    return CamelJson(new { error = fromErr }, 400);
                if (!IstDateHelper.TryParseInputDate(req.ToDate, out var toDt, out var toErr))
                    return CamelJson(new { error = toErr }, 400);
                if (fromDt != default && toDt != default && fromDt > toDt)
                    return CamelJson(new { error = "The From date is after the To date." }, 400);

                var scope = GetCurrentScope();
                if (string.Equals(req.ReportKind, "schemes", StringComparison.OrdinalIgnoreCase))
                    return CamelJson(_consoleBal.GetDetailedSchemeReport(req, scope, forExport: false));

                return CamelJson(_consoleBal.GetDetailedMemberReport(req, scope, forExport: false));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load detailed report.");
                return CamelJson(new { error = "The report could not be produced just now. Please try again." }, 500);
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Export")]
        public async Task<IActionResult> ExportTable([FromBody] ConsoleExportRequest? req, CancellationToken ct)
        {
            try
            {
                if (req == null || req.Columns.Count == 0)
                    return BadRequest(new { error = "Nothing to export." });

                var rowLists = req.Rows.Select(r => (IReadOnlyList<string>)r).ToList();
                byte[] bytes = await _excelService.BuildWorkbookAsync(req.Title, req.Notes, req.Columns, rowLists, ct);
                string fileName = SanitizeFileName(req.FileName, "export.xlsx");
                Response.Headers["X-Export-Rows"] = req.Rows.Count.ToString();
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Console Excel export failed.");
                return StatusCode(500, new { error = "The file could not be prepared. Please try again." });
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Reports/SummaryExport")]
        public async Task<IActionResult> ExportSummaryReport([FromBody] SummaryReportRunRequest? req, CancellationToken ct)
        {
            try
            {
                req ??= new SummaryReportRunRequest();
                var scope = GetCurrentScope();
                var result = await _consoleBal.RunSummaryReportAsync(req, scope, bypassWait: true);
                var notes = new List<string> { result.PeriodBasis, result.Footnote };
                var rowLists = result.Rows.Select(r => (IReadOnlyList<string>)r).ToList();

                byte[] bytes = await _excelService.BuildWorkbookAsync(result.Title, notes, result.Columns, rowLists, ct);
                string stamp = IstDateHelper.NowIst().ToString("yyyyMMdd-HHmm");
                string fileName = $"{SanitizeFileName(result.ReportKey, "report")}-{stamp}.xlsx";
                Response.Headers["X-Export-Rows"] = result.Rows.Count.ToString();
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Summary Excel export failed.");
                return StatusCode(500, new { error = "The file could not be prepared. Please try again." });
            }
        }

        [HttpPost("/BeneficiaryConsole/Api/Reports/DetailExport")]
        public async Task<IActionResult> ExportDetailReport([FromBody] DetailedReportRequest? req, CancellationToken ct)
        {
            try
            {
                req ??= new DetailedReportRequest();
                var scope = GetCurrentScope();
                byte[] bytes;
                string fileName;
                int rowCount;

                if (string.Equals(req.ReportKind, "schemes", StringComparison.OrdinalIgnoreCase))
                {
                    var data = _consoleBal.GetDetailedSchemeReport(req, scope, forExport: true);
                    var cols = new List<string> { "Application No.", "Scheme Name", "Scheme Status", "Beneficiary Name", "Mobile", "Aadhaar", "District", "Created Date", "Scheme Cost" };
                    var rows = data.Items.Select(x => (IReadOnlyList<string>)new List<string>
                    {
                        x.ApplicationNumber, x.SchemeName, x.SchemeStatus, x.MemberName, x.Mobile, x.Aadhaar, x.District, x.CreatedDateDisplay, x.SchemeCostDisplay
                    }).ToList();
                    rowCount = rows.Count;
                    bytes = await _excelService.BuildWorkbookAsync("Scheme Details Report", new List<string>(), cols, rows, ct);
                    fileName = "scheme-details.xlsx";
                }
                else
                {
                    var data = _consoleBal.GetDetailedMemberReport(req, scope, forExport: true);
                    var cols = new List<string> { "Application No.", "Beneficiary Name", "Mobile", "Aadhaar", "District", "Status", "Caste", "Local Body Area", data.LocalBodyHeading, "Created Date" };
                    var rows = data.Items.Select(x => (IReadOnlyList<string>)new List<string>
                    {
                        x.ApplicationNumber, x.MemberName, x.Mobile, x.Aadhaar, x.District, x.ApplicationStatus, x.Caste, x.LocalBodyArea, x.LocalBodyName, x.CreatedDateDisplay
                    }).ToList();
                    rowCount = rows.Count;
                    bytes = await _excelService.BuildWorkbookAsync("Beneficiary Details Report", new List<string>(), cols, rows, ct);
                    fileName = "member-details.xlsx";
                }

                Response.Headers["X-Export-Rows"] = rowCount.ToString();
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Detail report Excel export failed.");
                return StatusCode(500, new { error = "The file could not be prepared. Please try again." });
            }
        }

        [HttpGet("/BeneficiaryConsole/Document")]
        public IActionResult Document(int masterId, int docId, bool download = false)
        {
            var scope = GetCurrentScope();
            var doc = _consoleBal.GetAuthorizedDocument(masterId, docId, scope);
            if (doc == null) return NotFound("Document not found or outside your district scope.");

            var ftpModel = new FTPModel
            {
                UserName = _config["FTP:UserName"] ?? string.Empty,
                Password = _config["FTP:Password"] ?? string.Empty,
                FtpSite = _config["FTP:FtpSite"] ?? string.Empty,
                FileName = doc.Value.SavedFileName
            };
            string base64 = new FTPHelpers().DownloadFile(ftpModel);
            byte[] bytes = Convert.FromBase64String(base64);
            string mime = StringFunctions.GetMimeType(doc.Value.FileExtension);

            return download
                ? File(bytes, mime, SanitizeFileName(doc.Value.OriginalFileName, "document") + doc.Value.FileExtension)
                : File(bytes, mime);
        }

        [HttpGet("/BeneficiaryConsole/Photo/{masterId:int}")]
        [ResponseCache(Duration = 86400)]
        public IActionResult Photo(int masterId)
        {
            var scope = GetCurrentScope();
            var photo = _consoleBal.GetAuthorizedApplicantPhoto(masterId, scope);
            if (photo == null) return NotFound();

            var ftpModel = new FTPModel
            {
                UserName = _config["FTP:UserName"] ?? string.Empty,
                Password = _config["FTP:Password"] ?? string.Empty,
                FtpSite = _config["FTP:FtpSite"] ?? string.Empty,
                FileName = photo.Value.SavedFileName
            };
            string base64 = new FTPHelpers().DownloadFile(ftpModel);
            byte[] bytes = Convert.FromBase64String(base64);
            string mime = StringFunctions.GetMimeType(photo.Value.FileExtension);
            return File(bytes, mime);
        }

        private static string SanitizeFileName(string? name, string fallback)
        {
            if (string.IsNullOrWhiteSpace(name)) return fallback;
            var invalid = Path.GetInvalidFileNameChars();
            return new string(name.Where(c => !invalid.Contains(c)).ToArray());
        }

        public sealed class MultiSearchBody
        {
            public string? Query { get; set; }
            public string StatusFilter { get; set; } = "all";
        }

        public sealed class SchemeCatalogueRequestBody
        {
            public SchemeCatalogueFilterRequest? Filter { get; set; }
            public string? JobId { get; set; }
        }

        public sealed class SummaryRunBody
        {
            public SummaryReportRunRequest? Request { get; set; }
            public string? JobId { get; set; }
        }
    }
}
