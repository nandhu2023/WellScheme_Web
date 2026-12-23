using BAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Newtonsoft.Json;
using Serilog;
using TAHDCO.SessionExtensions;
using Utils;

namespace TAHDCO.Controllers
{
    public class LoanController : Controller
    {
        private readonly SchemeBAL _schemeBAL;
        private readonly StatusBAL _statusBAL;
        private readonly LoanBAL _loanBAL;
        private readonly FTPHelpers _fTPHelpers;
        private FTPModel _fTPModel;
        private readonly SettingsBAL _settingsBAL;
        public LoanController(IConfiguration config)
        {
            _schemeBAL = new SchemeBAL(config.GetConnectionString("DefaultConnection"), 1);
            _loanBAL = new LoanBAL(config.GetConnectionString("DefaultConnection"), 1);
            _statusBAL = new StatusBAL(config.GetConnectionString("DefaultConnection"), 1);
            _fTPModel = new FTPModel();
            _fTPModel.UserName = config["FTP:UserName"]?.ToString() ?? string.Empty;
            _fTPModel.Password = config["FTP:Password"]?.ToString() ?? string.Empty;
            _fTPModel.FtpSite = config["FTP:FtpSite"]?.ToString() ?? string.Empty;
            _settingsBAL = new SettingsBAL(config.GetConnectionString("DefaultConnection"), 1);
            _fTPHelpers = new FTPHelpers();
        }

        public IActionResult Index(string q = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(q))
                {
                    return BadRequest("Missing request token.");
                }

                string decoded;
                try
                {
                    decoded = StringFunctions.DecodeText(q);
                }
                catch
                {
                    return BadRequest("Invalid request token.");
                }

                List<string> qStrings = decoded.Split('~').ToList();
                if (qStrings.Count < 6
                    || !int.TryParse(qStrings[0], out int q_schemeId)
                    || !int.TryParse(qStrings[1], out int q_AppNumber)
                    || !bool.TryParse(qStrings[2], out bool q_isview)
                    || !bool.TryParse(qStrings[3], out bool q_IsApplicantAccess)
                    || !bool.TryParse(qStrings[4], out bool q_IsApproveAccess)
                    || !int.TryParse(qStrings[5], out int q_masterId))
                {
                    return BadRequest("Invalid request token.");
                }

                LoanapplicationpaymentmasterModel obj = _loanBAL.GetLoanApplicationById(q_AppNumber, q_masterId) ?? new LoanapplicationpaymentmasterModel();
                obj.LoanScheduledTypeList = new List<SelectListItem>
            {
                new SelectListItem { Text = "Select", Value = "" },
                new SelectListItem { Text = "Monthly", Value = "MONTHLY" },
                new SelectListItem { Text = "Quarterly", Value = "QUARTERLY" },
                new SelectListItem { Text = "Half-Yearly", Value = "HALF-YEARLY" },
                new SelectListItem { Text = "Yearly", Value = "YEARLY" },
            };
                obj.SchemeList = _schemeBAL.GetSchemeSelectList();
                obj.CommunityList = _statusBAL.Settings_GetDropdownListbyCode("COMMUNITY", 0, 1, -2);
                return View(obj);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult getSubsidyDetails(int LoanSanctionedAmount, int schemeid, int communityid)
        {
            try
            {
                var res = _loanBAL.getSubsidyDetails(LoanSanctionedAmount, schemeid, communityid);
                return Json(res);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult Paymentschedule(LoanapplicationpaymentmasterModel? obj)
        {
            try
            {
                if (obj == null)
                {
                    return BadRequest("Invalid payment schedule request.");
                }

                var qLoanString_for_view = Utils.StringFunctions.EncodeText(obj.SchemeId.ToString() + "~" + obj.Id + "~" + "True" + "~" + "False" + "~" + "False" + "~" + obj.MasterId);

                if (obj.loanPaymentSchedule == null || obj.loanPaymentSchedule.loanPaymentSummary == null)
                {
                    TempData["ErrorMsg"] = "Payment summary is invalid";
                    return RedirectToAction("Index", new { q = qLoanString_for_view });
                }
                if (obj.loanPaymentSchedule.loanPaymentSummary.EMI <= 0)
                {
                    TempData["ErrorMsg"] = "EMI is invalid";
                    return RedirectToAction("Index", new { q = qLoanString_for_view });
                }

                obj.EMIAmount = obj.loanPaymentSchedule.loanPaymentSummary.EMI;
                obj.TotalPaymentPayable = obj.loanPaymentSchedule.loanPaymentSummary.TotalPayment;
                obj.TotalInterestAmount = obj.loanPaymentSchedule.loanPaymentSummary.TotalInterestPayable;

                var res = _loanBAL.SavePaymentApplication(obj);
                if (res <= 0)
                {
                    TempData["ErrorMsg"] = "Failed to save payment calculation, please try again.";
                    return RedirectToAction("Index", new { q = qLoanString_for_view });
                }
                TempData["SuccessMsg"] = "Payment calculation Saved Successfully";
                return RedirectToAction("Index", new { q = qLoanString_for_view });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult getPaymentschedule(LoanapplicationpaymentmasterModel obj)
        {
            try
            {
                if (obj.LoanPaymentTenureChosen <= 0)
                {
                    return PartialView("Paymentschedule", obj.loanPaymentSchedule);
                }
                obj.loanPaymentSchedule = new LoanPaymentScheduleModel();
                var model = obj.loanPaymentSchedule;
                model.loanPaymentSummary = new LoanPaymentSummaryModel();
                model.loanPaymentSummary.TotalInterestPayable = Math.Round((obj.LoanAmount / 100) * obj.InterestPercentage, 2);
                model.loanPaymentSummary.TotalPayment = Math.Round(obj.LoanAmount + model.loanPaymentSummary.TotalInterestPayable, 2);
                model.loanPaymentSummary.EMI = Math.Round(model.loanPaymentSummary.TotalPayment / obj.LoanPaymentTenureChosen, 2);

                model.LoanPaymentScheduleList = new List<LoanPaymentScheduleModel>();
                decimal priciple = Math.Round(obj.LoanAmount / obj.LoanPaymentTenureChosen, 2);
                decimal interest = Math.Round(model.loanPaymentSummary.TotalInterestPayable / obj.LoanPaymentTenureChosen, 2);
                decimal balance = model.loanPaymentSummary.TotalPayment;
                DateTime date = obj.EMIStartsFrom;

                List<DateTime> dates = new List<DateTime>();
                DateTime usedAfterOvereddate = new DateTime();
                DateTime startedDate = new DateTime(date.Year, date.Month, 3);
                DateTime LoanPaymentstarted = new DateTime(date.Year, date.Month, 3);
                DateTime Upcomingemiduedate = new DateTime(date.Year, date.Month, 3);
                int monthly = 0, quarterly = 0, halfyearly = 0, yearly = 0;
                decimal Principles = 0, Interests = 0, TotalPayments = 0, Totalbalance = 0, previousdue = 0, previousbalance = 0;

                if (obj.LoanScheduledType == null || obj.LoanScheduledType == "")
                {

                }
                else if (obj.LoanPaymentTenureChosen == 1 && obj.LoanScheduledType == "MONTHLY")
                {
                    Upcomingemiduedate = Upcomingemiduedate.AddMonths(1);
                    LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();
                    loan.Principle = obj.LoanAmount;
                    loan.Interest = model.loanPaymentSummary.TotalInterestPayable;
                    loan.TotalPayment = model.loanPaymentSummary.TotalPayment; ;
                    loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                    loan.UpcomingPaymentDate = Upcomingemiduedate;
                    loan.Balance = 0;
                    model.LoanPaymentScheduleList.Add(loan);
                }
                else if (obj.LoanPaymentTenureChosen <= 3 && obj.LoanScheduledType == "QUARTERLY")
                {
                    Upcomingemiduedate = Upcomingemiduedate.AddMonths(3);
                    LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();
                    loan.Principle = obj.LoanAmount;
                    loan.Interest = model.loanPaymentSummary.TotalInterestPayable;
                    loan.TotalPayment = model.loanPaymentSummary.TotalPayment; ;
                    loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                    loan.UpcomingPaymentDate = Upcomingemiduedate;
                    loan.Balance = 0;
                    model.LoanPaymentScheduleList.Add(loan);
                }
                else if (obj.LoanPaymentTenureChosen <= 6 && obj.LoanScheduledType == "HALF-YEARLY")
                {
                    Upcomingemiduedate = Upcomingemiduedate.AddMonths(6);
                    LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();
                    loan.Principle = obj.LoanAmount;
                    loan.Interest = model.loanPaymentSummary.TotalInterestPayable;
                    loan.TotalPayment = model.loanPaymentSummary.TotalPayment; ;
                    loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                    loan.UpcomingPaymentDate = Upcomingemiduedate;
                    loan.Balance = 0;
                    model.LoanPaymentScheduleList.Add(loan);
                }
                else if (obj.LoanPaymentTenureChosen <= 12 && obj.LoanScheduledType == "YEARLY")
                {
                    Upcomingemiduedate = Upcomingemiduedate.AddMonths(12);
                    LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();
                    loan.Principle = obj.LoanAmount;
                    loan.Interest = model.loanPaymentSummary.TotalInterestPayable;
                    loan.TotalPayment = model.loanPaymentSummary.TotalPayment; ;
                    loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                    loan.UpcomingPaymentDate = Upcomingemiduedate;
                    loan.Balance = 0;
                    model.LoanPaymentScheduleList.Add(loan);
                }
                else
                {
                    for (int i = 0; i <= obj.LoanPaymentTenureChosen; i++)
                    {
                        DateTime currentMonth = LoanPaymentstarted;

                        if (obj.LoanScheduledType == "MONTHLY")
                        {
                            if (currentMonth >= startedDate)
                            {
                                dates.Add(currentMonth);
                            }
                        }
                        else if (obj.LoanScheduledType == "QUARTERLY")
                        {
                            if (quarterly == 3)
                            {
                                if (currentMonth >= startedDate)
                                {
                                    dates.Add(currentMonth);
                                }
                                quarterly = 0;
                            }
                        }
                        else if (obj.LoanScheduledType == "HALF-YEARLY")
                        {
                            if (halfyearly == 6)
                            {
                                if (currentMonth >= startedDate)
                                {
                                    dates.Add(currentMonth);
                                }
                                halfyearly = 0;
                            }
                        }
                        else if (obj.LoanScheduledType == "YEARLY")
                        {
                            if (yearly == 12)
                            {
                                if (currentMonth >= startedDate)
                                {
                                    dates.Add(currentMonth);
                                }
                                yearly = 0;
                            }
                        }
                        LoanPaymentstarted = LoanPaymentstarted.AddMonths(1);
                        monthly++;
                        quarterly++;
                        halfyearly++;
                        yearly++;
                    }
                    while (balance > 0)
                    {
                        Upcomingemiduedate = Upcomingemiduedate.AddMonths(1);
                        LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();

                        Principles = Principles + priciple;
                        Interests = Interests + interest;
                        TotalPayments = Interests + Principles;

                        balance = balance - (priciple + interest);
                        if (balance <= 0)
                        {
                            Principles = Interests = Totalbalance = 0;
                            TotalPayments = previousbalance;
                            balance = 0;
                        }
                        loan.IsUpcoming = true;

                        if (dates != null && dates.Count() > 0 && dates.Contains(Upcomingemiduedate))
                        {
                            loan.Principle = Principles;
                            loan.Interest = Interests;
                            loan.TotalPayment = TotalPayments;
                            loan.Balance = balance;

                            loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                            loan.UpcomingPaymentDate = Upcomingemiduedate;
                            model.LoanPaymentScheduleList.Add(loan);

                            previousdue = TotalPayments;
                            previousbalance = balance;
                            Principles = Interests = TotalPayments = 0;

                            usedAfterOvereddate = Upcomingemiduedate;
                            dates.Remove(Upcomingemiduedate);
                        }
                        else if (Principles == 0 && Interests == 0 && Totalbalance == 0)
                        {

                            loan.Principle = Principles;
                            loan.Interest = Interests;
                            loan.TotalPayment = TotalPayments;
                            loan.Balance = balance;


                            if (obj.LoanScheduledType == "MONTHLY")
                            {
                                usedAfterOvereddate = usedAfterOvereddate.AddMonths(1);
                            }
                            else if (obj.LoanScheduledType == "QUARTERLY")
                            {
                                usedAfterOvereddate = usedAfterOvereddate.AddMonths(3);
                            }
                            else if (obj.LoanScheduledType == "HALF-YEARLY")
                            {
                                usedAfterOvereddate = usedAfterOvereddate.AddMonths(6);
                            }
                            else if (obj.LoanScheduledType == "YEARLY")
                            {
                                usedAfterOvereddate = usedAfterOvereddate.AddMonths(12);
                            }

                            loan.year = usedAfterOvereddate.ToString("MMM-yyyy");
                            loan.UpcomingPaymentDate = usedAfterOvereddate;

                            model.LoanPaymentScheduleList.Add(loan);
                        }
                    }
                }

                return PartialView("Paymentschedule", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult Payment(string q = "", string q2 = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(q))
                {
                    return BadRequest("Missing request token.");
                }
                if (!string.IsNullOrEmpty(q2))
                {
                    try
                    {
                        string statusRes = StringFunctions.DecodeText(q2);
                        if (statusRes == "success")
                        {
                            TempData["SuccessMsg"] = "Payment completed successfully";
                        }
                        else if (statusRes == "failed")
                        {
                            TempData["ErrorMsg"] = "Failed to complete the payment, Please try again!";
                        }
                    }
                    catch
                    {
                        // Ignore malformed optional status token
                    }
                }

                string decodedQ;
                try
                {
                    decodedQ = StringFunctions.DecodeText(q);
                }
                catch
                {
                    return BadRequest("Invalid request token.");
                }

                List<string> qStrings = decodedQ.Split('~').ToList();
                if (qStrings.Count < 5
                    || !int.TryParse(qStrings[0], out int q_schemeId)
                    || !int.TryParse(qStrings[1], out int q_AppNumber)
                    || !bool.TryParse(qStrings[2], out bool q_isview)
                    || !bool.TryParse(qStrings[3], out bool q_IsApplicantAccess)
                    || !bool.TryParse(qStrings[4], out bool q_IsApproveAccess))
                {
                    return BadRequest("Invalid request token.");
                }

                LoanPaymentModel model = _loanBAL.GetLoanDetailsById(q_AppNumber) ?? new LoanPaymentModel();
                int roleId = HttpContext.Session.GetCurrentUser()?.RoleId ?? 0;
                var privileagedata = _settingsBAL.GetPaymentPrivillages(model.SchemeId, roleId);
                if (privileagedata != null)
                {
                    model.CanMakePayment = privileagedata.CanMakePayment;
                    model.PaymentStatusCode = privileagedata.StatusCode;
                }
                ViewData["IsApplicantAccess"] = q_IsApplicantAccess;

                LoanPaymentGatewayModel finalstring = new LoanPaymentGatewayModel();
                CurrentUpcomingModel upcomingstring = new CurrentUpcomingModel();
                if (model.Id != 0 && (model.currentDue?.LoanEMI ?? 0) != 0 && (model.currentDue?.TotalDue ?? 0) != 0)
                {
                    finalstring.Id = model.Id;
                    finalstring.LoanEMI = model.currentDue?.LoanEMI ?? 0;
                    finalstring.PreviousDue = model.currentDue?.PreviousDue ?? 0;
                    finalstring.PreviousEmiDues = model.currentDue?.PreviousEmiDues ?? 0;
                    finalstring.TotalDue = model.currentDue?.TotalDue ?? 0;
                    finalstring.EMIDueDate = model.currentDue?.EMIDueDate;
                    finalstring.Penalty = model.currentDue?.Penalty ?? 0;
                    finalstring.LoanNumber = model.LoanNumber;

                    string decryptedString = EncryptDecrypt.Encrypt(JsonConvert.SerializeObject(finalstring));
                    model.EncryptedPaymentstring = decryptedString;
                    upcomingstring.TotalDue = model.currentDue?.TotalDue ?? 0;
                    upcomingstring.PreviousDue = model.currentDue?.PreviousDue ?? 0;
                    upcomingstring.PreviousEmiDues = model.currentDue?.PreviousEmiDues ?? 0;
                    upcomingstring.Penalty = model.currentDue?.Penalty ?? 0;
                    upcomingstring.CurrentEMI = model.currentDue?.LoanEMI ?? 0;
                    upcomingstring.TotalDate = model.currentDue?.EMIDueDate;
                    upcomingstring.loanPayments = model.loanPayments?.Where(x => x.IsUpcoming == true).ToList();

                    string upcomingencryptedString = EncryptDecrypt.Encrypt(JsonConvert.SerializeObject(upcomingstring));
                    model.Encryptedupcomingstring = upcomingencryptedString;
                }

                Random rnd = new Random();
                model.AdvancePaymentstring = EncryptDecrypt.Encrypt(rnd.Next() + "~" + "ADVANCE");
                model.AdjustmentPaymentstring = EncryptDecrypt.Encrypt(rnd.Next() + "~" + "ADJUSTMENT");
                model.BulkPaymentstring = EncryptDecrypt.Encrypt(rnd.Next() + "~" + "BULK");
                model.RegularDDPaymentstring = EncryptDecrypt.Encrypt(rnd.Next() + "~" + "REGULAR");
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult UpdatePaymentStatus(int hostoryid, string status)
        {
            try
            {
                return Json(_loanBAL.UpdatePaymentStatus(hostoryid, "FAILURE"));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        private static bool TryDecryptPayload(string? encrypted, out string decrypted)
        {
            decrypted = string.Empty;
            if (string.IsNullOrWhiteSpace(encrypted))
            {
                return false;
            }
            try
            {
                decrypted = EncryptDecrypt.Decrypt(encrypted);
                return !string.IsNullOrWhiteSpace(decrypted);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryDecryptJson<T>(string? encrypted, out T? result) where T : class
        {
            result = null;
            if (!TryDecryptPayload(encrypted, out string decrypted))
            {
                return false;
            }
            try
            {
                result = JsonConvert.DeserializeObject<T>(decrypted);
                return result != null;
            }
            catch
            {
                return false;
            }
        }

        public IActionResult MakePaymentbyDD(string? content = null)
        {
            try
            {
                if (!TryDecryptJson(content, out LoanPaymentGatewayModel? decryptedString) || decryptedString == null)
                {
                    return Json("Failed to make payment.");
                }

                if (Convert.ToDecimal(decryptedString.LoanEMI) <= 0)
                {
                    return Json("Loan EMI is empty.");
                }
                if (Convert.ToDecimal(decryptedString.TotalDue) <= 0)
                {
                    return Json("Total Paid is empty.");
                }
                PaymentModel payment = new PaymentModel();
                payment.ApplicationId = decryptedString.Id;
                payment.ApplicationNumber = decryptedString.LoanNumber;
                payment.Amount = Convert.ToDecimal(decryptedString.TotalDue);
                payment.TotalDue = Convert.ToDecimal(decryptedString.TotalDue);
                payment.Penalty = Convert.ToDecimal(decryptedString.Penalty);
                payment.PreviousDue = Convert.ToDecimal(decryptedString.PreviousDue);
                payment.LoanEMI = Convert.ToDecimal(decryptedString.LoanEMI);
                payment.EMIDueDate = decryptedString.EMIDueDate ?? DateTime.Now;

                return Json("Failed to Save");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return Json("Failed to make payment.");
            }
        }
        public IActionResult MakePayment(string? content = null)
        {
            try
            {
                if (!TryDecryptJson(content, out LoanPaymentGatewayModel? decryptedString) || decryptedString == null)
                {
                    return BadRequest("Invalid payment payload.");
                }

                if (Convert.ToDecimal(decryptedString.LoanEMI) <= 0)
                {
                    return Json("Loan EMI is empty.");
                }
                if (Convert.ToDecimal(decryptedString.TotalDue) <= 0)
                {
                    return Json("Total Paid is empty.");
                }

                PaymentModel payment = new PaymentModel();
                payment.ApplicationId = decryptedString.Id;
                payment.ApplicationNumber = decryptedString.LoanNumber;
                payment.Amount = Convert.ToDecimal(decryptedString.TotalDue);
                payment.TotalDue = Convert.ToDecimal(decryptedString.TotalDue);
                payment.Penalty = Convert.ToDecimal(decryptedString.Penalty);
                payment.PreviousDue = Convert.ToDecimal(decryptedString.PreviousDue);
                payment.PreviousEmiDues = Convert.ToDecimal(decryptedString.PreviousEmiDues);
                payment.LoanEMI = Convert.ToDecimal(decryptedString.LoanEMI);
                payment.EMIDueDate = decryptedString.EMIDueDate ?? DateTime.Now;

                //var model = _loanBAL.SaveEMIPayment(null);
                return RedirectToAction("MakePayment", "Payment", new { q = EncryptDecrypt.Encrypt(JsonConvert.SerializeObject(payment)) });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest("Failed to process payment request.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BulkPayment(MakingPaymentModel? content)
        {
            try
            {
                if (content == null)
                {
                    return Json("Failed to Save.");
                }
                if (content.Id == 0)
                {
                    return Json("Id is empty.");
                }
                if (content.Amount < 0)
                {
                    return Json("Total Paid is empty or negative.");
                }

                if (!TryDecryptPayload(content.isAdvanceOrAdjustPayment, out string decryptisAdvanceOrAdjustPayment))
                {
                    return Json("Failed to Save");
                }
                var paymentTypeArray = decryptisAdvanceOrAdjustPayment.Split("~");
                if (paymentTypeArray.Length != 2)
                {
                    return Json("Failed to Save");
                }

                if (paymentTypeArray[1] == "REGULAR")
                {
                    if (!TryDecryptJson(content.EncryptedPaymentstring, out LoanPaymentGatewayModel? decryptedString) || decryptedString == null)
                    {
                        return Json("Failed to make payment.");
                    }
                    if (Convert.ToDecimal(decryptedString.LoanEMI) <= 0)
                    {
                        return Json("Loan EMI is empty.");
                    }
                    if (Convert.ToDecimal(decryptedString.TotalDue) <= 0)
                    {
                        return Json("Total Paid is empty.");
                    }

                    if (Convert.ToDecimal(decryptedString.TotalDue) != content.Amount)
                    {
                        return Json("Total Paid is not equal to the due amount.");
                    }
                    content.EMIDueDate = decryptedString.EMIDueDate;
                    content.Penalty = decryptedString.Penalty;
                    content.LoanEMI = decryptedString.LoanEMI;
                    content.PreviousDue = decryptedString.PreviousDue;
                    content.PreviousEmiDues = decryptedString.PreviousEmiDues;
                    content.PaymentType = "REGULAR";

                }
                else if (paymentTypeArray[1] == "ADVANCE")
                {
                    if (content.NoofDues <= 0)
                    {
                        return Json("No of Dues is not valid.");
                    }
                    if (!TryDecryptJson(content.EncryptedPaymentstring, out CurrentUpcomingModel? decryptedString) || decryptedString == null)
                    {
                        return Json("Failed to make payment.");
                    }
                    int count = 0;
                    DateTime? EMIDueDatae = null;
                    decimal total = decryptedString.TotalDue;
                    if (decryptedString.loanPayments != null)
                    {
                        foreach (var item in decryptedString.loanPayments)
                        {
                            count++;
                            total += item.TotalPayment;
                            if (count == content.NoofDues)
                            {
                                EMIDueDatae = item.UpcomingPaymentDate;
                                break;
                            }
                        }
                    }
                    if (content.Amount == 0)
                    {
                        return Json("Total Paid should not be zero.");
                    }
                    if (content.Amount != total)
                    {
                        return Json($"Total Paid is not equal to due amount. Total is {total}.");
                    }
                    content.EMIDueDate = EMIDueDatae;
                    content.Penalty = decryptedString.Penalty;
                    content.LoanEMI = decryptedString.CurrentEMI;
                    content.PreviousDue = decryptedString.PreviousDue;
                    content.PreviousEmiDues = decryptedString.PreviousEmiDues;
                    content.PaymentType = "ADVANCE";
                }
                else if (paymentTypeArray[1] == "ADJUSTMENT")
                {
                    if (content.NoofDues <= 0)
                    {
                        return Json("No of Dues is not valid.");
                    }
                    if (content.Amount != 0)
                    {
                        return Json("Total Paid should be zero.");
                    }
                    if (!TryDecryptJson(content.EncryptedPaymentstring, out CurrentUpcomingModel? decryptedString) || decryptedString == null)
                    {
                        return Json("Failed to make payment.");
                    }
                    DateTime? EMIDueDatae = null;
                    int count = 0;
                    decimal total = decryptedString.TotalDue;
                    if (decryptedString.loanPayments != null)
                    {
                        foreach (var item in decryptedString.loanPayments)
                        {
                            count++;
                            total += item.TotalPayment;
                            if (count == content.NoofDues)
                            {
                                EMIDueDatae = item.UpcomingPaymentDate;
                                break;
                            }
                        }
                    }
                    content.EMIDueDate = EMIDueDatae;
                    content.PaymentType = "ADJUSTMENT";
                }
                else if (paymentTypeArray[1] == "BULK")
                {
                    if (content.Amount == 0)
                    {
                        return Json("Total Paid should not be zero.");
                    }
                    if (content.Amount < 0)
                    {
                        return Json("Total Paid is empty or negative.");
                    }
                    content.EMIDueDate = DateTime.Now;
                    content.PaymentType = "BULK";
                }
                else
                {
                    return Json("Invalid payment type.");
                }
                var model = _loanBAL.SaveBulkPayment(content);
                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return Json("Failed to Save.");
            }
        }
        public MakingPaymentModel UploadDDFile(MakingPaymentModel model)
        {
            try
            {
                if (model.File != null)
                {
                    _fTPModel.file = model.File;
                    _fTPModel.FileName = Convert.ToString(Guid.NewGuid()) + System.IO.Path.GetExtension(model.File?.FileName);
                    bool v = _fTPHelpers.UploadFile(_fTPModel);
                    if (v)
                    {
                        model.DDOriginalFileName = model.File?.FileName ?? "";
                        model.DDSavedFileName = _fTPModel.FileName;
                        model.DDFileType = Path.GetExtension(model.File?.FileName ?? "");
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

        [HttpPost]
        public IActionResult getnextduedate(AdvancePaymentModel? model)
        {
            try
            {
                if (model == null)
                {
                    return Json("Failed to get payment due details.");
                }
                if (string.IsNullOrWhiteSpace(model.NoOfDues))
                {
                    return Json("No of Dues should not be null or empty.");
                }
                if (!int.TryParse(model.NoOfDues, out int noOfDues) || noOfDues <= 0)
                {
                    return Json("No of Dues is not valid.");
                }
                if (!TryDecryptJson(model.paymentstring, out CurrentUpcomingModel? decryptedString) || decryptedString == null)
                {
                    return Json("Failed to get payment due details.");
                }
                int count = 0;
                if (decryptedString.loanPayments != null)
                {
                    foreach (var item in decryptedString.loanPayments)
                    {
                        count++;
                        if (count == noOfDues)
                        {
                            return Json(item.UpcomingPaymentDate.ToString("MMM-yyyy"));
                        }
                    }
                }
                return Json($"Upcoming dues are less than {model.NoOfDues}");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return Json("Failed to get payment due details.");
            }
        }
    }
}
