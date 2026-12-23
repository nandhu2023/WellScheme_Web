using BAL;
using DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Operations;
using Model;
using Model.Constants;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using TAHDCO.Models;
using TAHDCO.Services;
using TAHDCO.SessionExtensions;
using Utils;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace TAHDCO.Controllers
{
    public class SettingsController : BaseController
    {
        private readonly string _ConnectionString;
        private readonly IConfiguration _config;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SettingsController(IConfiguration config, IWebHostEnvironment webHostEnvironment, IHostingEnvironment hostingEnvironment)
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
            _config = config;
            _webHostEnvironment = webHostEnvironment;

            _hostingEnvironment = hostingEnvironment;
        }


        public IActionResult Index()
        {
            return View();
        }

        #region Configuration
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult ConfigurationIndex(int Id = 0)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                ConfigurationModel model = new ConfigurationModel();
                model = _settingsBAL.SetConfigurationFormData(model, Id, setDropdownValues: true);
                ViewBag.SchemeIconCategoryId = _settingsBAL.GetCategoryIdByCode(CategoryCodes.SchemeIconCode);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfigurationIndex(ConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (ModelState.IsValid)
                {
                    int res = _settingsBAL.SaveConfiguration(model);
                    return Json(res);
                }
                else
                {
                    return Json(0);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult GetConfigurationById(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                ConfigurationModel model = new ConfigurationModel();
                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                model = _settingsBAL.SetConfigurationFormData(model, Id);
                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult DeleteConfigurationById(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));

                // Scheme Icons: do not delete an icon that a scheme group still uses (returns the message instead of 1/0)
                ConfigurationModel? config = _settingsBAL.GetConfigurationList(Id: Id).FirstOrDefault();
                int iconCategoryId = _settingsBAL.GetCategoryIdByCode(CategoryCodes.SchemeIconCode);
                if (config != null && iconCategoryId > 0 && config.CategoryId == iconCategoryId)
                {
                    List<string> usedBy = _settingsBAL.GetSchemeGroupList()
                        .Where(g => string.Equals(g.IconName, config.Value, StringComparison.OrdinalIgnoreCase))
                        .Select(g => g.GroupName)
                        .ToList();
                    if (usedBy.Count > 0)
                    {
                        return Json("This icon is used by scheme group: " + string.Join(", ", usedBy) + ". Change the icon of that group first.");
                    }
                }

                return Json(_settingsBAL.DeleteConfiguration(Id));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        /// <summary>
        /// Configuration -> General -> Scheme Icons: saves the image into wwwroot/SchemeGroupIcons
        /// (the folder the home page and the Scheme Group page read icons from) and adds it to the list.
        /// </summary>
        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadSchemeIcon(IFormFile? file)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                int iconCategoryId = _settingsBAL.GetCategoryIdByCode(CategoryCodes.SchemeIconCode);
                if (iconCategoryId <= 0)
                {
                    return Json(new { success = false, message = "The Scheme Icons category is not set up in the database." });
                }
                if (file == null || file.Length == 0)
                {
                    return Json(new { success = false, message = "Please select an image." });
                }
                if (file.Length > 5 * 1024 * 1024)
                {
                    return Json(new { success = false, message = "File size exceeds the 5MB limit." });
                }

                string ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
                string[] allowed = { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".svg" };
                if (!allowed.Contains(ext))
                {
                    return Json(new { success = false, message = "Unsupported file type. Allowed: " + string.Join(", ", allowed) });
                }

                byte[] head = new byte[16];
                int read;
                using (Stream s = file.OpenReadStream())
                {
                    read = await s.ReadAsync(head, 0, head.Length);
                }
                if (!LooksLikeImage(ext, head, read))
                {
                    return Json(new { success = false, message = "The file content does not match an image of type " + ext + "." });
                }

                // Keep the original name (readable in the dropdown); only letters, digits, space, - _ ( ) .
                string baseName = Path.GetFileNameWithoutExtension(file.FileName ?? "icon");
                baseName = new string(baseName.Where(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '_' || c == '(' || c == ')' || c == '.').ToArray()).Trim();
                if (string.IsNullOrEmpty(baseName)) { baseName = "icon"; }
                if (baseName.Length > 100) { baseName = baseName.Substring(0, 100); }

                string folder = Path.Combine(_hostingEnvironment.WebRootPath, "SchemeGroupIcons");
                Directory.CreateDirectory(folder);

                // Never overwrite an existing icon: add (1), (2), ... when the name is taken
                List<string> configured = _settingsBAL.GetParentGeneralConfigurationListByCode(CategoryCodes.SchemeIconCode)
                    .Select(x => x.Text ?? "").ToList();
                string fileName = baseName + ext;
                int n = 1;
                while (System.IO.File.Exists(Path.Combine(folder, fileName))
                       || configured.Any(x => string.Equals(x, fileName, StringComparison.OrdinalIgnoreCase)))
                {
                    fileName = baseName + " (" + n + ")" + ext;
                    n++;
                }

                using (FileStream fs = new FileStream(Path.Combine(folder, fileName), FileMode.CreateNew))
                {
                    await file.CopyToAsync(fs);
                }

                int res = _settingsBAL.SaveConfiguration(new ConfigurationModel
                {
                    Id = 0,
                    CategoryId = iconCategoryId,
                    Value = fileName,
                    Value_Ta = "",
                    SchemeId = -2,
                    Code = null
                });
                if (res <= 0)
                {
                    return Json(new { success = false, message = "Failed to save, Please try again!" });
                }
                return Json(new { success = true, fileName });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        private static bool LooksLikeImage(string ext, byte[] b, int n)
        {
            bool StartsWith(params byte[] sig) => n >= sig.Length && sig.Select((x, i) => b[i] == x).All(x => x);

            switch (ext)
            {
                case ".png": return StartsWith(0x89, 0x50, 0x4E, 0x47);
                case ".jpg":
                case ".jpeg": return StartsWith(0xFF, 0xD8, 0xFF);
                case ".gif": return StartsWith(0x47, 0x49, 0x46, 0x38);
                case ".webp": return n >= 12 && StartsWith(0x52, 0x49, 0x46, 0x46) && b[8] == 0x57 && b[9] == 0x45 && b[10] == 0x42 && b[11] == 0x50;
                case ".svg":
                    string text = System.Text.Encoding.UTF8.GetString(b, 0, n).TrimStart('﻿', ' ', '\r', '\n', '\t');
                    return text.StartsWith("<", StringComparison.Ordinal);
                default: return false;
            }
        }

        [HttpGet]
        public PartialViewResult ConfigurationList(int CategoryId = 0, int SchemeId = 0, bool IsGeneral = false)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<ConfigurationModel> list = _settingsBAL.GetConfigurationList(CategoryId: CategoryId, SchemeId: SchemeId, IsGeneral: IsGeneral);
                int iconCategoryId = _settingsBAL.GetCategoryIdByCode(CategoryCodes.SchemeIconCode);
                ViewBag.IsSchemeIcon = iconCategoryId > 0 && CategoryId == iconCategoryId;
                return PartialView(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult GetDistrictListbyCode(string Categorycode, int SchemeId = 0, bool IsGeneral = true)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                StatusBAL _settingsBAL = new StatusBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> model = _settingsBAL.Settings_GetDropdownListbyCode(Categorycode, 0, 1, -2);
                 model.RemoveAll(x => x.Value == "");
                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public List<SelectListItem> GetCategorySelectList(bool IsChild = false, bool IsGeneral = false)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> list = _settingsBAL.GetCategorySelectList(IsVisible: true, IsChild: IsChild, IsGeneral: IsGeneral);
                return list;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult VerifyConfigurationValue(int Id, int CategoryId, string Value, int SchemeId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (!_settingsBAL.CheckConfigurationDuplicatValue(Id, CategoryId, Value, SchemeId))
                {
                    return Json($"Value ({Value}) is already in use.");
                }
                return Json(true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [AcceptVerbs("GET", "POST")]
        public IActionResult VerifyConfigurationCode(int Id, int CategoryId, string Code, int SchemeId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (!_settingsBAL.CheckConfigurationDuplicatCode(Id, CategoryId, Code, SchemeId))
                {
                    return Json($"Code ({Code}) is already in use.");
                }
                return Json(true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion Configuration

        #region Dependent Configuration
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult DependentConfigurationIndex(int Id = 0)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                DependentConfigurationModel model = new DependentConfigurationModel();
                model = _settingsBAL.SetDependentConfigurationFormData(model, Id, setDropdownValues: true);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DependentConfigurationIndex(DependentConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (ModelState.IsValid)
                {
                    int res = _settingsBAL.SaveDependentConfiguration(model);
                    return Json(res);
                }
                else
                {
                    return Json(0);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult GetDependentConfigurationById(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                DependentConfigurationModel model = new DependentConfigurationModel();
                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                model = _settingsBAL.SetDependentConfigurationFormData(model, Id);
                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult GetCategorysParentConfigurationSelectList(int CategoryId, int SchemeId = 0)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> list = _settingsBAL.GetCategorysParentConfigurationSelectList(CategoryId, SchemeId);
                return Json(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult DeleteDependentConfigurationById(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                return Json(_settingsBAL.DeleteDependentConfiguration(Id));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public PartialViewResult DependentConfigurationList(int CategoryId = 0, int SchemeId = 0, int ConfigurationId = 0, bool IsGeneral = false)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<DependentConfigurationModel> list = _settingsBAL.GetDependentConfiguration(CategoryId: CategoryId, SchemeId: SchemeId, ConfigurationId: ConfigurationId, IsGeneral: IsGeneral);
                return PartialView(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult LoadParentCategory(int CategoryId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                ConfigCategoryModel model = new ConfigCategoryModel();
                model = _settingsBAL.LoadParentCategory(CategoryId);
                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult GetCategoryById(int CategoryId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                ConfigCategoryModel model = new ConfigCategoryModel();
                model = _settingsBAL.GetCategoryById(CategoryId);
                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [AcceptVerbs("GET", "POST")]
        public IActionResult VerifyDependentConfigurationValue(int Id, int CategoryId, string Value, int ConfigurationId, int SchemeId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (!_settingsBAL.CheckDependentConfigurationDuplicatValue(Id, CategoryId, Value, ConfigurationId, SchemeId))
                {
                    return Json($"Value ({Value}) is already in use.");
                }
                return Json(true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [AcceptVerbs("GET", "POST")]
        public IActionResult VerifyDependentConfigurationCode(int Id, int CategoryId, string Code, int ConfigurationId, int SchemeId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (!_settingsBAL.CheckDependentConfigurationDuplicatCode(Id, CategoryId, Code, ConfigurationId, SchemeId))
                {
                    return Json($"Code ({Code}) is already in use.");
                }
                return Json(true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion Dependent Configuration

        #region Document
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult DocumentConfigurationIndex(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                var model = _settingsBAL.SetDocumentConfigurationFormData(Id);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DocumentConfigurationIndex(DocumentConfigurationModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                    SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                    int res = _settingsBAL.SaveDocumentConfiguration(model);
                    return Json(res);
                }
                else
                {
                    return Json(0);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult DeleteDocumentConfigurationById(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                return Json(_settingsBAL.DeleteDocumentConfiguration(Id));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public PartialViewResult DocumentConfigurationList(int SchemeId = 0)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<DocumentConfigurationModel> list = _settingsBAL.GetDocumentConfigurationList(SchemeId);
                return PartialView(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult GetDocumentConfigurationById(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                var model = _settingsBAL.SetDocumentConfigurationFormData(Id);
                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion Document

        #region Document Mapping
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult DocumentMapping(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                var model = _settingsBAL.GetDocumentMappingById(Id);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DocumentMapping(DocumentMapping model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (ModelState.IsValid)
                {
                    int res = _settingsBAL.SaveDocumentMapping(model);
                    return Json(res);
                }
                else
                {
                    return Json(0);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult GetDocumentMappingById(int IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var model = _settingsBAL.GetDocumentMappingById(IdString);
                if (model != null && model.AcceptedDocuments != null)
                {
                    return Json(string.Join(",", model.AcceptedDocuments?.Select(n => n.ToString()).ToArray()));
                }
                else
                {
                    return Json("");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion

        #region Scheme Configuration
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult SchemeConfigurationIndex(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                SchemeConfigurationModel model = new SchemeConfigurationModel();
                model.SchemeList = _settingsBAL.GetSchemeSelectList();
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SchemeConfigurationIndex(SchemeConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (ModelState.IsValid)
                {
                    int res = _settingsBAL.SaveSchemeConfiguration(model);
                    return Json(res);
                }
                else
                {
                    return Json(0);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult SchemeConfigurationForm(int IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                StatusBAL _statusBAL = new StatusBAL(_ConnectionString, CurrentUserId);

                var model = _settingsBAL.GetSchemeConfigurationById(IdString);
                List<ConfigStatusModel> statusList = _statusBAL.GetStatusList(IdString);
                if (statusList.Count > 0)
                {
                    model.SchemeList = statusList.Select(x => new SelectListItem()
                    {
                        Value = x.Id.ToString(),
                        Text = x.StatusName
                    }).ToList();
                }
                else
                {
                    model.SchemeList = new List<SelectListItem>();
                }

                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion

        #region Role
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult RoleConfigurationIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> SchemeSelectList = _settingsBAL.GetSchemeSelectList();
                SchemeSelectList.ForEach(x =>
                {
                    x.Value = EncryptDecrypt.Encrypt(x.Value);
                });

                return View(SchemeSelectList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        [HttpGet]
        public PartialViewResult RoleConfigurationForm(string SchemeIdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                int SchemeId = Convert.ToInt32(EncryptDecrypt.Decrypt(SchemeIdString));

                RoleFormModel model = _settingsBAL.GetRolePrivilegeFormData(SchemeId);

                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public int RoleConfigurationForm(RoleFormModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (model.Privillage != null)
                {
                    return _settingsBAL.SaveRolePrivileges(model.Privillage);
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        #endregion Role

        #region Bank
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult BankIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> list = new List<SelectListItem>();
                list.Add(new SelectListItem() { Text = "Bank", Value = "" });
                list.AddRange(_settingsBAL.GetParentGeneralConfigurationListByCode("BANK"));
                return View(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public BranchConfigurationModel GetBranchById(int BranchId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                BranchConfigurationModel model = _settingsBAL.GetBranchInfo(BranchId);

                return model;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public PartialViewResult GetBranch(int BankId, int BranchId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                BranchConfigurationModel model = _settingsBAL.GetBranchInfo(BranchId);
                model.BankId = BankId;
                model.BranchId = BranchId;

                return PartialView("BranchInfo", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult BranchSave(BranchConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                int Id = _settingsBAL.SaveBankBranch(model);
                if (Id > 0)
                {
                    TempData["SuccessMsg"] = "Saved Successfully";
                }
                else
                {
                    TempData["ErrorMsg"] = "Failed to Save, Please try again!";
                }
                return RedirectToAction("BankIndex");
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        #endregion Bank

        #region Loan
        [Authorize(Roles = "USER")]
        public IActionResult LoanCalculationIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                LoanCalculationConfigurationModel model = new LoanCalculationConfigurationModel();
                model.SchemeList = _settingsBAL.GetSchemeSelectList();
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult LoanCalculationList(int Id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                return PartialView(_settingsBAL.GetLoanCofigListBySchemeId(Id));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult LoanCalculationForm(int id, int schemeid)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                return PartialView(_settingsBAL.GetLoanCofigurationById(id, schemeid));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost()]
        public IActionResult GetLoanCalculationForm(LoanCalculationConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                if (GetValidFromToExists(model))
                {
                    return Json(-2);
                }
                else
                {
                    return Json(_settingsBAL.SaveLoanCofiguration(model));
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult LoanCalculationRangeList(int id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                return PartialView(_settingsBAL.GetLoanRangeCofigListByLoanCofigId(id));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult LoanCalculationRangeView(int id, int configid, int schemeid)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                var model = _settingsBAL.GetLoanRangeCofigbyId(id, configid, schemeid);
                if (model != null)
                {
                    model.PaymentIntervalList = new List<SelectListItem>
                    {
                        new SelectListItem { Text = "Select", Value = "" },
                        new SelectListItem { Text = "Monthly", Value = "MONTHLY" },
                        new SelectListItem { Text = "Quarterly", Value = "QUARTERLY" },
                        new SelectListItem { Text = "Half-Yearly", Value = "HALF-YEARLY" },
                        new SelectListItem { Text = "Yearly", Value = "YEARLY" },
                    };
                    model.GenderList = new List<SelectListItem>
                    {
                        new SelectListItem { Text = "Select", Value = "" },
                        new SelectListItem { Text = "Male", Value = "MALE" },
                        new SelectListItem { Text = "Female", Value = "FEMALE" },
                        new SelectListItem { Text = "Others", Value = "OTHERS" },
                    };
                }
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost()]
        public IActionResult LoanCalculationRangeView(LoanCalculationConfigInRangeModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                if (GetValidRangeChoosen(model.Id, model.LoanCalculationConfigurationId, model.LoanAmountRangeFrom, model.LoanAmountRangeTo, model.Gender))
                {
                    return Json(-2);
                }
                else
                {
                    return Json(_settingsBAL.SaveLoanCofigurationInRange(model));
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public bool GetValidFromToExists(LoanCalculationConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                return Convert.ToBoolean(_settingsBAL.GetValidFromToExists(model));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public bool GetValidRangeChoosen(int id, int configid, decimal from, decimal to, string gender)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                return Convert.ToBoolean(_settingsBAL.GetValidRangeChoosen(id, configid, from, to, gender));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public bool DeleteLoanDetails(int id, string type)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                return Convert.ToBoolean(_settingsBAL.DeleteLoanDetails(id, type));
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        #endregion Loan

        #region Scheme Group
        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult SchemeGroupIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                List<SchemeGroupModel> list = new List<SchemeGroupModel>();
                list = _settingsBAL.GetSchemeGroupList();
                return View(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult CreateSchemeGroup(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));
                SchemeGroupModel model = new SchemeGroupModel();

                if (Id > 0)
                {
                    model = _settingsBAL.GetSchemeGroupList(Id)[0];
                }

                model.IconList = GetIconSelectList(model.IconName);

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [Authorize(Roles = "USER")]
        [HttpPost]
        public IActionResult CreateSchemeGroup(SchemeGroupModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                int result = _settingsBAL.SaveSchemeGroup(model);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = "Group saved Successfully";
                    return RedirectToAction("SchemeGroupIndex");
                }
                else
                {
                    TempData["ErrorMsg"] = "Failed to Save group, Please try again!";
                    model.IconList = GetIconSelectList(model.IconName);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public int DeleteSchemeGroup(string IdString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                var Code = Utils.StringFunctions.DecodeText(IdString);
                SchemeGroupModel model = new SchemeGroupModel();
                return _settingsBAL.DeleteSchemeGroup(Code);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult VerifyGroupName(string GroupName, int GroupId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (_settingsBAL.CheckGroupNameExist(GroupName, GroupId) > 0)
                {
                    return Json($"Group Name {GroupName} is already in use.");
                }
                return Json(true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [AcceptVerbs("GET", "POST")]
        public IActionResult VerifyGroupCode(string GroupCode, int GroupId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (_settingsBAL.CheckGroupCodeExist(GroupCode, GroupId) > 0)
                {
                    return Json($"Group Code {GroupCode} is already in use.");
                }
                return Json(true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public List<SelectListItem> GetIconSelectList(string? currentIcon = null)
        {
            // Icons managed in Configuration -> General -> Scheme Icons
            int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
            SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
            if (_settingsBAL.GetCategoryIdByCode(CategoryCodes.SchemeIconCode) > 0)
            {
                List<SelectListItem> configured = _settingsBAL.GetParentGeneralConfigurationListByCode(CategoryCodes.SchemeIconCode)
                    .Where(x => !string.IsNullOrWhiteSpace(x.Text))
                    .GroupBy(x => x.Text, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new SelectListItem() { Text = g.Key, Value = g.Key })
                    .OrderBy(x => x.Text, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                // Keep the group's current icon selectable even if it was removed from the list,
                // so saving the group never changes its icon by accident.
                if (!string.IsNullOrWhiteSpace(currentIcon) && !configured.Any(x => string.Equals(x.Value, currentIcon, StringComparison.OrdinalIgnoreCase)))
                {
                    configured.Insert(0, new SelectListItem() { Text = currentIcon, Value = currentIcon });
                }
                return configured;
            }

            // Scheme Icons category not set up yet (database script not run): list the folder as before
            List<SelectListItem> IconList = new List<SelectListItem>();
            string location = Path.Combine(_hostingEnvironment.WebRootPath, "SchemeGroupIcons");
            List<string> filePathList = Directory.GetFiles(location)?.ToList() ?? new List<string>();

            if (filePathList.Count > 0)
            {
                foreach (string path in filePathList)
                {
                    string fileName = Path.GetFileName(path);
                    IconList.Add(new SelectListItem() { Text = fileName, Value = fileName });
                }
            }
            return IconList;
        }


        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult SchemeDetailIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                SchemeDetailFormModel model = new SchemeDetailFormModel();
                model = _settingsBAL.GetSchemeDetailModel();
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public int SaveSchemeDetailAndGroupMapping(SchemeDetailFormModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                if (model.SchemeDetails != null)
                {
                    _settingsBAL.SaveSchemeDetailAndGroupMapping(model);
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion Scheme Group

        #region Infographic

        [HttpGet]
        public IActionResult InfographicIndex()
        {
            try
            {

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> isleaf = new List<SelectListItem> {
                    new SelectListItem { Text = "Select", Value = "" },
                    new SelectListItem { Text = "Yes", Value = "YES" },
                    new SelectListItem { Text = "No", Value = "NO" },
                    // new SelectListItem { Text = "Parent as Leaf", Value = "Parent as Leaf" } 
                };

                InfographicModel infographic = new InfographicModel();
                List<InfographicModel> model = _settingsBAL.GetInfographicsList();
                List<SelectListItem> List = new List<SelectListItem>();
                infographic.schemeLists = _settingsBAL.GetSchemeSelectList(false)?.Where(x => x.Value != "").ToList();
                infographic.isleafs = isleaf;

                if (model != null && model.Count > 0)
                {
                    //var parentnodes = model.Where(x => x.ParentId == 0).ToList();
                    //foreach (var node in parentnodes)
                    //{
                    //    getChildren(ref List, model, node);
                    //}
                    foreach (var item in model.Where(x => x.IsLeafNode == false))
                    {
                        if (!item.IsLeafNode)
                        {
                            List.Add(new SelectListItem { Text = item.NodeName, Value = item.InfographicId.ToString() });
                        }
                    }

                }

                infographic.Nodes = List;
                return View(infographic);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        private List<SelectListItem> getChildren(ref List<SelectListItem> list, List<InfographicModel> model, InfographicModel node)
        {
            var optionGroup = new SelectListGroup() { Name = node.NodeName.ToString(), Disabled = false, };

            var childrenNodes = model.Where(x => x.ParentId == node.InfographicId).ToList();
            if (childrenNodes != null && childrenNodes.Count > 0)
            {
                list.Add(new SelectListItem { Text = "Parent -" + node.NodeName, Value = node.InfographicId.ToString(), Group = optionGroup });
                foreach (var child in childrenNodes)
                {
                    var grandchildren = model.Where(x => x.ParentId == child.InfographicId).ToList();
                    if (grandchildren != null && grandchildren.Count > 0)
                    {
                        getChildren(ref list, model, child);
                    }
                    else
                    {
                        list.Add(new SelectListItem { Text = child.NodeName, Value = child.InfographicId.ToString(), Group = optionGroup, Disabled = child.IsLeafNode });
                    }
                }
            }
            else
            {
                list.Add(new SelectListItem { Text = node.NodeName, Value = node.InfographicId.ToString(), Disabled = node.IsLeafNode });
            }

            return list;
        }

        [HttpGet]
        public IActionResult InfographicList()
        {
            try
            {

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<InfographicModel> model = _settingsBAL.GetInfographicsList();
                var schemeLists = _settingsBAL.GetSchemeSelectList(false)?.Where(x => x.Value != "");
                if (model != null && model.Count > 0)
                {
                    foreach (var item in model)
                    {
                        item.schemes = string.Join(',', schemeLists.Where(x => item.SchemeIds != null ? item.SchemeIds.Contains(x.Value) : false).Select(y => y.Text).ToList());
                    }
                }
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult GetInfographicsById(int id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                InfographicModel model = _settingsBAL.GetInfographicsById(id);

                List<SelectListItem> list = new List<SelectListItem>();
                List<InfographicModel> listmodel = _settingsBAL.GetInfographicsList();

                if (listmodel != null && listmodel.Count > 0)
                {
                    foreach (var node in listmodel.Where(x => x.IsLeafNode == false || (x.IsLeafNode == true && x.IsParentasLeaf == true)))
                    {
                        list.Add(new SelectListItem { Text = node.NodeName, Value = node.InfographicId.ToString(), Disabled = node.InfographicId != model.ParentId });
                    }
                }
                if (model.ParentId == 0)
                {
                    model.ParentId = id;
                    var d = list.Where(x => x.Value == id.ToString()).FirstOrDefault();
                    if (d != null)
                        d.Disabled = false;
                }
                model.Nodes = list;
                model.IsLeafnodeString = model.IsLeafNode && model.IsParentasLeaf ? "Parent as Leaf" : model.IsLeafNode ? "YES" : "NO";

                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult GetInfographicsByPrentId(int parentId, bool isLeaf)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<InfographicModel> model = _settingsBAL.GetInfographicsListByParentId(parentId, isLeaf);

                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult DeleteInfographicsById(int id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                int model = _settingsBAL.DeleteInfographicsById(id);

                return Json(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult InfographicSave(InfographicModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                model.IsLeafNode = (model.IsLeafnodeString == "YES" || model.IsLeafnodeString == "Parent as Leaf") ? true : false;
                model.IsParentasLeaf = model.IsLeafNode && model.IsFromGroup ? true : false;

                int Id = _settingsBAL.InfographicSave(model);
                if (Id > 0)
                {
                    TempData["SuccessMsg"] = "Saved Successfully";
                }
                else
                {
                    TempData["ErrorMsg"] = "Failed to Save, Please try again!";
                }
                return Json(Id);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult GetInfographicList()
        {

            int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
            SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

            InfographicModel infographic = new InfographicModel();
            List<InfographicModel> model = _settingsBAL.GetInfographicsList();
            List<SelectListItem> List = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };

            if (model != null && model.Count > 0)
            {
                foreach (var item in model.Where(x => x.IsLeafNode == false))
                {
                    List.Add(new SelectListItem { Text = item.NodeName, Value = item.InfographicId.ToString() });
                }
            }

            infographic.Nodes = List;
            return Json(List);
        }
        #endregion

        #region Common
        public DomainSubDomainModel GetDomainSubDomainByTrade(int tradeId)
        {
            int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
            SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
            return _settingsBAL.GetDomainSubDomainByTrade(tradeId);
        }
        #endregion

        #region Subsidy Configuration

        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult SubsidyIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SchemeSubsidyConfigurationModel> model = _settingsBAL.GetSubsidyConfiguration(0, 0);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public SchemeSubsidyConfigurationModel GetSubsidyConfigurationById(int schemeId, int communityId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                SchemeSubsidyConfigurationModel? model = _settingsBAL.GetSubsidyConfigurationById(schemeId, communityId);

                return model;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult SubsidyConfigurationSave(int id, decimal subsidycost, decimal subsidypercentage)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                SchemeSubsidyConfigurationModel model = new SchemeSubsidyConfigurationModel();
                model.Id = id;
                model.SubsidyCost = subsidycost;
                model.SubsidyPercentage = subsidypercentage;

                int Id = _settingsBAL.SubsidyConfigurationSave(model);
                return Json(Id);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        #endregion

        #region FTPS Configuration
        [Authorize(Roles = "USER")]


        [HttpGet]
        public IActionResult FtpsIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                List<FtpsConfigurationModel> list = new List<FtpsConfigurationModel>();
                list = _settingsBAL.GetFtpsList();
                return View(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult CreateAndUpdateFtps(string IdString)
        {

            try
            {

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                FtpsConfigurationModel model = new FtpsConfigurationModel();
                var Id = Convert.ToInt32(Utils.StringFunctions.DecodeText(IdString));

                if (Id > 0)
                {
                    model = _settingsBAL.GetFtpsList(Id)[0];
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
        public IActionResult CreateAndUpdateFtps(FtpsConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                int result = _settingsBAL.CreateAndUpdateFtps(model);
                if (result == -1)
                {
                    TempData["ErrorMsg"] = "Ftps Not Create Because Horse Power value is already Avalaible";
                    return RedirectToAction("FtpsIndex");
                }
                else if (result > 0)
                {
                    TempData["SuccessMsg"] = "Ftps Created Successfully";
                    return RedirectToAction("FtpsIndex");
                }
                else
                {
                    TempData["ErrorMsg"] = "Failed to Create Ftps, Please try again!";

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult DeleteFtps(int Id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                bool result = _settingsBAL.DeleteFtps(Id);
                if (result)
                {
                    TempData["SuccessMsg"] = "Ftps Deleted Successfully";
                    return RedirectToAction("SchemeGroupIndex");
                }
                else
                {
                    TempData["ErrorMsg"] = "Failed to Delete Ftps, Please try again!";

                    return View(Id);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion

        #region General Configuration

        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult GeneralConfigurationIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                List<GeneralConfigurationModel> list = _settingsBAL.GetGeneralConfig();
                list.ForEach(x =>
                {
                    if (x.ConfigKey == GeneralConfigConstants.InterestSubsidyPercentageKey)
                    {
                        x.ConfigName = "Interest Subsidy Percentage";
                    }
                    else if (x.ConfigKey == GeneralConfigConstants.UrbanDistrictKey)
                    {
                        x.ConfigName = "Urban Districts";
                    }
                    else if (x.ConfigKey == GeneralConfigConstants.RuralDistrictKey)
                    {
                        x.ConfigName = "Rural Districts";
                    }
                });

                // Branding rows are edited in their own sections; the existing rows keep the original editor.
                GeneralConfigurationPageModel model = new GeneralConfigurationPageModel()
                {
                    SchemeRules = list.Where(x => !GeneralConfigCatalog.IsBrandingKey(x.ConfigKey)).ToList(),
                    Branding = new AppGeneralSettings(list),
                    CanEditBranding = HttpContext.Session.GetCurrentUser()?.IsSuperAdmin ?? false
                };
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        [HttpPost]
        public int SaveGeneralConfigurationIndex(GeneralConfigurationModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                // Branding rows are saved only through the validated, Super Admin-only branding actions.
                string? rowKey = _settingsBAL.GetGeneralConfig().FirstOrDefault(x => x.Id == model.Id)?.ConfigKey;
                if (GeneralConfigCatalog.IsBrandingKey(rowKey))
                {
                    return 0;
                }

                int Id = _settingsBAL.SaveGeneralConfig(model);
                return Id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        // ---- Branding (company / application identity, logos, footer, landing page, theme) ----
        // Only Super Admin users may change branding values.

        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveBrandingSetting(string configKey, string? configValue, [FromServices] IGeneralConfigurationService generalConfigService)
        {
            try
            {
                if (!(HttpContext.Session.GetCurrentUser()?.IsSuperAdmin ?? false))
                {
                    return Json(new { success = false, message = "Only Super Admin can change branding settings." });
                }
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                string? error = generalConfigService.SaveSetting(configKey, configValue, CurrentUserId);
                return Json(new { success = error == null, message = error ?? "Saved successfully." });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return Json(new { success = false, message = "Failed to save, please try again." });
            }
        }

        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAllBrandingSettings(Dictionary<string, string?> values, [FromServices] IGeneralConfigurationService generalConfigService)
        {
            try
            {
                if (!(HttpContext.Session.GetCurrentUser()?.IsSuperAdmin ?? false))
                {
                    return Json(new { success = false, message = "Only Super Admin can change branding settings." });
                }
                values ??= new Dictionary<string, string?>();

                // Validate everything first so that nothing is saved when one value is invalid.
                List<string> errors = new List<string>();
                foreach (KeyValuePair<string, string?> item in values)
                {
                    GeneralConfigField? field = GeneralConfigCatalog.Find(item.Key);
                    if (field == null || field.FieldType == GeneralConfigFieldType.Image)
                    {
                        continue; // images are saved by upload / remove only
                    }
                    string value = (item.Value ?? string.Empty).Trim();
                    string? error = GeneralConfigCatalog.Validate(field, field.FieldType == GeneralConfigFieldType.Color ? value.ToLowerInvariant() : value);
                    if (error != null) errors.Add(error);
                }
                if (errors.Count > 0)
                {
                    return Json(new { success = false, message = string.Join(" ", errors) });
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                AppGeneralSettings current = generalConfigService.GetSettings();
                int saved = 0;
                foreach (KeyValuePair<string, string?> item in values)
                {
                    GeneralConfigField? field = GeneralConfigCatalog.Find(item.Key);
                    if (field == null || field.FieldType == GeneralConfigFieldType.Image)
                    {
                        continue;
                    }
                    // Only changed values are written, so unrelated rows keep their audit information.
                    if (string.Equals(current.Raw(field.Key), (item.Value ?? string.Empty).Trim(), StringComparison.Ordinal))
                    {
                        continue;
                    }
                    string? error = generalConfigService.SaveSetting(field.Key, item.Value, CurrentUserId);
                    if (error != null)
                    {
                        return Json(new { success = false, message = error });
                    }
                    saved++;
                }
                return Json(new { success = true, message = saved == 0 ? "No changes to save." : $"{saved} setting(s) saved successfully." });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return Json(new { success = false, message = "Failed to save, please try again." });
            }
        }

        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadBrandingImage(string configKey, IFormFile? file, [FromServices] IGeneralConfigurationService generalConfigService)
        {
            try
            {
                if (!(HttpContext.Session.GetCurrentUser()?.IsSuperAdmin ?? false))
                {
                    return Json(new { success = false, message = "Only Super Admin can change branding settings." });
                }
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                (string? error, string? url) = await generalConfigService.UploadBrandingFileAsync(file, configKey, CurrentUserId);
                return Json(new { success = error == null, message = error ?? "Uploaded successfully.", url });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return Json(new { success = false, message = "Upload failed, please try again." });
            }
        }

        [Authorize(Roles = "USER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveBrandingImage(string configKey, [FromServices] IGeneralConfigurationService generalConfigService)
        {
            try
            {
                if (!(HttpContext.Session.GetCurrentUser()?.IsSuperAdmin ?? false))
                {
                    return Json(new { success = false, message = "Only Super Admin can change branding settings." });
                }
                GeneralConfigField? field = GeneralConfigCatalog.Find(configKey);
                if (field == null || field.FieldType != GeneralConfigFieldType.Image)
                {
                    return Json(new { success = false, message = "Unknown image configuration key." });
                }
                if (field.IsMandatory)
                {
                    return Json(new { success = false, message = $"{field.Label} is mandatory. Upload a new image to replace it." });
                }
                // The image file itself is kept on disk; only the configuration value is cleared.
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                string? error = generalConfigService.SaveSetting(field.Key, string.Empty, CurrentUserId);
                return Json(new { success = error == null, message = error ?? "Removed successfully." });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return Json(new { success = false, message = "Failed to remove, please try again." });
            }
        }

        #endregion General Configuration

        #region Help Document Configuration

        public IActionResult HelpDocumentConfigIndex()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                var sd = _settingsBAL.GetHelpDocumentConfig(new ConfigHelpDocumentModel { });
                sd.DocTypeSelectList = new List<SelectListItem>() {
                    new SelectListItem { Text = "Select", Value = ""},
                    new SelectListItem { Text = "General", Value = "GENERAL"},
                    new SelectListItem { Text = "Schemes", Value = "SCHEME"},
                    new SelectListItem { Text = "Roles", Value = "ROLE"},
                };

                sd.RoleSelectList = new();
                sd.RoleSelectList = new List<SelectListItem>() {
                    new SelectListItem { Text = "Select", Value = ""},
                };
                sd.RoleList?.ForEach(x =>
                {
                    sd.RoleSelectList.Add(new SelectListItem { Text = x.String_Key, Value = x.Int_Value.ToString() });
                });
                sd.SchemeSelectList = new List<SelectListItem>() {
                    new SelectListItem { Text = "Select", Value = ""},
                };
                sd.SchemeList?.ForEach(x =>
                {
                    sd.SchemeSelectList.Add(new SelectListItem { Text = x.String_Key, Value = x.Int_Value.ToString() });
                });
                sd.GeneralTypeList = new List<SelectListItem>() {
                    new SelectListItem { Text = "Select", Value = ""},
                    new SelectListItem { Text = "Eligibility", Value = "1"},
                };
                sd.FileTypeSelectList = new List<SelectListItem>() {
                    new SelectListItem { Text = "Select", Value = ""},
                    new SelectListItem { Text = "Document", Value = "DOCUMENT"},
                    new SelectListItem { Text = "Video", Value = "VIDEO"},
                };



                return View(sd);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        //[RequestSizeLimit(1500 * 1024 * 1024)]
        //[DisableRequestSizeLimit]
        [RequestSizeLimit(long.MaxValue)]
        [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)]
        public async Task<int> saveHelpDocument(ConfigHelpDocumentModel config)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                int SavedRecordId = 0;

                if (config.filedata != null)
                {
                    string OriginalFileName = config.filedata?.FileName ?? "";
                    string etention = Path.GetExtension(config.filedata?.FileName ?? "");
                    string fileName = Guid.NewGuid().ToString() + etention;
                    var savedFilePAth = _webHostEnvironment.ContentRootPath + "wwwroot\\HelpDocuments";
                    string sWebRootFolder = savedFilePAth + "\\" + fileName;

                    if (config.filedata.Length > 0)
                    {
                        using (var stream = System.IO.File.Create(sWebRootFolder))
                        {
                            await config.filedata.CopyToAsync(stream);
                        }
                    }
                    config.SavedLocation = savedFilePAth;
                    config.OriginalFileName = OriginalFileName;
                    config.SavedFileName = fileName;
                }

                SavedRecordId = _settingsBAL.SaveHelpDocumentConfig(config);
                if (SavedRecordId > 0)
                {
                    TempData["SuccessMsg"] = "Saved Successfully";
                }
                else
                {
                    TempData["ErrorMsg"] = "Failed to Save, Please try again!";
                }

                return SavedRecordId;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult HelpDocumentConfigList(string docMainType = "", int docTypeId = 0, string fileType = "")
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                ConfigHelpDocumentViewModel sd = _settingsBAL.GetHelpDocumentConfig(new ConfigHelpDocumentModel { DocMainType = docMainType ?? "", DocTypeId = docTypeId, FileType = fileType ?? "" });

                return PartialView(sd.ConfigurationList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult HelpDocumentConfigbyId(int id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                ConfigHelpDocumentViewModel sd = _settingsBAL.GetHelpDocumentConfig(new ConfigHelpDocumentModel { Id = id });

                return Json(sd?.ConfigurationList?.FirstOrDefault());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult DeleteHelpDocumentConfig(int id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                ConfigHelpDocumentViewModel sdw = _settingsBAL.GetHelpDocumentConfig(new ConfigHelpDocumentModel { Id = id });
                bool sd = _settingsBAL.DeleteHelpDocumentConfig(id);
                if (sd)
                {
                    var savedFilePAth = _webHostEnvironment.ContentRootPath + "wwwroot\\HelpDocuments\\" + sdw?.ConfigurationList?.FirstOrDefault()?.SavedFileName;
                    if (System.IO.File.Exists(savedFilePAth))
                    {
                        System.IO.File.Delete(savedFilePAth);
                    }
                }
                return Json(sd);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadHelpDocumentConfig(string savedfileNAme, string originalfileNAme)
        {
            var savedFilePAth = _webHostEnvironment.ContentRootPath + "wwwroot\\HelpDocuments\\" + savedfileNAme;

            var memory = new MemoryStream();
            using (var stream = new FileStream(savedFilePAth, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            return File(memory, StringFunctions.GetMimeType(Path.GetExtension(savedfileNAme)), originalfileNAme);
        }
        #endregion Help Document Configuration

        #region Status Configuration
        public IActionResult SchemeStatusConfigurationForm()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                List<SelectListItem> SchemeList = _settingsBAL.GetSchemeSelectList();
                return View(SchemeList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public List<SchemeStatusMappingModel> GetSelectedStatusList(int schemeId)
        {
            try
            {
                List<string> disabledStatus = new List<string>() { "REJECTED", "SAVED", "SUBMITTED" };
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                List<SchemeStatusMappingModel> SchemeStatusList = _settingsBAL.GetAllStatusList(schemeId).Where(x => !disabledStatus.Contains(x.StatusCode) && !(x.SortOrder < 0)).ToList();
                
                return SchemeStatusList;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public PartialViewResult SchemeStatusConfigurationView(int SchemeId, List<int> statusIds)
        {
            try
            {
                List<string> disabledStatus = new List<string>() { "REJECTED", "SAVED", "SUBMITTED" };

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                List<SchemeStatusMappingModel> SchemeStatusList = _settingsBAL.GetAllStatusList(SchemeId);
                if (statusIds != null && statusIds.Count > 0)
                {
                    SchemeStatusList = SchemeStatusList.Where(x => statusIds.Contains(x.Id) || disabledStatus.Contains(x.StatusCode) || x.SortOrder < 0).OrderBy(o => o.SortOrder).ToList();
                    List<SchemeStatusMappingModel> new_statusList = SchemeStatusList.Where(x => x.MappingId == 0).ToList();
                    SchemeStatusList = SchemeStatusList.Where(x => x.MappingId > 0).OrderBy(o => o.SortOrder).ToList();
                    SchemeStatusList.AddRange(new_statusList);

                    int orderNum = SchemeStatusList.Where(x => disabledStatus.Contains(x.StatusCode) || x.SortOrder < 0).Select(y => y.SortOrder).Max() + 1;

                    SchemeStatusList.ForEach(x =>
                    {
                        if (disabledStatus.Contains(x.StatusCode) || x.SortOrder < 0)
                        {
                            x.IsDisabled = true;
                        }
                        else
                        {
                            x.SortOrder = orderNum;
                            orderNum++;
                        }
                    });
                }
                else
                {
                    SchemeStatusList = SchemeStatusList.Where(x => x.MappingId > 0).OrderBy(o => o.SortOrder).ToList();
                    SchemeStatusList.ForEach(x =>
                    {
                        if (disabledStatus.Contains(x.StatusCode) || x.SortOrder < 0)
                        {
                            x.IsDisabled = true;
                        }
                    });
                }

                return PartialView("SchemeStatusConfigurationView", SchemeStatusList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public int SchemeStatusOrderSave(string orderListString)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SchemeStatusOrderSaveModel>? list = JsonConvert.DeserializeObject<List<SchemeStatusOrderSaveModel>>(orderListString);
                if (list != null && list.Count > 0)
                {
                    _settingsBAL.Config_StatusMapping_Delete(list);

                    list.ForEach(x =>
                    {
                        _settingsBAL.Config_StatusMapping_Save(x);
                    });
                }

                return 1;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public int SaveSchemeStatusList(List<int> statusIds, int SchemeId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                return 1;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion Status Configuration

    }






}
