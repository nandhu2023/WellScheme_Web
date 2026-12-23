
using DAL;
using Model;
using System.Data;

namespace BAL
{
    public class LoginBAL
    {
        private readonly LoginDAL loginDAL;
        private readonly UserDAL UserDAL;
        private readonly SettingsDAL SettingDAL;
        public LoginBAL(string connectionstring)
        {
            loginDAL = new LoginDAL(connectionstring);
            UserDAL = new UserDAL(connectionstring, 0);
            SettingDAL = new SettingsDAL(connectionstring, 0);
        }

        public int ValidateUser(string username, string password)
        {
            return loginDAL.ValidateUser(username, password);
        }
        public UserPrivillageInfoModel GetUserPrivillageInfo(int UserId)
        {
            UserPrivillageInfoModel model = new UserPrivillageInfoModel();

            UserModel user = UserDAL.GetUserList(UserId)[0];

            model.UserId = UserId;
            model.RoleId = user.RoleId;
            model.FirstName = user.FirstName;
            model.LastName = user.LastName;
            model.Email = user.Email;
            model.PhoneNumber = user.PhoneNumber;
            model.IsSuperAdmin = user.IsSuperAdmin;
            model.JobTitle = user.JobTitle;

            model.Designation = UserDAL.GetDesignarionNameById(model.RoleId);

            if (!string.IsNullOrEmpty(user.DistrictsIds?.Trim()))
            {
                model.DistrictsIds = user.DistrictsIds.Split(',').Select(x => Convert.ToInt32(x.Trim())).ToList();
            }
            if (!string.IsNullOrEmpty(user.SchemesIds?.Trim()))
            {
                model.SchemesIds = user.SchemesIds.Split(',').Select(x => Convert.ToInt32(x.Trim())).ToList();
            }
            if (!string.IsNullOrEmpty(user.BankIds?.Trim()))
            {
                model.BankIds = user.BankIds.Split(',').Select(x => Convert.ToInt32(x.Trim())).ToList();
            }
            if (!string.IsNullOrEmpty(user.BranchIds?.Trim()))
            {
                model.BranchIds = user.BranchIds.Split(',').Select(x => Convert.ToInt32(x.Trim())).ToList();
            }

            model.Privillage = SettingDAL.GetRolePrivilegeByUserId(UserId);

            return model;
        }
        public UserModel GetUserDetailsByID(int userid)
        {
            return loginDAL.GetUserDetailsByID(userid);
        }
        public ApplicantModel GetApplicantBy(int Id, int Mobile)
        {
            return loginDAL.GetApplicantBy(Id, Mobile);
        }
        public int SaveApplicant(string MobileNumber)
        {
            return loginDAL.SaveApplicant(MobileNumber);
        }
        public bool CheckUserExistOrNotByEmail(string Email)
        {
            return UserDAL.CheckUserExistOrNotByEmail(Email);
        }
        public bool UpdateForgotPasswordOTP(string Email, string OTP)
        {
            return UserDAL.UpdateForgotPasswordOTP(Email, OTP);
        }
        public bool UpdateNewPassword(string Email, string Password)
        {
            return UserDAL.UpdateNewPassword(Email, Password);
        }
        public string GetForgotPasswordOTP(string Email)
        {
            return UserDAL.GetForgotPasswordOTP(Email);
        }
    }
}