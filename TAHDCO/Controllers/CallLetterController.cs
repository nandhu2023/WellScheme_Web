using BAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Serilog;
using System.Data;
using System.Text;
using TAHDCO.SessionExtensions;
using Utils;
using Utils.UtilModels;

namespace TAHDCO.Controllers
{
    [Authorize(Roles = "USER")]
    public class CallLetterController : BaseController
    {
        private readonly string _ConnectionString;
        private readonly SMSConfiguration _smsConfig = new SMSConfiguration();
        public CallLetterController(IConfiguration config)
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
            config.GetSection("SMS").Bind(_smsConfig);
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                List<CallLetterModel> list = new List<CallLetterModel>();

                list.ForEach(x =>
                {
                    x.IsMessageSentForAll = !(x.Applications?.Where(a => a.IsSent == false).ToList().Count > 0);
                });

                if (list == null)
                {
                    list = new();
                }

                return View(list?.OrderByDescending(x => x.Id).ToList());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult LoadCallLetter()
        {
            try
            {
                return PartialView("CallletterList");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult LoadCallLetterList(CallletterDataTableAjaxPostModel sd)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _callletterBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);

                sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<CallLetterModel> list = _callletterBAL.GetCallLetters(sd);

                string new_dn = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

                if (list?.Records != null)
                {
                    int offset = sd.start;
                    foreach (var item in list.Records)
                    {


                        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                        var istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);

                        if (item.MeetingStatus == "CANCELED")
                        {
                            item.MeetingStatus = "CANCELED";
                        }
                        else if (istTime >= item.MeetingTimeTo)
                        {
                            item.MeetingStatus = "EXPIRED";
                        }
                        else if (istTime < item.MeetingTimeFrom)
                        {
                            item.MeetingStatus = "ACTIVE";
                        }
                        else
                        {
                            item.MeetingStatus = "ACTIVE";
                        }

                        var idString = Utils.StringFunctions.EncodeText(item.Id.ToString());

                        string actionButtons = "";
                        StringBuilder sb = new StringBuilder();

                        string view_href = Url.ActionLink("Create", "CallLetter", new { q = idString }) ?? "";
                        string printhref = Url.ActionLink("PrintCallLetterApplicationList", "CallLetter", new { CallLetterId = idString }) ?? "";
                        sb.Append("<div style='width:180px;'>");
                        sb.Append("<a  href='" + view_href + "' title='Edit'><span class='fa fa-pencil' style='color:blue;font-size:25px;cursor: pointer;'></span></a>");

                        if ((istTime < item.MeetingTimeFrom) && item.MeetingStatus == "ACTIVE")
                        {
                            sb.Append("<a onclick=\"CallLetterSendMessage(@item.Id,'SCHEDULED')\" href='#'><span class='fa fa-paper-plane' style='color:#23a123;font-size:25px;cursor: pointer;' title='Send interview Schedule'></span></a>");
                            sb.Append("<a onclick=\"CallLetterSendMessage(@item.Id,'RESCHEDULED')\" href='#'><span class='fa fa-history' style='color:#06568e;font-size:25px;cursor: pointer;' title='Send interview Re-Schedule'></span></a>");
                            sb.Append("<a onclick=\"CancelCallLetter(@item.Id)\" href='#'><b><span class='fa fa-times' style='color:brown; font-size:25px;cursor: pointer;' title='Cancel Meeting'></span></b></a>");
                        }

                        sb.Append("<a onclick=\"ConfirmDeleteTimeSheet('@idString')\" href='#'><span class='fa fa-trash' style='color:#ca0606;font-size:25px;cursor: pointer;' title='Delete'></span></a>");
                        sb.Append("<a  href='" + view_href + "' style='font-size:25px;cursor: pointer;' target='_blank'><span class='fa fa-print' title='Print'></span></a>");


                        sb.Replace("@idString", idString);
                        sb.Replace("@item.Id", item.Id.ToString());

                        item.ActionString = sb.ToString();
                        item.ActionString = item.ActionString.Replace(new_dn, "");

                        item.MeetingDateString = item.MeetingDate.ToString("dd/MM/yyyy") ?? "";
                        item.MeetingTimeFromString = item.MeetingTimeFrom.ToString("hh:mm:ss") ?? "";
                        item.MeetingTimeToString = item.MeetingTimeTo.ToString("hh:mm:ss") ?? "";

                        offset++;
                        item.SerialNo = offset;
                    }
                }

                return Json(new
                {
                    // this is what datatables wants sending back
                    draw = sd.draw,
                    recordsTotal = list.TotalRecords,
                    recordsFiltered = list.TotalRecords,
                    data = list.Records ?? new List<CallLetterModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult Create(string q)
        {
            try
            {
                int CallLetterId = 0;
                if (!string.IsNullOrEmpty(q))
                {
                    CallLetterId = Convert.ToInt32(Utils.StringFunctions.DecodeText(q).ToString());
                }

                UserPrivillageInfoModel CurrentUser = HttpContext.Session.GetCurrentUser();

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                CallLetterModel model = _settingsBAL.GetCallLetter(CurrentUser.UserId, CallLetterId, IsForForm: true);

                if (model.ApplicationList == null)
                {
                    model.ApplicationList = new List<SelectListItem>();
                }
                if (model.DistrictList == null)
                {
                    model.DistrictList = new List<SelectListItem>();
                }
                if (model.SchemeList == null)
                {
                    model.SchemeList = new List<SelectListItem>();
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
        public IActionResult Create(CallLetterModel model)
        {
            try
            {
                if (model == null || model.DistrictId <= 0 || model.SchemeId <= 0
                    || string.IsNullOrWhiteSpace(model.MeetingDateString)
                    || string.IsNullOrWhiteSpace(model.MeetingTimeFromString)
                    || string.IsNullOrWhiteSpace(model.MeetingTimeToString)
                    || string.IsNullOrWhiteSpace(model.Comments))
                {
                    return Json(-2);
                }

                if (model.ApplicationIds == null || model.ApplicationIds.Count == 0)
                {
                    return Json(-1);
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                int CallLetterId = _settingsBAL.SaveCallLetter(model);
                return Json(CallLetterId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult Delete(string q)
        {
            try
            {
                int CallLetterId = 0;
                if (!string.IsNullOrEmpty(q))
                {
                    CallLetterId = Convert.ToInt32(Utils.StringFunctions.DecodeText(q).ToString());
                }
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                int res = _settingsBAL.DeleteCallLetter(CallLetterId);

                return Json(res);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public List<SelectListItem> GetApplicationListForm(int DistrictId, int SchemeId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                List<SelectListItem> list = _settingsBAL.GetCallLetter_Applications_Form(DistrictId, SchemeId).Select(x => new SelectListItem()
                {
                    Text = x.ApplicationNumber,
                    Value = x.ApplicationId.ToString(),

                }).ToList();

                return list;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public PartialViewResult GetApplicationList(int CallLetterId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                List<CallLetterApplicationModel> list = _settingsBAL.GetCallLetter_Applications(CallLetterId: CallLetterId);

                return PartialView("ApplicationList", list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult CallLetter_SendMessage(int CallLetterId, string Status)
        {
            try
            {
                var baseUri = $"{Request.Scheme}://{Request.Host}";

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");

                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                CallLetterModel callLetter = _settingsBAL.GetCallLetter(CurrentUserId, Id: CallLetterId);
                if (callLetter.Applications?.Count > 0)
                {
                    foreach (CallLetterApplicationModel application in callLetter.Applications)
                    {
                        var statuses = _settingsBAL.GetCallLetter_Statuses(application.DistrictId, application.SchemeId);
                        if (statuses != null && !statuses.Contains(application.StatusCode))
                        {
                            continue;
                        }
                        StatusModel status_model = _userBAL.GetStatusByCode(application.StatusCode);
                        string status = status_model.StatusName;

                        UserModel _manager = _userBAL.GetDistrictManager(application.DistrictId, "DM");

                        if (!string.IsNullOrEmpty(application.EmalId))
                        {
                            //string qString = Utils.StringFunctions.EncodeText(application.SchemeId.ToString() + "~" + application.ApplicationNumber + "~" + "False" + "~" + "False" + "~" + "False");

                            CommonBAL _commonBAL = new CommonBAL();
                            EmailTemplateModel template = _commonBAL.GetEmailTemplate(Status);
                            if (template.Body == "")
                            {
                                template = _commonBAL.GetEmailTemplate("APPLICANT_DEFAULTMAILTEMPLATE");
                            }

                            EmailModel email = new EmailModel();
                            email.To = new List<string> { application.EmalId };
                            email.Subject = template.Subject;
                            email.Body = template.Body;
                            email.CC = new List<string> { _manager.Email };

                            email.SubjectPlaceHolders = new Dictionary<string, string>() { };
                            email.SubjectPlaceHolders.Add("{APPLICATION_ID}", application.ApplicationNumber);

                            email.BodyPlaceHolders = new Dictionary<string, string>() { };

                            email.BodyPlaceHolders.Add("{APPLICATION_ID}", application.ApplicationNumber);
                            email.BodyPlaceHolders.Add("{RECIPIENTFIRSTNAME}", application.FirstName);
                            email.BodyPlaceHolders.Add("{RECIPIENTLASTNAME}", application.LastName);
                            email.BodyPlaceHolders.Add("{STATUS}", "Call letter sent");
                            email.BodyPlaceHolders.Add("{APPLICATION_URL}", baseUri + "/Login/ApplicantLogin");
                            email.BodyPlaceHolders.Add("{MANAGER_NAME}", _manager.FirstName + " " + _manager.LastName);
                            email.BodyPlaceHolders.Add("{MANAGER_EMAIL}", _manager.Email);
                            email.BodyPlaceHolders.Add("{MANAGER_CONTACT}", _manager.PhoneNumber);

                            email.BodyPlaceHolders.Add("{FROM}", application.MeetingTimeFrom.ToString("hh:mm tt"));
                            email.BodyPlaceHolders.Add("{TO}", application.MeetingTimeTo.ToString("hh:mm tt"));
                            email.BodyPlaceHolders.Add("{DATE}", application.MeetingDate.ToString("dd/MM/yyyy"));
                            email.BodyPlaceHolders.Add("{COMMENT}", application.Comments);

                            Mail.SendMailAsync(email);

                        }
                        if (!string.IsNullOrEmpty(application.Mobile))
                        {
                            string Message = _smsConfig.Templates?.Find(x => x.Code == "CALLLETTER")?.Template ?? "";
                            if (!string.IsNullOrEmpty(Message))
                            {
                                Message = Message.Replace("{#app_no#}", application.ApplicationNumber);
                                Message = Message.Replace("{#status#}", status_model.StatusName);
                                Message = Message.Replace("{#common_text#}", "Attend Meeting required");
                            }

                            bool sms_action_status = SMSFunctions.SentSMS(_smsConfig, new List<string>() { application.Mobile }, Message);

                            _userBAL.Mail_SMS_Log_Save(new log_Mail_SMS()
                            {
                                LogType = "SMS",
                                UserRole = "DM",
                                Email = application.EmalId,
                                MobileNumber = application.Mobile,
                                MsgSubject = Message,
                                MsgBody = Message,
                                ApplicationId = application.ApplicationId,
                                ApplicationFromStatus = "CALLLETTER",
                                ApplicationToStatus = "CALLLETTER",
                                ActionById = _manager.Id.ToString(),
                                LoggedDate = DateTime.Now,
                                Status = sms_action_status ? "SUCCESS" : "FAILED"
                            });
                        }

                        if (!string.IsNullOrEmpty(application.EmalId) || !string.IsNullOrEmpty(application.Mobile))
                        {
                            _settingsBAL.Application_SendMessage(application);
                        }

                    }
                }

                return Json(CallLetterId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult Application_SendMessage(int ApplicationId, string Status)
        {
            try
            {
                var baseUri = $"{Request.Scheme}://{Request.Host}";

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                CallLetterApplicationModel application = _settingsBAL.GetCallLetter_Applications(ApplicationId)[0];
                if (application != null)
                {
                    var statuses = _settingsBAL.GetCallLetter_Statuses(application.DistrictId, application.SchemeId);
                    if (statuses != null && !statuses.Contains(application.StatusCode))
                    {
                        return Json(-1);
                    }

                    StatusModel status_model = _userBAL.GetStatusByCode(application.StatusCode);
                    string status = status_model.StatusName;

                    UserModel _manager = _userBAL.GetDistrictManager(application.DistrictId, "DM");

                    if (!string.IsNullOrEmpty(application.EmalId))
                    {
                        CommonBAL _commonBAL = new CommonBAL();
                        EmailTemplateModel template = _commonBAL.GetEmailTemplate(Status);
                        if (template.Body == "")
                        {
                            template = _commonBAL.GetEmailTemplate("APPLICANT_DEFAULTMAILTEMPLATE");
                        }

                        EmailModel email = new EmailModel();
                        email.To = new List<string> { application.EmalId };
                        email.Subject = template.Subject;
                        email.Body = template.Body;
                        email.CC = new List<string> { _manager.Email };

                        email.SubjectPlaceHolders = new Dictionary<string, string>() { };
                        email.SubjectPlaceHolders.Add("{APPLICATION_ID}", application.ApplicationNumber);

                        email.BodyPlaceHolders = new Dictionary<string, string>() { };

                        email.BodyPlaceHolders.Add("{APPLICATION_ID}", application.ApplicationNumber);
                        email.BodyPlaceHolders.Add("{RECIPIENTFIRSTNAME}", application.FirstName);
                        email.BodyPlaceHolders.Add("{RECIPIENTLASTNAME}", application.LastName);
                        email.BodyPlaceHolders.Add("{STATUS}", "Call letter sent");
                        email.BodyPlaceHolders.Add("{APPLICATION_URL}", baseUri + "/Login/ApplicantLogin");
                        email.BodyPlaceHolders.Add("{MANAGER_NAME}", _manager.FirstName + " " + _manager.LastName);
                        email.BodyPlaceHolders.Add("{MANAGER_EMAIL}", _manager.Email);
                        email.BodyPlaceHolders.Add("{MANAGER_CONTACT}", _manager.PhoneNumber);

                        email.BodyPlaceHolders.Add("{FROM}", application.MeetingTimeFrom.ToString("hh:mm tt"));
                        email.BodyPlaceHolders.Add("{TO}", application.MeetingTimeTo.ToString("hh:mm tt"));
                        email.BodyPlaceHolders.Add("{DATE}", application.MeetingDate.ToString("dd/MM/yyyy"));
                        email.BodyPlaceHolders.Add("{COMMENT}", application.Comments);

                        Mail.SendMailAsync(email);
                    }
                    if (!string.IsNullOrEmpty(application.Mobile))
                    {
                        string Message = _smsConfig.Templates?.Find(x => x.Code == "CALLLETTER")?.Template ?? "";
                        if (!string.IsNullOrEmpty(Message))
                        {
                            Message = Message.Replace("{#app_no#}", application.ApplicationNumber);
                            Message = Message.Replace("{#status#}", status_model.StatusName);
                            Message = Message.Replace("{#common_text#}", "Attend Meeting required");
                        }

                        bool sms_action_status = SMSFunctions.SentSMS(_smsConfig, new List<string>() { application.Mobile }, Message);

                        _userBAL.Mail_SMS_Log_Save(new log_Mail_SMS()
                        {
                            LogType = "SMS",
                            UserRole = "DM",
                            Email = application.EmalId,
                            MobileNumber = application.Mobile,
                            MsgSubject = Message,
                            MsgBody = Message,
                            ApplicationId = ApplicationId,
                            ApplicationFromStatus = "CALLLETTER",
                            ApplicationToStatus = "CALLLETTER",
                            ActionById = _manager.Id.ToString(),
                            LoggedDate = DateTime.Now,
                            Status = sms_action_status ? "SUCCESS" : "FAILED"
                        });
                    }
                    if (!string.IsNullOrEmpty(application.EmalId) || !string.IsNullOrEmpty(application.Mobile))
                    {
                        _settingsBAL.Application_SendMessage(application);
                    }

                    return Json(application.CallLetterId);
                }
                return Json(0);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult CallLetter_Cancel(int CallLetterId)
        {
            try
            {
                var baseUri = $"{Request.Scheme}://{Request.Host}";

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                int res = _settingsBAL.Cancel_CallLetter(CallLetterId);
                if (res == 1)
                {
                    CallLetterModel callLetter = _settingsBAL.GetCallLetter(CurrentUserId, Id: CallLetterId);
                    if (callLetter.Applications?.Count > 0)
                    {
                        foreach (CallLetterApplicationModel application in callLetter.Applications)
                        {
                            StatusModel status_model = _userBAL.GetStatusByCode(application.StatusCode);
                            string status = status_model.StatusName;

                            UserModel _manager = _userBAL.GetDistrictManager(application.DistrictId, "DM");

                            if (!string.IsNullOrEmpty(application.EmalId))
                            {
                                CommonBAL _commonBAL = new CommonBAL();
                                EmailTemplateModel template = _commonBAL.GetEmailTemplate("CANCELED");
                                if (template.Body == "")
                                {
                                    template = _commonBAL.GetEmailTemplate("APPLICANT_DEFAULTMAILTEMPLATE");
                                }

                                EmailModel email = new EmailModel();
                                email.To = new List<string> { application.EmalId };
                                email.Subject = template.Subject;
                                email.Body = template.Body;
                                email.CC = new List<string> { _manager.Email };

                                email.SubjectPlaceHolders = new Dictionary<string, string>() { };
                                email.SubjectPlaceHolders.Add("{APPLICATION_ID}", application.ApplicationNumber);

                                email.BodyPlaceHolders = new Dictionary<string, string>() { };

                                email.BodyPlaceHolders.Add("{APPLICATION_ID}", application.ApplicationNumber);
                                email.BodyPlaceHolders.Add("{RECIPIENTFIRSTNAME}", application.FirstName);
                                email.BodyPlaceHolders.Add("{RECIPIENTLASTNAME}", application.LastName);
                                email.BodyPlaceHolders.Add("{STATUS}", "Meeting Canceled");
                                email.BodyPlaceHolders.Add("{APPLICATION_URL}", baseUri + "/Login/ApplicantLogin");
                                email.BodyPlaceHolders.Add("{MANAGER_NAME}", _manager.FirstName + " " + _manager.LastName);
                                email.BodyPlaceHolders.Add("{MANAGER_EMAIL}", _manager.Email);
                                email.BodyPlaceHolders.Add("{MANAGER_CONTACT}", _manager.PhoneNumber);

                                email.BodyPlaceHolders.Add("{FROM}", application.MeetingTimeFrom.ToString("hh:mm tt"));
                                email.BodyPlaceHolders.Add("{TO}", application.MeetingTimeTo.ToString("hh:mm tt"));
                                email.BodyPlaceHolders.Add("{DATE}", application.MeetingDate.ToString("dd/MM/yyyy"));
                                email.BodyPlaceHolders.Add("{COMMENT}", application.Comments);

                                Mail.SendMailAsync(email);
                            }
                            if (!string.IsNullOrEmpty(application.Mobile))
                            {
                                string Message = _smsConfig.Templates?.Find(x => x.Code == "CALLLETTER")?.Template ?? "";
                                if (!string.IsNullOrEmpty(Message))
                                {
                                    Message = Message.Replace("{#app_no#}", application.ApplicationNumber);
                                    Message = Message.Replace("{#status#}", status_model.StatusName);
                                    Message = Message.Replace("{#common_text#}", "Meeting Canceled");
                                }

                                bool sms_action_status = SMSFunctions.SentSMS(_smsConfig, new List<string>() { application.Mobile }, Message);

                                _userBAL.Mail_SMS_Log_Save(new log_Mail_SMS()
                                {
                                    LogType = "SMS",
                                    UserRole = "DM",
                                    Email = application.EmalId,
                                    MobileNumber = application.Mobile,
                                    MsgSubject = Message,
                                    MsgBody = Message,
                                    ApplicationId = application.ApplicationId,
                                    ApplicationFromStatus = "CALLLETTER",
                                    ApplicationToStatus = "CALLLETTER",
                                    ActionById = _manager.Id.ToString(),
                                    LoggedDate = DateTime.Now,
                                    Status = sms_action_status ? "SUCCESS" : "FAILED"
                                });
                            }
                        }
                    }
                }
                return Json(1);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult PrintCallLetter(string ApplicationId)
        {
            int Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(ApplicationId));

            var baseUri = $"{Request.Scheme}://{Request.Host}";

            int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
            CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
            UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

            CallLetterApplicationModel application = _settingsBAL.GetCallLetter_Applications(Id)[0];

            CallLetterPrintModel model = new CallLetterPrintModel();

            if (application != null)
            {
                StatusModel status_model = _userBAL.GetStatusByCode(application.StatusCode);
                string status = status_model.StatusName;

                UserModel _manager = _userBAL.GetDistrictManager(application.DistrictId, "DM");

                model.ApplicationUrl = baseUri + "/Login/ApplicantLogin";
                model.ApplicationId = application.ApplicationNumber;
                model.CurrentStatus = status;
                model.FirstName = application.FirstName;
                model.LastName = application.LastName;
                model.ManagerName = _manager.FirstName + " " + _manager.LastName;
                model.ManagerEmail = _manager.Email;
                model.ManagerContact = _manager.PhoneNumber;
                model.MeetingTimeFrom = application.MeetingTimeFrom.ToString("hh:mm tt");
                model.MeetingTimeTo = application.MeetingTimeTo.ToString("hh:mm tt");
                model.MeetingDate = application.MeetingDate.ToString("dd/MM/yyyy");
                model.Comment = application.Comments;
            }

            return View("PrintCallLetter", model);
        }

        [HttpGet]
        public IActionResult PrintCallLetterApplicationList(string CallLetterId)
        {
            int Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(CallLetterId));

            int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
            CallLetterBAL _settingsBAL = new CallLetterBAL(_ConnectionString, CurrentUserId);
            List<CallLetterApplicationModel> list = _settingsBAL.GetCallLetter_Applications(CallLetterId: Id);

            return View("PrintApplicationList", list);
        }


    }
}
