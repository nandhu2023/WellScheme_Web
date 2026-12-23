using BAL;
using Model;
using Serilog;
using System.Collections.Immutable;
using Utils;
using Utils.UtilModels;

namespace TAHDCO.Helpers
{
    public static class MessageHelper
    {
        public static async Task<bool> SendEmailforHQAsync(this IConfiguration config, EDPModel model, Scheme_MasterDetails res, string emailbody, FTPHelpers _fTPHelpers, FTPModel _fTPModel, List<DocumentListModel> Scheme_DocumentDetailsList)
        {
            string[] ledingroles = new string[] { "LB", "NSB", "LDC", "SLB", "SLBC" };
            UserBAL _userBAL = new UserBAL(config.GetConnectionString("DefaultConnection"), 1);
            List<UserModel> UserList = _userBAL.GetUsersToSendMail(model.Scheme_GeneralDetails.DistrictId, res.SchemeId, res.StatusCode, res.Id);
            if (UserList.Any(x => ledingroles.Contains(x.Role)))
            {
                EmailModel email = new EmailModel();
                email.Subject = $"Application No: {res.ApplicationNumber}, Subsidy Released by Lending Bank ";
                email.Body = emailbody;
                email.IsBodyHtml = true;
                email.BodyPlaceHolders = new Dictionary<string, string>() { };


                Dictionary<string, MemoryStream> attachments = new Dictionary<string, MemoryStream>();
                if (Scheme_DocumentDetailsList != null)
                {
                    foreach (var item in Scheme_DocumentDetailsList)
                    {
                        try
                        {
                            _fTPModel.FileName = item.SavedFileName;
                            if (!attachments.ContainsKey(item.OriginalFileName))
                            {
                                byte[] fileContent = await _fTPHelpers.GetFile(_fTPModel);
                                if (fileContent != null && fileContent.Length > 0)
                                {
                                    attachments.Add(item.OriginalFileName, new MemoryStream(fileContent));
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex);
                        }
                    }
                }
                if (UserList.Count > 0)
                {
                    foreach (UserModel user in UserList)
                    {
                        if (!string.IsNullOrEmpty(user.Email) && ledingroles.Contains(user.Role))
                        {
                            email.To = new List<string> { user.Email };
                            Mail.SendMailAsync(email, attachments);
                        }
                    }
                }
            }
            return true;
        }
        public static async Task<bool> SendEmailAsync(this IConfiguration config, string emailaddress, string emailbody, string subject, byte[] fileContent, string fileName)
        {
            EmailModel email = new EmailModel();
            email.Subject = subject;
            email.Body = emailbody;
            email.IsBodyHtml = true;
            email.BodyPlaceHolders = new Dictionary<string, string>() { };

            Dictionary<string, MemoryStream> attachments = new Dictionary<string, MemoryStream>();

            if (fileContent != null && fileContent.Length > 0)
            {
                attachments.Add(fileName, new MemoryStream(fileContent));
            }

            email.To = new List<string> { emailaddress };
            Mail.SendMailAsync(email, attachments);
            return true;
        }
        public static bool SendApplicationMessage(this IConfiguration config, EDPModel model, Scheme_MasterDetails res, string baseUri, bool IsApprovalAction = false, string ActionBy = "")
        {
            if (model?.Scheme_GeneralDetails == null || res == null)
            {
                return false;
            }

            UserBAL _userBAL = new UserBAL(config.GetConnectionString("DefaultConnection"), 1);

            StatusModel? status_model = _userBAL.GetStatusByCode(res.StatusCode);
            string status = status_model?.StatusName ?? res.StatusCode ?? "";
            string appNo = !string.IsNullOrEmpty(res.ApplicationNumber) ? res.ApplicationNumber : (res.TemporaryNumber ?? "");

            // E-Mail

            List<UserModel>? UserList = _userBAL.GetUsersToSendMail(model.Scheme_GeneralDetails.DistrictId, res.SchemeId, res.StatusCode, res.Id);
            if (UserList != null && UserList.Count > 0)
            {
                CommonBAL _commonBAL = new CommonBAL();
                UserModel _manager = _userBAL.GetDistrictManager(model.Scheme_GeneralDetails.DistrictId, "DM") ?? new UserModel();

                foreach (UserModel user in UserList)
                {
                    if (!string.IsNullOrWhiteSpace(user?.Email))
                    {
                        try
                        {
                            EmailTemplateModel template = new EmailTemplateModel();

                            if (user.Role == "APPLICANT")
                            {
                                if (res.StatusCode == "SAVED")
                                {
                                    template = _commonBAL.GetEmailTemplate("APPLICANT_SAVED") ?? new EmailTemplateModel();
                                }
                                else
                                {
                                    template = _commonBAL.GetEmailTemplate("APPLICANT_DEFAULTMAILTEMPLATE") ?? new EmailTemplateModel();
                                }
                            }
                            else
                            {
                                template = _commonBAL.GetEmailTemplate(user.Role ?? "") ?? new EmailTemplateModel();
                                if (string.IsNullOrEmpty(template.Body))
                                {
                                    template = _commonBAL.GetEmailTemplate("APPLICANT_DEFAULTMAILTEMPLATE") ?? new EmailTemplateModel();
                                }
                            }

                            EmailModel email = new EmailModel();
                            email.To = new List<string> { user.Email };
                            email.Subject = template.Subject ?? "";
                            email.Body = template.Body ?? "";

                            email.SubjectPlaceHolders = new Dictionary<string, string>() { };
                            email.SubjectPlaceHolders.Add("{APPLICATION_ID}", appNo);

                            email.BodyPlaceHolders = new Dictionary<string, string>() { };
                            email.BodyPlaceHolders.Add("{APPLICATION_ID}", appNo);
                            email.BodyPlaceHolders.Add("{RECIPIENTFIRSTNAME}", user.FirstName ?? "");
                            email.BodyPlaceHolders.Add("{RECIPIENTLASTNAME}", user.LastName ?? "");
                            email.BodyPlaceHolders.Add("{STATUS}", status);
                            if (user.Role == "APPLICANT")
                            {
                                email.BodyPlaceHolders.Add("{APPLICATION_URL}", baseUri + "/Login/ApplicantLogin");
                            }
                            else
                            {
                                email.BodyPlaceHolders.Add("{APPLICATION_URL}", baseUri + "/Login/Index");
                            }
                            email.BodyPlaceHolders.Add("{MANAGER_NAME}", $"{_manager.FirstName ?? ""} {_manager.LastName ?? ""}".Trim());
                            email.BodyPlaceHolders.Add("{MANAGER_EMAIL}", _manager.Email ?? "");
                            email.BodyPlaceHolders.Add("{MANAGER_CONTACT}", _manager.PhoneNumber ?? "");

                            bool mail_res = true;

                            Mail.SendMailAsync(email);

                            foreach (var dict in email.BodyPlaceHolders ?? ImmutableDictionary<string, string>.Empty)
                            {
                                email.Body = (email.Body ?? "").Replace(dict.Key, dict.Value ?? "");
                            }
                            foreach (var dict in email.SubjectPlaceHolders ?? ImmutableDictionary<string, string>.Empty)
                            {
                                email.Subject = (email.Subject ?? "").Replace(dict.Key, dict.Value ?? "");
                            }

                            _userBAL.Mail_SMS_Log_Save(new log_Mail_SMS()
                            {
                                LogType = "MAIL",
                                UserRole = user.Role ?? "",
                                Email = user.Email,
                                MobileNumber = user.PhoneNumber,
                                MsgSubject = email.Subject,
                                MsgBody = email.Body,
                                ApplicationId = res.Id,
                                ApplicationFromStatus = res.StatusCode,
                                ApplicationToStatus = res.StatusCode,
                                ActionById = ActionBy,
                                LoggedDate = DateTime.Now,
                                Status = mail_res ? "SUCCESS" : "FAILED"
                            });
                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex, "SendApplicationMessage mail failed for ApplicationId {ApplicationId}: {Message}", res.Id, ex.Message);
                        }
                    }
                }
            }

            // SMS

            List<UserModel>? UserList_Send_SMS = _userBAL.GetUsersToSendSMS(model.Scheme_GeneralDetails.DistrictId, res.SchemeId, res.StatusCode, res.Id);
            if (UserList_Send_SMS != null && UserList_Send_SMS.Count > 0)
            {
                SMSConfiguration _smsConfig = new SMSConfiguration();
                config.GetSection("SMS").Bind(_smsConfig);

                foreach (UserModel user in UserList_Send_SMS)
                {
                    if (!string.IsNullOrWhiteSpace(user?.PhoneNumber))
                    {
                        try
                        {
                            string Message = _smsConfig.Templates?.Find(x => x.Code == "COMMON")?.Template ?? "";
                            if (!string.IsNullOrEmpty(Message))
                            {
                                Message = Message.Replace("{#app_no#}", appNo);
                                Message = Message.Replace("{#status#}", status);
                                Message = Message.Replace("{#common_text#}", _smsConfig.CommonTextReplaces?.Find(x => x.StatusCode == res.StatusCode)?.ReplaceText ?? "");
                            }

                            bool sms_action_status = SMSFunctions.SentSMS(_smsConfig, new List<string>() { user.PhoneNumber }, Message);

                            _userBAL.Mail_SMS_Log_Save(new log_Mail_SMS()
                            {
                                LogType = "SMS",
                                UserRole = user.Role ?? "",
                                Email = user.Email,
                                MobileNumber = user.PhoneNumber,
                                MsgSubject = Message,
                                MsgBody = Message,
                                ApplicationId = res.Id,
                                ApplicationFromStatus = res.StatusCode,
                                ApplicationToStatus = res.StatusCode,
                                ActionById = ActionBy,
                                LoggedDate = DateTime.Now,
                                Status = sms_action_status ? "SUCCESS" : "FAILED"
                            });
                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex, "SendApplicationMessage SMS failed for ApplicationId {ApplicationId}: {Message}", res.Id, ex.Message);
                        }
                    }
                }
            }

            return true;

        }
    }
}
