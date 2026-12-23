using BAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Model;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Serilog;
using System.Globalization;
using System.Text;
using System.Text.Json;
using TAHDCO.Helpers.BackgroundProcessHelper;
using TAHDCO.SessionExtensions;
using Utils;

namespace TAHDCO.Controllers
{
    //[Authorize(Roles = "USER")]
    public class UserController : BaseController
    {
        private readonly string _ConnectionString;
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly IBackgroundTaskQueue _backgroundTaskQueue;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        private IMemoryCache _cache;

        public UserController(IConfiguration config, IWebHostEnvironment webHostEnvironment,
            IBackgroundTaskQueue backgroundTaskQueue, IServiceScopeFactory serviceScopeFactory,
            IMemoryCache cache)
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
            _webHostEnvironment = webHostEnvironment;

            _backgroundTaskQueue = backgroundTaskQueue;
            _serviceScopeFactory = serviceScopeFactory;

            _cache = cache;
        }

        #region UserSetup
        [Authorize(Roles = "USER")]
        public IActionResult Index()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                List<UserModel> list = _userBAL.GetUserList();
                return View(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        private static List<int> ParseCommaSeparatedInts(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv))
            {
                return new List<int>();
            }
            List<int> result = new List<int>();
            foreach (string part in csv.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part.Trim(), out int val))
                {
                    result.Add(val);
                }
            }
            return result;
        }

        private static UserModel BuildUserFormViewModel(UserModel user, UserBAL userBAL)
        {
            UserModel viewModel = userBAL.GetUserById(user.Id);
            viewModel.FirstName = user.FirstName;
            viewModel.LastName = user.LastName;
            viewModel.Email = user.Email;
            viewModel.PhoneNumber = user.PhoneNumber;
            viewModel.JobTitle = user.JobTitle;
            viewModel.Password = user.Password;
            viewModel.RoleId = user.RoleId;
            viewModel.Districts = user.Districts ?? new List<int>();
            viewModel.Schemes = user.Schemes ?? new List<int>();
            viewModel.Banks = user.Banks ?? new List<int>();
            viewModel.Branches = user.Branches ?? new List<int>();
            if (viewModel.Banks.Count > 0)
            {
                viewModel.BranchList = userBAL.BuildBranchListForBanks(viewModel.Banks, viewModel.Branches);
            }
            return viewModel;
        }

        [Authorize(Roles = "USER")]
        [HttpGet]
        public IActionResult UserCreate(string UserId = "")
        {
            try
            {
                int userid = 0;
                if (!string.IsNullOrWhiteSpace(UserId))
                {
                    try
                    {
                        int.TryParse(Utils.StringFunctions.DecodeText(UserId), out userid);
                    }
                    catch
                    {
                        userid = 0;
                    }
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                UserModel model = _userBAL.GetUserById(userid);

                if (userid > 0)
                {
                    model.Districts = ParseCommaSeparatedInts(model.DistrictsIds);
                    model.Schemes = ParseCommaSeparatedInts(model.SchemesIds);
                    model.Banks = ParseCommaSeparatedInts(model.BankIds);
                    model.Branches = ParseCommaSeparatedInts(model.BranchIds);
                }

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
        public async Task<IActionResult> UserCreate(UserModel? user)
        {
            try
            {
                if (user == null)
                {
                    return RedirectToAction("Index");
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                user.FirstName = (user.FirstName ?? string.Empty).Trim();
                user.LastName = (user.LastName ?? string.Empty).Trim();
                user.Email = (user.Email ?? string.Empty).Trim();
                user.PhoneNumber = (user.PhoneNumber ?? string.Empty).Trim();
                user.JobTitle = (user.JobTitle ?? string.Empty).Trim();

                if (!_userBAL.VerifyEmail(user.Email, user.Id))
                {
                    ModelState.AddModelError(nameof(user.Email), $"Email {user.Email} is already in use.");
                }
                if (!_userBAL.VerifyPhoneNumber(user.PhoneNumber, user.Id))
                {
                    ModelState.AddModelError(nameof(user.PhoneNumber), $"Phone number {user.PhoneNumber} is already in use.");
                }
                if (user.RoleId <= 0)
                {
                    ModelState.AddModelError(nameof(user.RoleId), "Designation is required");
                }
                if (user.Districts == null || user.Districts.Count == 0)
                {
                    ModelState.AddModelError(nameof(user.Districts), "District is required");
                }
                if (user.Schemes == null || user.Schemes.Count == 0)
                {
                    ModelState.AddModelError(nameof(user.Schemes), "Scheme is required");
                }
                if (user.Banks == null || user.Banks.Count == 0)
                {
                    ModelState.AddModelError(nameof(user.Banks), "Bank is required");
                }
                if (user.Branches == null || user.Branches.Count == 0)
                {
                    ModelState.AddModelError(nameof(user.Branches), "Branch is required");
                }

                string[] validatedFields = new[]
                {
                    nameof(user.FirstName),
                    nameof(user.LastName),
                    nameof(user.Email),
                    nameof(user.PhoneNumber),
                    nameof(user.JobTitle),
                    nameof(user.Password),
                    nameof(user.RoleId),
                    nameof(user.Districts),
                    nameof(user.Schemes),
                    nameof(user.Banks),
                    nameof(user.Branches)
                };

                if (validatedFields.Any(f => ModelState.GetValidationState(f) == ModelValidationState.Invalid))
                {
                    return View(BuildUserFormViewModel(user, _userBAL));
                }

                user.DistrictsIds = string.Join(',', user.Districts ?? new List<int>());
                user.SchemesIds = string.Join(',', user.Schemes ?? new List<int>());
                user.BankIds = string.Join(',', user.Banks ?? new List<int>());
                user.BranchIds = string.Join(',', user.Branches ?? new List<int>());

                var result = _userBAL.SaveUser(user);
                if (result > 0)
                {
                    // ── NEW: ADTW SSO la also create ───────────────
                    await CreateUserInADTWAsync(user);
                    // ───────────────────────────────────────────────

                    TempData["SuccessMsg"] = "User saved Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMsg"] = "Failed to Save user, Please try again!";
                    return View(BuildUserFormViewModel(user, _userBAL));
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        // ── ADTW User Sync ────────────────────────────────────────────────
        private async Task CreateUserInADTWAsync(UserModel user)
        {
            try
            {
                var httpClientFactory = HttpContext.RequestServices
                    .GetRequiredService<IHttpClientFactory>();
                var config = HttpContext.RequestServices
                    .GetRequiredService<IConfiguration>();

                var client = httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Add("x-api-key", config["ADTWSSo:ApiKey"]);

                var payload = JsonSerializer.Serialize(new
                {
                    name = user.FirstName + " " + user.LastName,
                    email = user.Email,
                    phone_number = user.PhoneNumber,
                    username = user.Email,
                    source_portal = config["ADTWSSo:SourcePortal"]
                });

                var content = new StringContent(payload, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(
                    $"{config["ADTWSSo:BaseUrl"]}/users/create", content);

                var body = await response.Content.ReadAsStringAsync();
                Log.Information("ADTW User Create: {Status} - {Body}", response.StatusCode, body);
            }
            catch (Exception ex)
            {
                // ADTW fail ஆனாலும் TAHDCO save affect ஆகாது
                Log.Error(ex, "ADTW SSO user create failed: {Message}", ex.Message);
            }
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult VerifyEmail(string Email, int Id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                if (!_userBAL.VerifyEmail(Email, Id))
                {
                    return Json($"Email {Email} is already in use.");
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
        public IActionResult VerifyPhoneNumber(string PhoneNumber, int Id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                if (!_userBAL.VerifyPhoneNumber(PhoneNumber, Id))
                {
                    return Json($"Phone number {PhoneNumber} is already in use.");
                }
                return Json(true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpGet]
        public int UserDelete(string UserId = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UserId))
                {
                    return 0;
                }

                int userid = 0;
                try
                {
                    if (!int.TryParse(Utils.StringFunctions.DecodeText(UserId), out userid) || userid <= 0)
                    {
                        return 0;
                    }
                }
                catch
                {
                    return 0;
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);
                return _userBAL.DeleteUserById(userid);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }

        }
        [HttpGet]
        public List<SelectListItem> GetBranchListByBank(List<int>? BankIds)
        {
            try
            {
                if (BankIds == null || BankIds.Count == 0)
                {
                    return new List<SelectListItem>();
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                StatusBAL _StatusBAL = new StatusBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> list = new List<SelectListItem>();

                foreach (int bankId in BankIds)
                {
                    list.AddRange(_StatusBAL.Settings_GetDropdownListbyCode("BRANCH", bankId, 1, -2));
                }

                return list;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }

        }
        [HttpGet]
        public string GetBranchSelectListStringByBank(List<int>? BankIds)
        {
            try
            {
                if (BankIds == null || BankIds.Count == 0)
                {
                    return string.Empty;
                }

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                StatusBAL _StatusBAL = new StatusBAL(_ConnectionString, CurrentUserId);

                StringBuilder optionBuilder = new StringBuilder();

                foreach (int bankId in BankIds)
                {
                    ConfigurationModel? bank = _settingBAL.GetConfigurationList(Id: bankId)?.FirstOrDefault();
                    if (bank == null)
                    {
                        continue;
                    }

                    List<SelectListItem> list = _StatusBAL.Settings_GetBankBranchDropdownListbyCode("BRANCH", bankId, 1, -2, 0);
                    List<SelectListItem> validItems = list.Where(s => !string.IsNullOrWhiteSpace(s.Value)).ToList();

                    if (validItems.Count > 0)
                    {
                        string encodedLabel = System.Net.WebUtility.HtmlEncode(bank.Value ?? string.Empty);
                        optionBuilder.Append("<optgroup label=\"").Append(encodedLabel).Append("\">");

                        foreach (SelectListItem item in validItems)
                        {
                            string encodedVal = System.Net.WebUtility.HtmlEncode(item.Value ?? string.Empty);
                            string encodedText = System.Net.WebUtility.HtmlEncode(item.Text ?? string.Empty);
                            optionBuilder.Append("<option value=\"").Append(encodedVal).Append("\">").Append(encodedText).Append("</option>");
                        }

                        optionBuilder.Append("</optgroup>");
                    }
                }

                return optionBuilder.ToString();
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }

        }
        #endregion UserSetup

        #region UserUpload

        public IActionResult Upload()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult ImportRecord(IFormFile postedFile)
        {
            string _key = "_keyStatusOfUpload";

            _cache.Remove(_key);

            List<UserUploadViewModel> outputItems = new List<UserUploadViewModel>();

            if (postedFile != null)
            {
                string sFileExtention = Path.GetExtension(postedFile.FileName).ToLower();
                ISheet sheet;
                string SheetName = "Users";

                using (MemoryStream stream = new MemoryStream())
                {
                    postedFile.CopyTo(stream);

                    stream.Position = 0;

                    if (sFileExtention == ".xls")
                    {
                        HSSFWorkbook hssfwb = new HSSFWorkbook(stream);
                        sheet = hssfwb.GetSheetAt(0);
                        SheetName = sheet.SheetName;
                    }
                    else
                    {
                        XSSFWorkbook xssfwb = new XSSFWorkbook(stream);
                        sheet = xssfwb.GetSheetAt(0);
                        SheetName = sheet.SheetName;
                    }

                    IRow headerRow = sheet.GetRow(0);
                    List<UserUploadViewModel> applicantList = new List<UserUploadViewModel>();

                    for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                    {
                        UserUploadViewModel applicant = new UserUploadViewModel();

                        IRow row = sheet.GetRow(i);
                        if (row == null) continue;
                        if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;

                        applicant.Id = (row.GetCell(0) != null && row.GetCell(0).ToString() != "" ? row.GetCell(0).ToString() : "") ?? "";
                        applicant.FirstName = (row.GetCell(1) != null && row.GetCell(1).ToString() != "" ? row.GetCell(1).ToString() : "") ?? "";
                        applicant.LastName = (row.GetCell(2) != null && row.GetCell(2).ToString() != "" ? row.GetCell(2).ToString() : "") ?? "";
                        applicant.Email = (row.GetCell(3) != null && row.GetCell(3).ToString() != "" ? row.GetCell(3).ToString() : "") ?? "";
                        applicant.PhoneNumber = (row.GetCell(4) != null && row.GetCell(4).ToString() != "" ? row.GetCell(4).ToString() : "") ?? "";
                        applicant.JobTitle = (row.GetCell(5) != null && row.GetCell(5).ToString() != "" ? row.GetCell(5).ToString() : "") ?? "";
                        applicant.Password = (row.GetCell(6) != null && row.GetCell(6).ToString() != "" ? row.GetCell(6).ToString() : "") ?? "";
                        applicant.Designation = (row.GetCell(7) != null && row.GetCell(7).ToString() != "" ? row.GetCell(7).ToString() : "") ?? "";
                        applicant.District = (row.GetCell(8) != null && row.GetCell(8).ToString() != "" ? row.GetCell(8).ToString() : "") ?? "";
                        applicant.Schemes = (row.GetCell(9) != null && row.GetCell(9).ToString() != "" ? row.GetCell(9).ToString() : "") ?? "";
                        applicant.Bank = (row.GetCell(10) != null && row.GetCell(10).ToString() != "" ? row.GetCell(10).ToString() : "") ?? "";
                        applicant.Branch = (row.GetCell(11) != null && row.GetCell(11).ToString() != "" ? row.GetCell(11).ToString() : "") ?? "";

                        applicantList.Add(applicant);
                    }

                    if (applicantList.Count > 0)
                    {
                        List<UserModel> usersToCreate = new List<UserModel>();

                        int RecordCount = 0;

                        int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                        UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                        UserFieldValueModel configList = _userBAL.User_Get_FieldValueList();

                        foreach (UserUploadViewModel x in applicantList)
                        {
                            x.IsError = false;
                            x.ErrorColumns = new List<string>();
                            x.Error = new List<string>();

                            UserModel userToCreate = new UserModel();

                            #region Validation
                            if (string.IsNullOrEmpty(x.Id))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("Id");
                                x.Error.Add("Id is required");
                            }
                            if (string.IsNullOrEmpty(x.FirstName))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("FirstName");
                                x.Error.Add("First Name is required");
                            }
                            else
                            {
                                userToCreate.FirstName = x.FirstName;
                            }
                            if (string.IsNullOrEmpty(x.LastName))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("LastName");
                                x.Error.Add("Last Name is required");
                            }
                            else
                            {
                                userToCreate.LastName = x.LastName;
                            }
                            if (string.IsNullOrEmpty(x.Email))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("Email");
                                x.Error.Add("Email is required");
                            }
                            else
                            {
                                UserValidationModel? userExist = configList?.UserList?.Where(y => y.Email == x.Email.Trim())?.FirstOrDefault();
                                if (userExist != null)
                                {
                                    x.IsError = true;
                                    x.ErrorColumns.Add("Email");
                                    x.Error.Add("User exist with same email");
                                }
                                else
                                {
                                    userToCreate.Email = x.Email.Trim();
                                }
                            }
                            if (string.IsNullOrEmpty(x.PhoneNumber))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("PhoneNumber");
                                x.Error.Add("PhoneNumber is required");
                            }
                            else
                            {
                                UserValidationModel? userExist = configList?.UserList?.Where(y => y.PhoneNumber == x.PhoneNumber.Trim())?.FirstOrDefault();
                                if (userExist != null)
                                {
                                    x.IsError = true;
                                    x.ErrorColumns.Add("PhoneNumber");
                                    x.Error.Add("User exist with same phone number");
                                }
                                else
                                {
                                    userToCreate.PhoneNumber = x.PhoneNumber.Trim();
                                }
                            }
                            if (string.IsNullOrEmpty(x.JobTitle))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("JobTitle");
                                x.Error.Add("JobTitle is required");
                            }
                            else
                            {
                                userToCreate.JobTitle = x.JobTitle.Trim();
                            }
                            if (string.IsNullOrEmpty(x.Password))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("Password");
                                x.Error.Add("Password is required");
                            }
                            else
                            {
                                userToCreate.Password = x.Password.Trim();
                            }
                            if (string.IsNullOrEmpty(x.Designation))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("Designation");
                                x.Error.Add("Designation is required");
                            }
                            else
                            {
                                KeyValuePairs? designationExist = configList?.Role_KeyValuePairs?.Where(y => y.String_Key == x.Designation.Trim())?.FirstOrDefault();
                                if (designationExist == null)
                                {
                                    x.IsError = true;
                                    x.ErrorColumns.Add("Designation");
                                    x.Error.Add("Given designation is not valid");
                                }
                                else
                                {
                                    userToCreate.RoleId = designationExist.Int_Value;
                                }
                            }
                            if (string.IsNullOrEmpty(x.District))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("District");
                                x.Error.Add("District is required");
                            }
                            else
                            {
                                if (x.District.Trim().ToLower() == "all")
                                {
                                    userToCreate.Districts = configList?.District_KeyValuePairs?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                    userToCreate.DistrictsIds = string.Join(',', userToCreate.Districts);
                                }
                                else
                                {
                                    var keys = x.District.Split(",").Select(c => c.Trim());
                                    if (keys != null && keys.Count() > 0)
                                    {
                                        List<KeyValuePairs> districtExist = configList?.District_KeyValuePairs?.Where(y => !string.IsNullOrWhiteSpace(y.String_Key) && keys.Contains(y.String_Key.Trim()))?.ToList() ?? new List<KeyValuePairs>();
                                        if (districtExist?.Count == 0)
                                        {
                                            x.IsError = true;
                                            x.ErrorColumns.Add("District");
                                            x.Error.Add("Given district is not valid");
                                        }
                                        else
                                        {
                                            userToCreate.Districts = districtExist?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                            userToCreate.DistrictsIds = string.Join(',', userToCreate.Districts);
                                        }
                                    }
                                }

                            }
                            if (string.IsNullOrEmpty(x.Schemes))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("Schemes");
                                x.Error.Add("Schemes is required");
                            }
                            else
                            {
                                if (x.Schemes.Trim().ToLower() == "all")
                                {
                                    userToCreate.Schemes = configList?.Scheme_KeyValuePairs?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                    userToCreate.SchemesIds = string.Join(',', userToCreate.Schemes);
                                }
                                else
                                {
                                    var keys = x.Schemes.Split(",").Select(c => c.Trim());
                                    if (keys != null && keys.Count() > 0)
                                    {
                                        List<KeyValuePairs> schemeExist = configList?.Scheme_KeyValuePairs?.Where(y => !string.IsNullOrWhiteSpace(y.String_Key) && keys.Contains(y.String_Key.Trim()))?.ToList() ?? new List<KeyValuePairs>();
                                        if (schemeExist.Count == 0)
                                        {
                                            x.IsError = true;
                                            x.ErrorColumns.Add("Schemes");
                                            x.Error.Add("Given scheme is not valid");
                                        }
                                        else
                                        {
                                            userToCreate.Schemes = schemeExist?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                            userToCreate.SchemesIds = string.Join(',', userToCreate.Schemes);
                                        }
                                    }
                                }
                            }
                            if (string.IsNullOrEmpty(x.Bank))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("Bank");
                                x.Error.Add("Bank is required");
                            }
                            else
                            {
                                if (x.Bank.Trim().ToLower() == "all")
                                {
                                    userToCreate.Banks = configList?.Bank_KeyValuePairs?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                    userToCreate.BankIds = string.Join(',', userToCreate.Banks);
                                }
                                else
                                {
                                    var keys = x.Bank.Split(",").Select(c => c.Trim());
                                    if (keys != null && keys.Count() > 0)
                                    {
                                        List<KeyValuePairs> bankExist = configList?.Bank_KeyValuePairs?.Where(y => !string.IsNullOrWhiteSpace(y.String_Key) &&  keys.Contains(y.String_Key.Trim()))?.ToList() ?? new List<KeyValuePairs>();
                                        if (bankExist.Count == 0)
                                        {
                                            x.IsError = true;
                                            x.ErrorColumns.Add("Bank");
                                            x.Error.Add("Given bank is not valid");
                                        }
                                        else
                                        {
                                            userToCreate.Banks = bankExist?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                            userToCreate.BankIds = string.Join(',', bankExist?.Select(y => y.Int_Value)?.ToList() ?? new List<int>());
                                        }
                                    }
                                }
                            }

                            if (string.IsNullOrEmpty(x.Branch))
                            {
                                x.IsError = true;
                                x.ErrorColumns.Add("Branch");
                                x.Error.Add("Branch is required");
                            }
                            else
                            {
                                if (x.Branch.Trim().ToLower() == "all")
                                {
                                    if (x.Bank.Trim().ToLower() == "all")
                                    {
                                        userToCreate.Branches = configList?.Branch_KeyValuePairs?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                        userToCreate.BranchIds = string.Join(',', userToCreate.Branches);
                                    }
                                    else if (userToCreate.Banks?.Count > 0)
                                    {
                                        userToCreate.Branches = configList?.Branch_KeyValuePairs?.Where(z => userToCreate.Banks.Contains(z.Int_Parant))?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                        userToCreate.BranchIds = string.Join(',', userToCreate.Branches);
                                    }
                                }
                                else
                                {
                                    var keys = x.Branch.Split(",").Select(c => c.Trim());
                                    if (keys != null && keys.Count() > 0)
                                    {
                                        List<KeyValuePairs> branchExist = configList?.Branch_KeyValuePairs?.Where(y => !string.IsNullOrWhiteSpace(y.String_Code) && keys.Contains(y.String_Code.Trim()))?.ToList() ?? new List<KeyValuePairs>();
                                        if (branchExist.Count == 0)
                                        {
                                            x.IsError = true;
                                            x.ErrorColumns.Add("Branch");
                                            x.Error.Add("Given branch is not valid");
                                        }
                                        else
                                        {
                                            userToCreate.Branches = branchExist?.Select(y => y.Int_Value)?.ToList() ?? new List<int>();
                                            userToCreate.BranchIds = string.Join(',', branchExist?.Select(y => y.Int_Value)?.ToList() ?? new List<int>());
                                        }
                                    }
                                }
                            }
                            #endregion Validation

                            if (x.IsError == false)
                            {
                                usersToCreate.Add(userToCreate);
                            }
                            else
                            {
                                outputItems.Add(x);
                                RecordCount = RecordCount + 1;
                            }

                            //if (RecordCount == 10)
                            //{
                            //    break;
                            //}
                        }

                        if (usersToCreate.Count > 0 && outputItems.Count == 0)
                        {
                            _backgroundTaskQueue.QueueBackgroundWorkItem(workItem: token =>
                            {
                                using (var scope = _serviceScopeFactory.CreateScope())
                                {
                                    MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions();
                                    cacheEntryOptions.SlidingExpiration = TimeSpan.FromMinutes(300);
                                    cacheEntryOptions.Priority = CacheItemPriority.Normal;

                                    try
                                    {
                                        _cache.Set(_key, "Running", cacheEntryOptions);

                                        foreach (UserModel item in usersToCreate)
                                        {
                                            _userBAL.SaveUser(item);
                                        }

                                        _cache.Set(_key, "Completed", cacheEntryOptions);
                                    }
                                    catch (Exception ex)
                                    {
                                        _cache.Set(_key, "Error", cacheEntryOptions);
                                        Log.Error(ex, ex.Message);
                                    }
                                }

                                return Task.CompletedTask;
                            });
                        }
                    }
                }
            }

            if (outputItems.Count > 0)
            {
                TempData["SuccessMsg"] = "";
                TempData["ErrorMsg"] = "Error found in uploaded file";

                return View("Upload", outputItems);
            }
            else
            {
                TempData["SuccessMsg"] = "Saved Successfully";
                TempData["ErrorMsg"] = "";

                return View("Upload", new List<UserUploadViewModel>());
            }
        }

        public string GetUserUploadProcessStatus()
        {
            string value;

            if (_cache.TryGetValue("_keyStatusOfUpload", out value))
            {
                return value;
            }
            return "";
        }

        [HttpGet]
        public IActionResult DownloadTemplateFile()
        {
            string sWebRootFolder = _webHostEnvironment.ContentRootPath + "wwwroot\\Templates\\UserUploadTemplate.xlsx";
            string exportName = "UserUploadTemplate.xlsx";
            var memory = new MemoryStream();
            using (var stream = new FileStream(sWebRootFolder, FileMode.Open))
            {
                stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            return File(memory, StringFunctions.GetMimeType(Path.GetExtension(sWebRootFolder)), exportName);
        }

        #endregion UserUpload

        #region User 
        [Authorize(Roles = "USER")]
        public IActionResult Dashboard()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();

                SchemeCountFilterModel model = _userBAL.SetSchemeCountFilterValues(currentUser);

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public PartialViewResult LoadSchemeCount(int SchemeId, int DistrictId, string Year)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();

                SchemeRecordCountModel model = _schemeBAL.GetSchemeCountNew(SchemeId, DistrictId, Year, currentUser);

                //SchemeRecordCountModel model = _schemeBAL.GetSchemeCount(SchemeId, currentUser.UserId, DistrictId, Year, currentUser.SchemesIds ?? new List<int>());

                //List<int> SatusIds = currentUser.Privillage.Where(p => p.CanView == true).Select(s => s.StatusId).ToList();

                //List<RecordCount> rejectedList = model.RecordCount?.Where(x => x.StatusCode == "REJECTED")?.ToList() ?? new List<RecordCount>(); ;

                //model.RecordCount = model.RecordCount?.Where(x => SatusIds.Contains(x.StatusId) && x.StatusCode != "REJECTED")?.OrderBy(y => y.Order)?.ToList() ?? new List<RecordCount>();

                //if (rejectedList.Count > 0)
                //{
                //    model.RecordCount.AddRange(rejectedList);
                //}

                model.SchemeId = SchemeId;
                model.DistrictId = DistrictId;
                model.Year = Year;

                return PartialView("SchemeCount", model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [Authorize(Roles = "USER")]
        public IActionResult Applications(string q)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();

                string StatusId = "0";
                string year = "";
                string SchemeId = "";
                string DistrictId = "";

                if (!string.IsNullOrEmpty(q))
                {
                    string[] queryStrings = Utils.StringFunctions.DecodeText(q).Split('~');

                    StatusId = queryStrings[0];
                    SchemeId = queryStrings[1];
                    year = queryStrings[2];
                    DistrictId = queryStrings[3];
                }
                SchemeCountFilterModel model = _userBAL.SetSchemeCountFilterValues(currentUser);

                if (model.StatusList != null && !string.IsNullOrWhiteSpace(StatusId))
                {
                    model.StatusList.ForEach(x =>
                    {
                        if (x.Value == StatusId)
                        {
                            x.Selected = true;
                        }
                        else
                        {
                            x.Selected = false;
                        }
                    });
                }
                if (model.DistrictList != null && !string.IsNullOrWhiteSpace(DistrictId))
                {
                    model.DistrictList.ForEach(x =>
                    {
                        if (x.Value == DistrictId)
                        {
                            x.Selected = true;
                        }
                        else
                        {
                            x.Selected = false;
                        }
                    });
                }
                if (model.SchemeList != null && !string.IsNullOrWhiteSpace(SchemeId))
                {
                    model.SchemeList.ForEach(x =>
                    {
                        if (x.Value == SchemeId)
                        {
                            x.Selected = true;
                        }
                        else
                        {
                            x.Selected = false;
                        }
                    });
                }
                if (model.YearList != null && !string.IsNullOrWhiteSpace(year))
                {
                    model.YearList.ForEach(x =>
                    {
                        if (x.Value == year)
                        {
                            x.Selected = true;
                        }
                        else
                        {
                            x.Selected = false;
                        }
                    });
                }

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public PartialViewResult LoadApplicationList(int SchemeId, int DistrictId, string Year, int Status, bool IsExpired = false)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                List<SchemeViewModel> list = null; // _schemeBAL.GetSchemeRecordList(SchemeId, currentUser.UserId, DistrictId, Year, Status, currentUser.SchemesIds ?? new List<int>(), "", IsExpired);
                return PartialView("ApplicationList", list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        private string GetDomainName(string url)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri uri))
            {
                if (uri.IsDefaultPort)
                {
                    return uri.Host;
                }
                else
                {
                    return $"{uri.Host}:{uri.Port}";
                }
            }
            else
            {
                throw new ArgumentException("Invalid URL format", nameof(url));
            }
        }

        public IActionResult LoadApplicationList1(DataTableAjaxPostModel sd)
        {
            try
            {


                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                sd.UserId = CurrentUserId;
                RegistrationFilterResponseModel<SchemeViewModel> list = _schemeBAL.GetSchemeRecordList1(sd, currentUser);

                string new_dn = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
                //string dummy_link = Url.ActionLink("Index", "EDP", new { q = "TestQuery" }) ?? "";
                //string old_dm = GetDomainName(dummy_link);

                if (list?.Records != null)
                {
                    int offset = sd.start;
                    foreach (var item in list.Records)
                    {
                        string actionButtons = "";
                        StringBuilder sb = new StringBuilder();

                        var qString_for_view = StringFunctions.EncodeText(item.SchemeId.ToString() + "~" + item.RecordNumber + "~" + "True" + "~" + "False" + "~" + "False");
                        var qLoanString_for_view = StringFunctions.EncodeText(item.SchemeId.ToString() + "~" + item.LoanId + "~" + "True" + "~" + "False" + "~" + "False" + "~" + item.RecordId);
                        var qLoanpayString_for_view = StringFunctions.EncodeText(item.SchemeId.ToString() + "~" + item.LoanId + "~" + "True" + "~" + "False" + "~" + "False");
                        var qString_for_edit = StringFunctions.EncodeText(item.SchemeId.ToString() + "~" + item.RecordNumber + "~" + "False" + "~" + "False" + "~" + "False");
                        var qString_for_approve = StringFunctions.EncodeText(item.SchemeId.ToString() + "~" + item.RecordNumber + "~" + "False" + "~" + "False" + "~" + "True");

                        if (item.IsExpired == true)
                        {
                            if (item.CanView)
                            {
                                string view_href = Url.ActionLink("Index", "EDP", new { q = qString_for_view }) ?? "";
                                sb.Append(@"<a href='" + view_href + "' title='View' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-eye' style='color:#4d4c4e;'></span></a>");

                                if (item.StatusCode != "SAVED")
                                {
                                    string view_href_2 = Url.ActionLink("Index", "EDP", new { q = qString_for_view, IsPrint = "1" }) ?? "";
                                    sb.Append(@"<a href='" + view_href_2 + "' title='Print' target='_blank' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-print' style='color:#4d4c4e;'></span></a>");
                                }
                            }
                        }
                        else
                        {
                            if (item.CanView)
                            {
                                string view_href = Url.ActionLink("Index", "EDP", new { q = qString_for_view }) ?? "";
                                sb.Append(@"<a href='" + view_href + "' title='View' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-eye' style='color:#4d4c4e;'></span></a>");

                                if (item.StatusCode != "SAVED")
                                {
                                    string view_href_2 = Url.ActionLink("Index", "EDP", new { q = qString_for_view, IsPrint = "1" }) ?? "";
                                    sb.Append(@"<a href='" + view_href_2 + "' title='Print' target='_blank' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-print' style='color:#4d4c4e;'></span></a>");
                                }
                            }
                            if (item.CanUpdate)
                            {
                                string view_href = Url.ActionLink("Index", "EDP", new { q = qString_for_edit }) ?? "";
                                sb.Append(@"<a href='" + view_href + "' title='Edit' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-pencil' style='color:blue;'></span></a>");
                            }
                            if (item.CanApprove && item.StatusCode != "SAVED")
                            {
                                string view_href = Url.ActionLink("Index", "EDP", new { q = qString_for_approve }) ?? "";
                                sb.Append(@"<a href='" + view_href + "' title='Approve' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-check' style='color:green;'></span></a>");
                            }
                            if (((item.SchemeCode == "NSES" && item.ParentId == 0 && item.CanMakePayment) || (item.SchemeCode != "NSES" && item.CanMakePayment)))
                            {
                                string view_href = Url.ActionLink("Index", "Loan", new { q = qLoanString_for_view }) ?? "";
                                sb.Append(@"<a href='" + view_href + "' title='Loan Calculation' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-credit-card' style='color:green;'></span></a>");

                                if (item.LoanId > 0)
                                {
                                    string view_href_2 = Url.ActionLink("Payment", "Loan", new { q = qLoanpayString_for_view }) ?? "";
                                    sb.Append(@"<a href='" + view_href_2 + "' title='Loan Payment' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-money' style='color:green;'></span></a>");
                                }
                            }
                            if (item.CanDelete)
                            {
                                sb.Append(@"<a title='Delete' onclick='OptionClick()' style='font-size:25px;'><span class='fa fa-trash' style='color:gray;'></span></a>");
                            }
                        }

                        string view_href_view = Url.ActionLink("Index", "EDP", new { q = qString_for_view }) ?? "";
                        item.RecordNumber = @"<a href='" + view_href_view + "' title='View' onclick='OptionClick()' style='color:#0b68a9;text-decoration:underline;font-weight:bold;'>" + item.RecordNumber + "</a>";

                        item.ActionString = sb.ToString();
                        item.ActionString = item.ActionString.Replace(new_dn, "");

                        item.DateString = item.Date.ToString("dd/MM/yyyy hh:mm:ss") ?? "";
                        if (!(item.IsBulkApprovedDate == default(DateTime)))
                        {
                            item.IsBulkApprovedDateString = item.IsBulkApprovedDate.ToString("dd/MM/yyyy hh:mm:ss") ?? "";
                        }
                        if (!(item.SubmittedDate == default(DateTime)))
                        {
                            item.SubmittedDateString = item.SubmittedDate.ToString("dd/MM/yyyy hh:mm:ss") ?? "";
                        }
                        if (!string.IsNullOrWhiteSpace(item.IsBulkApprovedByName))
                        {
                            if (item.IsBulkApproval)
                            {
                                item.ApprovalType = "Bulk";
                            }
                            else
                            {
                                item.ApprovalType = "Single";
                            }
                        }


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
                    data = list.Records ?? new List<SchemeViewModel>(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [Authorize(Roles = "USER")]
        public IActionResult ApplicationsModified()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);
                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                SchemeCountFilterModel model = _userBAL.SetSchemeCountFilterValues(currentUser);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        public IActionResult ApplicationsModifiedList(int SchemeId, int DistrictId, string FromDate, string ToDate, int Status)
        {
            try
            {
                DateTime fromDate = DateTime.ParseExact(FromDate, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
                DateTime toDate = DateTime.ParseExact(ToDate, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                List<ApplicationSubsidyDetailModel> list = _schemeBAL.GetSchemeModifiedList(SchemeId, DistrictId, fromDate, toDate, Status);
                return PartialView("ApplicationModifiedList", list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [Authorize(Roles = "USER")]
        public IActionResult ApplicationsInterestSubsidyPage()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                UserBAL _userBAL = new UserBAL(_ConnectionString, CurrentUserId);
                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                SchemeCountFilterModel model = _userBAL.SetSchemeCountFilterValues(currentUser);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        public IActionResult ApplicationsInterestSubsidyList(int SchemeId, int DistrictId, string FromDate, string ToDate, int Status)
        {
            try
            {
                DateTime fromDate = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime toDate = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                List<ApplicationInterestSubsidyModel> list = _schemeBAL.GetInterestSubsidyList(SchemeId, DistrictId, fromDate, toDate, Status);
                return PartialView("ApplicationsInterestSubsidyList", list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [Authorize(Roles = "USER")]
        public IActionResult ApplicationsInterestSubsidyForm(int MasterId)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);
                UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                ApplicationInterestSubsidyModel model = _schemeBAL.GetInterestSubsidyById(MasterId);

                model.SI_MasterId = MasterId;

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
        public int ApplicationsInterestSubsidyFormSave(ApplicationInterestSubsidyModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);

                int id = _schemeBAL.SaveInterestSubsidyDetails(model);

                return id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public PartialViewResult GetMailSMSLogList(int ApplicationId)
        {
            try
            {
                UserBAL _userBAL = new UserBAL(_ConnectionString, 0);
                List<log_Mail_SMS> list = _userBAL.GetMail_SMS_Log_List(new log_Mail_SMS() { ApplicationId = ApplicationId });
                return PartialView("MailSMSLogList", list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion User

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

        [HttpGet]
        public IActionResult GetStatusSelectListByScheme(int schemeId, bool isbulk = false)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);
                StatusBAL _statusBAL = new StatusBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> statusSelectList = new List<SelectListItem>();

                if (schemeId > 0)
                {
                    statusSelectList = new List<SelectListItem>() { new SelectListItem() { Text = "All Status", Value = "0" } };

                    List<ConfigStatusModel> statusList = _statusBAL.GetStatusList(schemeId);

                    if (statusList.Count > 0)
                    {
                        statusSelectList.AddRange(statusList.Select(x => new SelectListItem()
                        {
                            Value = x.Id.ToString(),
                            Text = x.StatusName
                        }).ToList());
                    }
                }
                else
                {
                    UserPrivillageInfoModel currentUser = HttpContext.Session.GetCurrentUser();
                    statusSelectList = new List<SelectListItem>() { new SelectListItem() { Text = "All Status", Value = "0" } };
                    statusSelectList.AddRange(_statusBAL.GetAllStatusList(currentUser.UserId));
                }
                if (isbulk)
                {
                    statusSelectList = statusSelectList?.Where(x => x.Text != "Rejected").ToList();
                }
                return Json(statusSelectList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
    }
}
