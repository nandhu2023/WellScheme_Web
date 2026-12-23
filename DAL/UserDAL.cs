using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using System.Data;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class UserDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;
        public UserDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }

        public List<UserModel> GetUserList(int UserId = 0)
        {
            List<UserModel> list = new List<UserModel>();

            string Query = "SELECT Id, FirstName, LastName, Email, PhoneNumber, DistrictsIds, SchemesIds, BankIds, BranchIds, RoleId, CreatedBy, CreatedDate, Updatedby, UpdatedDate, IsSuperAdmin, JobTitle FROM account_userdetails WHERE ifnull(Deletedby,0)=0";

            if (UserId > 0)
            {
                Query += " AND Id=" + UserId + ";";
            }

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        UserModel model = new UserModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.FirstName = dr["FirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.LastName = dr["LastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                        {
                            model.JobTitle = dr["JobTitle"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                        {
                            model.Email = dr["Email"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                        {
                            model.PhoneNumber = dr["PhoneNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictsIds"].ToString()))
                        {
                            model.DistrictsIds = dr["DistrictsIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemesIds"].ToString()))
                        {
                            model.SchemesIds = dr["SchemesIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BankIds"].ToString()))
                        {
                            model.BankIds = dr["BankIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BranchIds"].ToString()))
                        {
                            model.BranchIds = dr["BranchIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        {
                            model.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            model.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        {
                            model.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsSuperAdmin"].ToString()))
                        {
                            model.IsSuperAdmin = Convert.ToBoolean(Convert.ToInt32(dr["IsSuperAdmin"].ToString()));
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }

        public int SaveUser(UserModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pFirstName", Value = model.FirstName },
                new MySqlParameter(){ ParameterName = "pLastName", Value = model.LastName },
                new MySqlParameter(){ ParameterName = "pJobTitle", Value = model.JobTitle },
                new MySqlParameter(){ ParameterName = "pEmail", Value = model.Email },
                new MySqlParameter(){ ParameterName = "pPhoneNumber", Value = model.PhoneNumber },
                new MySqlParameter(){ ParameterName = "pDistrictsIds", Value = model.DistrictsIds },
                new MySqlParameter(){ ParameterName = "pSchemesIds", Value = model.SchemesIds },
                new MySqlParameter(){ ParameterName = "pBankIds", Value = model.BankIds },
                new MySqlParameter(){ ParameterName = "pBranchIds", Value = model.BranchIds },
                new MySqlParameter(){ ParameterName = "pRoleId", Value = Convert.ToString(model.RoleId) },
                new MySqlParameter(){ ParameterName = "pPassword", Value = model.Password },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now.ToString("yyyy-MM-dd") },
               };
            string res = _mySqlHelper.ExecuteScalar("User_Save", CommandType.StoredProcedure, param);

            int UserId = Convert.ToInt32(res);

            if (UserId > 0)
            {
                SaveUserSubTable("D", UserId, model.Districts);
                SaveUserSubTable("S", UserId, model.Schemes);
                SaveUserSubTable("BA", UserId, model.Banks);
                SaveUserSubTable("BR", UserId, model.Branches);
            }

            return UserId;
        }

        public bool SaveUserSubTable(string code, int UserId, List<int> Ids)
        {
            string DeleteQuery = "DELETE FROM account_user_SubTable_Value WHERE Code='" + code + "' AND UserId=" + UserId + ";";

            _mySqlHelper.ExecuteNonQuery(DeleteQuery, CommandType.Text);

            if (Ids == null || Ids.Count == 0)
            {
                return true;
            }

            string InsertQuery = "INSERT INTO account_user_SubTable_Value(UserId,Code,Value) VALUES";

            foreach (int Id in Ids)
            {
                InsertQuery += "(" + UserId + ", '" + code + "', " + Id + "),";
            }

            InsertQuery = InsertQuery.Remove(InsertQuery.Length - 1);

            _mySqlHelper.ExecuteNonQuery(InsertQuery, CommandType.Text);

            return true;
        }
        public string GetDesignarionNameById(int DesignationId)
        {
            string RoleName = "";
            string Query = "SELECT RoleName FROM master_role WHERE Id=" + DesignationId + " LIMIT 1;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["RoleName"].ToString()))
                        {
                            RoleName = dr["RoleName"].ToString() ?? "";
                        }
                    }
                }
            }
            return RoleName;
        }

        public UserModel GetUser(int UserId = 0)
        {
            UserModel model = new UserModel();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = UserId }
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("User_Get", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        model.DistrictList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[0], true);
                        model.District_KeyValuePairs = CommonFunctionsDAL.GenerateKeyValuePairListItemFromTable(ds.Tables[0]);
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.BankList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[1], true);
                        model.Bank_KeyValuePairs = CommonFunctionsDAL.GenerateKeyValuePairListItemFromTable(ds.Tables[1]);
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        //model.BranchList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[2], true);
                        model.Branch_KeyValuePairs = CommonFunctionsDAL.GenerateKeyValuePairListItemFromTable(ds.Tables[2]);
                    }
                    if (ds.Tables.Count > 3 && ds.Tables[3] != null)
                    {
                        model.SchemeList = new List<SelectListItem>();
                        model.Scheme_KeyValuePairs = new List<KeyValuePairs>();

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            SelectListItem schemeItem = new SelectListItem();
                            KeyValuePairs kvp = new KeyValuePairs();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                schemeItem.Value = dr["Id"].ToString();
                                kvp.Int_Value = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                schemeItem.Text = (dr["SchemeName"]?.ToString() ?? "");
                                kvp.String_Key = (dr["SchemeName"]?.ToString() ?? "");
                            }

                            model.Scheme_KeyValuePairs.Add(kvp);
                            model.SchemeList.Add(schemeItem);
                        }
                    }
                    if (ds.Tables.Count > 4 && ds.Tables[4] != null)
                    {
                        model.RoleList = new List<SelectListItem>();

                        foreach (DataRow dr in ds.Tables[4].Rows)
                        {
                            SelectListItem SelectItem = new SelectListItem();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                SelectItem.Value = dr["Id"].ToString();
                            }
                            if (!string.IsNullOrEmpty(dr["RoleName"].ToString()))
                            {
                                SelectItem.Text = (dr["RoleName"]?.ToString() ?? "");
                            }

                            model.RoleList.Add(SelectItem);
                        }
                    }
                    if (ds.Tables.Count > 5 && ds.Tables[5] != null)
                    {
                        foreach (DataRow dr in ds.Tables[5].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.FirstName = dr["FirstName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.LastName = dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                            {
                                model.JobTitle = dr["JobTitle"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                            {
                                model.Email = dr["Email"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                            {
                                model.PhoneNumber = dr["PhoneNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DistrictsIds"].ToString()))
                            {
                                model.DistrictsIds = dr["DistrictsIds"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemesIds"].ToString()))
                            {
                                model.SchemesIds = dr["SchemesIds"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BankIds"].ToString()))
                            {
                                model.BankIds = dr["BankIds"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BranchIds"].ToString()))
                            {
                                model.BranchIds = dr["BranchIds"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                            {
                                model.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Password"].ToString()))
                            {
                                model.Password = dr["Password"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                            {
                                model.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                            {
                                model.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                            {
                                model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IsSuperAdmin"].ToString()))
                            {
                                model.IsSuperAdmin = Convert.ToBoolean(Convert.ToInt32(dr["IsSuperAdmin"].ToString()));
                            }
                        }
                    }
                    if (ds.Tables.Count > 6 && ds.Tables[6] != null)
                    {
                        model.StatusList = new List<ConfigStatusModel>();

                        foreach (DataRow dr in ds.Tables[6].Rows)
                        {
                            ConfigStatusModel item = new ConfigStatusModel();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                item.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                item.StatusName = dr["StatusName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusNameTa"].ToString()))
                            {
                                item.StatusNameTa = dr["StatusNameTa"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                            {
                                item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                            {
                                item.OrderNo = Convert.ToInt32(dr["SortOrder"].ToString());
                            }

                            if (!model.StatusList.Select(i => i.Id).Contains(item.Id))
                            {
                                model.StatusList.Add(item);
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(model.DistrictsIds) && model.DistrictList?.Count > 0)
                    {
                        List<string> DistrictsIds = model.DistrictsIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                        model.DistrictList.ForEach(x =>
                        {
                            if (DistrictsIds.Contains(x.Value))
                            {
                                x.Selected = true;
                            }
                        });

                        if (model.District_KeyValuePairs != null)
                        {
                            List<int> parsedIds = DistrictsIds.Select(x => int.TryParse(x, out int v) ? v : -1).Where(v => v >= 0).ToList();
                            model.District_KeyValuePairs.RemoveAll(r => !parsedIds.Contains(r.Int_Value));
                        }
                    }
                    if (!string.IsNullOrEmpty(model.SchemesIds) && model.SchemeList?.Count > 0)
                    {
                        List<string> SchemesIds = model.SchemesIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                        model.SchemeList.ForEach(x =>
                        {
                            if (SchemesIds.Contains(x.Value))
                            {
                                x.Selected = true;
                            }
                        });

                        if (model.Scheme_KeyValuePairs != null)
                        {
                            List<int> parsedIds = SchemesIds.Select(x => int.TryParse(x, out int v) ? v : -1).Where(v => v >= 0).ToList();
                            model.Scheme_KeyValuePairs.RemoveAll(r => !parsedIds.Contains(r.Int_Value));
                        }
                    }
                    if (!string.IsNullOrEmpty(model.BankIds) && model.BankList?.Count > 0)
                    {
                        List<string> BankIds = model.BankIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                        model.BankList.ForEach(x =>
                        {
                            if (BankIds.Contains(x.Value))
                            {
                                x.Selected = true;
                            }
                        });
                        if (model.Bank_KeyValuePairs != null)
                        {
                            List<int> parsedIds = BankIds.Select(x => int.TryParse(x, out int v) ? v : -1).Where(v => v >= 0).ToList();
                            model.Bank_KeyValuePairs.RemoveAll(r => !parsedIds.Contains(r.Int_Value));
                        }
                    }
                    if (!string.IsNullOrEmpty(model.BranchIds) && model.BranchList?.Count > 0)
                    {
                        List<string> BranchIds = model.BranchIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                        model.BranchList.ForEach(x =>
                        {
                            if (BranchIds.Contains(x.Value))
                            {
                                x.Selected = true;
                            }
                        });
                        if (model.Branch_KeyValuePairs != null)
                        {
                            List<int> parsedIds = BranchIds.Select(x => int.TryParse(x, out int v) ? v : -1).Where(v => v >= 0).ToList();
                            model.Branch_KeyValuePairs.RemoveAll(r => !parsedIds.Contains(r.Int_Value));
                        }
                    }
                    if (model.RoleId > 0 && model.RoleList?.Count > 0)
                    {
                        model.RoleList.ForEach(x =>
                        {
                            if (model.RoleId.ToString() == x.Value.Trim())
                            {
                                x.Selected = true;
                            }
                        });
                    }
                }
            }
            return model;
        }

        public int DeleteUser(int Id)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd");

            string Query = "UPDATE account_userdetails SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + Id;

            bool res = _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);

            if (res)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public int CheckUserPhoneNumberExist(UserModel user)
        {
            if (string.IsNullOrWhiteSpace(user?.PhoneNumber))
            {
                return 0;
            }

            string Query = user.Id > 0
                ? "SELECT Id FROM account_userdetails WHERE ifnull(Deletedby,0)=0 AND PhoneNumber=@PhoneNumber AND Id<>@Id"
                : "SELECT Id FROM account_userdetails WHERE ifnull(Deletedby,0)=0 AND PhoneNumber=@PhoneNumber";

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter("@PhoneNumber", user.PhoneNumber.Trim()),
                new MySqlParameter("@Id", user.Id)
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand(Query, CommandType.Text, param))
            {
                return dt?.Rows.Count ?? 0;
            }
        }

        public int CheckUserEmailExist(UserModel user)
        {
            if (string.IsNullOrWhiteSpace(user?.Email))
            {
                return 0;
            }

            string Query = user.Id > 0
                ? "SELECT Id FROM account_userdetails WHERE ifnull(Deletedby,0)=0 AND Email=@Email AND Id<>@Id"
                : "SELECT Id FROM account_userdetails WHERE ifnull(Deletedby,0)=0 AND Email=@Email";

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter("@Email", user.Email.Trim()),
                new MySqlParameter("@Id", user.Id)
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand(Query, CommandType.Text, param))
            {
                return dt?.Rows.Count ?? 0;
            }
        }

        public UserModel GetDistrictManager(int DistrictId, string RoleCode)
        {
            UserModel model = new UserModel();

            string Query = @"SELECT Id, FirstName, LastName, Email, PhoneNumber, DistrictsIds, SchemesIds, BankIds, BranchIds, RoleId, CreatedBy, CreatedDate, Updatedby, UpdatedDate, IsSuperAdmin, JobTitle FROM account_userdetails AUD 
                            INNER JOIN account_user_subtable_value AUSV ON AUSV.UserId = AUD.Id AND AUSV.Code = 'D' 
                            WHERE AUD.RoleId=(SELECT mr.Id FROM master_role mr WHERE mr.RoleCode='REPLACE_ROLE_CODE_HERE' LIMIT 1) AND ifnull(AUD.Deletedby,0)=0
                            AND AUSV.Value=" + DistrictId + " LIMIT 1;";

            Query = Query.Replace("REPLACE_ROLE_CODE_HERE", RoleCode);

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.FirstName = dr["FirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.LastName = dr["LastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                        {
                            model.JobTitle = dr["JobTitle"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                        {
                            model.Email = dr["Email"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                        {
                            model.PhoneNumber = dr["PhoneNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictsIds"].ToString()))
                        {
                            model.DistrictsIds = dr["DistrictsIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemesIds"].ToString()))
                        {
                            model.SchemesIds = dr["SchemesIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BankIds"].ToString()))
                        {
                            model.BankIds = dr["BankIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BranchIds"].ToString()))
                        {
                            model.BranchIds = dr["BranchIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        {
                            model.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            model.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        {
                            model.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsSuperAdmin"].ToString()))
                        {
                            model.IsSuperAdmin = Convert.ToBoolean(Convert.ToInt32(dr["IsSuperAdmin"].ToString()));
                        }
                    }
                }
            }

            return model;
        }

        public List<UserModel> GetUsersToSendMail(int DistrictId, int SchemeId, string StatusCode, int ApplicationMasterId)
        {
            List<UserModel> list = new List<UserModel>();

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "p_StatusCode", Value = StatusCode },
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = ApplicationMasterId },
                new MySqlParameter(){ ParameterName = "p_Via", Value = "MAIL" }
               };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("User_GetToSendMail", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        UserModel model = new UserModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.FirstName = dr["FirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.LastName = dr["LastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                        {
                            model.JobTitle = dr["JobTitle"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                        {
                            model.Email = dr["Email"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                        {
                            model.PhoneNumber = dr["PhoneNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictsIds"].ToString()))
                        {
                            model.DistrictsIds = dr["DistrictsIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemesIds"].ToString()))
                        {
                            model.SchemesIds = dr["SchemesIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BankIds"].ToString()))
                        {
                            model.BankIds = dr["BankIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BranchIds"].ToString()))
                        {
                            model.BranchIds = dr["BranchIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        {
                            model.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            model.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        {
                            model.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsSuperAdmin"].ToString()))
                        {
                            model.IsSuperAdmin = Convert.ToBoolean(Convert.ToInt32(dr["IsSuperAdmin"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["RoleCode"].ToString()))
                        {
                            model.Role = dr["RoleCode"].ToString() ?? "";
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }

        public List<UserModel> GetUsersToSendSMS(int DistrictId, int SchemeId, string StatusCode, int ApplicationMasterId)
        {
            List<UserModel> list = new List<UserModel>();

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "p_StatusCode", Value = StatusCode },
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = ApplicationMasterId },
                new MySqlParameter(){ ParameterName = "p_Via", Value = "SMS" }
               };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("User_GetToSendMail", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        UserModel model = new UserModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.FirstName = dr["FirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.LastName = dr["LastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                        {
                            model.JobTitle = dr["JobTitle"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                        {
                            model.Email = dr["Email"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                        {
                            model.PhoneNumber = dr["PhoneNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictsIds"].ToString()))
                        {
                            model.DistrictsIds = dr["DistrictsIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemesIds"].ToString()))
                        {
                            model.SchemesIds = dr["SchemesIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BankIds"].ToString()))
                        {
                            model.BankIds = dr["BankIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BranchIds"].ToString()))
                        {
                            model.BranchIds = dr["BranchIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        {
                            model.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            model.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        {
                            model.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsSuperAdmin"].ToString()))
                        {
                            model.IsSuperAdmin = Convert.ToBoolean(Convert.ToInt32(dr["IsSuperAdmin"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["RoleCode"].ToString()))
                        {
                            model.Role = dr["RoleCode"].ToString() ?? "";
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }

        public bool CheckUserExistOrNotByEmail(string Email)
        {
            int UserId = 0;
            string Query = "SELECT Id FROM account_userdetails WHERE Email='" + Email + "' LIMIT 1;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            UserId = Convert.ToInt32(dr["Id"].ToString());
                        }
                    }
                }
            }

            if (UserId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool UpdateForgotPasswordOTP(string Email, string OTP)
        {
            string Query = "UPDATE account_userdetails SET ForgotPasswordOTP='" + OTP + "' WHERE Email='" + Email + "';";
            return _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
        }

        public bool UpdateNewPassword(string Email, string Password)
        {
            string Query = "UPDATE account_logindetails SET Password='" + Password + "' WHERE UserName='" + Email + "';";
            return _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
        }

        public string GetForgotPasswordOTP(string Email)
        {
            string ForgotPasswordOTP = "";
            string Query = "SELECT ForgotPasswordOTP FROM account_userdetails WHERE Email='" + Email + "' LIMIT 1;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["ForgotPasswordOTP"].ToString()))
                        {
                            ForgotPasswordOTP = dr["ForgotPasswordOTP"].ToString() ?? "";
                        }
                    }
                }
            }
            return ForgotPasswordOTP;
        }

        public UserModel GetUserByEmail(string Email)
        {
            UserModel model = new UserModel();

            string Query = @"SELECT AUD.Id, AUD.FirstName, AUD.LastName, AUD.Email, AUD.PhoneNumber,
                             AUD.DistrictsIds, AUD.SchemesIds, AUD.BankIds, AUD.BranchIds,
                             AUD.RoleId, AUD.CreatedBy, AUD.CreatedDate, AUD.Updatedby,
                             AUD.UpdatedDate, AUD.IsSuperAdmin, AUD.JobTitle,
                             MR.RoleName AS Role
                      FROM account_userdetails AUD
                      LEFT JOIN master_role MR ON MR.Id = AUD.RoleId
                      WHERE ifnull(AUD.Deletedby,0)=0
                      AND AUD.Email='" + Email + @"'
                      LIMIT 1;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        model.Id = Convert.ToInt32(dr["Id"].ToString());
                    if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        model.FirstName = dr["FirstName"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        model.LastName = dr["LastName"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                        model.JobTitle = dr["JobTitle"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                        model.Email = dr["Email"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                        model.PhoneNumber = dr["PhoneNumber"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["DistrictsIds"].ToString()))
                        model.DistrictsIds = dr["DistrictsIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["SchemesIds"].ToString()))
                        model.SchemesIds = dr["SchemesIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["BankIds"].ToString()))
                        model.BankIds = dr["BankIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["BranchIds"].ToString()))
                        model.BranchIds = dr["BranchIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        model.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                    if (!string.IsNullOrEmpty(dr["Role"].ToString()))
                        model.Role = dr["Role"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        model.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
                    if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                    if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        model.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                    if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                    if (!string.IsNullOrEmpty(dr["IsSuperAdmin"].ToString()))
                        model.IsSuperAdmin = Convert.ToBoolean(Convert.ToInt32(dr["IsSuperAdmin"].ToString()));
                }
            }

            return model;
        }

        public UserModel GetSuperAdminUser()
        {
            UserModel model = new UserModel();

            string Query = @"SELECT Id, FirstName, LastName, Email, PhoneNumber,
                             DistrictsIds, SchemesIds, BankIds, BranchIds,
                             RoleId, CreatedBy, CreatedDate, Updatedby,
                             UpdatedDate, IsSuperAdmin, JobTitle
                      FROM account_userdetails
                      WHERE ifnull(Deletedby,0)=0
                      AND IsSuperAdmin = 1
                      LIMIT 1;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        model.Id = Convert.ToInt32(dr["Id"].ToString());
                    if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        model.FirstName = dr["FirstName"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        model.LastName = dr["LastName"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                        model.JobTitle = dr["JobTitle"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                        model.Email = dr["Email"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                        model.PhoneNumber = dr["PhoneNumber"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["DistrictsIds"].ToString()))
                        model.DistrictsIds = dr["DistrictsIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["SchemesIds"].ToString()))
                        model.SchemesIds = dr["SchemesIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["BankIds"].ToString()))
                        model.BankIds = dr["BankIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["BranchIds"].ToString()))
                        model.BranchIds = dr["BranchIds"].ToString() ?? "";
                    if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        model.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                    if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        model.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
                    if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                    if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        model.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                    if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                    if (!string.IsNullOrEmpty(dr["IsSuperAdmin"].ToString()))
                        model.IsSuperAdmin = Convert.ToBoolean(Convert.ToInt32(dr["IsSuperAdmin"].ToString()));
                }
            }

            return model;
        }

        #region Mail_SMS_Log
        public int Mail_SMS_Log_Save(log_Mail_SMS model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "p_LogType", Value = model.LogType },
                new MySqlParameter(){ ParameterName = "p_Email", Value = model.Email },
                new MySqlParameter(){ ParameterName = "p_UserRole", Value = model.UserRole },
                new MySqlParameter(){ ParameterName = "p_MobileNumber", Value = model.MobileNumber },
                new MySqlParameter(){ ParameterName = "p_MsgSubject", Value = model.MsgSubject },
                new MySqlParameter(){ ParameterName = "p_MsgBody", Value = model.MsgBody },
                new MySqlParameter(){ ParameterName = "p_ApplicationId", Value = model.ApplicationId },
                new MySqlParameter(){ ParameterName = "p_ApplicationFromStatus", Value = model.ApplicationFromStatus },
                new MySqlParameter(){ ParameterName = "p_ApplicationToStatus", Value = model.ApplicationToStatus },
                new MySqlParameter(){ ParameterName = "p_ActionById", Value = model.ActionById },
                new MySqlParameter(){ ParameterName = "p_LoggedDate", Value = DateTime.Now },
                new MySqlParameter(){ ParameterName = "p_Status", Value = model.Status }
               };
            string res = _mySqlHelper.ExecuteScalar("logs_Mail_SMS_Save", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public List<log_Mail_SMS> GetMail_SMS_Log_List(log_Mail_SMS model)
        {
            List<log_Mail_SMS> list = new List<log_Mail_SMS>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "p_LogType", Value = model.LogType },
                new MySqlParameter(){ ParameterName = "p_Email", Value = model.Email },
                new MySqlParameter(){ ParameterName = "p_MobileNumber", Value = model.MobileNumber },
                new MySqlParameter(){ ParameterName = "p_ApplicationId", Value = model.ApplicationId },
                new MySqlParameter(){ ParameterName = "p_ActionById", Value = model.ActionById },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("logs_Mail_SMS_Get", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            log_Mail_SMS item = new log_Mail_SMS();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                item.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LogType"].ToString()))
                            {
                                item.LogType = dr["LogType"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                            {
                                item.Email = dr["Email"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["UserRole"].ToString()))
                            {
                                item.UserRole = dr["UserRole"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MobileNumber"].ToString()))
                            {
                                item.MobileNumber = dr["MobileNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MsgSubject"].ToString()))
                            {
                                item.MsgSubject = dr["MsgSubject"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MsgBody"].ToString()))
                            {
                                item.MsgBody = dr["MsgBody"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationId"].ToString()))
                            {
                                item.ApplicationId = Convert.ToInt32(dr["ApplicationId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationFromStatus"].ToString()))
                            {
                                item.ApplicationFromStatus = dr["ApplicationFromStatus"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationToStatus"].ToString()))
                            {
                                item.ApplicationToStatus = dr["ApplicationToStatus"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ActionById"].ToString()))
                            {
                                item.ActionById = dr["ActionById"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoggedDate"].ToString()))
                            {
                                item.LoggedDate = Convert.ToDateTime(dr["LoggedDate"]?.ToString() ?? "");
                            }
                            if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                            {
                                item.Status = dr["Status"]?.ToString() ?? "";
                            }

                            list.Add(item);
                        }
                    }
                }
            }
            return list;
        }
        #endregion Mail_SMS_Log

        public UserFieldValueModel User_Get_FieldValueList()
        {
            UserFieldValueModel model = new UserFieldValueModel();

            using (DataSet ds = _mySqlHelper.ExecuteMutipleSelectCommand("User_Get_FieldValueList", CommandType.StoredProcedure))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        model.District_KeyValuePairs = CommonFunctionsDAL.GenerateKeyValuePairListItemFromTable(ds.Tables[0]);
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.Bank_KeyValuePairs = CommonFunctionsDAL.GenerateKeyValuePairListItemFromTable(ds.Tables[1]);
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        model.Branch_KeyValuePairs = new List<KeyValuePairs>();

                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            KeyValuePairs kvp = new KeyValuePairs();

                            if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                            {
                                kvp.String_Key = dr["Value"]?.ToString()?.Trim() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                kvp.Int_Value = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                            {
                                kvp.Int_Parant = Convert.ToInt32(dr["ParentId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Code"].ToString()))
                            {
                                kvp.String_Code = dr["Code"].ToString() ?? "";
                            }

                            model.Branch_KeyValuePairs.Add(kvp);
                        }

                    }
                    if (ds.Tables.Count > 3 && ds.Tables[3] != null)
                    {
                        model.Scheme_KeyValuePairs = new List<KeyValuePairs>();

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            KeyValuePairs kvp = new KeyValuePairs();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                kvp.Int_Value = Convert.ToInt32(dr["Id"].ToString()?.Trim());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                kvp.String_Key = (dr["SchemeName"]?.ToString()?.Trim() ?? "");
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                kvp.String_Code = (dr["SchemeCode"]?.ToString()?.Trim() ?? "");
                            }

                            model.Scheme_KeyValuePairs.Add(kvp);
                        }
                    }
                    if (ds.Tables.Count > 4 && ds.Tables[4] != null)
                    {
                        model.Role_KeyValuePairs = new List<KeyValuePairs>();

                        foreach (DataRow dr in ds.Tables[4].Rows)
                        {
                            KeyValuePairs kvp = new KeyValuePairs();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                kvp.Int_Value = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["RoleName"].ToString()))
                            {
                                kvp.String_Key = (dr["RoleName"]?.ToString()?.Trim() ?? "");
                            }
                            if (!string.IsNullOrEmpty(dr["RoleCode"].ToString()))
                            {
                                kvp.String_Code = (dr["RoleCode"]?.ToString()?.Trim() ?? "");
                            }
                            model.Role_KeyValuePairs.Add(kvp);
                        }
                    }
                    if (ds.Tables.Count > 5 && ds.Tables[5] != null)
                    {
                        model.UserList = new List<UserValidationModel>();

                        foreach (DataRow dr in ds.Tables[5].Rows)
                        {
                            UserValidationModel userItem = new UserValidationModel();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                userItem.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Email"].ToString()))
                            {
                                userItem.Email = dr["Email"].ToString()?.Trim() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PhoneNumber"].ToString()))
                            {
                                userItem.PhoneNumber = dr["PhoneNumber"].ToString()?.Trim() ?? "";
                            }

                            model.UserList.Add(userItem);
                        }
                    }
                }
            }
            return model;
        }
    }
}
