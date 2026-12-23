using BAL;
using CCA.Util;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Model;
using Serilog;
using System.Security.Claims;
using TAHDCO.SessionExtensions;
using Utils;
using Utils.UtilModels;

namespace TAHDCO.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginBAL loginBAL;
        private readonly SMSConfiguration _smsConfig = new SMSConfiguration();

        private readonly IServiceProvider _serviceProvider;
        private readonly IRazorViewEngine _razorViewEngine;
        private readonly ITempDataProvider _tempDataProvider;

        //private RoleManager<IdentityRole> roleManager;
        public LoginController(IConfiguration config, IServiceProvider serviceProvider, IRazorViewEngine razorViewEngine, ITempDataProvider tempDataProvider)
        {
            loginBAL = new LoginBAL(config.GetConnectionString("DefaultConnection"));

            config.GetSection("SMS").Bind(_smsConfig);

            _razorViewEngine = razorViewEngine;
            _tempDataProvider = tempDataProvider;
            _serviceProvider = serviceProvider;
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                string? cookieValue = HttpContext.Request.Cookies["TAHDCO_WEB_COOKIES"]?.ToString();
                
                if (cookieValue != null)
                {
                    List<string> values = Utils.EncryptDecrypt.Decrypt(cookieValue)?.ToString()?.Split("~")?.ToList() ?? new List<string>();
                    int userid = loginBAL.ValidateUser(values[1], values[2]);
                    if (userid > 0)
                    {
                        UserPrivillageInfoModel userDetails = loginBAL.GetUserPrivillageInfo(userid);
                        userDetails.UserName = values[1];
                        userDetails.Password = values[2];
                        SetLogin(userDetails);
                        return RedirectToAction("Applications", "User");
                    }
                    else
                    {
                        return View(new LoginModel());
                    }
                }
                return View(new LoginModel());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(LoginModel? model)
        {
            try
            {
                if (model == null)
                {
                    return View(new LoginModel());
                }

                if (!ModelState.IsValid)
                {
                    return View(model);
                }
                else
                {
                    model.Password = EncryptDecrypt.Encrypt(model.Password ?? string.Empty);
                    model.UserName = model.UserName?.Trim() ?? string.Empty;

                    var userid = loginBAL.ValidateUser(model.UserName, model.Password);
                    if (userid > 0)
                    {
                        UserPrivillageInfoModel userDetails = loginBAL.GetUserPrivillageInfo(userid);
                        userDetails.UserName = model.UserName;
                        userDetails.Password = model.Password;
                        SetLogin(userDetails);
                        return RedirectToAction("Applications", "User");
                    }
                    else
                    {
                        model.LoginError = "Wrong UserName and Password, Please try again.";
                        model.Password = EncryptDecrypt.Decrypt(model.Password);
                        return View(model);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult ApplicantLogin()
        {
            try
            {
                string? Mobile = HttpContext.Session.GetString("UserName")?.ToString();
                if (!string.IsNullOrEmpty(Mobile))
                {
                    return RedirectToAction("Index", "Applicant");
                }
                return View(new ApplicantLoginModel());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplicantLogin(ApplicantLoginModel? model)
        {
            try
            {
                if (model == null)
                {
                    return View(new ApplicantLoginModel());
                }

                if (model.IsSubmitWithOTP == 1)
                {
                    if (ModelState.IsValid)
                    {
                        string OTP = HttpContext.Session.GetString(model.MobileNumber ?? string.Empty) ?? "";
                        if (OTP == (model.OTP ?? string.Empty).Trim())
                        {
                            SetApplicantLogin(model);
                            return RedirectToAction("Index", "Applicant");
                        }
                        else
                        {
                            model.LoginError = "Invalid OTP";
                            model.ShowOTPBox = true;
                            model.IsSubmitWithOTP = 1;
                            return View(model);
                        }
                    }
                    else
                    {
                        return View(model);
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(model.MobileNumber))
                    {
                        // Send OTP and set the OTP in session
                        if (_smsConfig.EnableTempOTP)
                        {
                            HttpContext.Session.SetString(model.MobileNumber, "123456");

                            model.OTP = "123456";
                            model.ShowOTPBox = true;
                            model.IsSubmitWithOTP = 1;
                        }
                        else
                        {
                            Random generator = new Random();
                            string rnumber = generator.Next(0, 1000000).ToString("D6");

                            HttpContext.Session.SetString(model.MobileNumber, rnumber);

                            string Message = _smsConfig.Templates?.Find(x => x.Code == "SENDOTP")?.Template?.Replace("{#otp#}", rnumber)?.ToString() ?? "";
                            SMSFunctions.SentSMS(_smsConfig, new List<string>() { model.MobileNumber }, Message);

                            model.OTP = rnumber;
                            model.ShowOTPBox = true;
                            model.IsSubmitWithOTP = 1;
                        }
                    }

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public bool ResendOTP(string MobileNumber)
        {
            try
            {
                if (!string.IsNullOrEmpty(MobileNumber))
                {
                    // Send OTP and set the OTP in session
                    if (_smsConfig.EnableTempOTP)
                    {
                        HttpContext.Session.SetString(MobileNumber, "123456");
                    }
                    else
                    {
                        Random generator = new Random();
                        string rnumber = generator.Next(0, 1000000).ToString("D6");

                        HttpContext.Session.SetString(MobileNumber, rnumber);

                        string Message = _smsConfig.Templates?.Find(x => x.Code == "SENDOTP")?.Template?.Replace("{#otp#}", rnumber)?.ToString() ?? "";
                        SMSFunctions.SentSMS(_smsConfig, new List<string>() { MobileNumber }, Message);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public void SetLogin(UserPrivillageInfoModel model)
        {
            try
            {
                // Remove all Sessions and Cache before set 
                HttpContext.Session.Clear();
                HttpContext.Session.SetString("UserName", model.UserName.ToString());
                HttpContext.Session.SetString("UserId_en", model.UserId.ToString());
                HttpContext.Session.SetString("LoginType", "USER");
                HttpContext.Session.SetObject("CurrentUser", model);


                string _cookie_value = Utils.EncryptDecrypt.Encrypt("USER" + "~" + model.UserName.ToString() + "~" + model.Password.ToString());
                CookieOptions option = new CookieOptions();
                option.Expires = DateTime.Now.AddDays(1);
                Response.Cookies.Append("TAHDCO_WEB_COOKIES", _cookie_value, option);

                //IdentityResult result = await roleManager.CreateAsync(new IdentityRole("USER"));


                ClaimsIdentity identity = null;
                bool isAuthenticate = false;
                identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name,model.UserName.ToString()),
                    new Claim(ClaimTypes.Role,"USER")
                }, CookieAuthenticationDefaults.AuthenticationScheme);
                isAuthenticate = true;

                if (isAuthenticate)
                {
                    var principal = new ClaimsPrincipal(identity);
                    var login = HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public void SetApplicantLogin(ApplicantLoginModel model)
        {
            try
            {
                // Remove all Sessions and Cache before set 
                HttpContext.Session.Clear();
                HttpContext.Session.SetString("UserName", model.MobileNumber.ToString());
                HttpContext.Session.SetString("UserId_en", "1");
                HttpContext.Session.SetString("LoginType", "APPLICANT");
                HttpContext.Session.SetObject("CurrentUser", new UserPrivillageInfoModel
                {
                    UserId = 1,
                    RoleId = 0,
                    UserName = model.MobileNumber.ToString(),
                    PhoneNumber = model.MobileNumber.ToString()
                });

                //IdentityResult result = await roleManager.CreateAsync(new IdentityRole("APPLICANT"));


                ClaimsIdentity identity = null;
                bool isAuthenticate = false;
                identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name,model.MobileNumber.ToString()),
                    new Claim(ClaimTypes.Role,"APPLICANT")
                }, CookieAuthenticationDefaults.AuthenticationScheme);
                isAuthenticate = true;

                if (isAuthenticate)
                {
                    var principal = new ClaimsPrincipal(identity);
                    HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal).GetAwaiter().GetResult();
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult LogoutAsync()
        {
            try
            {
                //IdentityResult result = await roleManager.DeleteAsync(new IdentityRole("USER"));
                HttpContext.Session.Clear();
                HttpContext.SignOutAsync();
                Response.Cookies.Delete("TAHDCO_WEB_COOKIES");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult ApplicantLogout()
        {
            try
            {
                //IdentityResult result = await roleManager.DeleteAsync(new IdentityRole("APPLICANT"));
                HttpContext.Session.Clear();
                HttpContext.SignOutAsync();
                return RedirectToAction("ApplicantLogin");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgetPasswordModel());
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgetPasswordModel model)
        {
            try
            {
                if (!string.IsNullOrEmpty(model.EmailAddress))
                {
                    bool IsExist = loginBAL.CheckUserExistOrNotByEmail(model.EmailAddress);
                    if (IsExist)
                    {
                        if (!string.IsNullOrEmpty(model.OTP))
                        {
                            string savedOTP = loginBAL.GetForgotPasswordOTP(model.EmailAddress)?.Trim() ?? "";
                            if (savedOTP == model.OTP.Trim())
                            {
                                Random generator = new Random();
                                string rnumber_password = generator.Next(0, 100000000).ToString("D8");

                                EmailModel email = new EmailModel();
                                email.To = new List<string> { model.EmailAddress };
                                email.Subject = "Your " + BrandContext.ShortName + " account new password";
                                email.Body = "Your " + BrandContext.ShortName + " account password has been updated, Your new password is {pass} , Please use your email id as user name. Thanks";
                                email.BodyPlaceHolders = new Dictionary<string, string>() { };
                                email.BodyPlaceHolders.Add("{pass}", rnumber_password);

                                if (Mail.SendMail(email))
                                {
                                    loginBAL.UpdateNewPassword(model.EmailAddress, Utils.EncryptDecrypt.Encrypt(rnumber_password));
                                    loginBAL.UpdateForgotPasswordOTP(model.EmailAddress, "");

                                    model.PasswordSent = true;

                                    model.ErrorMessage = "";
                                    model.InformationMessage = "";
                                    model.SuccessMessage = "New password has been sent to your email address, Please check your email";
                                }
                            }
                        }
                        else
                        {
                            Random generator = new Random();
                            string rnumber_otp = generator.Next(0, 1000000).ToString("D6");

                            EmailModel email = new EmailModel();
                            email.To = new List<string> { model.EmailAddress };
                            email.Subject = "OTP to update " + BrandContext.ShortName + " account password";
                            email.Body = "Your OTP to update " + BrandContext.ShortName + " account password is {otp}. Thanks";
                            email.BodyPlaceHolders = new Dictionary<string, string>() { };
                            email.BodyPlaceHolders.Add("{otp}", rnumber_otp);

                            if (Mail.SendMail(email))
                            {
                                loginBAL.UpdateForgotPasswordOTP(model.EmailAddress, rnumber_otp);

                                model.OTPSent = true;

                                model.ErrorMessage = "";
                                model.SuccessMessage = "";
                                model.InformationMessage = "Your OTP has been sent to your email address, Please check your email";
                            }
                        }
                    }
                    else
                    {
                        model.ErrorMessage = "Email address does not exist.";
                        model.SuccessMessage = "";
                        model.InformationMessage = "";
                    }
                }
                else
                {
                    model.ErrorMessage = "Email address required.";
                    model.SuccessMessage = "";
                    model.InformationMessage = "";
                }

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public bool ResendForgotPasswordMailOTP(string EmailAddress)
        {
            try
            {
                if (!string.IsNullOrEmpty(EmailAddress))
                {
                    Random generator = new Random();
                    string rnumber_otp = generator.Next(0, 1000000).ToString("D6");

                    EmailModel email = new EmailModel();
                    email.To = new List<string> { EmailAddress };
                    email.Subject = "OTP to update " + BrandContext.ShortName + " account password";
                    email.Body = "Your OTP to update " + BrandContext.ShortName + " account password is {otp}. Thanks";
                    email.BodyPlaceHolders = new Dictionary<string, string>() { };
                    email.BodyPlaceHolders.Add("{otp}", rnumber_otp);

                    if (Mail.SendMail(email))
                    {
                        loginBAL.UpdateForgotPasswordOTP(EmailAddress, rnumber_otp);

                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public int SMS()
        {
            SMSFunctions.SentSMS(_smsConfig, new List<string>() { "9626430462" }, "Dear SIVA, your username is SIVA123 and password is SIVA@123. -TAHDCO");

            //string HtmlString = await RenderToStringAsync("ApplicationOnSave", _smsConfig);

            return 1;
        }

        public async Task<string> RenderToStringAsync(string viewName, object model)
        {
            try
            {
                var httpContext = new DefaultHttpContext { RequestServices = _serviceProvider };
                var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

                using (var sw = new StringWriter())
                {
                    var viewResult = _razorViewEngine.FindView(actionContext, viewName, false);

                    if (viewResult.View == null)
                    {
                        throw new ArgumentNullException($"{viewName} does not match any available view");
                    }

                    var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                    {
                        Model = model
                    };

                    var viewContext = new ViewContext(
                        actionContext,
                        viewResult.View,
                        viewDictionary,
                        new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                        sw,
                        new HtmlHelperOptions()
                    );

                    await viewResult.View.RenderAsync(viewContext);
                    return sw.ToString();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [AllowAnonymous]
        public IActionResult PaymentSuccess(object? model = null)
        {
            List<PaymentResponseContentModel> responseList = new List<PaymentResponseContentModel>();
            try
            {
                if (!Request.HasFormContentType)
                {
                    return View(responseList);
                }

                string? responseString = Request.Form["encResp"];
                if (string.IsNullOrWhiteSpace(responseString))
                {
                    return View(responseList);
                }

                string workingKey = "15C9C17EAEBB88C3282151BC2FF4522F";
                CCACrypto ccaCrypto = new CCACrypto();
                string encResponse = ccaCrypto.Decrypt(responseString, workingKey);

                encResponse?.Split('&').ToList().ForEach(x =>
                {
                    string[] keyValuePair = x.Trim().Split('=');
                    if (keyValuePair.Length >= 2)
                    {
                        responseList.Add(new PaymentResponseContentModel() { Key = keyValuePair[0], Value = keyValuePair[1] });
                    }
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
            }

            return View(responseList);
        }
        [AllowAnonymous]
        public IActionResult PaymentFailed(object? model = null)
        {
            return View();
        }
        public IActionResult MakePayment(int ApplicationId)
        {
            CCACrypto ccaCrypto = new CCACrypto();

            string workingKey = "15C9C17EAEBB88C3282151BC2FF4522F";
            string strAccessCode = "AVKO43KC89CI34OKIC";
            string MerchantId = "2252879";

            string ccaRequest = "";
            string strEncRequest = "";

            PaymentModel model = new PaymentModel();

            ccaRequest += "tid=" + DateTime.Now.ToString("yyyyMMddHHmmssfffffff") + "&";
            ccaRequest += "merchant_id=" + MerchantId + "&";
            ccaRequest += "order_id=" + DateTime.Now.ToString("yyyyMMddHHmmssfffffff") + "123456" + "&";
            ccaRequest += "amount=" + 1.00 + "&";
            ccaRequest += "currency=" + "INR" + "&";
            ccaRequest += "redirect_url=" + "https://localhost:7295/Login/PaymentSuccess" + "&";
            ccaRequest += "cancel_url=" + "https://localhost:7295/Login/PaymentFailed" + "&";


            strEncRequest = ccaCrypto.Encrypt(ccaRequest, workingKey);

            PaymentRequestContentModel viewModel = new PaymentRequestContentModel();

            viewModel.strAccessCode = strAccessCode;
            viewModel.strEncRequest = strEncRequest;

            return View(viewModel);
        }
    }
}
