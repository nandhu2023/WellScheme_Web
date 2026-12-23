using BAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Serilog;

namespace TAHDCO.Controllers
{
    public class StatusController : BaseController
    {
        private readonly string _ConnectionString;
        public StatusController(IConfiguration config)
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                EditModel model = new EditModel
                {
                    TypeList = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Select", Value = "" },
                    new SelectListItem { Text = "Scheme", Value = "SCHEME" },
                    new SelectListItem { Text = "Status", Value = "STATUS" },
                },
                    SchemeList = _settingsBAL.GetSchemeSelectList(),
                    ReferneceList = new List<SelectListItem>
                {
                    new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "Select", Value = "" },
                },
                };
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult GetList(string type, int schemeid, int configid = 0, int isgeneral = 0)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                StatusBAL _statusBAL = new StatusBAL(_ConnectionString, CurrentUserId);
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> list = new List<SelectListItem>();
                if (type != "" && type == "SCHEME")
                {
                    list = _settingsBAL.GetSchemeSelectList();
                }
                else if (type != "" && type != "STATUS")
                {
                    list = _statusBAL.Settings_GetDropdownListbyCode(type, configid, isgeneral, schemeid);

                    var selectItem = list?.FirstOrDefault(i => i.Text.ToLower().Trim() == "flower shop");
                    if (selectItem != null)
                    {
                        list.Remove(selectItem);
                        list.Insert(1, selectItem);
                    }
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult GetBranchList(string type, int schemeid, int districtId, int configid = 0, int isgeneral = 0)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                StatusBAL _statusBAL = new StatusBAL(_ConnectionString, CurrentUserId);
                List<SelectListItem> list = new List<SelectListItem>();
                list = _statusBAL.Settings_GetBankBranchDropdownListbyCode(type, configid, isgeneral, schemeid, districtId);
                return Json(list);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        public IActionResult GetData(string type, int schemeid, int Id)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                StatusBAL _statusBAL = new StatusBAL(_ConnectionString, CurrentUserId);
                SettingsBAL _settingsBAL = new SettingsBAL(_ConnectionString, CurrentUserId);

                List<SelectListItem> list = new List<SelectListItem>();
                string valq = "";
                string valueTa = "";
                if (type != "" && type == "SCHEME")
                {
                    list = _settingsBAL.GetSchemeSelectList();
                    valq = list.Where(x => x.Value == schemeid.ToString())?.FirstOrDefault()?.Text.Split("/")[0] ?? "";
                    valueTa = list.Where(x => x.Value == schemeid.ToString())?.FirstOrDefault()?.Text.Split("/")[1] ?? "";
                }
                else if (type != "" && type == "STATUS")
                {
                    list = _statusBAL.Settings_GetDropdownListbyCode("STATUS", 0, 0, schemeid);
                    valq = list.Where(x => x.Value == Id.ToString())?.FirstOrDefault()?.Text.Split("/")[0] ?? "";
                    valueTa = list.Where(x => x.Value == Id.ToString())?.FirstOrDefault()?.Text.Split("/")[1] ?? "";
                }
                return Json(new { valq, valueTa });
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
        [HttpPost]
        public IActionResult Index(EditModel model)
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                StatusBAL _statusBAL = new StatusBAL(_ConnectionString, CurrentUserId);

                var val = _statusBAL.Settings_SaveValueChange(model.Type == "SCHEME" ? model.SchemeId : model.ReferneceId, 0, model.ValueEng, model.ValueTa, model.Type);
                return Json(val);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
    }
}
