using BAL;
using DAL;
using ICSharpCode.SharpZipLib.Checksum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Model.Constants;
using Newtonsoft.Json;
using Razor.Templating.Core;
using Serilog;
using System.Globalization;
using System.Text;
using System.Text.Json;
using TAHDCO.Helpers;
using TAHDCO.Helpers.BackgroundProcessHelper;
using TAHDCO.Services;
using TAHDCO.SessionExtensions;
using Utils;
using NewtonsoftJson = Newtonsoft.Json;
using SystemTextJson = System.Text.Json;


namespace TAHDCO.Controllers
{
    public class EDPController : BaseController
    {
        private readonly IConfiguration _config;
        private readonly EDPBAL _edpBAL;
        private readonly SettingsBAL _settingsBAL;
        private readonly SettingsDAL _settingsDAL;
        private readonly StatusBAL _statusBAL;
        private readonly SchemeDAL _schemeDAL;
        private readonly SchemeBAL _schemeBAL;
        private readonly UserBAL _userBAL;
        private readonly FTPHelpers _fTPHelpers;
        private FTPModel _fTPModel;
        private readonly EligibilityBAL _eligibilityBAL;
        private readonly IBackgroundTaskQueue _backgroundTaskQueue;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public EDPController(IConfiguration config, IBackgroundTaskQueue backgroundTaskQueue, IServiceScopeFactory serviceScopeFactory)
        {
            _config = config;
            _edpBAL = new EDPBAL(config.GetConnectionString("DefaultConnection"), 1);
            _eligibilityBAL = new EligibilityBAL(config.GetConnectionString("DefaultConnection"), 1);
            _settingsBAL = new SettingsBAL(config.GetConnectionString("DefaultConnection"), 1);
            _settingsDAL = new SettingsDAL(config.GetConnectionString("DefaultConnection"), 1);
            _schemeDAL = new SchemeDAL(config.GetConnectionString("DefaultConnection"), 1);
            _statusBAL = new StatusBAL(config.GetConnectionString("DefaultConnection"), 1);
            _userBAL = new UserBAL(config.GetConnectionString("DefaultConnection"), 1);
            _schemeBAL = new SchemeBAL(config.GetConnectionString("DefaultConnection"), 1);
            _fTPModel = new FTPModel();
            _fTPModel.UserName = config["FTP:UserName"]?.ToString() ?? string.Empty;
            _fTPModel.Password = config["FTP:Password"]?.ToString() ?? string.Empty;
            _fTPModel.FtpSite = config["FTP:FtpSite"]?.ToString() ?? string.Empty;
            _fTPHelpers = new FTPHelpers();
            _backgroundTaskQueue = backgroundTaskQueue;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public int Index1(EligibilityCriteriaModel? eligility = null)
        {
            return 1;
        }

        [HttpGet]
        public IActionResult Index(string q = "", string q2 = "", string q3 = "", string q4 = "", string IsPrint = "" , string ApplicationData = "")
        {
            try
            {

                List<string> qStrings = StringFunctions.DecodeText(q).Split('~').ToList();
                string Q3Text = StringFunctions.DecodeText(q3);

                int q_schemeId = Convert.ToInt32(qStrings[0]);
                string q_AppNumber = qStrings[1];
                bool q_isview = Convert.ToBoolean(qStrings[2]);
                bool q_IsApplicantAccess = Convert.ToBoolean(qStrings[3]);
                bool q_IsApproveAccess = Convert.ToBoolean(qStrings[4]);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();

                var Id = q_schemeId;
                EDPModel model = new EDPModel();

                if (!string.IsNullOrWhiteSpace(ApplicationData))
                {
                    // Deserialize fresh model
                    var esevairef = JsonConvert.DeserializeObject<esevairefModel>(ApplicationData) ?? new esevairefModel();

                    model = new EDPModel
                    {
                        esevairefModel = esevairef,
                    };

                    // Save to session
                    HttpContext.Session.SetString("EDPModel", JsonConvert.SerializeObject(model));
                }
                else
                {
                    // Load from session if available
                    var sessionData = HttpContext.Session.GetString("EDPModel");
                    model = !string.IsNullOrWhiteSpace(sessionData)
                        ? JsonConvert.DeserializeObject<EDPModel>(sessionData) ?? new EDPModel()
                        : new EDPModel();

                    // Ensure defaults if session model was partially empty
                    model.esevairefModel ??= new esevairefModel();
                }
                model.MasterDetails = new Scheme_MasterDetails();
                model.MasterDetails.SchemeId = Id;
                model.MasterDetails.IsParentCopy = Q3Text == "PARENT";
                model.MasterDetails.IsView = q_isview;
                // ✅ Always load main data first
                model = _edpBAL.GetEDPDetailsById(model, q_AppNumber);

                // ✅ Then handle print mode
                if (!string.IsNullOrWhiteSpace(IsPrint))
                {
                    model.MasterDetails.IsPrint = (IsPrint == "1");

                    // ✅ Reload full data for print view (ensures Taluk/District load in DEV & CLIENT)
                    if (model.MasterDetails.Id > 0)
                    {
                        model = _edpBAL.GetEDPDetailsById(model, model.MasterDetails.ApplicationNumber);
                    }
                }




                if (!string.IsNullOrEmpty(q2))
                {
                    List<string> qStrings2 = StringFunctions.DecodeText(q2).Split('~').ToList();

                    model.Scheme_GeneralDetails.DistrictId = Convert.ToInt32(qStrings2[0]);
                    model.Scheme_GeneralDetails.IsSanitaryworker = Convert.ToBoolean(qStrings2[1]);
                    model.Scheme_GeneralDetails.IsAvailedAnyAssistance = Convert.ToBoolean(qStrings2[2]);
                    model.Scheme_GeneralDetails.RefNo = qStrings2[3];
                    model.Scheme_GeneralDetails.Gender = Convert.ToInt32(qStrings2[4]);
                    model.Scheme_GeneralDetails.Religion = Convert.ToInt32(qStrings2[5]);
                    model.Scheme_GeneralDetails.Caste = Convert.ToInt32(qStrings2[6]);

                    model.Scheme_GeneralDetails.DateofBirth = DateTime.ParseExact(qStrings2[7], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    model.Scheme_GeneralDetails.Age = Convert.ToInt32(qStrings2[8]);
                    model.Scheme_GeneralDetails.NoOfMembersinSHG = Convert.ToInt32(qStrings2[9]);
                    model.MasterDetails.ValidationGuid = Guid.Parse(qStrings2[10]);

                    model.Scheme_GeneralDetails.CasteList = _statusBAL.Settings_GetDropdownListbyCode("CASTE", model.Scheme_GeneralDetails.Caste, 1, -2);

                    model.IsValuesFromEligibilityForm = true;
                }
                if (!string.IsNullOrEmpty(q4))
                {
                    string mobileNumber = EncryptDecrypt.Decrypt(q4);
                    model.Scheme_GeneralDetails.Mobile = mobileNumber;
                }

                ConfigSchemeModel? SchemeList = _schemeDAL.GetSchemeList(model.MasterDetails.SchemeId)?.FirstOrDefault();
                model.MasterDetails.SchemeName = (SchemeList?.SchemeName ?? "");
                model.MasterDetails.SchemeNameTamil = (SchemeList?.SchemeName_Ta ?? SchemeList?.SchemeName ?? "");
                model.MasterDetails.SchemeCode = (SchemeList?.SchemeCode ?? "");
                ViewData["Actiontype"] = model.MasterDetails.SchemeName;
                ViewData["ActiontypeTa"] = model.MasterDetails.SchemeNameTamil;
                ViewData["IsApplicantAccess"] = q_IsApplicantAccess;
                model.IsApplicantAccess = q_IsApplicantAccess;

                model.MasterDetails.CanShowPrint = (!string.IsNullOrEmpty(model.MasterDetails.StatusCode) && model.MasterDetails.StatusCode != "SAVED" && q_IsApproveAccess) || q_IsApproveAccess || model.MasterDetails.IsView;


                bool CanApprove = false;
                bool CanReturn = false;
                if (!q_isview && q_IsApproveAccess)
                {
                    if (currentUser != null)
                    {
                        CanApprove = currentUser?.Privillage?.Find(x => x.RoleId == currentUser.RoleId && x.SchemeId == Id && x.StatusCode == model.MasterDetails.StatusCode)?.CanApprove ?? false;
                        CanReturn = currentUser?.Privillage?.Find(x => x.RoleId == currentUser.RoleId && x.SchemeId == Id && x.StatusCode == model.MasterDetails.StatusCode)?.CanReturn ?? false;
                    }
                }
                if (!CanReturn)
                {
                    model.Scheme_ApprovalDetails.StatusList.RemoveAll(x => x.Value == "RETURENED");
                }

                if (CanApprove && currentUser != null)
                {
                    model.Scheme_ApprovalDetails.JobTitle = currentUser.JobTitle;
                    model.Scheme_ApprovalDetails.UserFirstAndLastName = currentUser.FirstName + " " + currentUser.LastName;
                }

                model.MasterDetails.IsApprovalStatus = CanApprove;

                if (currentUser != null)
                {
                    UserRolePrivileagesModel privi = currentUser?.Privillage?.Find(x => x.RoleId == currentUser.RoleId && x.SchemeId == Id && x.StatusCode == model.MasterDetails.StatusCode) ?? new UserRolePrivileagesModel();

                    //model.CanEdit_UtilisationCertificate = privi?.CanReturn ?? false;
                    //model.CanView_UtilisationCertificate = privi?.CanReturn ?? false;
                    //model.CanEdit_Form3 = privi?.CanReturn ?? false;
                    //model.CanView_Form3 = privi?.CanReturn ?? false;

                    model.CanEdit_UtilisationCertificate = privi?.CanEditUtilisationCertificate ?? false;
                    model.CanView_UtilisationCertificate = privi?.CanViewUtilisationCertificate ?? false;
                    model.CanEdit_Form3 = privi?.CanEditForm3 ?? false;
                    model.CanView_Form3 = privi?.CanViewForm3 ?? false;

                    if (model.CanView_UtilisationCertificate)
                    {
                        model.UtilisationCertificate = _edpBAL.Get_Utilisation_Certificate(ApplicationId: model.MasterDetails.Id);
                    }
                    if (model.CanView_Form3)
                    {
                        model.Form3 = _edpBAL.Get_Scheme_Form_3(ApplicationId: model.MasterDetails.Id);
                    }
                }



                model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList.ForEach(x =>
                {
                    var qString = StringFunctions.EncodeText(x.SavedFileName + "~" + x.FileType + "~" + x.OriginalFileName);
                    var fg = StringFunctions.DecodeText(qString);
                    x.DocumentNameFileType_EncString = "/EDP/DownloadFile?q=" + qString;
                    x.MasterId = model.MasterDetails.Id;
                });

                if (!string.IsNullOrEmpty(model.MasterDetails.ApplicantImage) && !string.IsNullOrEmpty(model.MasterDetails.ApplicantImageFileType))
                {
                    string MimeTypePrefix = "data:" + StringFunctions.GetMimeType(model.MasterDetails.ApplicantImageFileType) + ";base64, ";

                    model.MasterDetails.ApplicantImageFileString = MimeTypePrefix + GetFileString(model.MasterDetails.ApplicantImage);
                }

                if (model.MasterDetails?.Id > 0)
                {
                    List<Scheme_ApprovalDetails> approvalHistory = _edpBAL.GetApprovalHistory(model.MasterDetails.Id);

                    if (approvalHistory.Count > 0)
                    {
                        int LastCommentId = approvalHistory.Select(x => x.Id).Max();

                        if (q_IsApplicantAccess)
                        {
                            model.ApprovalHistory = approvalHistory.Where(a => a.Id == LastCommentId && a.Status == "REJECTED").ToList();
                        }
                        else
                        {
                            approvalHistory.ForEach(x =>
                            {
                                if (!string.IsNullOrEmpty(x.SavedFileName) && !string.IsNullOrEmpty(x.OriginalFileName) && !string.IsNullOrEmpty(x.FileType))
                                {
                                    var qString = StringFunctions.EncodeText(x.SavedFileName + "~" + x.FileType + "~" + x.OriginalFileName);
                                    x.FileDownloadLink = "/EDP/DownloadFile?q=" + qString;
                                }
                            });

                            model.ApprovalHistory = approvalHistory;

                            List<Scheme_ApprovalDocument> approvalDocs = _edpBAL.GetApprovalDocumentsByMasterId(model.MasterDetails.Id);
                            if (approvalDocs.Count > 0)
                            {
                                model.ApprovalHistory.ForEach(h =>
                                {
                                    h.UploadedDocuments = approvalDocs.Where(a => a.ApprovalCommentId == h.Id).ToList();
                                    h.UploadedDocuments.ForEach(a =>
                                    {
                                        if (!string.IsNullOrEmpty(a.SavedFileName) && !string.IsNullOrEmpty(a.FileType))
                                        {
                                            var qStringDoc = StringFunctions.EncodeText(a.SavedFileName + "~" + a.FileType + "~" + a.OriginalFileName);
                                            a.FileDownloadLink = "/EDP/DownloadFile?q=" + qStringDoc;
                                        }
                                    });
                                });
                            }
                        }

                    }

                    if (model.MasterDetails.SubmittedDate != default(DateTime))
                    {
                        if (model.ApprovalHistory == null)
                        {
                            model.ApprovalHistory = new List<Scheme_ApprovalDetails>();
                        }

                        Scheme_ApprovalDetails submittedRow = new Scheme_ApprovalDetails
                        {
                            UserFirstAndLastName = "Applicant",
                            ApprovedDateTime = model.MasterDetails.SubmittedDate,
                            Status = "Application Submitted",
                            StatusCodeFrom = "Application Saved",
                            StatusCodeTo = "Application Submitted"
                        };

                        model.ApprovalHistory.Insert(0, submittedRow);
                    }
                }

                if (currentUser != null && model.MasterDetails != null)
                {
                    List<UserRolePrivileagesModel> currentUserPrivillage = _settingsBAL.GetRolePrivilegeByUserId(currentUser.UserId);
                    if (currentUserPrivillage?.Count > 0)
                    {
                        model.SchemePrivillageStatus = currentUserPrivillage.Where(x => x.SchemeId == model.MasterDetails.SchemeId && x.CanView && x.StatusCode != "REJECTED")?.OrderBy(o => o.SortOrder)?.ToList();

                        //UserRolePrivileagesModel? rej = currentUserPrivillage.Find(x => x.SchemeId == model.MasterDetails.SchemeId && x.CanView && x.StatusCode == "REJECTED");
                        //if (rej != null && model.SchemePrivillageStatus != null)
                        //{
                        //    model.SchemePrivillageStatus.Add(rej);
                        //}

                    }
                }


                if (Q3Text == "PARENT")
                {
                    if (model.MasterDetails != null)
                    {
                        model.MasterDetails.ParentId = model.MasterDetails.Id;
                        model.MasterDetails.ParentApplicationNumber = model.MasterDetails.ApplicationNumber;
                        model.MasterDetails.Id = 0;
                        model.MasterDetails.StatusCode = "SAVED";
                        model.MasterDetails.IsParentCopy = true;

                        model.Scheme_GeneralDetails.Id = 0;
                        model.Scheme_TermsandConditions.Id = 0;
                        model.EDUModel.Id = 0;
                        model.Scheme_DocumentDetailList.Id = 0;
                        model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList.ForEach(x => x.Id = 0);
                    }
                }

                var districts = _settingsDAL.GetDistrictList();
                model.LPModel.DistrictList = districts.Select(d => new SelectListItem
                {
                    Value = d.DistrictId.ToString(),
                    Text = d.DistrictName
                }).ToList();

                // If editing existing record and District has value, populate Taluk list
                if (model.LPModel.District > 0)
                {
                    var taluks = _settingsDAL.GetTalukListByDistrict(model.LPModel.District);
                    model.LPModel.TalukList = taluks.Select(t => new SelectListItem
                    {
                        Value = t.TalukId.ToString(),
                        Text = t.TalukName
                    }).ToList();
                }
                else
                {
                    model.LPModel.TalukList = new List<SelectListItem>();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(EDPModel model)
        {
            try
            {
                Scheme_MasterDetails res = new Scheme_MasterDetails();
                if (model != null && model.MasterDetails != null)
                {
                    model.MasterDetails.IsSubmitted = true;
                    res = await _edpBAL.SaveEDPDetails(model, HttpContext.Session.GetCurrentUser()?.RoleId ?? 0);
                }

                if (res != null)
                {
                    string reqId = model?.esevairefModel?.REQID ?? string.Empty;
                    string userId = model?.esevairefModel?.UserId ?? string.Empty;
                    string password = model?.esevairefModel?.Password ?? string.Empty;
                    string serviceId = model?.esevairefModel?.ServiceID ?? string.Empty;
                    string departmentId = model?.esevairefModel?.DepartmentID ?? string.Empty;
                    string centreCode = model?.esevairefModel?.CentreCode ?? string.Empty;

                    bool hasAllRequired =
                        !string.IsNullOrEmpty(reqId) &&
                        !string.IsNullOrEmpty(userId) &&
                        !string.IsNullOrEmpty(password) &&
                        !string.IsNullOrEmpty(serviceId) &&
                        !string.IsNullOrEmpty(departmentId) &&
                        !string.IsNullOrEmpty(centreCode);

                    if (hasAllRequired)
                    {
                        var logPayload = new
                        {
                            REQID = reqId,
                            UserId = userId,
                            Password = password,
                            ServiceID = serviceId,
                            DepartmentID = departmentId,
                            CentreCode = centreCode,
                            OprCode = model?.esevairefModel?.OprCode ?? string.Empty,
                            UniqueId = model?.esevairefModel?.UniqueId ?? string.Empty,
                            Service = model?.MasterDetails?.SchemeName ?? string.Empty,
                            ServiceCode = serviceId,
                            ApplicationReferenceNo = model?.MasterDetails?.TemporaryNumber ?? string.Empty,
                            CustomerName = model?.Scheme_GeneralDetails?.FirstName ?? string.Empty,
                            CustomerContactNo = model?.Scheme_GeneralDetails?.Mobile ?? string.Empty,
                            CentreType = model?.esevairefModel?.CentreType ?? string.Empty,
                            Checksum = model?.esevairefModel?.Checksum ?? string.Empty
                        };
        

                        string dataToSign =
                            $"RequestID={logPayload.REQID}" +
                            $"&UserID={logPayload.UserId}" +
                            $"&OprCode={logPayload.OprCode}" +
                            $"&UniqueID={logPayload.UniqueId}" +
                            $"&Service={logPayload.Service}" +
                            $"&ServiceCode={logPayload.ServiceCode}" +
                            $"&PaidAmount=60.00" +
                            $"&UserCharge=60.00" +
                            $"&ApplicationReferenceNo={logPayload.ApplicationReferenceNo}" +
                            $"&CustomerName={logPayload.CustomerName}" +
                            $"&CustomerContactNo={logPayload.CustomerContactNo}" +
                            $"&CenterType={logPayload.CentreType}" +
                            $"&checksum={logPayload.Checksum}";

                        string secretKey = "yOJGEx52hzcrerXnngE3YWdAvPoV4Bg7p9NUgQOqyyZbPXOtIgIV3MtSxnvcYquwz3egGv5JojTuwtTwJvC5QSFGTQDmpbAjkeTcoQXEtupI1epFmlPDsseggbodtknc";

                        using (var httpClient = new HttpClient())
                        {
                            var baseUrl = $"{Request.Scheme}://{Request.Host}";
                            var checksumUrl = $"{baseUrl}{Url.Action("GenerateChecksum", "General")}";

                            // ✅ Call GenerateChecksum
                            var checksumResponse = await httpClient.PostAsJsonAsync(checksumUrl, new
                            {
                                Data = dataToSign,
                                Value = secretKey
                            });

                            checksumResponse.EnsureSuccessStatusCode();

                            var checksumRaw = await checksumResponse.Content.ReadAsStringAsync();
                            var checksumResult = SystemTextJson.JsonSerializer.Deserialize<Dictionary<string, string>>(checksumRaw);

                            if (checksumResult == null || !checksumResult.TryGetValue("status", out var status) || status != "success")
                            {
                                TempData["ErrorMsg"] = "Checksum generation failed";
                                return RedirectToAction("Index", "Home");
                            }

                            string checksum = checksumResult.GetValueOrDefault("checksum", "");

                            var payloadWithChecksum = new Dictionary<string, string>
                            {
                                { "RequestID", logPayload.REQID },
                                { "UserId", logPayload.UserId },
                                { "OprCode", logPayload.OprCode },
                                { "UniqueID", logPayload.UniqueId },
                                { "Service", logPayload.Service },
                                { "ServiceCode", logPayload.ServiceCode },
                                { "PaidAmount", "60.00" },
                                { "UserCharge", "60.00" },
                                { "ApplicationReferenceNo", logPayload.ApplicationReferenceNo },
                                { "CustomerName", logPayload.CustomerName },
                                { "CustomerContactNo", logPayload.CustomerContactNo },
                                { "CenterType", logPayload.CentreType },
                                { "Checksum", checksum }
                            };


                            var esevaModel = new esevairefModel
                            {
                                UserId = logPayload.UserId,
                                Password = logPayload.Password,
                                OprCode = logPayload.OprCode,
                                UniqueId = logPayload.UniqueId,
                                REQID = logPayload.REQID,
                                ServiceID = logPayload.ServiceID,
                                DepartmentID = logPayload.DepartmentID,
                                CentreCode = logPayload.CentreCode,
                                CentreType = logPayload.CentreType,
                                Checksum = checksum ?? logPayload.Checksum,
                                Service = logPayload.Service,
                                ServiceCode = logPayload.ServiceCode,
                                PaidAmount = "",
                                UserCharge = "",
                                ApplicationReferenceNo = logPayload.ApplicationReferenceNo,
                                CustomerName = logPayload.CustomerName,
                                CustomerContactNo = logPayload.CustomerContactNo,
                                CenterType = logPayload.CentreType,
                                TYPE = model?.esevairefModel?.TYPE ?? string.Empty,
                                TRANNO = model?.esevairefModel?.TRANNO ?? string.Empty,
                                PayMode = model?.esevairefModel?.PayMode ?? string.Empty,
                            };


                            int logId = _edpBAL.SaveTnegaRequestLog(esevaModel);

                            if (logId == 0) // failure
                            {
                                TempData["ErrorMsg"] = "SaveTnegaRequestLog failed";
                                return RedirectToAction("Index", "Home");
                            }

                            string qString1;
                            if (model?.IsApplicantAccess ?? false)
                            {
                                qString1 = Utils.StringFunctions.EncodeText(
                                    res.SchemeId.ToString() + "~" +
                                    res.TemporaryNumber + "~" +
                                    "True~True~False");
                            }
                            else
                            {
                                qString1 = Utils.StringFunctions.EncodeText(
                                    res.SchemeId.ToString() + "~" +
                                    res.TemporaryNumber + "~" +
                                    "False~False~False");
                            }

                            if (model != null)
                            {
                                _config.SendApplicationMessage(model, res, $"{Request.Scheme}://{Request.Host}", false);
                            }

                            // ✅ Redirect to payment page
                            string paymentUrl = "https://www.tnesevai.tn.gov.in/Payment/DepartmentPayment.aspx";
                            var sb = new StringBuilder();
                            sb.Append("<html><body onload='document.forms[0].submit()'>");
                            sb.Append($"<form method='post' action='{paymentUrl}'>");
                            foreach (var kv in payloadWithChecksum)
                            {
                                sb.Append($"<input type='hidden' name='{kv.Key}' value='{kv.Value}' />");
                            }
                            sb.Append("</form></body></html>");

                            return Content(sb.ToString(), "text/html");
                        }
                    }

                    // 🔄 Existing Flow
                    string qString;
                    if (model?.IsApplicantAccess ?? false)
                    {
                        qString = Utils.StringFunctions.EncodeText(
                            res.SchemeId.ToString() + "~" +
                            res.TemporaryNumber + "~" +
                            "True~True~False");
                    }
                    else
                    {
                        qString = Utils.StringFunctions.EncodeText(
                            res.SchemeId.ToString() + "~" +
                            res.TemporaryNumber + "~" +
                            "False~False~False");
                    }

                    if (model != null)
                    {
                        _config.SendApplicationMessage(model, res, $"{Request.Scheme}://{Request.Host}", false);
                    }

                    return RedirectToAction("Index", "EDP", new { q = qString });
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }




        [HttpPost()]
        [ValidateAntiForgeryToken]
        public async Task<string> SaveIndex(EDPModel model)
        {
            try
            {
                if (model.MasterDetails.ParentId > 0 && model.MasterDetails.Id == 0)
                {
                    EDPModel model_2 = new EDPModel();

                    model_2.MasterDetails = new Scheme_MasterDetails();
                    model_2.MasterDetails.SchemeId = model.MasterDetails.SchemeId;
                    model_2.MasterDetails.ValidationGuid = model.MasterDetails.ValidationGuid;
                    model_2 = _edpBAL.GetEDPDetailsById(model_2, model.MasterDetails.ParentApplicationNumber);

                    model_2.MasterDetails.ParentId = model.MasterDetails.ParentId;
                    model_2.MasterDetails.ParentApplicationNumber = model.MasterDetails.ApplicationNumber;
                    model_2.MasterDetails.Id = 0;
                    model_2.MasterDetails.StatusCode = "SAVED";
                    model_2.MasterDetails.IsParentCopy = true;

                    model_2.Scheme_GeneralDetails.Id = 0;
                    model_2.Scheme_TermsandConditions.Id = 0;
                    model_2.EDUModel.Id = 0;
                    model_2.Scheme_DocumentDetailList.Id = 0;
                    model_2.Scheme_DocumentDetailList.Scheme_DocumentDetailsList.ForEach(x => x.Id = 0);


                    model_2.EDUModel.LoanAmountDetail = model.EDUModel.LoanAmountDetail;

                    #region SecurityFormValue
                    model_2.EDUModel.Surety_Name = model.EDUModel.Surety_Name;
                    model_2.EDUModel.Surety_Age = model.EDUModel.Surety_Age;
                    model_2.EDUModel.Surety_DoB = model.EDUModel.Surety_DoB;
                    model_2.EDUModel.Surety_Address = model.EDUModel.Surety_Address;
                    model_2.EDUModel.Surety_Mobile = model.EDUModel.Surety_Mobile;
                    model_2.EDUModel.Surety_Email = model.EDUModel.Surety_Email;
                    model_2.EDUModel.Surety_Employed = model.EDUModel.Surety_Employed;
                    model_2.EDUModel.Surety_Designation = model.EDUModel.Surety_Designation;
                    model_2.EDUModel.Surety_WorkingAs = model.EDUModel.Surety_WorkingAs;
                    model_2.EDUModel.Surety_WorkPlaceAddress = model.EDUModel.Surety_WorkPlaceAddress;
                    model_2.EDUModel.SuretyAadharNumber = model.EDUModel.SuretyAadharNumber;
                    model_2.EDUModel.SuretyAadhar_Saved_FileName = model.EDUModel.SuretyAadhar_Saved_FileName;
                    model_2.EDUModel.SuretyAadhar_Original_FileName = model.EDUModel.SuretyAadhar_Original_FileName;
                    model_2.EDUModel.SuretyAadhar_FileExtention = model.EDUModel.SuretyAadhar_FileExtention;
                    model_2.EDUModel.SuretyPANCardNumber = model.EDUModel.SuretyPANCardNumber;
                    model_2.EDUModel.SuretyPANCard_Saved_FileName = model.EDUModel.SuretyPANCard_Saved_FileName;
                    model_2.EDUModel.SuretyPANCard_Original_FileName = model.EDUModel.SuretyPANCard_Original_FileName;
                    model_2.EDUModel.SuretyPANCard_FileExtention = model.EDUModel.SuretyPANCard_FileExtention;
                    model_2.EDUModel.SuretyPaySlip_Saved_FileName = model.EDUModel.SuretyPaySlip_Saved_FileName;
                    model_2.EDUModel.SuretyPaySlip_Original_FileName = model.EDUModel.SuretyPaySlip_Original_FileName;
                    model_2.EDUModel.SuretyPaySlip_FileExtention = model.EDUModel.SuretyPaySlip_FileExtention;
                    model_2.EDUModel.FixedDepositOrCollateralSecurity = model.EDUModel.FixedDepositOrCollateralSecurity;
                    model_2.EDUModel.FixedDepositDocument_Saved_FileName = model.EDUModel.FixedDepositDocument_Saved_FileName;
                    model_2.EDUModel.FixedDepositDocument_Original_FileName = model.EDUModel.FixedDepositDocument_Original_FileName;
                    model_2.EDUModel.FixedDepositDocument_FileExtention = model.EDUModel.FixedDepositDocument_FileExtention;
                    model_2.EDUModel.Installment = model.EDUModel.Installment;
                    model_2.EDUModel.FDRNo = model.EDUModel.FDRNo;
                    model_2.EDUModel.NameOfBank = model.EDUModel.NameOfBank;
                    model_2.EDUModel.CollateralSecurityDocument_Saved_FileName = model.EDUModel.CollateralSecurityDocument_Saved_FileName;
                    model_2.EDUModel.CollateralSecurityDocument_Original_FileName = model.EDUModel.CollateralSecurityDocument_Original_FileName;
                    model_2.EDUModel.CollateralSecurityDocument_FileExtention = model.EDUModel.CollateralSecurityDocument_FileExtention;
                    model_2.EDUModel.ValueOfLand = model.EDUModel.ValueOfLand;
                    model_2.EDUModel.PropertyTitleToTAHDCORegNo = model.EDUModel.PropertyTitleToTAHDCORegNo;
                    model_2.EDUModel.InsuranceWithStudent_Saved_FileName = model.EDUModel.InsuranceWithStudent_Saved_FileName;
                    model_2.EDUModel.InsuranceWithStudent_Original_FileName = model.EDUModel.InsuranceWithStudent_Original_FileName;
                    model_2.EDUModel.InsuranceWithStudent_FileExtention = model.EDUModel.InsuranceWithStudent_FileExtention;
                    model_2.EDUModel.ParentAggrementExecuted_Saved_FileName = model.EDUModel.ParentAggrementExecuted_Saved_FileName;
                    model_2.EDUModel.ParentAggrementExecuted_Original_FileName = model.EDUModel.ParentAggrementExecuted_Original_FileName;
                    model_2.EDUModel.ParentAggrementExecuted_FileExtention = model.EDUModel.ParentAggrementExecuted_FileExtention;

                    model_2.EDUModel.FeesStructure_Saved_FileName = model.EDUModel.FeesStructure_Saved_FileName;
                    model_2.EDUModel.FeesStructure_Original_FileName = model.EDUModel.FeesStructure_Original_FileName;
                    model_2.EDUModel.FeesStructure_FileExtention = model.EDUModel.FeesStructure_FileExtention;

                    model_2.EDUModel.LoanRequired_Saved_FileName = model.EDUModel.LoanRequired_Saved_FileName;
                    model_2.EDUModel.LoanRequired_Original_FileName = model.EDUModel.LoanRequired_Original_FileName;
                    model_2.EDUModel.LoanRequired_FileExtention = model.EDUModel.LoanRequired_FileExtention;

                    model_2.IsApplicantAccess = model.IsApplicantAccess;

                    #endregion SecurityFormValue

                    model = model_2;
                }

                if (model?.MasterDetails == null)
                {
                    return "REDIRECT_TO_HOME";
                }

                bool isNewOrSaved = model.MasterDetails.Id == 0
                    || string.IsNullOrEmpty(model.MasterDetails.StatusCode)
                    || model.MasterDetails.StatusCode == "SAVED";

                if (model.MasterDetails.Id == 0 && model.MasterDetails.ValidationGuid != Guid.Empty)
                {
                    var masterId = _edpBAL.checkApplicationDuplicate(model.MasterDetails.ValidationGuid);
                    if (masterId > 0)
                    {
                        var masterDetails = await _edpBAL.GetMasterDetails(masterId);
                        if (masterDetails != null && masterDetails.Id > 0)
                        {
                            string isApplicant = model.IsApplicantAccess ? "True" : "False";
                            return StringFunctions.EncodeText(masterDetails.SchemeId.ToString() + "~" + (masterDetails.TemporaryNumber ?? "") + "~" + "False" + "~" + isApplicant + "~" + "False");
                        }
                        return "REDIRECT_TO_HOME";
                    }
                }

                int roleId = HttpContext.Session.GetCurrentUser()?.RoleId ?? 0;
                Scheme_MasterDetails res = await _edpBAL.SaveEDPDetails(model, roleId);
                res.Idstring = Utils.StringFunctions.EncodeText(res.Id.ToString());

                var qString = "";

                if (model.IsApplicantAccess)
                {
                    qString = Utils.StringFunctions.EncodeText(res.SchemeId.ToString() + "~" + (res.TemporaryNumber ?? "") + "~" + "False" + "~" + "True" + "~" + "False");
                }
                else
                {
                    qString = Utils.StringFunctions.EncodeText(res.SchemeId.ToString() + "~" + (res.TemporaryNumber ?? "") + "~" + "False" + "~" + "False" + "~" + "False");
                }

                if (isNewOrSaved)
                {
                    _config.SendApplicationMessage(model, res, $"{Request.Scheme}://{Request.Host}", false);
                }

                return qString;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        [HttpPost]
        public IActionResult RedirectToIndex(string data_string)
        {
            try
            {
                Thread.Sleep(3000);

                return RedirectToAction("Index", "EDP", new
                {
                    q = data_string
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        #region Bulk Approval

        [HttpGet()]
        public IActionResult ApproveRejectBulk()
        {
            try
            {
                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                SchemeCountFilterModel model = _userBAL.SetSchemeCountFilterValues(currentUser);

                model.SchemeList?.Where(x => x.Value == "0").ToList().ForEach(x => { x.Text = "Select Scheme"; });
                model.StatusList?.Where(x => x.Value == "0").ToList().ForEach(x => { x.Text = "Select Status"; });

                model.StatusList = model.StatusList?.Where(x => x.Text != "Rejected").ToList();

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet()]
        public PartialViewResult ApprovalApplicationList(int SchemeId, int DistrictId, string Year, int Status, bool IsExpired = false)
        {
            try
            {
                BulkApprovalModel model = new BulkApprovalModel();
                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                model.SchemeList = _schemeBAL.GetSchemeRecordList(SchemeId, currentUser.UserId, DistrictId, Year, Status, currentUser.SchemesIds ?? new List<int>(), "", IsExpired);
                model.SchemeList = model.SchemeList.Where(x => x.CanApprove == true && x.StatusCode != "SAVED").ToList();
                return PartialView("ApprovalApplicationList", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }

        }
        [HttpPost()]
        public async Task<IActionResult> ApproveRejectBulk(BulkApprovalFormModel form_model)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(form_model.selectedIncidentIds))
                {
                    var exist = _edpBAL.checkApprovalDuplicate(form_model.ValidationCheck);
                    if (exist > 0)
                    {
                        return RedirectToAction("ApproveRejectBulk");
                    }

                    List<int> applicationIds = form_model.selectedIncidentIds.Split(',')?.Select(x => Convert.ToInt32(x))?.ToList() ?? new List<int>();
                    foreach (int applicationId in applicationIds)
                    {
                        EDPModel model = new EDPModel();
                        model.MasterDetails = await _edpBAL.GetMasterDetails(applicationId);
                        model.Scheme_ApprovalDetails = new Scheme_ApprovalDetails() { Status = form_model.AStatus };

                        UserPrivillageInfoModel? currentUser = HttpContext.Session.GetCurrentUser();
                        model.Scheme_ApprovalDetails.CreatedBy = currentUser?.UserId ?? 0;
                        model.Scheme_ApprovalDetails.ValidationCheck = form_model.ValidationCheck;
                        model.Scheme_ApprovalDetails.IsBulkApproval = true;

                        int res = await _edpBAL.SaveApproveReject(model, currentUser?.RoleId ?? 0);

                        if (res > 0)
                        {
                            if (model.Scheme_ApprovalDetails.Status == "REJECTED")
                            {
                                TempData["SuccessMsg"] = "Application Rejected Successfully";
                            }
                            else if (model.Scheme_ApprovalDetails.Status == "APPROVED")
                            {
                                TempData["SuccessMsg"] = "Application Approved Successfully";
                            }
                            else if (model.Scheme_ApprovalDetails.Status == "RETURENED")
                            {
                                TempData["SuccessMsg"] = "Application Returned Successfully";
                            }

                            ApplicationMailnfoModel application = _edpBAL.Get_ApplicationMailInfo(model.MasterDetails.Id);
                            EDPModel eDPModel = new EDPModel();
                            eDPModel.Scheme_GeneralDetails = new Scheme_DetailsModel();
                            eDPModel.Scheme_GeneralDetails.DistrictId = application.DistrictId;
                            eDPModel.Scheme_GeneralDetails.EmalId = application.EmalId;

                            Scheme_MasterDetails masterDetails = new Scheme_MasterDetails();
                            masterDetails.SchemeId = application.SchemeId;
                            masterDetails.StatusCode = application.StatusCode;
                            masterDetails.SchemeCode = application.SchemeCode;
                            masterDetails.ApplicationNumber = application.ApplicationNumber;
                            masterDetails.TemporaryNumber = application.TemporaryNumber;
                            masterDetails.Id = application.Id;

                            if (model.Scheme_ApprovalDetails.StatusCodeTo == "SUBSIDYRELEASEDTOLENDINGBANK" && model.Scheme_ApprovalDetails.Status == "APPROVED")
                            {
                                EDPViewModel edpviewmodel = _edpBAL.GetEDPDetailsById(model.MasterDetails.Id);
                                string emailbody = await RazorTemplateEngine.RenderAsync("Views/General/Index.cshtml", edpviewmodel);
                                _backgroundTaskQueue.QueueBackgroundWorkItem(workItem: token =>
                                {
                                    using (var scope = _serviceScopeFactory.CreateScope())
                                    {
                                        try
                                        {
                                            List<DocumentListModel> list = _edpBAL.GetDocumetListbyId(model.MasterDetails.Id);
                                            _ = _config.SendEmailforHQAsync(eDPModel, masterDetails, emailbody, _fTPHelpers, _fTPModel, list);
                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error(ex, ex.Message);
                                        }
                                    }

                                    return Task.CompletedTask;
                                });
                            }
                            _config.SendApplicationMessage(eDPModel, masterDetails, $"{Request.Scheme}://{Request.Host}", true);
                        }
                        else
                        {
                            TempData["ErrorMsg"] = "Somthing Went Wrong, Please try again!";
                        }
                    }
                }

                return RedirectToAction("ApproveRejectBulk");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return RedirectToAction("ApproveRejectBulk");
            }
        }

        #endregion Bulk Approval

        [HttpPost()]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveReject(EDPModel? model)
        {
            try
            {
                if (model == null || model.Scheme_ApprovalDetails == null || model.MasterDetails == null)
                {
                    TempData["ErrorMsg"] = "Invalid approval request.";
                    return RedirectToAction("Applications", "User");
                }

                if (model.Scheme_ApprovalDetails.File != null)
                {
                    _fTPModel.file = model.Scheme_ApprovalDetails.File;
                    _fTPModel.FileName = Convert.ToString(Guid.NewGuid()) + System.IO.Path.GetExtension(model.Scheme_ApprovalDetails.File?.FileName);
                    bool v = _fTPHelpers.UploadFile(_fTPModel);
                    if (v)
                    {
                        model.Scheme_ApprovalDetails.OriginalFileName = model.Scheme_ApprovalDetails.File?.FileName ?? "";
                        model.Scheme_ApprovalDetails.SavedFileName = _fTPModel.FileName;
                        model.Scheme_ApprovalDetails.FileType = Path.GetExtension(model.Scheme_ApprovalDetails.File?.FileName ?? "");
                    }
                }
                if (model.Scheme_ApprovalDetails.ApprovalDocuments != null)
                {
                    foreach (Scheme_ApprovalDocument doc in model.Scheme_ApprovalDetails.ApprovalDocuments)
                    {
                        if (doc.File == null) { continue; }

                        _fTPModel.file = doc.File;
                        _fTPModel.FileName = Convert.ToString(Guid.NewGuid()) + System.IO.Path.GetExtension(doc.File?.FileName);
                        bool v_doc = _fTPHelpers.UploadFile(_fTPModel);
                        if (v_doc)
                        {
                            doc.OriginalFileName = doc.File?.FileName ?? "";
                            doc.SavedFileName = _fTPModel.FileName;
                            doc.FileType = Path.GetExtension(doc.File?.FileName ?? "");
                        }
                    }
                }

                UserPrivillageInfoModel? currentUser = HttpContext.Session.GetCurrentUser();
                model.Scheme_ApprovalDetails.CreatedBy = currentUser?.UserId ?? 0;
                model.Scheme_ApprovalDetails.IsBulkApproval = false;

                int res = await _edpBAL.SaveApproveReject(model, currentUser?.RoleId ?? 0);
                if (res > 0)
                {
                    if (model.Scheme_ApprovalDetails.Status == "REJECTED")
                    {
                        TempData["SuccessMsg"] = "Application Rejected Successfully";
                    }
                    else if (model.Scheme_ApprovalDetails.Status == "APPROVED")
                    {
                        TempData["SuccessMsg"] = "Application Approved Successfully";
                    }

                    ApplicationMailnfoModel application = _edpBAL.Get_ApplicationMailInfo(model.MasterDetails.Id);
                    EDPModel eDPModel = new EDPModel();
                    eDPModel.Scheme_GeneralDetails = new Scheme_DetailsModel();
                    eDPModel.Scheme_GeneralDetails.DistrictId = application.DistrictId;
                    eDPModel.Scheme_GeneralDetails.EmalId = application.EmalId;

                    Scheme_MasterDetails masterDetails = new Scheme_MasterDetails();
                    masterDetails.SchemeId = application.SchemeId;
                    masterDetails.StatusCode = application.StatusCode;
                    masterDetails.SchemeCode = application.SchemeCode;
                    masterDetails.ApplicationNumber = application.ApplicationNumber;
                    masterDetails.TemporaryNumber = application.TemporaryNumber;
                    masterDetails.Id = application.Id;

                    if (model.Scheme_ApprovalDetails.StatusCodeTo == "SUBSIDYRELEASEDTOLENDINGBANK" && model.Scheme_ApprovalDetails.Status == "APPROVED")
                    {

                        EDPViewModel edpviewmodel = _edpBAL.GetEDPDetailsById(model.MasterDetails.Id);
                        string emailbody = await RazorTemplateEngine.RenderAsync("Views/General/Index.cshtml", edpviewmodel);
                        _backgroundTaskQueue.QueueBackgroundWorkItem(workItem: token =>
                        {
                            using (var scope = _serviceScopeFactory.CreateScope())
                            {
                                try
                                {
                                    List<DocumentListModel> list = _edpBAL.GetDocumetListbyId(model.MasterDetails.Id);
                                    _ = _config.SendEmailforHQAsync(eDPModel, masterDetails, emailbody, _fTPHelpers, _fTPModel, list);
                                }
                                catch (Exception ex)
                                {
                                    Log.Error(ex, ex.Message);
                                }
                            }

                            return Task.CompletedTask;
                        });
                    }
                    _config.SendApplicationMessage(eDPModel, masterDetails, $"{Request.Scheme}://{Request.Host}", true);
                }
                else
                {
                    TempData["ErrorMsg"] = "Somthing Went Wrong, Please try again!";
                }
                return RedirectToAction("Applications", "User");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult GeneralDetails()
        {
            try
            {
                Scheme_DetailsModel model = new Scheme_DetailsModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult ApprovalDetails()
        {
            try
            {
                Scheme_DetailsModel model = new Scheme_DetailsModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult EDPSchemeDetails()
        {
            try
            {
                Scheme_TradeDetails model = new Scheme_TradeDetails();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult LPSchemeDetails()
        {
            try
            {
                LPModel model = new LPModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }




        public IActionResult FTPSSchemeDetails()
        {
            try
            {
                LPModel model = new LPModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult SGHSchemeDetails()
        {
            try
            {
                LPModel model = new LPModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult EDUSchemeDetails()
        {
            try
            {
                EDUModel model = new EDUModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult SGHSchemeMemberDetails()
        {
            try
            {
                LPModel model = new LPModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult SGHSchemeMemberList()
        {
            try
            {
                LPModel model = new LPModel();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult CostDetails()
        {
            try
            {
                Scheme_EDP_CostDetails model = new Scheme_EDP_CostDetails();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult DocumentDetails()
        {
            try
            {
                Scheme_DocumentDetails model = new Scheme_DocumentDetails();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        public async Task<EDUFileUploadModel> UploadEDUSchemeFiles(
            EDUFileUploadModel model,
            [FromServices] IDocumentIntelligenceService documentIntelligenceService,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (model.File != null)
                {
                    if (string.IsNullOrWhiteSpace(model.UploadType))
                    {
                        var validation = await documentIntelligenceService.ValidateDocumentAsync(
                            model.File,
                            model.InputFieldName,
                            cancellationToken);

                        if (ApplyValidationOutcome(model, validation))
                        {
                            return model;
                        }
                    }

                    if (!string.IsNullOrEmpty(model.Saved_FileName))
                    {
                        DeleteFile(model.Saved_FileName);
                    }

                    _fTPModel.file = model.File;
                    _fTPModel.FileName = Convert.ToString(Guid.NewGuid()) + System.IO.Path.GetExtension(model.File?.FileName);
                    bool v = _fTPHelpers.UploadFile(_fTPModel);
                    if (v)
                    {
                        model.Original_FileName = model.File?.FileName ?? "";
                        model.Saved_FileName = _fTPModel.FileName;
                        model.FileExtention = Path.GetExtension(model.File?.FileName ?? "");

                        model = _edpBAL.SaveEDUUpload(model);

                        var qString = StringFunctions.EncodeText(model.Saved_FileName + "~" + model.FileExtention + "~" + model.Original_FileName);
                        model.DownloadLink = "/EDP/DownloadFile?q=" + qString;
                        model.Message = "success";
                    }
                    else
                    {
                        model.Message = "File upload failed. Please try again.";
                    }

                    model.File = null;
                }

                return model;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        private static bool ApplyValidationOutcome(EDUFileUploadModel model, DocumentValidationOutcome validation)
        {
            model.ValidationAttempted = validation.Attempted;
            model.ValidationId = validation.ValidationId;
            model.ValidationProfileId = validation.ProfileId;
            model.ValidationStatus = validation.Status;
            model.IsDocumentValid = validation.IsValid;
            model.ValidationDocumentType = validation.DocumentType;
            model.ValidationMessage = validation.Message;
            model.ValidationChecks = validation.Checks;

            if (!validation.ShouldBlockUpload)
            {
                return false;
            }

            model.Saved_FileName = string.Empty;
            model.Original_FileName = string.Empty;
            model.FileExtention = string.Empty;
            model.DownloadLink = string.Empty;
            model.File = null;
            model.Message = string.IsNullOrWhiteSpace(validation.Message)
                ? "Uploaded document does not match the expected document type for this field."
                : validation.Message;
            return true;
        }

        #region TNeGA Log Store

        [HttpPost]
        [Route("EDP/SaveTnegaRequestLog")]
        [Produces("application/json")]

        public IActionResult SaveTnegaRequestLog([FromBody] Dictionary<string, string> dict)
        {
            try
            {
                if (dict == null || dict.Count == 0)
                    return new JsonResult(new { status = "error", message = "Empty or invalid request payload." });

                var model = new esevairefModel
                {
                    REQID = dict.GetValueOrDefault("RequestID", ""),
                    UserId = dict.GetValueOrDefault("UserId", ""),
                    OprCode = dict.GetValueOrDefault("OprCode", ""),
                    UniqueId = dict.GetValueOrDefault("UniqueID", ""),
                    Service = dict.GetValueOrDefault("Service", ""),
                    ServiceCode = dict.GetValueOrDefault("ServiceCode", ""),
                    ApplicationReferenceNo = dict.GetValueOrDefault("ApplicationReferenceNo", ""),
                    CustomerName = dict.GetValueOrDefault("CustomerName", ""),
                    CustomerContactNo = dict.GetValueOrDefault("CustomerContactNo", ""),
                    CentreType = dict.GetValueOrDefault("CenterType", ""),
                    Checksum = dict.GetValueOrDefault("Checksum", "")
                };

                var result = _edpBAL.SaveTnegaRequestLog(model);

                if (result > 0)
                    return new JsonResult(new { status = "success", message = "Request log saved successfully." });

                return new JsonResult(new { status = "error", message = "Failed to save request log." });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = "error", message = $"Exception: {ex.Message}" });
            }
        }





        #endregion
        private Scheme_DocumentDetails uploadfiles(Scheme_DocumentDetails model)
        {
            try
            {
                if (model.File != null)
                {
                    if (!string.IsNullOrEmpty(model.SavedFileName))
                    {
                        DeleteFile(model.SavedFileName);
                    }

                    _fTPModel.file = model.File;
                    _fTPModel.FileName = Convert.ToString(Guid.NewGuid()) + System.IO.Path.GetExtension(model.File?.FileName);
                    bool v = _fTPHelpers.UploadFile(_fTPModel);
                    if (v)
                    {
                        model.OriginalFileName = model.File?.FileName ?? "";
                        model.SavedFileName = _fTPModel.FileName;
                        model.FileType = Path.GetExtension(model.File?.FileName ?? "");
                    }
                }

                return model;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        public Scheme_DocumentDetails SaveFile(Scheme_DocumentDetails model)
        {
            try
            {
                uploadfiles(model);

                int Id = _edpBAL.SaveDocumentDetails(model);

                model.Id = Id;
                model.File = null;

                var qString = StringFunctions.EncodeText(model.SavedFileName + "~" + model.FileType + "~" + model.OriginalFileName);
                model.DocumentNameFileType_EncString = "/EDP/DownloadFile?q=" + qString;

                return model;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }

        }
        public IFormFile GetFile(string e, string n, string o)
        {
            try
            {
                if (!string.IsNullOrEmpty(e) && !string.IsNullOrEmpty(n))
                {
                    string FileName = Utils.StringFunctions.DecodeText(e);
                    string Extention = Utils.StringFunctions.DecodeText(n);
                    string OrifinalFileName = Utils.StringFunctions.DecodeText(o);

                    _fTPModel.FileName = FileName;
                    string fileContent = _fTPHelpers.DownloadFile(_fTPModel);

                    byte[] bytes = Convert.FromBase64String(fileContent);
                    MemoryStream memory = new MemoryStream(bytes);

                    IFormFile file = new FormFile(memory, 0, bytes.Length, _fTPModel.FileName, _fTPModel.FileName);

                    return file;
                }

                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult DownloadFile(string q)
        {
            try
            {
                if (!string.IsNullOrEmpty(q))
                {
                    var fg = StringFunctions.DecodeText(q);
                    List<string> qStrings = StringFunctions.DecodeText(q).Split('~').ToList();

                    string FileName = qStrings[0];
                    string Extention = qStrings[1];
                    string OrifinalFileName = qStrings[2] == "" ? "File" + DateTime.Now.ToString() : qStrings[2];

                    _fTPModel.FileName = FileName;
                    string fileContent = _fTPHelpers.DownloadFile(_fTPModel);

                    byte[] bytes = Convert.FromBase64String(fileContent);
                    MemoryStream memory = new MemoryStream(bytes);

                    memory.Position = 0;
                    string MimeType = StringFunctions.GetMimeType(Extention);

                    return File(memory, MimeType, OrifinalFileName + Extention);
                }

                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult ViewFile(string q)
        {
            if (!string.IsNullOrEmpty(q))
            {
                List<string> qStrings = StringFunctions.DecodeText(q).Split('~').ToList();

                string FileName = qStrings[0];
                string Extention = qStrings[1];

                _fTPModel.FileName = FileName;
                string fileContent = _fTPHelpers.DownloadFile(_fTPModel);

                byte[] bytes = Convert.FromBase64String(fileContent);
                MemoryStream memory = new MemoryStream(bytes);

                memory.Position = 0;
                string MimeType = StringFunctions.GetMimeType(Extention);

                return File(memory, MimeType); // No filename
            }

            return null;
        }
        public bool DeleteFile(string e)
        {
            try
            {
                if (!string.IsNullOrEmpty(e))
                {
                    _fTPModel.FileName = e;

                    return _fTPHelpers.DeleteFile(_fTPModel);
                }

                return false;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public string GetFileString(string fileName)
        {
            try
            {
                if (!string.IsNullOrEmpty(fileName))
                {
                    _fTPModel.FileName = fileName;
                    string fileContent = _fTPHelpers.DownloadFile(_fTPModel);

                    return fileContent;
                }

                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public SchemeImageUploadModel SaveProfileImage(SchemeImageUploadModel model)
        {
            try
            {
                if (!string.IsNullOrEmpty(model.ApplicantImageExist))
                {
                    DeleteFile(model.ApplicantImageExist);
                }
                _fTPModel.file = model.ImageFile;
                _fTPModel.FileName = Convert.ToString(Guid.NewGuid()) + System.IO.Path.GetExtension(model.ImageFile?.FileName);
                bool v = _fTPHelpers.UploadFile(_fTPModel);
                if (v)
                {
                    model.SavedName = _fTPModel.FileName;
                    model.FileType = Path.GetExtension(model.ImageFile?.FileName ?? "");
                }

                _edpBAL.SaveApplicantImage(model);

                model.ImageFile = null;

                return model;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        public int CheckApplicationExist(int schemeId, int userId, int applicationId, string mobileNumber, string aadharNumber, string familyCardNumber)
        {
            try
            {
                return _edpBAL.CheckApplicationExist(schemeId, userId, applicationId, mobileNumber, aadharNumber, familyCardNumber);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }



        #region SGH Member
        [HttpGet]
        public PartialViewResult Load_SGH_Member_Form(int pId, int pMasterId, int IsView)
        {
            try
            {
                SGHMemberDetailsModel model = _edpBAL.Get_SGH_Member_ById(pId, pMasterId);

                model.SGHDetailsList.ForEach(x =>
                {
                    var qString = StringFunctions.EncodeText(x.SavedFileName + "~" + x.FileType + "~" + x.OriginalFileName);
                    x.DocumentNameFileType_EncString = "/EDP/DownloadFile?q=" + qString;
                    x.MasterId = model.MasterId;
                });

                model.MasterId = pMasterId;
                if (IsView == 1)
                {
                    model.IsView = true;
                }
                return PartialView("SGHSchemeMemberDetails", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult Save_SGH_Member(SGHMemberDetailsModel model)
        {
            try
            {
                return Json(_edpBAL.Save_SGH_Member(model));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public bool Delete_SGH_Member(int Id)
        {
            try
            {
                return _edpBAL.Delete_SGH_Member(Id);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public PartialViewResult GetById_SGH_Member(int MasterId)
        {
            try
            {
                EDPModel model = new EDPModel();
                model.SHGModel = new SHGModel();
                model.MasterDetails = new Scheme_MasterDetails();

                model.SHGModel.SGHMemberDetailsList = _edpBAL.Get_SGH_Member(0, MasterId);

                return PartialView("MemberList", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public PartialViewResult GetList_SGH_Member(int SGHId)
        {
            try
            {
                EDPModel model = new EDPModel();
                model.SHGModel = new SHGModel();
                model.SHGModel.SGHMemberDetailsList = _edpBAL.Get_SGH_Member(0, SGHId);

                return PartialView("SGHSchemeMemberList", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        #endregion SGH Member

        public decimal Scheme_GetLoanMaxApprovalPercentage(string SchemeCode, decimal loanAmount)
        {
            try
            {
                return _edpBAL.Scheme_GetLoanMaxApprovalPercentage(SchemeCode, loanAmount);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public SchemeSubsidyConfigurationModel Scheme_GetSubsidyAmountByCommunity(int Id, int SchemeId)
        {
            try
            {
                return _edpBAL.Scheme_GetSubsidyAmountByCommunity(Id, SchemeId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }




        [HttpGet]
        public PartialViewResult Edit_Utilisation_Certificate(int Id = 0, int SchemeId = 0, int ApplicationId = 0)
        {
            try
            {
                SchemeUtilisationCertificateModel model = new SchemeUtilisationCertificateModel();
                if (Id > 0)
                {
                    model = _edpBAL.Get_Utilisation_Certificate(Id: Id)[0];
                }
                else
                {
                    model.Id = 0;
                    model.SchemeId = SchemeId;
                    model.ApplicationId = ApplicationId;
                }
                return PartialView("Utilisation_Certificat_CreateEdit", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public int Save_Utilisation_Certificate(SchemeUtilisationCertificateModel model)
        {
            try
            {
                return _edpBAL.SaveScheme_Utilisation_Certificate(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public PartialViewResult Utilisation_Certificate(int ApplicationId, int CanEdit)
        {
            try
            {
                List<SchemeUtilisationCertificateModel> list = _edpBAL.Get_Utilisation_Certificate(ApplicationId: ApplicationId);

                EDPModel model = new EDPModel();
                model.UtilisationCertificate = list;
                model.CanEdit_UtilisationCertificate = CanEdit == 1;

                return PartialView("Utilisation_Certificate_list", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public int Delete_Utilisation_Certificate(int Id)
        {
            try
            {
                int res = _edpBAL.Delete_Utilisation_Certificate(Id);

                return res;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }



        [HttpGet]
        public PartialViewResult Edit_Scheme_Form_3(int Id = 0, int SchemeId = 0, int ApplicationId = 0)
        {
            try
            {
                SchemeForm3Model model = new SchemeForm3Model();
                if (Id > 0)
                {
                    model = _edpBAL.Get_Scheme_Form_3(Id: Id)[0];
                }
                else
                {
                    model.Id = 0;
                    model.SchemeId = SchemeId;
                    model.ApplicationId = ApplicationId;
                }

                return PartialView("Scheme_Form_3_CreateEdit", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public int Save_Scheme_Form_3(SchemeForm3Model model)
        {
            try
            {
                return _edpBAL.SaveScheme_Scheme_Form_3(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public PartialViewResult Scheme_Form_3(int ApplicationId, int CanEdit)
        {
            try
            {
                List<SchemeForm3Model> list = _edpBAL.Get_Scheme_Form_3(ApplicationId: ApplicationId);

                EDPModel model = new EDPModel();
                model.Form3 = list;
                model.CanEdit_Form3 = CanEdit == 1;

                return PartialView("Scheme_Form_3_list", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        [HttpGet]
        public int Delete_Form_3(int Id)
        {
            try
            {
                int res = _edpBAL.Delete_Form3(Id);

                return res;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        [HttpGet]
        public FtpsConfigurationModel GetSubsidyAmountAndBeneficiaryContribution(string hp_value)
        {
            return _edpBAL.GetSubsidyAmountAndBeneficiaryContribution(Convert.ToInt32(hp_value));
        }
        [HttpGet]
        public List<SelectListItem> GetLocalBodyList(int districtId)
        {
            List<GeneralConfigurationModel> list = _settingsBAL.GetGeneralConfig();
            var ruralDistricts = list?.FirstOrDefault(x => x.ConfigKey == GeneralConfigConstants.RuralDistrictKey)?.ConfigValue;
            var urbanDistricts = list?.FirstOrDefault(x => x.ConfigKey == GeneralConfigConstants.UrbanDistrictKey)?.ConfigValue;

            List<SelectListItem> localBodies = new List<SelectListItem>()
            {
                new SelectListItem { Text = "Select", Value = "" }
            };
            if (!string.IsNullOrEmpty(ruralDistricts) && ruralDistricts.Split(",").ToList().Contains(districtId.ToString()))
            {
                localBodies.Add(new SelectListItem { Text = "Rural", Value = "RURAL" });
            }
            if (!string.IsNullOrEmpty(urbanDistricts) && urbanDistricts.Split(",").ToList().Contains(districtId.ToString()))
            {
                localBodies.Add(new SelectListItem { Text = "Urban", Value = "URBAN" });
            }

            //if (localBodies.Count == 2)
            //{
            //    localBodies = localBodies.Where(y => y.Value != "").ToList();
            //    localBodies.ForEach(x =>
            //    {
            //        x.Selected = true;
            //    });
            //}

            return localBodies;
        }

        [HttpGet]
        public DistrictInfoModel GetDistrictInfo(int districtId)
        {
            DistrictInfoModel districtInfo = _settingsBAL.GetDistrictInfo(districtId);
            return districtInfo;
        }

        [HttpGet]
        public IActionResult ApplicationsToUpdateGender()
        {
            try
            {
                GenderUpdateModel model = new GenderUpdateModel();
                model.Applications = _edpBAL.GetApplicationToUpdateGender();
                model.GenderSelectList = new List<SelectListItem>() { new SelectListItem() { Text = "Select", Value = "0" } };
                model.GenderSelectList.AddRange(_settingsBAL.GetParentGeneralConfigurationListByCode("GENDER"));
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        [HttpGet]
        public int ApplicationSaveGender(int GenderId, int GeneralTableId)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                return _edpBAL.UpdateApplicantGender(GenderId, GeneralTableId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }




    }
}
