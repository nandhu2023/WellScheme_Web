using System;
using System.Globalization;
using System.Data;
using System.Reflection;
using System.Text;
using BAL;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
using MySqlX.XDevAPI.Common;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Serilog;
using TAHDCO.CustomeAttribute;
using TAHDCO.Helpers;
using TAHDCO.Helpers.BackgroundProcessHelper;
using TAHDCO.SessionExtensions;
using Utils;

namespace TAHDCO.Controllers
{
    public class ReportController : Controller
    {
        private readonly string _ConnectionString;
        private readonly ReportBAL _reportBAL;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBackgroundTaskQueue _backgroundTaskQueue;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IConfiguration _config;
        private readonly FTPHelpers _fTPHelpers;
        private FTPModel _fTPModel;
        public ReportController(IConfiguration config, IWebHostEnvironment webHostEnvironment, IBackgroundTaskQueue backgroundTaskQueue, IServiceScopeFactory serviceScopeFactory)
        {
            _reportBAL = new ReportBAL(config.GetConnectionString("DefaultConnection"), 1);
            _ConnectionString = config.GetConnectionString("DefaultConnection");
            _webHostEnvironment = webHostEnvironment;
            _backgroundTaskQueue = backgroundTaskQueue;
            _serviceScopeFactory = serviceScopeFactory;
            _config = config;
            _fTPModel = new FTPModel();
            _fTPHelpers = new FTPHelpers();
            _fTPModel.UserName = config["FTP:UserName"]?.ToString() ?? string.Empty;
            _fTPModel.Password = config["FTP:Password"]?.ToString() ?? string.Empty;
            _fTPModel.FtpSite = config["FTP:FtpSite"]?.ToString() ?? string.Empty;
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                return View(_reportBAL.GetReportFilters(CurrentUserId) ?? new ReportFilterModel());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult DumpIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                return View(_reportBAL.ExportDumpGet() ?? new List<ExportDumpModel>());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult Index(ReportFilterModel? model)
        {
            try
            {
                model ??= new ReportFilterModel();
                if (model.ReportOutput == "TABLE")
                {
                    model.ReportSelections ??= new List<string>();
                    //var details = _reportBAL.ApplicationInfo(model);
                    return View("Report", model);
                }
                else
                {
                    var details = _reportBAL.ChartDetails(model) ?? new ReportChartsModel();
                    return View("ChartView", details);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult Report(ReportFilterModel? model)
        {
            try
            {
                model ??= new ReportFilterModel();
                model.ReportSelections ??= new List<string>();
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult ChartView(ReportFilterModel? model)
        {
            try
            {
                ReportChartsModel chartsModel = (model != null && model.financialyearFrom > 0 && model.financialyearTo > 0)
                    ? (_reportBAL.ChartDetails(model) ?? new ReportChartsModel())
                    : new ReportChartsModel();
                return View(chartsModel);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult ApplicationInfo(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "APPLICATION_INFO" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult ApplicationInfo1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportApplicationInfoModel> list = _reportBAL.ApplicationInfo(sd);

                bool isTahdcoEdpUser = (currentUser?.Email?.ToLower() == "tahdcoedp@gmail.com");

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportApplicationInfoModel>(),
                    loggedUser = currentUser?.Email ?? "Unknown",
                    isTahdcoEdpUser = isTahdcoEdpUser
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult SchemeApplicationSummary(ReportFilterModel model)
        {
            try
            {
                SchemeApplicationSummaryResponse result = _reportBAL.SchemeApplicationSummary(model);
                return Json(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult ExportSchemeApplicationSummary(ReportFilterModel model)
        {
            try
            {
                SchemeApplicationSummaryResponse result = _reportBAL.SchemeApplicationSummary(model);

                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Scheme Application Summary");

                string[] headers = {
                    "Financial Year", "Portal / Department", "Scheme Category", "Scheme Name", "District",
                    "Application Count", "SC Application Count", "ST Application Count", "Other Application Count",
                    "Male", "Female", "Transgender", "Application Status",
                    "Planned Amount", "Distribution Amount", "Balance Amount", "Planned Count"
                };
                for (int c = 0; c < headers.Length; c++)
                {
                    ws.Cell(1, c + 1).Value = headers[c];
                }
                ws.Row(1).Style.Font.Bold = true;

                int r = 2;
                foreach (var item in result.Records.Append(result.Total))
                {
                    ws.Cell(r, 1).Value = item.FinancialYear;
                    ws.Cell(r, 2).Value = item.PortalDepartment;
                    ws.Cell(r, 3).Value = item.SchemeCategory;
                    ws.Cell(r, 4).Value = item.SchemeName;
                    ws.Cell(r, 5).Value = item.District;
                    ws.Cell(r, 6).Value = item.ApplicationCount;
                    ws.Cell(r, 7).Value = item.SCCount;
                    ws.Cell(r, 8).Value = item.STCount;
                    ws.Cell(r, 9).Value = item.OtherCount;
                    ws.Cell(r, 10).Value = item.MaleCount;
                    ws.Cell(r, 11).Value = item.FemaleCount;
                    ws.Cell(r, 12).Value = item.TransgenderCount;
                    ws.Cell(r, 13).Value = item.ApplicationStatus;
                    ws.Cell(r, 14).Value = item.PlannedAmount;
                    ws.Cell(r, 15).Value = item.DistributionAmount;
                    ws.Cell(r, 16).Value = item.BalanceAmount;
                    ws.Cell(r, 17).Value = item.PlannedCount;
                    r++;
                }
                ws.Row(r - 1).Style.Font.Bold = true;
                ws.Range(2, 15, r - 1, 15).Style.NumberFormat.Format = "#,##0.00";
                ws.Columns().AdjustToContents();

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                string fileName = $"Scheme_Application_Summary_{DateTime.Now:ddMMyyyyHHmmss}.xlsx";
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExportApplicationInfo(ReportFilterModel? reportFilterModel, string? reportType)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(reportType))
                {
                    return BadRequest("reportType is required.");
                }

                reportFilterModel ??= new ReportFilterModel();
                int defaultYear = DateTime.Now.Month >= 4 ? DateTime.Now.Year : DateTime.Now.Year - 1;
                if (!reportFilterModel.financialyearFrom.HasValue || reportFilterModel.financialyearFrom.Value < 1900 || reportFilterModel.financialyearFrom.Value > 9998)
                {
                    reportFilterModel.financialyearFrom = defaultYear;
                }
                if (!reportFilterModel.financialyearTo.HasValue || reportFilterModel.financialyearTo.Value < reportFilterModel.financialyearFrom.Value || reportFilterModel.financialyearTo.Value > 9998)
                {
                    reportFilterModel.financialyearTo = reportFilterModel.financialyearFrom.Value;
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel? currentUser = HttpContext.Session.GetCurrentUser();
                DataTableAjaxPostModel postModel = new DataTableAjaxPostModel() { reportFilterModel = reportFilterModel };
                postModel.UserId = CurrentUserId;
                postModel.start = 0;
                postModel.length = int.MaxValue;

                if (reportType == "APPLICATION_INFO")
                {
                    _backgroundTaskQueue.QueueBackgroundWorkItem(workItem: token =>
                    {
                        using (var scope = _serviceScopeFactory.CreateScope())
                        {
                            var d = DateTime.Now.ToString("ddMMyyyyhhmmss");
                            string filename = "AccuracyMeasurementReport.xlsx";
                            string sheetName = "Application Info Report";
                            ExportDumpModel model = new ExportDumpModel();
                            model.ReportType = "Application Info";
                            model.Status = "In-Progress";
                            model.CreatedBy = currentUser?.UserId ?? CurrentUserId;
                            var res = _reportBAL.Export_Dump_Save(model);
                            try
                            {

                                DataTable list = _reportBAL.ApplicationInfoforReport(postModel);


                                bool isTahdcoEdpUser = currentUser?.Email?.ToLower() == "tahdcoedp@gmail.com";

                                // Remove Bank Account column for non-EDP users
                                if (!isTahdcoEdpUser && list.Columns.Contains("bankAccountNumber"))
                                {
                                    list.Columns.Remove("bankAccountNumber");
                                }


                                using var workbook = new XLWorkbook();
                                var worksheet = workbook.Worksheets.Add(sheetName);

                                worksheet.Cell(1, 1).InsertTable(list);

                                model.Id = res;
                                model.Status = "Generating report";
                                _reportBAL.Export_Dump_Save(model);

                              



                                worksheet.Columns().AdjustToContents();

                                using var stream = new MemoryStream();
                                workbook.SaveAs(stream);
                                stream.Position = 0;

                                // Optionally, send the email with the Excel file as an attachment
                                // _ = _config.SendEmailAsync(currentUser.Email, "Files sent", "ReportApplicationInfo", stream.ToArray(), filename);

                                model.SavedFileName = $"{Guid.NewGuid()}.xlsx";
                                model.OriginalFileName = $"Application_Info_{d}";
                                model.Status = "Success";

                                try
                                {
                                    // No need to copy the file stream again; the Excel data is already in `stream`
                                    _fTPModel.file = new FormFile(stream, 0, stream.Length, string.Empty, model.SavedFileName);
                                    _fTPModel.FileName = model.SavedFileName;

                                    // Upload the file
                                    bool v = _fTPHelpers.UploadFile(_fTPModel);
                                    if (v)
                                    {
                                        _reportBAL.Export_Dump_Save(model);
                                    }
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine($"Error: {e.Message}");
                                    throw;
                                }


                            }
                            catch (Exception ex)
                            {
                                Log.Error(ex, ex.Message);
                            }
                        }

                        return Task.CompletedTask;
                    });
                    return Ok(true);
                }
                else if (reportType == "APPLICATION_DOCUMENTS")
                {
                    RegistrationFilterResponseModel<ReportApplicationDocumentModel> list = _reportBAL.ApplicationDocuments(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportApplicationDocumentModel>(), "Export_ApplicationDocuments"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "APPLICATION_STATUSES")
                {
                    RegistrationFilterResponseModel<ReportApplicationStatusModel> list = _reportBAL.ApplicationStatus(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportApplicationStatusModel>(), "Export_ApplicationStatus"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "APPLICATION_SHG_MEMBERS")
                {
                    RegistrationFilterResponseModel<ReportSGHMembersModel> list = _reportBAL.ApplicationSGHMembers(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportSGHMembersModel>(), "Export_ApplicationSGHMembers"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "EDUCATIONAL_FEES_AND_LOAN")
                {
                    RegistrationFilterResponseModel<Report_LoanAmountDetailModel> list = _reportBAL.EducationalFeesAndLoan(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<Report_LoanAmountDetailModel>(), "Export_EducationalFeesAndLoan"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "TAHDCO_LOAN_INFORMATION")
                {
                    RegistrationFilterResponseModel<ReportLoanInformationModel> list = _reportBAL.LoanInformation(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportLoanInformationModel>(), "Export_LoanInformation"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "LOAN_RECOVERY_SCHEDULES")
                {
                    RegistrationFilterResponseModel<ReportLoanScheduleModel> list = _reportBAL.LoanSchedules(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportLoanScheduleModel>(), "Export_LoanSchedule"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "LOAN_RECOVERY_PAYMENTS")
                {
                    RegistrationFilterResponseModel<ReportLoanRecoveryModel> list = _reportBAL.LoanPayments(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportLoanRecoveryModel>(), "Export_LoanPayments"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "FORM_3_UPLOADS")
                {
                    RegistrationFilterResponseModel<ReportForm3Model> list = _reportBAL.Form3regs(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportForm3Model>(), "Export_Form3"); // Example for 'ConvertListIntoExcelAsync' function
                }
                else if (reportType == "UC_UPLOADS")
                {
                    RegistrationFilterResponseModel<ReportUCModel> list = _reportBAL.UCUploads(postModel);
                    return await ConvertListIntoExcelAsync(list?.Records ?? new List<ReportUCModel>(), "Export_UCUploads"); // Example for 'ConvertListIntoExcelAsync' function
                }
                return BadRequest("Invalid or unsupported reportType.");

            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult ApplicationDocuments(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "APPLICATION_DOCUMENTS" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult ApplicationDocuments1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportApplicationDocumentModel> list = _reportBAL.ApplicationDocuments(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportApplicationDocumentModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult ApplicationSGHMembers(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "APPLICATION_SHG_MEMBERS" };
                return PartialView(_reportBAL.ApplicationInfo(model));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult ApplicationSGHMembers1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportSGHMembersModel> list = _reportBAL.ApplicationSGHMembers(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportSGHMembersModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult ApplicationStatus(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "APPLICATION_STATUSES" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult ApplicationStatus1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportApplicationStatusModel> list = _reportBAL.ApplicationStatus(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportApplicationStatusModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult EducationalFeesAndLoan(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "EDUCATIONAL_FEES_AND_LOAN" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult EducationalFeesAndLoan1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<Report_LoanAmountDetailModel> list = _reportBAL.EducationalFeesAndLoan(sd);
                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<Report_LoanAmountDetailModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult LoanInformation(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "TAHDCO_LOAN_INFORMATION" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult LoanInformation1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportLoanInformationModel> list = _reportBAL.LoanInformation(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportLoanInformationModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult LoanSchedules(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "LOAN_RECOVERY_SCHEDULES" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult LoanSchedules1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportLoanScheduleModel> list = _reportBAL.LoanSchedules(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportLoanScheduleModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult LoanPayments(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "LOAN_RECOVERY_PAYMENTS" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult LoanPayments1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportLoanRecoveryModel> list = _reportBAL.LoanPayments(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportLoanRecoveryModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult UCUploads(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "UC_UPLOADS" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult Form3Uploads(ReportFilterModel model)
        {
            try
            {
                model.ReportSelections = new List<string> { "FORM_3_UPLOADS" };
                //_reportBAL.ApplicationInfo(model)
                return PartialView(new ReportModel { ReportFilter = model });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult Ucuploads1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportUCModel> list = _reportBAL.UCUploads(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportUCModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult Form3regs1(DataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser(); sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<ReportForm3Model> list = _reportBAL.Form3regs(sd);

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list?.TotalRecords,
                    recordsFiltered = list?.TotalRecords,
                    data = list?.Records ?? new List<ReportForm3Model>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        #region SFDB API Integration

        [HttpPost]
        [AllowAnonymous]
        public IActionResult GetSFDBBeneficiaryDetails(
            [FromBody] ExtSFDBBeneficiaryRequest req)
        {
            try
            {
                if (req == null || !ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        status = false,
                        message = "Invalid request body. Numeric fields (financialYearFrom, " +
                                  "financialYearTo, pageNumber, pageSize) must be numbers, not empty strings.",
                        errors = ModelState
                            .Where(m => m.Value?.Errors.Count > 0)
                            .Select(m => new
                            {
                                field = m.Key,
                                error = m.Value!.Errors.First().ErrorMessage
                            })
                            .ToList()
                    });
                }

                bool hasFrom = !string.IsNullOrWhiteSpace(req.FromDate);
                bool hasTo = !string.IsNullOrWhiteSpace(req.ToDate);

                DateTime? fromDt = null;
                DateTime? toDt = null;

                if (hasFrom || hasTo)
                {
                    if (!hasFrom || !hasTo)
                    {
                        return BadRequest(new
                        {
                            status = false,
                            message = "Both fromDate and toDate are required when using a date filter."
                        });
                    }

                    if (!ExtTryParseDate(req.FromDate, out DateTime f))
                    {
                        return BadRequest(new
                        {
                            status = false,
                            message = "Invalid fromDate. Allowed formats: yyyy-MM-dd, dd-MM-yyyy, dd/MM/yyyy, dd.MM.yyyy"
                        });
                    }

                    if (!ExtTryParseDate(req.ToDate, out DateTime t))
                    {
                        return BadRequest(new
                        {
                            status = false,
                            message = "Invalid toDate. Allowed formats: yyyy-MM-dd, dd-MM-yyyy, dd/MM/yyyy, dd.MM.yyyy"
                        });
                    }

                    if (t.Date < f.Date)
                    {
                        return BadRequest(new
                        {
                            status = false,
                            message = $"toDate ({t:yyyy-MM-dd}) cannot be earlier than fromDate ({f:yyyy-MM-dd})."
                        });
                    }

                    fromDt = f.Date;
                    toDt = t.Date.AddDays(1).AddSeconds(-1);

                    req.FinancialYearFrom = 0;
                    req.FinancialYearTo = 0;

                    req.FromDate = fromDt.Value.ToString("yyyy-MM-dd HH:mm:ss");
                    req.ToDate = toDt.Value.ToString("yyyy-MM-dd HH:mm:ss");
                }

                RegistrationFilterResponseModel<SFDBBeneficiaryModel> result =
                    _reportBAL.ExtGetSFDBBeneficiaries(req);

                List<SFDBBeneficiaryModel> records =
                    result?.Records ?? new List<SFDBBeneficiaryModel>();

                var data = records
                    .GroupBy(x => new
                    {
                        x.SFDBSchemeId,
                        x.SchemeCode,
                        x.SchemeName
                    })
                    .OrderBy(g => g.Key.SFDBSchemeId)
                    .Select(g => new
                    {
                        scheme = new
                        {
                            sfdb_scheme_id = g.Key.SFDBSchemeId,
                            scheme_code = g.Key.SchemeCode,
                            scheme_name = g.Key.SchemeName
                        },

                        beneficiary_count = g.Count(),

                        beneficiaries = g
                            .OrderBy(b => b.SerialNo)
                            .ToList()
                    })
                    .ToList();

                int yFrom = req.FinancialYearFrom;

                int yTo =
                    (req.FinancialYearTo == 0 && yFrom > 0)
                        ? yFrom + 1
                        : req.FinancialYearTo;

                return Json(new
                {
                    status = true,

                    financial_year =
                       fromDt.HasValue
                           ? "CUSTOM_DATE_RANGE"
                           : (yFrom > 0 ? $"{yFrom}-{yTo}" : "ALL"),

                    filters = new
                    {
                        from_date = fromDt.HasValue ? fromDt.Value.ToString("yyyy-MM-dd") : "",
                        to_date = toDt.HasValue ? toDt.Value.ToString("yyyy-MM-dd") : "",
                        district_ids = req.DistrictIds ?? "",
                        scheme_ids = req.SchemeIds ?? "",
                        sfdb_scheme_id = req.SfdbSchemeId ?? "",
                        search_string = req.SearchString ?? "",
                        benefit_status_rule =
                            "Scheme benefit status and above only (Rejected excluded)"
                    },

                    page_number =
                        req.PageNumber <= 1
                            ? 1
                            : req.PageNumber,

                    page_size = req.Next,

                    total_records = result?.TotalRecords ?? 0,
                    total_schemes = data.Count,
                    records_in_this_page = records.Count,

                    data
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);

                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        message = "Something went wrong",
                        debug = ex.Message   // TODO: remove before deploy
                    });
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetSFDBSchemeList()
        {
            try
            {
                var probe =
                    _reportBAL.ExtGetSFDBBeneficiaries(
                        new ExtSFDBBeneficiaryRequest
                        {
                            PageNumber = 1,
                            PageSize = 5000
                        });

                var schemes =
                    (probe?.Records ?? new List<SFDBBeneficiaryModel>())
                        .GroupBy(x => new
                        {
                            x.SFDBSchemeId,
                            x.SchemeCode,
                            x.SchemeName
                        })
                        .Select(g => new
                        {
                            sfdb_scheme_id = g.Key.SFDBSchemeId,
                            scheme_code = g.Key.SchemeCode,
                            scheme_name = g.Key.SchemeName,
                            beneficiary_count = g.Count()
                        })
                        .OrderBy(x => x.sfdb_scheme_id)
                        .ToList();

                return Json(new
                {
                    status = true,
                    total_schemes = schemes.Count,
                    data = schemes
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);

                return StatusCode(
                    500,
                    new
                    {
                        status = false,
                        message = "Something went wrong"
                    });
            }
        }

        private static readonly string[] ExtDateFormats =
        {
           "yyyy-MM-dd",
           "yyyy/MM/dd",
           "dd-MM-yyyy",
           "dd/MM/yyyy",
           "dd.MM.yyyy",
           "yyyy-MM-dd HH:mm:ss"
       };

        private static bool ExtTryParseDate(string? value, out DateTime result)
        {
            result = default;

            value = (value ?? "").Trim();

            if (value.Length == 0)
                return false;

            return DateTime.TryParseExact(
                value,
                ExtDateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result);
        }

        #endregion SFDB API Integration

        [HttpGet]
        public async Task<FileResult> Test()
        {
            try
            {
                List<TestModel> list = new List<TestModel>()
                {
                    new TestModel()
                    {
                        Name = "",
                        Age = 0,
                        DOB = DateTime.Now,
                        Percent = 0,
                        IsText = true
                    }
                };

                var res = await ConvertListIntoExcelAsync(list, "TestFileName"); // Example for 'ConvertListIntoExcelAsync' function

                return res;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        /// <summary>
        /// This function will return .xlsx file stream result for any list. 
        /// column name will be the property name or use ExportProperty custome attribute
        /// [ExportProperty(propertyDisplayName: "Test Display Name")]
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="fileName"></param>
        /// <returns>.xlsx file stream result</returns>
        private async Task<FileStreamResult> ConvertListIntoExcelAsync<T>(List<T> list, string fileName)
        {
            Directory.CreateDirectory(_webHostEnvironment.ContentRootPath + "/Files");
            string sWebRootFolder = _webHostEnvironment.ContentRootPath + "/Files";

            string _fileNameGuid = fileName + "_" + DateTime.Now.ToString("MMddyyyyhhmmtt");

            string exportName = _fileNameGuid + ".xlsx";

            PropertyInfo[] properties = StringFunctions.GetPropertiesWithAttribute<T, ExportPropertyAttribute>();

            using (var fs = new FileStream(Path.Combine(sWebRootFolder, _fileNameGuid), FileMode.Create, FileAccess.Write))
            {
                IWorkbook workbook;
                workbook = new XSSFWorkbook();

                var headerStyle = workbook.CreateCellStyle();
                headerStyle.FillForegroundColor = HSSFColor.Yellow.Index2;
                headerStyle.FillPattern = FillPattern.SolidForeground;

                ISheet excelSheet = workbook.CreateSheet("Sheet1");
                IRow row = excelSheet.CreateRow(0);
                int i = 0;

                foreach (var property in properties)
                {
                    ExportPropertyAttribute? infoAttribute = Attribute.GetCustomAttribute(property, typeof(ExportPropertyAttribute)) as ExportPropertyAttribute;
                    string columnName = (!string.IsNullOrWhiteSpace(infoAttribute?.FieldDisplayName ?? "") ? infoAttribute?.FieldDisplayName : property.Name) ?? "";
                    var header = row.CreateCell(i);
                    header.CellStyle = headerStyle;
                    header.SetCellValue(columnName);
                    i++;
                }

                if (list.Count > 0)
                {
                    int j = 0;

                    foreach (var item in list)
                    {
                        ++j;
                        row = excelSheet.CreateRow(j);
                        int k = 0;

                        foreach (var prop in properties)
                        {
                            string value = "";

                            if (prop.PropertyType.Name.ToLower() == "datetime")
                            {
                                value = Convert.ToDateTime(prop?.GetValue(item)).ToString("dddd, dd-MM-yyyy hh:mm tt");
                            }
                            else
                            {
                                value = prop?.GetValue(item)?.ToString() ?? "";
                            }

                            row.CreateCell(k).SetCellValue(value);
                            k++;
                        }
                    }
                }

                workbook.Write(fs);
            }

            var memory = new MemoryStream();

            using (var stream = new FileStream(Path.Combine(sWebRootFolder, _fileNameGuid), FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            if (System.IO.File.Exists(Path.Combine(sWebRootFolder, _fileNameGuid)))
            {
                System.IO.File.Delete(Path.Combine(sWebRootFolder, _fileNameGuid));
            }
            memory.Position = 0;

            return File(memory, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", exportName);
        }

        public DataTable ConvertStreamToDataTable(Stream stream)
        {
            DataTable dt = new DataTable();

            using (StreamReader reader = new StreamReader(stream))
            {
                bool isFirstLine = true;
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');

                    if (isFirstLine)
                    {
                        foreach (string column in values)
                        {
                            dt.Columns.Add(column);
                        }
                        isFirstLine = false;
                    }
                    else
                    {
                        dt.Rows.Add(values);
                    }
                }
            }
            return dt;
        }


        [HttpPost]
        public IActionResult GetSchemeSummary([FromBody] ExtSchemeSummaryRequest req)
        {
            try
            {
                req ??= new ExtSchemeSummaryRequest();

                ExtSchemeSummaryResult res = _reportBAL.ExtGetSchemeSummaryFull(req);
                List<ExtSchemeSummaryModel> rows = res.Summary;

                int unmapped = rows.Sum(x => x.UnmappedCount);
                if (unmapped > 0)
                    Log.Warning("ExtAPI_SchemeSummary: {Count} applications have a STATUSCODE " +
                                "missing from config_statusgroup", unmapped);

                // districtId + schemeCode  ->  its application rows
                var appLookup = res.Applications
                    .GroupBy(a => a.DistrictId + "||" + a.SchemeCode)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var data = rows
                    .GroupBy(x => new { x.DistrictId, x.DistrictCode, x.DistrictName, x.DistrictNameTa })
                    .OrderBy(d => d.Key.DistrictName)
                    .Select(d => new
                    {
                        district = new
                        {
                            id = d.Key.DistrictId,
                            code = d.Key.DistrictCode,
                            name = d.Key.DistrictName,
                            nameTa = d.Key.DistrictNameTa
                        },
                        schemes = d
                            .GroupBy(x => ExtToCamelKey(x.SchemeCode))
                            .ToDictionary(g => g.Key, g =>
                            {
                                // all rows belonging to this district + scheme
                                var apps = g.Select(x => x.SchemeCode)
                                            .Distinct()
                                            .SelectMany(code =>
                                                appLookup.TryGetValue(d.Key.DistrictId + "||" + code, out var l)
                                                    ? l
                                                    : new List<ExtSchemeSummaryApplicationModel>())
                                            .ToList();

                                int submittedCount = g.Sum(x => x.SubmittedCount);
                                var submittedRows = ExtBucket(apps, "SUBMITTED");

                                return (object)new
                                {
                                    schemeCode = g.First().SchemeCode,
                                    schemeName = g.First().SchemeName,

                                    // every status key = { count, applications[] }
                                    totalApplications = ExtBlock(g.Sum(x => x.TotalApplications), apps),
                                    savedCount = ExtBlock(g.Sum(x => x.SavedCount), ExtBucket(apps, "SAVED")),
                                    submittedCount = ExtBlock(submittedCount, submittedRows),
                                    dmPending = ExtBlock(submittedCount, submittedRows),   // same population as submitted
                                    inProgressCount = ExtBlock(g.Sum(x => x.InProgressCount), ExtBucket(apps, "IN_PROGRESS")),
                                    forwardedCount = ExtBlock(g.Sum(x => x.ForwardedCount), ExtBucket(apps, "FORWARDED")),
                                    schemePaymentCount = ExtBlock(g.Sum(x => x.SchemePaymentCount), ExtBucket(apps, "PAYMENT_DONE")),
                                    rejectedCount = ExtBlock(g.Sum(x => x.RejectedCount), ExtBucket(apps, "REJECTED"))
                                };
                            })
                    })
                    .ToList();

                return Ok(new
                {
                    status = true,
                    financialYear = req.FinancialYearFrom > 0
                        ? $"{req.FinancialYearFrom}-{(req.FinancialYearTo == 0 ? req.FinancialYearFrom + 1 : req.FinancialYearTo)}"
                        : "ALL",
                    district = new
                    {
                        id = req.District?.Id ?? req.DistrictId ?? "",
                        code = req.District?.Code ?? "",
                        name = req.District?.Name ?? ""
                    },
                    unmappedStatusCount = unmapped,
                    totalDistricts = data.Count,
                    data
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return StatusCode(500, new { status = false, message = "Something went wrong" });
            }
        }


        private static List<ExtSchemeSummaryApplicationModel> ExtBucket(
            List<ExtSchemeSummaryApplicationModel> src, string bucketCode)
            => src.Where(a => string.Equals(a.BucketCode, bucketCode, StringComparison.OrdinalIgnoreCase)).ToList();

        private static object ExtBlock(int count, List<ExtSchemeSummaryApplicationModel> src) => new
        {
            count,
            applications = src.Select(a => new
            {
                applicationId = a.ApplicationId,
                applicationNumber = a.ApplicationNumber,
                temporaryNumber = a.TemporaryNumber,
                applicantName = a.ApplicantName,
                firstName = a.FirstName,
                lastName = a.LastName,
                fathersName = a.FatherName,
                mobile = a.Mobile,
                alternateMobile = a.AlternateMobile,
                email = a.EmailId,
                aadharNo = a.AadhaarNumber,
                community = a.Community,
                caste = a.Caste,
                gender = a.Gender,
                district = a.SchemeAppliedDistrict,
                statusCode = a.StatusCode,
                statusName = a.ApplicationStatus,
                appliedOn = a.AppliedOn,
                submittedOn = a.SubmittedOn,
                loanAmount = a.LoanAmount
            }).ToList()
        };

        [HttpPost]
        public IActionResult GetSchemeApplicationDetails([FromBody] ExtApplicationDetailsRequest req)
        {
            try
            {
                req ??= new ExtApplicationDetailsRequest();
                var list = _reportBAL.ExtGetApplicationDetails(req);

                return Json(new
                {
                    draw = req.draw,
                    recordsTotal = list?.TotalRecords ?? 0,
                    recordsFiltered = list?.TotalRecords ?? 0,
                    data = list?.Records ?? new List<PublicReportApplicationInfoModel>()
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return StatusCode(500, new { status = false, message = "Something went wrong" });
            }
        }

        // "PM-AJAY-GROUP" -> "pmAjayGroup"
        private static string ExtToCamelKey(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "unknown";
            var parts = code.Split(new[] { '-', '_', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var sb = new StringBuilder(parts[0].ToLowerInvariant());
            for (int i = 1; i < parts.Length; i++)
            {
                sb.Append(char.ToUpperInvariant(parts[i][0]));
                if (parts[i].Length > 1) sb.Append(parts[i].Substring(1).ToLowerInvariant());
            }
            return sb.ToString();
        }

    }

    public class TestModel
    {
        [ExportProperty(propertyDisplayName: "Test Display Name")]
        public string Name { get; set; } = string.Empty;
        [ExportProperty]
        public DateTime DOB { get; set; }
        [ExportProperty]
        public bool IsText { get; set; }
        [ExportProperty]
        public int Age { get; set; }
        public decimal Percent { get; set; }
    }
}