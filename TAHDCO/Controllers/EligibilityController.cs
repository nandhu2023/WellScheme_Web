using BAL;
using DAL;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Serilog;
using System.Security.Claims;
using TAHDCO.SessionExtensions;
using Utils;
using Model.Master;  // adjust namespace if needed

namespace TAHDCO.Controllers
{
    public class EligibilityController : Controller
    {
        private readonly EligibilityBAL _eligibilityBAL;
        private readonly SettingsBAL _settingsBAL;
        private readonly SettingsDAL _settingsDAL;
        private readonly SchemeBAL _schemeBAL;
        private readonly LoginBAL _loginBAL;
        private readonly EDPBAL _edPBAL;
        private readonly SMSConfiguration _smsConfig = new SMSConfiguration();
        private readonly string _connectionString;
        private readonly ILogger<EligibilityController>? _logger;


        //private RoleManager<IdentityRole> roleManager;
        public EligibilityController(IConfiguration config , ILogger<EligibilityController>? logger)
        {
            config.GetSection("SMS").Bind(_smsConfig);

            _eligibilityBAL = new EligibilityBAL(config.GetConnectionString("DefaultConnection"), 1);
            _settingsBAL = new SettingsBAL(config.GetConnectionString("DefaultConnection"), 1);
            _schemeBAL = new SchemeBAL(config.GetConnectionString("DefaultConnection"), 1);
            _settingsDAL = new SettingsDAL(config.GetConnectionString("DefaultConnection"), 1);
            _edPBAL = new EDPBAL(config.GetConnectionString("DefaultConnection"), 1);
            _loginBAL = new LoginBAL(config.GetConnectionString("DefaultConnection"));
            _connectionString = config.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        public IActionResult Index(string model2String = "", int Id = 0, string g = "")
        {
            try
            {
                EligibilityCriteriaModel model2 = new EligibilityCriteriaModel();


                string? esevairefJson = HttpContext.Session.GetString("EsevairefModel");

                if (!string.IsNullOrEmpty(esevairefJson))
                {
                    var esevairefModel = JsonConvert.DeserializeObject<esevairefModel>(esevairefJson);
                    if (esevairefModel != null)
                    {
                        model2.UserId = esevairefModel.UserId ?? model2.UserId;
                        model2.Password = esevairefModel.Password ?? model2.Password;
                        model2.OprCode = esevairefModel.OprCode ?? model2.OprCode;
                        model2.UniqueId = esevairefModel.UniqueId ?? model2.UniqueId;
                        model2.REQID = esevairefModel.REQID ?? model2.REQID;
                        model2.ServiceID = esevairefModel.ServiceID ?? model2.ServiceID;
                        model2.DepartmentID = esevairefModel.DepartmentID ?? model2.DepartmentID;
                        model2.CentreCode = esevairefModel.CentreCode ?? model2.CentreCode;
                        model2.CentreType = esevairefModel.CentreType ?? model2.CentreType;
                        model2.Checksum = esevairefModel.Checksum ?? model2.Checksum;
                    }
                }
              
                var models = _eligibilityBAL.GetConfigurationDetailsById(model2);
                var documents = _settingsBAL.GetDocumentConfigurationList(model2.SchemeId);
                var sche = _settingsBAL.GetSchemeConfigurationById(model2.SchemeId);

                models.schemeConfigurationList = Checkeligibility(model2, false);
                models.DocumentList = documents.Where(w => w.IsRequired)
                                               .DistinctBy(x => x.DocumentCategory)
                                               .ToList();
                models.SchemeId = model2.SchemeId;

                if (sche != null)
                {
                    model2.SchemeCode = sche.SchemeCode;
                    model2.SchemeId = 0;
                }

                if (!string.IsNullOrEmpty(model2.GroupCode) || !string.IsNullOrEmpty(g))
                {
                    string groupCodeToUse = !string.IsNullOrEmpty(model2.GroupCode)
                        ? model2.GroupCode
                        : g;

                    SchemeGroupModel group = _settingsBAL.GetSchemeGroupList(0)
                        ?.Find(x => x.GroupCode == groupCodeToUse) ?? new SchemeGroupModel();

                    model2.GroupName = group.GroupName ?? "";
                    model2.GroupNameTamil = string.IsNullOrWhiteSpace(group.GroupNameTamil) ? (group.GroupName ?? "") : group.GroupNameTamil;
                    model2.GroupId = group.GroupId;

                    InfographicModel infoGraphicModel = _settingsBAL.GetInfographicsRecordByGroupId(group.GroupId);
                    model2.InfoGraphicId = infoGraphicModel.InfographicId;
                    model2.IsLeafe = infoGraphicModel.IsLeafNode;
                }
                SetAgeLimits(model2);

                return View(model2);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        [HttpPost]
        public IActionResult Index(EligibilityCriteriaModel model)
        {
            try
            {
                var list = Checkeligibility(model, true);

                List<string> errormsg = new List<string>();
                int res = _eligibilityBAL.IsApplicationCanbeSubmitted(model.SchemeId);

                if (model.SchemeId > 0 && list.Count > 0 && Convert.ToInt32(list[0].SchemeId) > 0 && res == 1)
                {
                    // SchemeId~AppNumber~isview~IsApplicantAccess~IsApproveAccess
                    var qString = Utils.StringFunctions.EncodeText(model.SchemeId.ToString() + "~" + "" + "~" + "False" + "~" + "True" + "~" + "False");

                    string IsSanitaryworker = model.IsSanitaryWorkerScheme.Contains("YES") ? "True" : "False";
                    string IsAvailedAnyAssistance = model.IsAlreadyAvailed.Contains("YES") ? "True" : "False";

                    model.ValidationGuid = Guid.NewGuid();
                    // District ~ IsSanitaryworker ~ IsAvailedAnyAssistance ~ RefNo ~ Gender ~ Religion ~ Community
                    var qString2 = Utils.StringFunctions.EncodeText(model.District.ToString() + "~" + IsSanitaryworker + "~" + IsAvailedAnyAssistance + "~" + model.RefNo + "~" + model.Gender + "~" + model.Religion + "~" + model.Caste + "~" + model.DateofBirth + "~" + model.Age + "~" + model.NoOfMembersinSHG + "~" + model.ValidationGuid.ToString());

                    string qstring3 = EncryptDecrypt.Encrypt(qString + "~" + qString2);
                    return RedirectToAction("Validation", "Eligibility", new
                    {
                        q = qstring3,
                        Data = JsonConvert.SerializeObject(model)
                    });

                }
                else
                {
                    var daatas = _eligibilityBAL.GetSchemeConfigurationById(0);
                    var schemedata = daatas.Where(e => model.SchemeId == e.SchemeId).FirstOrDefault();
                    if (res == -1)
                    {
                        errormsg.Add("Application reached maximum limit");
                    }
                    else if (res == -2)
                    {
                        errormsg.Add("Application reached maximum yearly limit");
                    }
                    else
                    {
                        if (schemedata != null)
                        {
                            if (!(schemedata.MinimumAge <= model.Age && schemedata.MaximumAge >= model.Age))
                            {
                                errormsg.Add("Age should be between " + schemedata.MinimumAge + " to " + schemedata.MaximumAge);
                            }
                        }
                        if (schemedata != null)
                        {
                            if (!(schemedata.MinimumNoOfMembers <= model.NoOfMembersinSHG && schemedata.MaximumNoOfMembers >= model.NoOfMembersinSHG))
                            {
                                errormsg.Add("No of members should be between " + schemedata.MinimumNoOfMembers + " and " + schemedata.MaximumNoOfMembers);
                            }
                        }
                    }

                    ViewData["errorss"] = errormsg;

                    if (model.IsAlreadyAvailed.IndexOf("NO") != -1)
                    {
                        model.IsAlreadyAvailed = "NO";
                    }
                    else if (model.IsAlreadyAvailed.IndexOf("YES") != -1)
                    {
                        model.IsAlreadyAvailed = "YES";
                    }
                    if (model.IsSanitaryWorkerScheme.IndexOf("NO") != -1)
                    {
                        model.IsSanitaryWorkerScheme = "NO";
                    }
                    else if (model.IsSanitaryWorkerScheme.IndexOf("YES") != -1)
                    {
                        model.IsSanitaryWorkerScheme = "YES";
                    }

                    var models = _eligibilityBAL.GetConfigurationDetailsById(model);
                    var documents = _settingsBAL.GetDocumentConfigurationList(model.SchemeId);
                    var sche = _settingsBAL.GetSchemeConfigurationById(model.SchemeId);

                    models.schemeConfigurationList = Checkeligibility(model, false);
                    models.DocumentList = documents.Where(w => w.IsRequired == true).DistinctBy(x => x.DocumentCategory).ToList();
                    models.SchemeId = model.SchemeId;
                    if (sche != null)
                    {
                        model.SchemeCode = sche.SchemeCode;
                        model.SchemeId = 0;
                    }
                    if (!string.IsNullOrEmpty(model.GroupCode))
                    {
                        SchemeGroupModel group = _settingsBAL.GetSchemeGroupList(0)?.Find(x => x.GroupCode == model.GroupCode) ?? new SchemeGroupModel();
                        model.GroupName = group.GroupName ?? "";
                        model.GroupId = group.GroupId;
                        InfographicModel infoGraphicModel = _settingsBAL.GetInfographicsRecordByGroupId(group.GroupId);
                        model.InfoGraphicId = infoGraphicModel.InfographicId;
                        model.IsLeafe = infoGraphicModel.IsLeafNode;
                    }
                    SetAgeLimits(model);   // ADDED
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }


        [HttpPost]
        public string Check(EligibilityCriteriaModel model)
        {
            try
            {
                var list = Checkeligibility(model, false);
                return string.Join(",", list.Select(x => x.SchemeId).ToList());
                //return PartialView("SchemeInfographicView", list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public IActionResult LoadDrillDown(int parentId, bool isLeaf = false, string selectedSchemeIds = "", bool IsFirstLoad = false)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");

                List<InfographicModel> model = _settingsBAL.GetInfographicsListByParentId(parentId, isLeaf);
                var originalPageSchemeIds = model.Where(x => x.SchemeId > 0).Select(x => x.SchemeId).ToList();
                if (isLeaf)
                {
                    List<int> schemeList = selectedSchemeIds?.Split(',')?.Select(x => Convert.ToInt32(x))?.ToList() ?? new List<int>();
                    model = model.Where(x => schemeList.Contains(x.SchemeId)).ToList();
                }

                if (IsFirstLoad && isLeaf == false)
                {
                    List<int> NodeIds = new List<int>();

                    if (!string.IsNullOrEmpty(selectedSchemeIds) && model.Count > 0)
                    {
                        List<int> schemeList = selectedSchemeIds.Split(',')?.Select(x => Convert.ToInt32(x))?.ToList() ?? new List<int>();
                        List<InfographicSchemeIdModel> all = new List<InfographicSchemeIdModel>();
                        List<InfographicSchemeIdModel> leaves = new List<InfographicSchemeIdModel>();
                        if (schemeList.Count > 0)
                        {
                            all = _settingsBAL.GetAllInfographicRecords();
                            all.Where(k => (k.SchemesIds?.Count ?? 0) > 0).ToList().ForEach(x =>
                            {
                                bool hasMatch = schemeList.Select(x => x).Intersect(x.SchemesIds ?? new List<int>()).Any();

                                if (hasMatch)
                                {
                                    leaves.Add(x);
                                }
                            });
                        }
                        if (leaves.Count > 0)
                        {
                            foreach (InfographicSchemeIdModel item in leaves)
                            {
                                if (item.ParentNodeId != null)
                                {
                                    int _parent = item.ParentNodeId ?? 0;
                                    while (_parent > 0)
                                    {
                                        InfographicSchemeIdModel? parentRecord = all.Find(x => x.Id == _parent);
                                        if (parentRecord?.ParentNodeId != null)
                                        {
                                            _parent = parentRecord.ParentNodeId ?? 0;
                                        }
                                        else
                                        {
                                            NodeIds.Add(_parent);
                                            _parent = 0;
                                        }
                                    }
                                }
                                else
                                {
                                    NodeIds.Add(item.Id);
                                }
                            }

                            model = model.Where(x => NodeIds.Contains(x.ParentId))?.ToList() ?? new List<InfographicModel>();
                        }
                    }
                }

                if (model.Count == 0)
                {
                    var schemes = _eligibilityBAL.GetSchemeConfigurationById(0);

                    // 2. FETCH LIMITS ONLY FOR THE SCHEMES BELONGING TO THIS SPECIFIC PAGE
                    var pageSchemes = schemes.Where(x => originalPageSchemeIds.Contains(x.SchemeId)).ToList();

                    if (pageSchemes.Count > 0)
                    {
                        int minAge = pageSchemes.Min(x => x.MinimumAge);
                        int maxAge = pageSchemes.Max(x => x.MaximumAge);

                        ViewBag.NoSchemeMessage = $"Not Eligible. This scheme is available only for applicants between {minAge} and {maxAge} years of age.";
                    }
                    else
                    {
                        ViewBag.NoSchemeMessage = "No Scheme Available";
                    }
                }

                return PartialView("LoadDrillDown", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult Documentlist(int id)
        {
            try
            {
                var model = _settingsBAL.GetDocumentConfigurationList(id);
                model = model.Where(w => w.IsRequired == true).DistinctBy(x => x.DocumentCategory).ToList();
                return PartialView(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult SchemeEligibilityFields(int id)
        {
            try
            {
                EligibilityCriteriaModel eligibility = new EligibilityCriteriaModel();
                var model = _settingsBAL.GetSchemeConfigurationById(id);
                if (model != null)
                {
                    eligibility.SchemeCode = model.SchemeCode;
                }
                return PartialView(eligibility);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        private List<SchemeConfigurationModel> Checkeligibility(EligibilityCriteriaModel model, bool onSubmit)
        {
            try
            {
                var daatas = _eligibilityBAL.GetSchemeConfigurationById(0);
                List<int> schemeids = new List<int>();
                List<SchemeConfigurationModel> schemeList = new List<SchemeConfigurationModel>();
                if (daatas != null)
                {
                    //daatas = daatas.Where(x => x.GroupCode == model.GroupCode).ToList();

                    if (model.IsAlreadyAvailed != "")
                    {
                        schemeids = daatas.Where(e => e.IsAlreadyAvailed == model.IsAlreadyAvailed).Select(s => s.SchemeId).ToList();
                    }
                    if (model.Caste > 0)
                    {
                        schemeids = daatas.Where(e => schemeids.Contains(e.SchemeId) && e.EligibilityCastes.Contains(model.Caste)).Select(s => s.SchemeId).ToList();
                    }
                    if (model.Gender > 0)
                    {
                        schemeids = daatas.Where(e => schemeids.Contains(e.SchemeId) && e.EligibilityGenders.Contains(model.Gender)).Select(s => s.SchemeId).ToList();
                    }
                    //if (model.Religion > 0)
                    //{
                    //    schemeids = daatas.Where(e => schemeids.Contains(e.SchemeId) && e.EligibilityReligions.Contains(model.Religion)).Select(s => s.SchemeId).ToList();
                    //}
                    if (model.IsSanitaryWorkerScheme != "")
                    {
                        schemeids = daatas.Where(e => schemeids.Contains(e.SchemeId) && e.IsSanitaryWorkerScheme == model.IsSanitaryWorkerScheme).Select(s => s.SchemeId).ToList();
                    }
                    if (model.District > 0)
                    {
                        schemeids = daatas.Where(e => schemeids.Contains(e.SchemeId) && e.EligibilityDistricts.Contains(model.District)).Select(s => s.SchemeId).ToList();
                    }
                    if (model.Age >= 0)
                    {
                        schemeids = daatas.Where(e => schemeids.Contains(e.SchemeId) && e.MinimumAge <= model.Age && e.MaximumAge >= model.Age).Select(s => s.SchemeId).ToList();
                    }
                    if (onSubmit == true)
                    {
                        schemeids = daatas.Where(e => schemeids.Contains(e.SchemeId) && e.SchemeId == model.SchemeId && e.MinimumNoOfMembers <= model.NoOfMembersinSHG && e.MaximumNoOfMembers >= model.NoOfMembersinSHG).Select(s => s.SchemeId).ToList();
                    }

                    schemeList = daatas.Where(x => schemeids.Contains(x.SchemeId)).ToList();
                }

                return schemeList;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        // ===== Indha group-la ulla schemes-la irundhu mattum Min/Max Age =====
        private void SetAgeLimits(EligibilityCriteriaModel model)
        {
            try
            {
                var allConfig = _eligibilityBAL.GetSchemeConfigurationById(0) ?? new List<SchemeConfigurationModel>();

                if (allConfig.Count == 0)
                {
                    return;
                }

                List<int> groupSchemeIds = GetSchemeIdsUnderNode(model.InfoGraphicId);

                var scoped = groupSchemeIds.Count > 0
                    ? allConfig.Where(x => groupSchemeIds.Contains(x.SchemeId)).ToList()
                    : new List<SchemeConfigurationModel>();

                if (scoped.Count == 0)
                {
                    Log.Warning("SetAgeLimits: group-ku scheme kidaikkala. InfoGraphicId={0}", model.InfoGraphicId);
                    return;
                }

                model.MinAgeLimit = scoped.Min(x => x.MinimumAge);
                model.MaxAgeLimit = scoped.Max(x => x.MaximumAge);

                Log.Information("SetAgeLimits: InfoGraphicId={0}, Schemes={1}, Min={2}, Max={3}",
                    model.InfoGraphicId,
                    string.Join(",", scoped.Select(x => x.SchemeId)),
                    model.MinAgeLimit,
                    model.MaxAgeLimit);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
            }
        }

        // ===== Oru infographic node-ku keezhe ulla ellaa scheme id-um =====
        private List<int> GetSchemeIdsUnderNode(int rootNodeId)
        {
            List<int> result = new List<int>();

            if (rootNodeId <= 0)
            {
                return result;
            }

            var all = _settingsBAL.GetAllInfographicRecords() ?? new List<InfographicSchemeIdModel>();

            if (all.Count == 0)
            {
                return result;
            }

            List<int> currentLevel = new List<int> { rootNodeId };
            List<int> visited = new List<int>();

            while (currentLevel.Count > 0)
            {
                List<int> nextLevel = new List<int>();

                foreach (int nodeId in currentLevel)
                {
                    if (visited.Contains(nodeId))
                    {
                        continue;
                    }
                    visited.Add(nodeId);

                    var node = all.Find(x => x.Id == nodeId);
                    if (node?.SchemesIds != null && node.SchemesIds.Count > 0)
                    {
                        result.AddRange(node.SchemesIds);
                    }

                    var children = all.Where(x => x.ParentNodeId == nodeId).Select(x => x.Id).ToList();
                    nextLevel.AddRange(children);
                }

                currentLevel = nextLevel;
            }

            return result.Distinct().ToList();
        }

        [HttpGet]
        public IActionResult Validation(string q, string Data)
        {
            try
            {
                MobileValidationModel model = new MobileValidationModel();
                model.ApplicationQuery = q;
                model.ApplicationEligibilityData = Data;
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost("Eligibility/Validation")]
        [HttpPost("Eligibility/ValidationAsync")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidationAsync(MobileValidationModel? model)
        {
            try
            {
                model ??= new MobileValidationModel();
                if (model.MobileNumber?.Length == 10)
                {
                    if (_edPBAL.CheckApplicationExist(0, 0, 0, model.MobileNumber, "", "") != 1)
                    {
                        if (model.IsSubmitWithOTP == 1 && !string.IsNullOrEmpty(model.OTP))
                        {

                            string OTP = HttpContext.Session.GetString(model.MobileNumber + "_validate") ?? "";
                            if (OTP == (model.OTP ?? string.Empty).Trim())
                            {
                                string qString = !string.IsNullOrWhiteSpace(model.ApplicationQuery)
                                    ? (EncryptDecrypt.Decrypt(model.ApplicationQuery) ?? "")
                                    : "";
                                string qStringData = model.ApplicationEligibilityData ?? "";
                                List<string> list = !string.IsNullOrWhiteSpace(qString)
                                    ? qString.Split("~").ToList()
                                    : new List<string>();

                                if (list.Count < 2)
                                {
                                    model.LoginError = "Invalid application details. Please check eligibility again.";
                                    model.ShowOTPBox = true;
                                    model.IsSubmitWithOTP = 1;
                                    return View(model);
                                }

                                int ApplicantId = _loginBAL.SaveApplicant(model.MobileNumber);

                                if (ApplicantId > 0)
                                {
                                    // Remove all Sessions and Cache before set 
                                    HttpContext.Session.Clear();
                                    HttpContext.Session.SetString("UserName", model.MobileNumber.ToString());
                                    HttpContext.Session.SetString("UserId_en", ApplicantId.ToString());
                                    HttpContext.Session.SetString("LoginType", "APPLICANT");
                                    HttpContext.Session.SetObject("CurrentUser", new UserPrivillageInfoModel
                                    {
                                        UserId = ApplicantId,
                                        RoleId = 0,
                                        UserName = model.MobileNumber.ToString(),
                                        PhoneNumber = model.MobileNumber.ToString()
                                    });
                                    await HttpContext.Session.CommitAsync();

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
                                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                                    }

                                    return RedirectToAction("Index", "EDP", new
                                    {
                                        q = list[0],
                                        q2 = list[1],
                                        ApplicationData = qStringData,
                                        q4 = EncryptDecrypt.Encrypt(model.MobileNumber.ToString())
                                    });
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
                                model.LoginError = "Invalid OTP";
                                model.ShowOTPBox = true;
                                model.IsSubmitWithOTP = 1;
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
                                    HttpContext.Session.SetString(model.MobileNumber + "_validate", "123456");

                                    model.OTP = "123456";
                                    model.ShowOTPBox = true;
                                    model.IsSubmitWithOTP = 1;
                                }
                                else
                                {
                                    Random generator = new Random();
                                    string rnumber = generator.Next(0, 1000000).ToString("D6");

                                    HttpContext.Session.SetString(model.MobileNumber + "_validate", rnumber);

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
                    else
                    {
                        model.LoginError = "Duplicate Mobile Number";
                        return View(model);
                    }
                }
                else
                {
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
                        HttpContext.Session.SetString(MobileNumber + "_validate", "123456");
                    }
                    else
                    {
                        Random generator = new Random();
                        string rnumber = generator.Next(0, 1000000).ToString("D6");

                        HttpContext.Session.SetString(MobileNumber + "_validate", rnumber);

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BackToEligibilityCheck(MobileValidationModel? model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.ApplicationEligibilityData))
                {
                    return RedirectToAction("Index");
                }

                string qString = EncryptDecrypt.Encrypt(model.ApplicationEligibilityData);

                if (!string.IsNullOrEmpty(qString))
                {
                    return RedirectToAction("Index", new { model2String = qString });
                }
                else
                {
                    return View("Validation", model);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public PartialViewResult Get_LoanOverallPlanTable(int SchemeId)
        {
            try
            {
                List<LoanOverallPlanTableModel> list = _settingsBAL.Get_LoanOverallPlanTable(SchemeId);
                return PartialView("LoanOverallPlanTable", list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Esevai([FromForm] esevairefModel? model = null, string? g = null)
        {
            try
            {
                model ??= new esevairefModel();
                HttpContext.Session.SetString("EsevairefModel", JsonConvert.SerializeObject(model));
                await HttpContext.Session.CommitAsync();

                if (!string.IsNullOrWhiteSpace(model.UserId) || !string.IsNullOrWhiteSpace(model.REQID))
                {
                    using (MySqlConnection conn = new MySqlConnection(_connectionString))
                    {
                        string query = @"INSERT INTO Esevairefstore  
        (UserId, Password, OprCode, UniqueId, REQID, ServiceID, DepartmentID, CentreCode , CentreType , Checksum , FunctionType) 
        VALUES (@UserId, @Password, @OprCode, @UniqueId, @REQID, @ServiceID, @DepartmentID, @CentreCode , @CentreType , @Checksum , @FunctionType)";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@UserId", model.UserId ?? string.Empty);
                            cmd.Parameters.AddWithValue("@Password", model.Password ?? string.Empty);
                            cmd.Parameters.AddWithValue("@OprCode", model.OprCode ?? string.Empty);
                            cmd.Parameters.AddWithValue("@UniqueId", model.UniqueId ?? string.Empty);
                            cmd.Parameters.AddWithValue("@REQID", model.REQID ?? string.Empty);
                            cmd.Parameters.AddWithValue("@ServiceID", model.ServiceID ?? string.Empty);
                            cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID ?? string.Empty);
                            cmd.Parameters.AddWithValue("@CentreCode", model.CentreCode ?? string.Empty);
                            cmd.Parameters.AddWithValue("@CentreType", model.CentreType ?? string.Empty);
                            cmd.Parameters.AddWithValue("@Checksum", model.Checksum ?? string.Empty);
                            cmd.Parameters.AddWithValue("@FunctionType", "Redirection");

                            await conn.OpenAsync();
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
            }

            return RedirectToAction("Index", new { g = g ?? string.Empty });
        }

        [HttpGet]
        public JsonResult GetDistrictList()
        {
            var districts = _settingsDAL.GetDistrictList()
                .Select(d => new { value = d.DistrictId, text = d.DistrictName })
                .ToList();

            return Json(districts);
        }

        [HttpPost]
        public JsonResult GetTaluksByDistrict(int districtId)
        {
            var taluks = _settingsDAL.GetTalukListByDistrict(districtId)
                .Select(t => new { value = t.TalukId, text = t.TalukName })
                .ToList();

            return Json(taluks);
        }


    }
}
