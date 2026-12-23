using DAL;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Utils;
using Utils.UtilModels;

namespace BAL
{
    public class UserBAL
    {
        private readonly UserDAL _userDAL;
        private readonly StatusDAL _statusDAL;
        private readonly int _currentUserId;
        public UserBAL(string connectionstring, int currentUserId)
        {
            _userDAL = new UserDAL(connectionstring, currentUserId);
            _statusDAL = new StatusDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
        }

        public List<UserModel> GetUserList()
        {
            return _userDAL.GetUserList();
        }
        public int SaveUser(UserModel model)
        {
            string Opration = "";
            string Password = model.Password;

            if (model.Id > 0)
            {
                Opration = "updated";
            }
            else
            {
                Opration = "created";
            }

            model.Password = EncryptDecrypt.Encrypt(model.Password);

            int UserId = _userDAL.SaveUser(model);

            if (UserId > 0)
            {
                EmailModel email = new EmailModel();
                email.To = new List<string> { model.Email };
                email.Subject = "Account " + Opration + " in " + BrandContext.ShortName;
                email.Body = "Your account has been " + Opration + " in " + BrandContext.ShortName + ", Your password is {pass} , Please use your email id as user name. Thanks";
                email.BodyPlaceHolders = new Dictionary<string, string>() { };
                email.BodyPlaceHolders.Add("{pass}", Password ?? "12345");

                Utils.Mail.SendMailAsync(email);
            }

            return UserId;
        }
        public string GetDesignarionNameById(int DesignationId)
        {
            return _userDAL.GetDesignarionNameById(DesignationId);
        }
        public UserModel GetUserById(int Id)
        {
            UserModel user = _userDAL.GetUser(Id);
            if (!string.IsNullOrEmpty(user.Password))
            {
                user.Password = Utils.EncryptDecrypt.Decrypt(user.Password);
            }

            if (user.Bank_KeyValuePairs != null && !string.IsNullOrEmpty(user.BranchIds?.Trim()))
            {
                user.BranchList = new List<SelectListItem>();
                List<string> SelectedBranchIds = user.BranchIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToList();
                user.Branch_KeyValuePairs = new List<KeyValuePairs>();

                foreach (KeyValuePairs item in user.Bank_KeyValuePairs)
                {
                    List<SelectListItem> list = _statusDAL.Settings_GetBankBranchDropdownListbyCode("BRANCH", item.Int_Value, 1, -2, 0);
                    var optionGroup = new SelectListGroup() { Name = item.String_Key };
                    foreach (SelectListItem item2 in list)
                    {
                        if (string.IsNullOrWhiteSpace(item2.Value))
                        {
                            continue;
                        }
                        if (SelectedBranchIds.Contains(item2.Value) && int.TryParse(item2.Value, out int branchIdVal))
                        {
                            user.Branch_KeyValuePairs.Add(new KeyValuePairs()
                            {
                                String_Key = item2.Text,
                                Int_Key = branchIdVal
                            });
                        }
                        user.BranchList.Add(new SelectListItem()
                        {
                            Value = item2.Value,
                            Text = item2.Text,
                            Selected = SelectedBranchIds.Contains(item2.Value),
                            Group = optionGroup
                        });
                    }
                }
            }

            user.DistrictList ??= new List<SelectListItem>();
            user.SchemeList ??= new List<SelectListItem>();
            user.BankList ??= new List<SelectListItem>();
            user.BranchList ??= new List<SelectListItem>();
            user.RoleList = user.RoleList?.Where(x => x.Value?.Trim() != "-1")?.ToList() ?? new List<SelectListItem>();

            return user;
        }

        public List<SelectListItem> BuildBranchListForBanks(List<int>? bankIds, List<int>? selectedBranchIds = null)
        {
            List<SelectListItem> branchList = new List<SelectListItem>();
            if (bankIds == null || bankIds.Count == 0)
            {
                return branchList;
            }

            HashSet<string> selectedSet = selectedBranchIds != null
                ? selectedBranchIds.Select(id => id.ToString()).ToHashSet()
                : new HashSet<string>();

            var allBanks = _statusDAL.Settings_GetDropdownListbyCode("BANK", 0, 1, -2);
            foreach (int bankId in bankIds.Distinct())
            {
                string bankName = allBanks.FirstOrDefault(b => b.Value == bankId.ToString())?.Text ?? ("Bank " + bankId);
                var optionGroup = new SelectListGroup() { Name = bankName };
                List<SelectListItem> branches = _statusDAL.Settings_GetBankBranchDropdownListbyCode("BRANCH", bankId, 1, -2, 0);
                foreach (SelectListItem branch in branches)
                {
                    if (string.IsNullOrWhiteSpace(branch.Value))
                    {
                        continue;
                    }
                    branchList.Add(new SelectListItem()
                    {
                        Value = branch.Value,
                        Text = branch.Text,
                        Selected = selectedSet.Contains(branch.Value),
                        Group = optionGroup
                    });
                }
            }

            return branchList;
        }

        public bool VerifyEmail(string? email, int Id)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return true;
            }
            UserModel model = new UserModel();
            model.Email = email.Trim();
            model.Id = Id;
            int existCount = _userDAL.CheckUserEmailExist(model);
            return existCount <= 0;
        }
        public bool VerifyPhoneNumber(string? phone, int Id)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return true;
            }
            UserModel model = new UserModel();
            model.PhoneNumber = phone.Trim();
            model.Id = Id;
            int existCount = _userDAL.CheckUserPhoneNumberExist(model);
            return existCount <= 0;
        }
        public int DeleteUserById(int Id)
        {
            return _userDAL.DeleteUser(Id);
        }

        public SchemeCountFilterModel SetSchemeCountFilterValues(UserPrivillageInfoModel User)
        {
            SchemeCountFilterModel model = new SchemeCountFilterModel();

            int StartYear = 2022;
            int currentYear = DateTime.Now.Year;
            //if (DateTime.Now.Month < 4)
            //{
            //    currentYear = DateTime.Now.Year - 1;
            //}

            model.YearList = new List<SelectListItem>();

            do
            {
                string YearString = StartYear + "-" + (StartYear + 1);
                string YeartextString = "Apr " + StartYear + " - " + "March " + (StartYear + 1);
                model.YearList.Add(new SelectListItem() { Value = YearString, Text = YeartextString, Selected = (StartYear == currentYear) });

                StartYear = StartYear + 1;
            }
            while (currentYear >= StartYear);

            UserModel user = _userDAL.GetUser(User.UserId);

            model.SchemeList = new List<SelectListItem>();
            model.SchemeList.Add(new SelectListItem() { Text = "All Schemes", Value = "0" });
            if (user.Scheme_KeyValuePairs != null)
            {
                model.SchemeList.AddRange(user.Scheme_KeyValuePairs.Select(x => new SelectListItem() { Text = x.String_Key, Value = x.Int_Value.ToString() }).OrderBy(x => x.Text));
            }

            model.DistrictList = new List<SelectListItem>();
            model.DistrictList.Add(new SelectListItem() { Text = "All District", Value = "0" });
            if (user.District_KeyValuePairs != null)
            {
                model.DistrictList.AddRange(user.District_KeyValuePairs.Select(x => new SelectListItem() { Text = x.String_Key, Value = x.Int_Value.ToString() }).OrderBy(x => x.Text));
            }

            model.StatusList = new List<SelectListItem>();
            model.StatusList.Add(new SelectListItem() { Text = "All Status", Value = "0" });
            if (user.StatusList != null)
            {
                model.StatusList.AddRange(user.StatusList.Select(x => new SelectListItem() { Text = x.StatusName, Value = x.Id.ToString() }).OrderBy(x => x.Text));
            }

            return model;
        }



        public UserModel GetDistrictManager(int DistrictId, string RoleCode)
        {
            return _userDAL.GetDistrictManager(DistrictId, RoleCode);
        }
        public List<UserModel> GetUsersToSendMail(int DistrictId, int SchemeId, string StatusCode, int ApplicationMasterId = 0)
        {
            return _userDAL.GetUsersToSendMail(DistrictId, SchemeId, StatusCode, ApplicationMasterId);
        }
        public List<UserModel> GetUsersToSendSMS(int DistrictId, int SchemeId, string StatusCode, int ApplicationMasterId = 0)
        {
            return _userDAL.GetUsersToSendSMS(DistrictId, SchemeId, StatusCode, ApplicationMasterId);
        }

        public bool CheckUserExistOrNotByEmail(string Email)
        {
            return _userDAL.CheckUserExistOrNotByEmail(Email);
        }
        public string GetForgotPasswordOTP(string Email)
        {
            return _userDAL.GetForgotPasswordOTP(Email);
        }

        #region Mail_SMS_Log
        public int Mail_SMS_Log_Save(log_Mail_SMS model)
        {
            return _userDAL.Mail_SMS_Log_Save(model);
        }
        public List<log_Mail_SMS> GetMail_SMS_Log_List(log_Mail_SMS model)
        {
            return _userDAL.GetMail_SMS_Log_List(model);
        }
        public StatusModel GetStatusByCode(string StatusCode)
        {
            StatusModel model = _statusDAL.GetStatusByCode(StatusCode);
            return model;
        }
        #endregion Mail_SMS_Log

        public UserFieldValueModel User_Get_FieldValueList()
        {
            return _userDAL.User_Get_FieldValueList();
        }
        public UserModel GetUserByEmail(string Email)
        {
            return _userDAL.GetUserByEmail(Email);
        }
        public UserModel GetSuperAdminUser()
        {
            return _userDAL.GetSuperAdminUser();
        }
        public string TestFunction()
        {
            Thread.Sleep(3000);
            return "Test";
        }
    }
}
