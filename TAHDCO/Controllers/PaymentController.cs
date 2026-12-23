using BAL;
using CCA.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
using Newtonsoft.Json;
using Serilog;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using Utils;

namespace TAHDCO.Controllers
{
    public class PaymentController : Controller
    {
        private readonly SchemeBAL _schemeBAL;
        private readonly StatusBAL _statusBAL;
        private readonly LoanBAL _loanBAL;
        private readonly EDPBAL _edpBAL;
        private readonly IConfiguration _configuration;
        private PaymentConfigModel _paymentConfig = new PaymentConfigModel();
        public PaymentController(IConfiguration config)
        {
            _schemeBAL = new SchemeBAL(config.GetConnectionString("DefaultConnection"), 1);
            _loanBAL = new LoanBAL(config.GetConnectionString("DefaultConnection"), 1);
            _statusBAL = new StatusBAL(config.GetConnectionString("DefaultConnection"), 1);
            _edpBAL = new EDPBAL(config.GetConnectionString("DefaultConnection"), 1);
            _configuration = config;
            config.GetSection("CCAPG").Bind(_paymentConfig);
        }

        public IActionResult Index()
        {

            PaymentModel model = new PaymentModel()
            {
                Amount = 1,
                ApplicationId = 1,
                ApplicationNumber = "TAHDCO-2023-04-000001",
                MobileNumber = "9626430462",
                EmailAddress = "silambarasanknk2207@gmail.com"
            };

            return RedirectToAction("MakePayment", model);

        }

        public IActionResult MakePayment(string q)
        {
            try
            {
                PaymentModel? model = JsonConvert.DeserializeObject<PaymentModel>(Utils.EncryptDecrypt.Decrypt(q));

                if (model == null)
                {
                    return Json("Failed to make payment.");
                }
                if (model != null)
                {
                    CCACrypto ccaCrypto = new CCACrypto();

                    string ccaRequest = "";
                    var baseUri = $"{Request.Scheme}://{Request.Host}";

                    string OrderId = DateTime.Now.ToString("yyyyMMddHHmmssfffffff") + "123456";

                    ccaRequest += "tid=" + DateTime.Now.ToString("yyyyMMddHHmmssfffffff") + "&";
                    ccaRequest += "merchant_id=" + _paymentConfig.MerchantId + "&";
                    ccaRequest += "order_id=" + OrderId + "&";
                    ccaRequest += "amount=" + model.TotalDue + "&";
                    ccaRequest += "currency=" + _paymentConfig.Currency + "&";
                    ccaRequest += "redirect_url=" + baseUri + _paymentConfig.RedirectURL + "&";
                    ccaRequest += "cancel_url=" + baseUri + _paymentConfig.CancelURL + "&";

                    ccaRequest += "merchant_param1=" + model.ApplicationId + "-" + model.PreviousEmiDues + "&";
                    ccaRequest += "merchant_param2=" + model.PreviousDue + "&";
                    ccaRequest += "merchant_param3=" + model.Penalty + "&";
                    ccaRequest += "merchant_param4=" + model.LoanEMI + "&";
                    ccaRequest += "merchant_param5=" + model.EMIDueDate + "&";
                    ccaRequest += "eci_value=" + model.PreviousEmiDues + "&";
                    ccaRequest += "delivery_zip=" + model.PreviousEmiDues + "&";
                    ccaRequest += "delivery_zip=" + model.PreviousEmiDues + "&";
                    ccaRequest += "delivery_country=" + model.PreviousEmiDues + "&";
                    ccaRequest += "delivery_tel=" + model.PreviousEmiDues + "&";




                    PaymentRequestContentModel viewModel = new PaymentRequestContentModel();

                    viewModel.strAccessCode = _paymentConfig.AccessCode;
                    viewModel.strEncRequest = ccaCrypto.Encrypt(ccaRequest, _paymentConfig.WorkingKey);

                    if (_paymentConfig.EnableTestMode)
                    {
                        viewModel.PaymentURL = _paymentConfig.PaymenyURL_Test;
                    }
                    else
                    {
                        viewModel.PaymentURL = _paymentConfig.PaymenyURL_Live;
                    }

                    PaymentTempValueModel temp_model = new PaymentTempValueModel() { ApplicationId = model.ApplicationId, PaymentOrderIdTempLog = OrderId, PaymentTempLog = model.TotalDue.ToString() };
                    if (_edpBAL.Save_ApplicationPaymentLog(temp_model))
                    {
                        return View(viewModel);
                    }
                    else
                    {
                        return RedirectToAction("ErrorPage");
                    }
                }
                else
                {
                    return RedirectToAction("ErrorPage");
                }
            }
            catch (Exception)
            {
                return RedirectToAction("ErrorPage");
            }
        }

        public IActionResult ErrorPage()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult PaymentSuccess()
        {
            try
            {
                if (!Request.HasFormContentType)
                {
                    return RedirectToAction("ErrorPage");
                }

                string? responseString = Request.Form["encResp"];
                if (string.IsNullOrWhiteSpace(responseString))
                {
                    return RedirectToAction("ErrorPage");
                }

                string workingKey = _paymentConfig.WorkingKey;
                CCACrypto ccaCrypto = new CCACrypto();
                string encResponse = ccaCrypto.Decrypt(responseString, workingKey);
                if (string.IsNullOrWhiteSpace(encResponse))
                {
                    return RedirectToAction("ErrorPage");
                }

                List<PaymentResponseContentModel> responseList = new List<PaymentResponseContentModel>();
                encResponse.Split('&').ToList().ForEach(x =>
                {
                    string[] KeyValuePair = x.Trim().Split('=');
                    if (KeyValuePair.Length >= 2)
                    {
                        responseList.Add(new PaymentResponseContentModel() { Key = KeyValuePair[0], Value = KeyValuePair[1] });
                    }
                });

                //string sttusCheckResponce = GetTransactionStatus(responseList.Find(x => x.Key == "bank_ref_no")?.Value ?? "", responseList.Find(x => x.Key == "order_id")?.Value ?? "");

                int id = 0;
                decimal previousEMIDue = 0;
                var idandAmounts = responseList.Find(x => x.Key == "merchant_param1")?.Value;
                var spliteddata = idandAmounts?.Split("-");
                if (spliteddata?.Count() == 2)
                {
                    int.TryParse(spliteddata[0], out id);
                    decimal.TryParse(spliteddata[1], out previousEMIDue);
                }

                if (id <= 0)
                {
                    return RedirectToAction("ErrorPage");
                }

                PaymentTempValueModel temp_log = _edpBAL.Get_ApplicationPaymentLog(id);

                if (temp_log != null
                    && responseList.Count > 0
                    && decimal.TryParse(responseList.Find(x => x.Key == "amount")?.Value, out decimal paidAmount)
                    && decimal.TryParse(temp_log.PaymentTempLog, out decimal expectedAmount)
                    && paidAmount == expectedAmount
                    && responseList.Find(x => x.Key == "order_id")?.Value?.Trim() == temp_log.PaymentOrderIdTempLog?.Trim())
                {
                    PaymentTempValueModel temp_model = new PaymentTempValueModel() { ApplicationId = temp_log.ApplicationId, PaymentOrderIdTempLog = "", PaymentTempLog = "" };
                    _edpBAL.Save_ApplicationPaymentLog(temp_model);
                    int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                    MakingPaymentModel model = new MakingPaymentModel();
                    model.Id = id;

                    string StatusString = "";
                    string status = "";
                    if (responseList.Find(x => x.Key == "order_status")?.Value?.ToLower() == "success")
                    {
                        _schemeBAL.SavePaymentLog(encResponse, "SUCCESS", CurrentUserId);

                        model.PreviousDue = Convert.ToDecimal(responseList.Where(x => x.Key == "merchant_param2").FirstOrDefault()?.Value);
                        model.Penalty = Convert.ToDecimal(responseList.Where(x => x.Key == "merchant_param3").FirstOrDefault()?.Value);
                        model.LoanEMI = Convert.ToDecimal(responseList.Where(x => x.Key == "merchant_param4").FirstOrDefault()?.Value);
                        model.PreviousEmiDues = previousEMIDue;
                        model.EMIDueDate = DateTime.ParseExact(responseList.Where(x => x.Key == "merchant_param5").FirstOrDefault()?.Value ?? "", "dd/MM/yyyy 000000", CultureInfo.InvariantCulture);

                        model.ToatalPaid = paidAmount;

                        var d = _loanBAL.SaveEMIPayment(model);

                        StatusString = StringFunctions.EncodeText("success");
                        status = "success";
                    }
                    else
                    {
                        _schemeBAL.SavePaymentLog(encResponse, "FAILED", CurrentUserId);

                        StatusString = StringFunctions.EncodeText("failed");
                        status = "failed";
                    }

                    PaymentSuccessCallBackModel mod = new PaymentSuccessCallBackModel()
                    {
                        ApplicationId = model.Id,
                        StatusString = StatusString,
                        Status = status,
                        bank_ref_no = responseList.Where(x => x.Key == "bank_ref_no").FirstOrDefault()?.Value ?? "",
                        tracking_id = responseList.Where(x => x.Key == "tracking_id").FirstOrDefault()?.Value ?? ""
                    };
                    return View("SuccessCallBackPage", mod);

                    //return RedirectToAction("Payment", "Loan", new { q = qw, q2 = StatusString });
                }
                else
                {
                    return RedirectToAction("ErrorPage");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return RedirectToAction("ErrorPage");
            }
        }

        [HttpGet]
        public IActionResult GoToPaymentPage(int Id, string? q2 = null)
        {
            try
            {
                if (Id <= 0)
                {
                    return RedirectToAction("ErrorPage");
                }

                string qw = "";
                string? userType = HttpContext.Session.GetString("LoginType")?.ToString();
                if (!string.IsNullOrEmpty(userType) && userType == "APPLICANT")
                {
                    qw = StringFunctions.EncodeText(0.ToString() + "~" + Id + "~" + "True" + "~" + "True" + "~" + "False");
                }
                else if (!string.IsNullOrEmpty(userType) && userType == "USER")
                {
                    qw = StringFunctions.EncodeText(0.ToString() + "~" + Id + "~" + "True" + "~" + "False" + "~" + "False");
                }
                else
                {
                    qw = StringFunctions.EncodeText(0.ToString() + "~" + Id + "~" + "True" + "~" + "True" + "~" + "False");
                }

                return RedirectToAction("Payment", "Loan", new { q = qw, q2 = q2 });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return RedirectToAction("ErrorPage");
            }
        }

        [AllowAnonymous]
        public IActionResult PaymentFailed()
        {
            try
            {
                string workingKey = _paymentConfig.WorkingKey;
                CCACrypto ccaCrypto = new CCACrypto();
                string responseString = Request.Form["encResp"];
                string encResponse = ccaCrypto.Decrypt(responseString, workingKey);

                List<PaymentResponseContentModel> responseList = new List<PaymentResponseContentModel>();
                encResponse.Split('&')?.ToList()?.ForEach(x =>
                {
                    string[] KeyValuePair = x.Trim().Split('=');
                    responseList.Add(new PaymentResponseContentModel() { Key = KeyValuePair[0], Value = KeyValuePair[1] });
                });

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                _schemeBAL.SavePaymentLog(responseString, "FAILED", CurrentUserId);

                string StatusString = StringFunctions.EncodeText("failed");
                string applicationId = responseList.Where(x => x.Key == "merchant_param1").FirstOrDefault()?.Value ?? "";

                PaymentSuccessCallBackModel mod = new PaymentSuccessCallBackModel()
                {
                    ApplicationId = Convert.ToInt32(applicationId),
                    Status = "failed",
                    StatusString = StatusString,
                    bank_ref_no = responseList.Where(x => x.Key == "bank_ref_no").FirstOrDefault()?.Value ?? "",
                    tracking_id = responseList.Where(x => x.Key == "tracking_id").FirstOrDefault()?.Value ?? ""
                };

                return View("SuccessCallBackPage", mod);
            }
            catch (Exception ex)
            {
                return RedirectToAction("ErrorPage");
            }
        }

        private string GetTransactionStatus(string reference_no, string order_no)
        {
            try
            {
                string ResJson = "";

                if (!string.IsNullOrEmpty(reference_no) && !string.IsNullOrEmpty(order_no))
                {
                    PaymentStatusCheckPayloadModel model = new PaymentStatusCheckPayloadModel() { reference_no = reference_no, order_no = order_no };

                    string orderStatusQueryJson = JsonConvert.SerializeObject(model);
                    string encJson = "";


                    string queryUrl = _paymentConfig.StatusCheckURL;

                    CCACrypto ccaCrypto = new CCACrypto();
                    encJson = ccaCrypto.Encrypt(orderStatusQueryJson, _paymentConfig.WorkingKey);

                    // make query for the status of the order to ccAvenues change the command param as per your need
                    string authQueryUrlParam = "enc_request=" + encJson + "&access_code=" + _paymentConfig.AccessCode + "&command=orderStatusTracker&request_type=JSON&response_type=JSON";

                    // Url Connection
                    string message = postPaymentRequestToGateway(queryUrl, authQueryUrlParam);
                    //Response.Write(message);
                    NameValueCollection param = getResponseMap(message);
                    string status = "";
                    string encResJson = "";
                    if (param != null && param.Count == 2)
                    {
                        for (int i = 0; i < param.Count; i++)
                        {
                            if ("status".Equals(param.Keys[i]))
                            {
                                status = param[i];
                            }
                            if ("enc_response".Equals(param.Keys[i]))
                            {
                                encResJson = param[i];
                                //Response.Write(encResXML);
                            }
                        }
                        if (!"".Equals(status) && status.Equals("0"))
                        {
                            ResJson = ccaCrypto.Decrypt(encResJson, _paymentConfig.WorkingKey);
                        }
                        else if (!"".Equals(status) && status.Equals("1"))
                        {
                            Console.WriteLine("failure response from ccAvenues: " + encResJson);
                            ResJson = encResJson ?? "";
                        }
                    }
                }

                return ResJson;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return "";
            }
        }

        private string postPaymentRequestToGateway(string queryUrl, string urlParam)
        {

            string message = "";
            try
            {
                StreamWriter myWriter = null;// it will open a http connection with provided url
                WebRequest objRequest = WebRequest.Create(queryUrl);//send data using objxmlhttp object
                objRequest.Method = "POST";
                //objRequest.ContentLength = TranRequest.Length;
                objRequest.ContentType = "application/x-www-form-urlencoded";//to set content type
                myWriter = new System.IO.StreamWriter(objRequest.GetRequestStream());
                myWriter.Write(urlParam);//send data
                myWriter.Close();//closed the myWriter object

                // Getting Response
                System.Net.HttpWebResponse objResponse = (System.Net.HttpWebResponse)objRequest.GetResponse();//receive the responce from objxmlhttp object 
                using (System.IO.StreamReader sr = new System.IO.StreamReader(objResponse.GetResponseStream()))
                {
                    message = sr.ReadToEnd();
                    //Response.Write(message);
                }
            }
            catch (Exception exception)
            {
                Log.Error(exception, exception.Message);
                Console.Write("Exception occured while connection." + exception);
            }

            return message;

        }

        private NameValueCollection getResponseMap(string message)
        {
            try
            {
                NameValueCollection Params = new NameValueCollection();
                if (message != null || !"".Equals(message))
                {
                    string[] segments = message.Split('&');
                    foreach (string seg in segments)
                    {
                        string[] parts = seg.Split('=');
                        if (parts.Length > 0)
                        {
                            string Key = parts[0].Trim();
                            string Value = parts[1].Trim();
                            Params.Add(Key, Value);
                        }
                    }
                }
                return Params;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return new NameValueCollection();
            }
        }


    }
}
