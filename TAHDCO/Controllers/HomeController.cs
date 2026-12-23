using System.Diagnostics;
using BAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting.Internal;
using Model;
using TAHDCO.Models;
using TAHDCO.SessionExtensions;
using Utils;

namespace TAHDCO.Controllers
{
    public class HomeController : Controller
    {
        private readonly SchemeBAL _schemeBAL;
        private readonly SettingsBAL _settingBAL;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _ConnectionString;
        private PaymentConfigModel _paymentConfig = new PaymentConfigModel();

        public HomeController(IConfiguration config, IWebHostEnvironment env)
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
            _schemeBAL = new SchemeBAL(_ConnectionString, 1);
            _settingBAL = new SettingsBAL(_ConnectionString, 1);
            _webHostEnvironment = env;
        }

        public IActionResult Index()
        {
            string? cookieValue = HttpContext.Request.Cookies["TAHDCO_WEB_COOKIES"]?.ToString();
            string? userName = HttpContext.Session.GetString("UserName");

            if (cookieValue != null && string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Index", "Login");
            }
            DashboardGroupModel dashboardGroupModel = _settingBAL.GetGroupInfo();
            return View(dashboardGroupModel);
        }

        public IActionResult Helppage()
        {
            return View();
        }
        public IActionResult HelpDocuments(string? code = null)
        {
            HelpModel helpModel = new()
            {
                DocumentList = new List<string>(),
                VideoFileName = code?.Trim() ?? string.Empty
            };

            string safeCode = Path.GetFileName(code?.Trim() ?? string.Empty);
            if (!string.IsNullOrWhiteSpace(safeCode))
            {
                string webRoot = _webHostEnvironment.WebRootPath
                    ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
                string targetDir = Path.Combine(webRoot, "Help", safeCode, "Files");
                if (Directory.Exists(targetDir))
                {
                    foreach (string file in Directory.GetFiles(targetDir))
                    {
                        helpModel.DocumentList.Add(Path.GetFileName(file));
                    }
                }
            }
            return View(helpModel);
        }

        [HttpGet]
        public IActionResult DownloadTemplateFile(string? code = null, string? fileName = null)
        {
            string safeCode = Path.GetFileName(code?.Trim() ?? string.Empty);
            string safeFileName = Path.GetFileName(fileName?.Trim() ?? string.Empty);
            if (string.IsNullOrWhiteSpace(safeCode) || string.IsNullOrWhiteSpace(safeFileName))
            {
                return NotFound("Template file not specified.");
            }

            string webRoot = _webHostEnvironment.WebRootPath
                ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
            string location = Path.Combine(webRoot, "Help", safeCode, "Files", safeFileName);
            if (!System.IO.File.Exists(location))
            {
                return NotFound("Template file not found.");
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(location, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                stream.CopyTo(memory);
            }
            string mimeType = StringFunctions.GetMimeType(Path.GetExtension(safeFileName));
            memory.Position = 0;
            return File(memory, mimeType, safeFileName);
        }

        public IActionResult Admin()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Help()
        {
            ConfigHelpDocumentViewModel configModel = _settingBAL.GetHelpDocumentConfig(new ConfigHelpDocumentModel());

            if (configModel.ConfigurationList?.Count > 0)
            {
                string userType = HttpContext.Session.GetString("UserId_en") ?? "0";
                UserPrivillageInfoModel CurrentUser = HttpContext.Session.GetCurrentUser();

                List<KeyValuePairs> SchemeList = configModel.ConfigurationList.Where(c => c.DocMainType == "SCHEME").Select(x => new KeyValuePairs() { String_Key = x.DocType, Int_Value = x.DocTypeId }).Distinct().ToList();
                List<KeyValuePairs> GeneralList = configModel.ConfigurationList.Where(c => c.DocMainType == "GENERAL").Select(x => new KeyValuePairs() { String_Key = x.DocType, Int_Value = x.DocTypeId }).Distinct().ToList();

                if (SchemeList != null && SchemeList.Count > 0)
                {
                    configModel.SchemeList = SchemeList.GroupBy(x => x.String_Key).Select(x => x.First()).ToList();
                }
                if (GeneralList != null && GeneralList.Count > 0)
                {
                    configModel.GeneralList = GeneralList.GroupBy(x => x.String_Key).Select(x => x.First()).ToList();
                }
            }
            else
            {
                configModel.SchemeList = new List<KeyValuePairs>();
                configModel.GeneralList = new List<KeyValuePairs>();
            }

            if (configModel.SchemeList?.Count > 0)
            {
                List<ConfigSchemeModel> schemeList = _settingBAL.GetSchemeList();
                configModel.SchemeList.ForEach(x =>
                {
                    x.String_Code = schemeList.Find(y => y.Id == x.Int_Value)?.SchemeCode ?? x.String_Key;
                });
            }

            configModel.RoleList = new List<KeyValuePairs>();

            return View(configModel);
        }
        public IActionResult UserHelp()
        {
            UserPrivillageInfoModel CurrentUser = HttpContext.Session.GetCurrentUser() ?? new UserPrivillageInfoModel();
            ConfigHelpDocumentViewModel configModel = _settingBAL.GetHelpDocumentConfig(new ConfigHelpDocumentModel()) ?? new ConfigHelpDocumentViewModel();
            configModel.RoleList = new List<KeyValuePairs>();
            configModel.SchemeList = new List<KeyValuePairs>();
            configModel.GeneralList = new List<KeyValuePairs>();

            if (configModel.ConfigurationList?.Count > 0)
            {
                var roleDocs = configModel.ConfigurationList.Where(c => c.DocMainType == "ROLE");
                if (!CurrentUser.IsSuperAdmin && CurrentUser.RoleId > 0)
                {
                    var matchingRoleDocs = roleDocs.Where(c => c.DocTypeId == CurrentUser.RoleId).ToList();
                    if (matchingRoleDocs.Count > 0)
                    {
                        roleDocs = matchingRoleDocs;
                    }
                }

                List<KeyValuePairs> RoleList = roleDocs
                    .Select(x => new KeyValuePairs() { String_Key = x.DocType, Int_Value = x.DocTypeId })
                    .Distinct()
                    .ToList();
                if (RoleList.Count > 0)
                {
                    configModel.RoleList = RoleList.GroupBy(x => x.Int_Value).Select(x => x.First()).ToList();
                }

                List<KeyValuePairs> GeneralList = configModel.ConfigurationList
                    .Where(c => c.DocMainType == "GENERAL")
                    .Select(x => new KeyValuePairs() { String_Key = x.DocType, Int_Value = x.DocTypeId })
                    .Distinct()
                    .ToList();
                if (GeneralList.Count > 0)
                {
                    configModel.GeneralList = GeneralList.GroupBy(x => x.String_Key).Select(x => x.First()).ToList();
                }

                List<KeyValuePairs> SchemeList = configModel.ConfigurationList
                    .Where(c => c.DocMainType == "SCHEME")
                    .Select(x => new KeyValuePairs() { String_Key = x.DocType, Int_Value = x.DocTypeId })
                    .Distinct()
                    .ToList();
                if (SchemeList.Count > 0)
                {
                    configModel.SchemeList = SchemeList.GroupBy(x => x.String_Key).Select(x => x.First()).ToList();
                    List<ConfigSchemeModel> schemeList = _settingBAL.GetSchemeList();
                    configModel.SchemeList.ForEach(x =>
                    {
                        x.String_Code = schemeList.Find(y => y.Id == x.Int_Value)?.SchemeCode ?? x.String_Key;
                    });
                }
            }

            return View("Help", configModel);
        }
        public IActionResult HelpPagePopup(int Id, string Name, string Type)
        {
            ConfigHelpDocumentViewModel configModel = _settingBAL.GetHelpDocumentConfig(new ConfigHelpDocumentModel() { 
                DocTypeId = Id,
                DocMainType = Type,
            });
            return View(configModel);
        }
        public IActionResult SetLanguage(string? culture = "en-IN", string? returnUrl = "/")
        {
            string effectiveCulture = "en-IN";
            if (!string.IsNullOrWhiteSpace(culture))
            {
                try
                {
                    effectiveCulture = System.Globalization.CultureInfo.GetCultureInfo(culture.Trim()).Name;
                }
                catch (System.Globalization.CultureNotFoundException)
                {
                    effectiveCulture = "en-IN";
                }
            }

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(effectiveCulture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return Redirect("/");
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadHelpDocumentConfig(string? savedfileNAme = null, string? originalfileNAme = null)
        {
            string safeSavedName = Path.GetFileName(savedfileNAme?.Trim() ?? string.Empty);
            if (string.IsNullOrWhiteSpace(safeSavedName))
            {
                return NotFound("Help document not specified.");
            }

            string webRoot = _webHostEnvironment.WebRootPath
                ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
            var savedFilePAth = Path.Combine(webRoot, "HelpDocuments", safeSavedName);
            if (!System.IO.File.Exists(savedFilePAth))
            {
                return NotFound("Help document not found.");
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(savedFilePAth, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            string downloadName = !string.IsNullOrWhiteSpace(originalfileNAme)
                ? Path.GetFileName(originalfileNAme.Trim())
                : safeSavedName;
            return File(memory, StringFunctions.GetMimeType(Path.GetExtension(safeSavedName)), downloadName);
        }

    }
}