using BAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
using Serilog;
using System.Data;
using TAHDCO.Helpers;
using Utils;

namespace TAHDCO.Controllers
{
    [Authorize(Roles = "APPLICANT")]
    public class ApplicantController : BaseController
    {
        private readonly IConfiguration _config;
        private readonly EligibilityBAL _eligibilityBAL;
        private readonly SettingsBAL _settingsBAL;
        private readonly SchemeBAL _schemeBAL;
        private readonly EDPBAL _edpBAL;
        private readonly UserBAL _userBAL;
        private readonly StatusBAL _statusBAL;
        public ApplicantController(IConfiguration config)
        {
            _config = config;
            _eligibilityBAL = new EligibilityBAL(config.GetConnectionString("DefaultConnection"), 1);
            _settingsBAL = new SettingsBAL(config.GetConnectionString("DefaultConnection"), 1);
            _schemeBAL = new SchemeBAL(config.GetConnectionString("DefaultConnection"), 1);
            _edpBAL = new EDPBAL(config.GetConnectionString("DefaultConnection"), 1);
            _userBAL = new UserBAL(config.GetConnectionString("DefaultConnection"), 1);
            _statusBAL = new StatusBAL(config.GetConnectionString("DefaultConnection"), 1);
        }

        #region Application Search
        public IActionResult Index()
        {
            try
            {
                //string TestString = EncryptDecrypt.Encrypt("0");

                return View();
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public PartialViewResult ApplicationList(string SearchString, string SearchType)
        {
            try
            {
                string userName_mobile = HttpContext.Session.GetString("UserName")?.ToString() ?? "";

                if (string.IsNullOrEmpty(SearchString))
                {
                    if (!string.IsNullOrEmpty(userName_mobile))
                    {
                        SearchString = userName_mobile;
                    }
                }

                List<SchemeViewModel> list = new List<SchemeViewModel>();

                if (SearchType == "Load" || SearchType == "TrackYourStatus")
                {
                    list = _schemeBAL.GetSchemeRecordByNumber(SearchString, userName_mobile);
                }
                else if (SearchType == "UploadUC")
                {
                    _schemeBAL.GetSchemeRecordByNumber(SearchString, userName_mobile).ForEach(x =>
                    {
                        string lastStatus = _statusBAL.GetPreviousStatus("UCUPLOD", x.SchemeId).StatusCode;
                        if (x.StatusCode?.Trim()?.ToLower() == lastStatus?.Trim()?.ToLower())
                        {
                            list.Add(x);
                        }
                    });
                }
                else if (SearchType == "RequestMoney" || SearchType == "LoanRePayment")
                {
                    _schemeBAL.GetSchemeRecordByNumber(SearchString, userName_mobile).ForEach(x =>
                    {
                        string lastStatus = _statusBAL.Status_GetLast(x.SchemeId, (x.ParentId > 0 ? 1 : 0)).StatusCode;
                        if (x.StatusCode?.Trim()?.ToLower() == lastStatus?.Trim()?.ToLower())
                        {
                            list.Add(x);
                        }
                    });
                }

                ViewBag.SearchType = SearchType;

                return PartialView(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        public IActionResult UploadUCApplication()
        {
            try
            {
                string SearchString = HttpContext.Session.GetString("UserName")?.ToString() ?? "";

                List<SchemeViewModel> list = _schemeBAL.GetSchemeRecordByNumber(SearchString, SearchString)?.Where(x => x.StatusCode == "UCUPLOD")?.ToList() ?? new List<SchemeViewModel>();
                return View(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult MoneyRequestApplication()
        {
            try
            {
                string SearchString = HttpContext.Session.GetString("UserName")?.ToString() ?? "";

                //_statusBAL.Status_GetLast();

                List<SchemeViewModel> list = _schemeBAL.GetSchemeRecordByNumber(SearchString, SearchString)?.Where(x => x.StatusCode == "UCUPLOD")?.ToList() ?? new List<SchemeViewModel>();
                return View(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        [HttpGet]
        public IActionResult UploadUC(string q)
        {
            try
            {
                int masterId = Convert.ToInt32(StringFunctions.DecodeText(q));
                UCUploadModel model = _edpBAL.Get_EDU_UC_Details(masterId);
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult UploadUC(UCUploadModel model)
        {
            try
            {
                bool res = _edpBAL.Save_EDU_UC_Details(model);

                if (res)
                {
                    EDPModel edpmodel = new EDPModel();

                    edpmodel.MasterDetails = new Scheme_MasterDetails();
                    edpmodel.MasterDetails.SchemeId = model.SchemeId;
                    edpmodel.MasterDetails.IsView = false;
                    edpmodel = _edpBAL.GetEDPDetailsById(edpmodel, model.ApplicationNumber);

                    if (model != null)
                    {
                        _config.SendApplicationMessage(edpmodel, edpmodel.MasterDetails, $"{Request.Scheme}://{Request.Host}");
                    }

                    TempData["SuccessMsg"] = "UC Document Saved Successfully";

                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMsg"] = "Somthing Went Wrong, Please try again!";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        #endregion Application Search
    }
}
