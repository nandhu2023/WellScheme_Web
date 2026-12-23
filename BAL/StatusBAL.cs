using DAL;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;

namespace BAL
{
    public class StatusBAL
    {
        private readonly StatusDAL _statusDAL;
        private readonly UserDAL _userDAL;
        private readonly int _currentUserId;
        public StatusBAL(string connectionstring, int currentUserId)
        {
            _statusDAL = new StatusDAL(connectionstring, currentUserId);
            _userDAL = new UserDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
        }
        public List<SelectListItem> Settings_GetDropdownListbyCode(string StausCode, int ConfigId, int p_Isgeneral, int p_Scheme)
        {
            return _statusDAL.Settings_GetDropdownListbyCode(StausCode, ConfigId, p_Isgeneral, p_Scheme);
        }
        public List<SelectListItem> Settings_GetBankBranchDropdownListbyCode(string StausCode, int ConfigId, int p_Isgeneral, int p_Scheme, int districtId)
        {
            return _statusDAL.Settings_GetBankBranchDropdownListbyCode(StausCode, ConfigId, p_Isgeneral, p_Scheme, districtId);
        }
        public int Settings_SaveValueChange(int p_Id, int p_IsDependent, string p_Value, string p_ValueTa, string p_Type)
        {
            return _statusDAL.Settings_SaveValueChange(p_Id, p_IsDependent, p_Value, p_ValueTa, p_Type);
        }

        public List<ConfigStatusModel> GetStatusList(int SchemeId)
        {
            return _statusDAL.GetStatusList(SchemeId);
        }

        public List<SelectListItem> GetAllStatusList(int UserId)
        {
            List<SelectListItem> StatusList = new List<SelectListItem>();
            UserModel user = _userDAL.GetUser(UserId);
            StatusList = new List<SelectListItem>();
            if (user.StatusList != null)
            {
                StatusList.AddRange(user.StatusList.Select(x => new SelectListItem() { Text = x.StatusName, Value = x.Id.ToString() }).OrderBy(x => x.Text));
            }
            return StatusList;
        }

        public StatusModel GetNextStatus(string CurrentStatusCode, int SchemeId)
        {
            return _statusDAL.GetNextStatus(CurrentStatusCode, SchemeId);
        }

        public StatusModel Status_GetLast(int SchemeId, int IsChild)
        {
            return _statusDAL.Status_GetLast(SchemeId, IsChild);
        }

        public StatusModel GetPreviousStatus(string CurrentStatusCode, int SchemeId)
        {
            return _statusDAL.GetPreviousStatus(CurrentStatusCode, SchemeId);
        }
    }
}
