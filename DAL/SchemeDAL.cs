using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using System.Data;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class SchemeDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;
        public SchemeDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }

        public List<ConfigSchemeModel> GetSchemeList(int Id = 0)
        {
            List<ConfigSchemeModel> list = new List<ConfigSchemeModel>();

            string Query = "SELECT Id, SchemeName, SchemeName_Ta, SchemeCode, SchemesLimitPerYear, CreatedBy, CreatedDate, Updatedby, UpdatedDate FROM config_schememaster";

            if (Id > 0)
            {
                Query += " WHERE Id=" + Id.ToString();
            }
            Query = Query + ";";
            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ConfigSchemeModel item = new ConfigSchemeModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            item.SchemeName = dr["SchemeName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName_Ta"].ToString()))
                        {
                            item.SchemeName_Ta = dr["SchemeName_Ta"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            item.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemesLimitPerYear"].ToString()))
                        {
                            item.SchemesLimitPerYear = Convert.ToInt32(dr["SchemesLimitPerYear"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            item.CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            item.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        {
                            item.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            item.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public SchemeRecordCountModel GetSchemeCount(List<int> SchemeId, int UserId, int DistrictId, string Year)
        {
            List<string> Years = Year.Split('-').ToList();
            DateTime from = new DateTime(Convert.ToInt32(Years[0]), 4, 1);
            DateTime to = new DateTime(Convert.ToInt32(Years[1]), 3, 31);

            SchemeRecordCountModel model = new SchemeRecordCountModel();
            model.RecordCount = new List<RecordCount>();
            model.SchemeId = SchemeId.Count > 0 ? 0 : SchemeId.FirstOrDefault();

            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = string.Join(",",SchemeId) },
                new MySqlParameter(){ ParameterName = "p_UserId", Value = UserId },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_From_Year", Value = from },
                new MySqlParameter(){ ParameterName = "p_To_Year", Value = to }
              };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetCount", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        RecordCount item = new RecordCount();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.StatusId = Convert.ToInt32(dr["Id"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            item.Status = dr["StatusName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusNameTa"].ToString()))
                        {
                            item.StatusTa = dr["StatusNameTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Count"].ToString()))
                        {
                            item.Count = Convert.ToInt32(dr["Count"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                        {
                            item.Order = Convert.ToInt32(dr["SortOrder"]?.ToString());
                        }

                        model.RecordCount.Add(item);
                    }
                }
            }

            return model;
        }

        public List<RecordCountNew> GetSchemeCountNew(List<int> SchemeId, List<int> DistrictId, List<string> StatusCode, string Year, int roleId, int userId)
        {
            List<string> Years = Year.Split('-').ToList();
            DateTime from = new DateTime(Convert.ToInt32(Years[0]), 4, 1);
            DateTime to = new DateTime(Convert.ToInt32(Years[1]), 3, 31);

            List<RecordCountNew> model = new List<RecordCountNew>();

            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = string.Join(",",SchemeId) },
                new MySqlParameter(){ ParameterName = "p_StatusCode", Value = string.Join(",",StatusCode) },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = string.Join(",",DistrictId) },
                new MySqlParameter(){ ParameterName = "p_From_Year", Value = from },
                new MySqlParameter(){ ParameterName = "p_To_Year", Value = to },
                new MySqlParameter(){ ParameterName = "pUserId", Value = userId },
                new MySqlParameter(){ ParameterName = "pRoleId", Value = roleId }
              };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetCount_New", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        RecordCountNew item = new RecordCountNew();

                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            item.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Count"].ToString()))
                        {
                            item.Count = Convert.ToInt32(dr["Count"]?.ToString());
                        }

                        model.Add(item);
                    }
                }
            }

            return model;
        }

        public List<SchemeViewModel> GetSchemeRecordList(List<int> SchemeId, int UserId, int DistrictId, string Year, int StatusId, string ApplicationNumber = "", bool IsExpired = false)
        {
            List<string> Years = Year.Split('-').ToList();
            DateTime from = new DateTime(Convert.ToInt32(Years[0]), 4, 1);
            DateTime to = new DateTime(Convert.ToInt32(Years[1]), 3, 31);

            List<SchemeViewModel> list = new List<SchemeViewModel>();

            MySqlParameter[] param = new MySqlParameter[]
             {
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = string.Join(",",SchemeId)},
                new MySqlParameter(){ ParameterName = "p_UserId", Value = UserId },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_From_Year", Value = from },
                new MySqlParameter(){ ParameterName = "p_To_Year", Value = to },
                new MySqlParameter(){ ParameterName = "p_Status", Value = StatusId },
                new MySqlParameter(){ ParameterName = "p_ApplicationNumber", Value = ApplicationNumber },
                new MySqlParameter(){ ParameterName = "pIsExpired", Value = IsExpired }
             };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetList", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeViewModel item = new SchemeViewModel();

                        if (!string.IsNullOrEmpty(dr["RecordId"].ToString()))
                        {
                            item.RecordId = Convert.ToInt32(dr["RecordId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanId"].ToString()))
                        {
                            item.LoanId = Convert.ToInt32(dr["LoanId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            item.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            item.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                        {
                            item.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            item.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Scheme"].ToString()))
                        {
                            item.Scheme = dr["Scheme"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeTa"].ToString()))
                        {
                            item.SchemeTa = dr["SchemeTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                        {
                            item.Status = dr["Status"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusTa"].ToString()))
                        {
                            item.StatusTa = dr["StatusTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            item.Date = Convert.ToDateTime(dr["Date"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["CanView"].ToString()))
                        {
                            item.CanView = Convert.ToBoolean(Convert.ToInt32(dr["CanView"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanUpdate"].ToString()))
                        {
                            item.CanUpdate = Convert.ToBoolean(Convert.ToInt32(dr["CanUpdate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanApprove"].ToString()))
                        {
                            item.CanApprove = Convert.ToBoolean(Convert.ToInt32(dr["CanApprove"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanDelete"].ToString()))
                        {
                            item.CanDelete = Convert.ToBoolean(Convert.ToInt32(dr["CanDelete"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanMakePayment"].ToString()))
                        {
                            item.CanMakePayment = Convert.ToBoolean(Convert.ToInt32(dr["CanMakePayment"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["IsExpired"].ToString()))
                        {
                            item.IsExpired = Convert.ToInt32(dr["IsExpired"]?.ToString()) == 1;
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }
        public RegistrationFilterResponseModel<SchemeViewModel> GetSchemeRecordList1(DataTableAjaxPostModel sd, UserPrivillageInfoModel privillage)
        {
            List<int> schemeIds = new List<int>();
            List<int> districtIds = new List<int>();
            List<string> statusCodes = new List<string>();
            if (sd.SchemeId > 0)
            {
                statusCodes = privillage.Privillage.Where(y => y.StatusCode != null && y.CanView == true && y.SchemeId == sd.SchemeId)?.OrderBy(o => o.SortOrder)?.Select(x => x.StatusCode ?? "")?.Distinct()?.ToList() ?? new List<string>();
            }
            else
            {
                statusCodes = privillage.Privillage.Where(y => y.StatusCode != null && y.CanView == true)?.OrderBy(o => o.SortOrder)?.Select(x => x.StatusCode ?? "")?.Distinct()?.ToList() ?? new List<string>();
            }

            if (sd.Status > 0)
            {
                statusCodes = privillage.Privillage.Where(y => y.StatusCode != null && y.CanView == true && y.StatusId == sd.Status)?.Select(x => x.StatusCode ?? "")?.Distinct()?.ToList() ?? new List<string>();
            }

            if (sd.SchemeId > 0)
            {
                schemeIds.Add(sd.SchemeId);
            }
            else
            {
                schemeIds = privillage.SchemesIds ?? new List<int>();
            }

            if (sd.DistrictId > 0)
            {
                districtIds.Add(sd.DistrictId);
            }
            else
            {
                districtIds = privillage.DistrictsIds ?? new List<int>();
            }

            List<string> Years = sd.Year.Split('-').ToList();
            DateTime from = new DateTime(Convert.ToInt32(Years[0]), 4, 1);
            DateTime to = new DateTime(Convert.ToInt32(Years[1]), 3, 31);

            var sortcolun = sd?.order?[0]?.column ?? 1;
            var sortdirection = sd?.order?[0]?.dir ?? "desc";
            if (sortcolun == 0)
            {
                sortcolun = 1;
                sortdirection = "desc";
            }
            var sortingstring = CommonModel.appColumns.FirstOrDefault(x => x.OrderId == sortcolun)?.Sortingstring;
            sortingstring = sortingstring?.Replace("<sortorder>", sortdirection);

            List<SchemeViewModel> list = new List<SchemeViewModel>();
            RegistrationFilterResponseModel<SchemeViewModel> model = new RegistrationFilterResponseModel<SchemeViewModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = string.Join(",",schemeIds) },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = string.Join(",",districtIds) },
                new MySqlParameter(){ ParameterName = "p_StatusCode", Value = string.Join(",",statusCodes) },

                new MySqlParameter(){ ParameterName = "p_From_Year", Value = from },
                new MySqlParameter(){ ParameterName = "p_To_Year", Value = to },

                new MySqlParameter(){ ParameterName = "pType", Value = "ALL"},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.start},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.length},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.search.value ?? ""},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value =sortingstring},
                new MySqlParameter(){ ParameterName = "pIsExpired", Value =sd.IsExpired? "1":"0" },
                new MySqlParameter(){ ParameterName = "pUserId", Value = privillage.UserId },
                new MySqlParameter(){ ParameterName = "pRoleId", Value = privillage.RoleId },
              };

            using (DataSet dS = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_GetList_Paging", CommandType.StoredProcedure, param))
            {
                if (dS != null && dS.Tables.Count >= 0 && dS.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dS.Tables[0].Rows)
                    {
                        SchemeViewModel item = new SchemeViewModel();

                        if (!string.IsNullOrEmpty(dr["RecordId"].ToString()))
                        {
                            item.RecordId = Convert.ToInt32(dr["RecordId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanId"].ToString()))
                        {
                            item.LoanId = Convert.ToInt32(dr["LoanId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            item.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            item.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                        {
                            item.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            item.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Scheme"].ToString()))
                        {
                            item.Scheme = dr["Scheme"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeTa"].ToString()))
                        {
                            item.SchemeTa = dr["SchemeTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                        {
                            item.Status = dr["Status"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusTa"].ToString()))
                        {
                            item.StatusTa = dr["StatusTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            item.Date = Convert.ToDateTime(dr["Date"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictName"].ToString()))
                        {
                            item.DistrictName = dr["DistrictName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsExpired"].ToString()))
                        {
                            item.IsExpired = Convert.ToInt32(dr["IsExpired"]?.ToString()) == 1;
                        }

                        if (!string.IsNullOrEmpty(dr["IsBulkApprovedBy"].ToString()))
                        {
                            item.IsBulkApprovedBy = Convert.ToInt32(dr["IsBulkApprovedBy"]?.ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["IsBulkApprovedDate"].ToString()))
                        {
                            item.IsBulkApprovedDate = Convert.ToDateTime(dr["IsBulkApprovedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsBulkApprovedByName"].ToString()))
                        {
                            item.IsBulkApprovedByName = dr["IsBulkApprovedByName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                        {
                            item.SubmittedDate = Convert.ToDateTime(dr["SubmittedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsBulkApproval"].ToString()))
                        {
                            item.IsBulkApproval = dr["IsBulkApproval"].ToString() == "1";
                        }

                        if (item.SchemeId > 0 && !string.IsNullOrWhiteSpace(item.StatusCode))
                        {
                            UserRolePrivileagesModel? _privillage = privillage.Privillage.Where(x => x.SchemeId == item.SchemeId && x.StatusCode == item.StatusCode).FirstOrDefault();
                            if (_privillage != null)
                            {
                                item.CanView = _privillage.CanView;
                                item.CanUpdate = _privillage.CanUpdate;
                                item.CanApprove = _privillage.CanApprove;
                                item.CanDelete = _privillage.CanDelete;
                                item.CanMakePayment = _privillage.CanMakePayment;
                            }
                        }
                        

                        list.Add(item);
                    }
                    model.Records = list;
                }
                if (dS != null && dS.Tables.Count > 0 && dS.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in dS.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            model.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }

            return model;
        }

        public List<ApplicationSubsidyDetailModel> GetSchemeModifiedList(int SchemeId, int DistrictId, DateTime from, DateTime to, int StatusId)
        {
            List<ApplicationSubsidyDetailModel> list = new List<ApplicationSubsidyDetailModel>();

            MySqlParameter[] param = new MySqlParameter[]
             {
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_From_date", Value = from },
                new MySqlParameter(){ ParameterName = "p_To_date", Value = to },
                new MySqlParameter(){ ParameterName = "p_Status", Value = StatusId }
             };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetModifiedList", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ApplicationSubsidyDetailModel item = new ApplicationSubsidyDetailModel();

                        if (!string.IsNullOrEmpty(dr["RecordId"].ToString()))
                        {
                            item.RecordId = Convert.ToInt32(dr["RecordId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            item.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["District"].ToString()))
                        {
                            item.DistrictName = dr["District"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            item.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                        {
                            item.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            item.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Scheme"].ToString()))
                        {
                            item.Scheme = dr["Scheme"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeTa"].ToString()))
                        {
                            item.SchemeTa = dr["SchemeTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                        {
                            item.Status = dr["Status"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusTa"].ToString()))
                        {
                            item.StatusTa = dr["StatusTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            item.Date = Convert.ToDateTime(dr["Date"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            item.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsExpired"].ToString()))
                        {
                            item.IsExpired = Convert.ToInt32(dr["IsExpired"]?.ToString()) == 1;
                        }

                        if (!string.IsNullOrEmpty(dr["Finance_PromotorsCost"].ToString()))
                        {
                            item.Finance_PromotorsCost = Convert.ToDecimal(dr["Finance_PromotorsCost"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Amount"].ToString()))
                        {
                            item.Amount = Convert.ToDecimal(dr["Amount"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                        {
                            item.Finance_Loan = Convert.ToDecimal(dr["Finance_Loan"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Total"].ToString()))
                        {
                            item.Finance_Total = Convert.ToDecimal(dr["Finance_Total"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                        {
                            item.SubsidyAmount = Convert.ToDecimal(dr["SubsidyAmount"]?.ToString());
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public List<ApplicationInterestSubsidyModel> GetInterestSubsidyList(int SchemeId, int DistrictId, DateTime from, DateTime to, int StatusId)
        {
            List<ApplicationInterestSubsidyModel> list = new List<ApplicationInterestSubsidyModel>();

            MySqlParameter[] param = new MySqlParameter[]
             {
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_From_date", Value = from },
                new MySqlParameter(){ ParameterName = "p_To_date", Value = to },
                new MySqlParameter(){ ParameterName = "p_Status", Value = StatusId }
             };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetInterestSubsidyList", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ApplicationInterestSubsidyModel item = new ApplicationInterestSubsidyModel();

                        item.StatusSelectList = InterestSubsidyStatusList();

                        if (!string.IsNullOrEmpty(dr["RecordId"].ToString()))
                        {
                            item.RecordId = Convert.ToInt32(dr["RecordId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            item.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["District"].ToString()))
                        {
                            item.DistrictName = dr["District"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            item.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                        {
                            item.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            item.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Scheme"].ToString()))
                        {
                            item.Scheme = dr["Scheme"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeTa"].ToString()))
                        {
                            item.SchemeTa = dr["SchemeTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                        {
                            item.Status = dr["Status"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusTa"].ToString()))
                        {
                            item.StatusTa = dr["StatusTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            item.Date = Convert.ToDateTime(dr["Date"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            item.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsExpired"].ToString()))
                        {
                            item.IsExpired = Convert.ToInt32(dr["IsExpired"]?.ToString()) == 1;
                        }

                        if (!string.IsNullOrEmpty(dr["Finance_PromotorsCost"].ToString()))
                        {
                            item.Finance_PromotorsCost = Convert.ToDecimal(dr["Finance_PromotorsCost"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Amount"].ToString()))
                        {
                            item.Amount = Convert.ToDecimal(dr["Amount"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                        {
                            item.Finance_Loan = Convert.ToDecimal(dr["Finance_Loan"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Total"].ToString()))
                        {
                            item.Finance_Total = Convert.ToDecimal(dr["Finance_Total"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                        {
                            item.SubsidyAmount = Convert.ToDecimal(dr["SubsidyAmount"]?.ToString());
                        }


                        if (!string.IsNullOrEmpty(dr["SI_Id"].ToString()))
                        {
                            item.SI_Id = Convert.ToInt32(dr["SI_Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_MasterId"].ToString()))
                        {
                            item.SI_MasterId = Convert.ToInt32(dr["SI_MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_Bank"].ToString()))
                        {
                            item.SI_Bank = dr["SI_Bank"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SI_BankBranch"].ToString()))
                        {
                            item.SI_BankBranch = dr["SI_BankBranch"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SI_BankIFSC"].ToString()))
                        {
                            item.SI_BankIFSC = dr["SI_BankIFSC"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SI_BankAccountNumber"].ToString()))
                        {
                            item.SI_BankAccountNumber = dr["SI_BankAccountNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SI_LoanOutstandingPrincipalAmount"].ToString()))
                        {
                            item.SI_LoanOutstandingPrincipalAmount = Convert.ToDecimal(dr["SI_LoanOutstandingPrincipalAmount"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_LoanInterestPercentage"].ToString()))
                        {
                            item.SI_LoanInterestPercentage = Convert.ToDecimal(dr["SI_LoanInterestPercentage"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_TotalOutstandingInterestAmount"].ToString()))
                        {
                            item.SI_TotalOutstandingInterestAmount = Convert.ToDecimal(dr["SI_TotalOutstandingInterestAmount"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_InterestSubsidyPercentage"].ToString()))
                        {
                            item.SI_InterestSubsidyPercentage = Convert.ToDecimal(dr["SI_InterestSubsidyPercentage"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_FinalSubsidyAmount"].ToString()))
                        {
                            item.SI_FinalSubsidyAmount = Convert.ToDecimal(dr["SI_FinalSubsidyAmount"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_RecordStatus"].ToString()))
                        {
                            item.SI_RecordStatus = dr["SI_RecordStatus"]?.ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SI_CreatedBy"].ToString()))
                        {
                            item.SI_CreatedBy = Convert.ToInt32(dr["SI_CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_CreatedDate"].ToString()))
                        {
                            item.SI_CreatedDate = Convert.ToDateTime(dr["SI_CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_Updatedby"].ToString()))
                        {
                            item.SI_Updatedby = Convert.ToInt32(dr["SI_Updatedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SI_UpdatedDate"].ToString()))
                        {
                            item.SI_UpdatedDate = Convert.ToDateTime(dr["SI_UpdatedDate"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["SI_Bank_Text"].ToString()))
                        {
                            item.SI_Bank_Text = dr["SI_Bank_Text"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SI_BankBranch_Text"].ToString()))
                        {
                            item.SI_BankBranch_Text = dr["SI_BankBranch_Text"]?.ToString() ?? "";
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public ApplicationInterestSubsidyModel GetInterestSubsidyById(int MasterId)
        {
            ApplicationInterestSubsidyModel model = new ApplicationInterestSubsidyModel();

            model.StatusSelectList = InterestSubsidyStatusList();

            MySqlParameter[] param = new MySqlParameter[]
             {
                new MySqlParameter(){ ParameterName = "p_Id", Value = MasterId }
             };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_GetInterestSubsidyById", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        model.BankSelectList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[0]);
                    }
                    else
                    {
                        model.BankSelectList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                    }
                    if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["RecordId"].ToString()))
                            {
                                model.RecordId = Convert.ToInt32(dr["RecordId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                            {
                                model.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["District"].ToString()))
                            {
                                model.DistrictName = dr["District"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                            {
                                model.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                            {
                                model.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                            {
                                model.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Scheme"].ToString()))
                            {
                                model.Scheme = dr["Scheme"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeTa"].ToString()))
                            {
                                model.SchemeTa = dr["SchemeTa"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                            {
                                model.Status = dr["Status"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusTa"].ToString()))
                            {
                                model.StatusTa = dr["StatusTa"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                            {
                                model.Date = Convert.ToDateTime(dr["Date"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                            {
                                model.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.FirstName = dr["FirstName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.LastName = dr["LastName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IsExpired"].ToString()))
                            {
                                model.IsExpired = Convert.ToInt32(dr["IsExpired"]?.ToString()) == 1;
                            }

                            if (!string.IsNullOrEmpty(dr["Finance_PromotorsCost"].ToString()))
                            {
                                model.Finance_PromotorsCost = Convert.ToDecimal(dr["Finance_PromotorsCost"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Amount"].ToString()))
                            {
                                model.Amount = Convert.ToDecimal(dr["Amount"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                            {
                                model.Finance_Loan = Convert.ToDecimal(dr["Finance_Loan"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_Total"].ToString()))
                            {
                                model.Finance_Total = Convert.ToDecimal(dr["Finance_Total"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                            {
                                model.SubsidyAmount = Convert.ToDecimal(dr["SubsidyAmount"]?.ToString());
                            }


                            if (!string.IsNullOrEmpty(dr["SI_Id"].ToString()))
                            {
                                model.SI_Id = Convert.ToInt32(dr["SI_Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_MasterId"].ToString()))
                            {
                                model.SI_MasterId = Convert.ToInt32(dr["SI_MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_Bank"].ToString()))
                            {
                                model.SI_Bank = dr["SI_Bank"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SI_BankBranch"].ToString()))
                            {
                                model.SI_BankBranch = dr["SI_BankBranch"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SI_BankIFSC"].ToString()))
                            {
                                model.SI_BankIFSC = dr["SI_BankIFSC"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SI_BankAccountNumber"].ToString()))
                            {
                                model.SI_BankAccountNumber = dr["SI_BankAccountNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SI_LoanOutstandingPrincipalAmount"].ToString()))
                            {
                                model.SI_LoanOutstandingPrincipalAmount = Convert.ToDecimal(dr["SI_LoanOutstandingPrincipalAmount"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_LoanInterestPercentage"].ToString()))
                            {
                                model.SI_LoanInterestPercentage = Convert.ToDecimal(dr["SI_LoanInterestPercentage"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_TotalOutstandingInterestAmount"].ToString()))
                            {
                                model.SI_TotalOutstandingInterestAmount = Convert.ToDecimal(dr["SI_TotalOutstandingInterestAmount"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_InterestSubsidyPercentage"].ToString()))
                            {
                                model.SI_InterestSubsidyPercentage = Convert.ToDecimal(dr["SI_InterestSubsidyPercentage"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_FinalSubsidyAmount"].ToString()))
                            {
                                model.SI_FinalSubsidyAmount = Convert.ToDecimal(dr["SI_FinalSubsidyAmount"]?.ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_RecordStatus"].ToString()))
                            {
                                model.SI_RecordStatus = dr["SI_RecordStatus"]?.ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["SI_CreatedBy"].ToString()))
                            {
                                model.SI_CreatedBy = Convert.ToInt32(dr["SI_CreatedBy"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_CreatedDate"].ToString()))
                            {
                                model.SI_CreatedDate = Convert.ToDateTime(dr["SI_CreatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_Updatedby"].ToString()))
                            {
                                model.SI_Updatedby = Convert.ToInt32(dr["SI_Updatedby"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SI_UpdatedDate"].ToString()))
                            {
                                model.SI_UpdatedDate = Convert.ToDateTime(dr["SI_UpdatedDate"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["SI_Bank_Text"].ToString()))
                            {
                                model.SI_Bank_Text = dr["SI_Bank_Text"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SI_BankBranch_Text"].ToString()))
                            {
                                model.SI_BankBranch_Text = dr["SI_BankBranch_Text"]?.ToString() ?? "";
                            }

                            if (model.SI_InterestSubsidyPercentage == 0)
                            {
                                model.SI_InterestSubsidyPercentage = InterestSubsidyPercentage();
                            }

                        }
                    }

                }
            }

            return model;
        }

        public List<SelectListItem> InterestSubsidyStatusList()
        {
            return new List<SelectListItem>()
            {
                new SelectListItem() { Text = "Select Status", Value = "" },
                new SelectListItem() { Text = "Requested", Value = "SUBSIDYREQUESTED" },
                new SelectListItem() { Text = "Paid", Value = "SUBSIDYPAID" }
            };
        }

        public decimal InterestSubsidyPercentage()
        {
            decimal Percentage = 0;
            string Query = "SELECT ConfigValue FROM config_general WHERE ConfigKey='" + Model.Constants.GeneralConfigConstants.InterestSubsidyPercentageKey + "' LIMIT 1;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["ConfigValue"].ToString()))
                        {
                            Percentage = Convert.ToDecimal(dr["ConfigValue"].ToString() ?? "0");
                        }
                    }
                }
            }
            return Percentage;
        }
        public int SaveInterestSubsidyDetails(ApplicationInterestSubsidyModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.SI_Id) },
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.SI_MasterId) },
                new MySqlParameter(){ ParameterName = "pBank", Value = Convert.ToString(model.SI_Bank) },
                new MySqlParameter(){ ParameterName = "pBankBranch", Value = Convert.ToInt32(model.SI_BankBranch) },
                new MySqlParameter(){ ParameterName = "pBankIFSC", Value = Convert.ToString(model.SI_BankIFSC) },
                new MySqlParameter(){ ParameterName = "pBankAccountNumber", Value = Convert.ToString(model.SI_BankAccountNumber) },
                new MySqlParameter(){ ParameterName = "pLoanOutstandingPrincipalAmount", Value = Convert.ToString(model.SI_LoanOutstandingPrincipalAmount) },
                new MySqlParameter(){ ParameterName = "pLoanInterestPercentage", Value = Convert.ToString(model.SI_LoanInterestPercentage) },
                new MySqlParameter(){ ParameterName = "pTotalOutstandingInterestAmount", Value = Convert.ToString(model.SI_TotalOutstandingInterestAmount) },
                new MySqlParameter(){ ParameterName = "pInterestSubsidyPercentage", Value = Convert.ToString(model.SI_InterestSubsidyPercentage) },
                new MySqlParameter(){ ParameterName = "pFinalSubsidyAmount", Value = Convert.ToString(model.SI_FinalSubsidyAmount) },
                new MySqlParameter(){ ParameterName = "pRecordStatus", Value = Convert.ToString(model.SI_RecordStatus) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_InterestSubsidy_SaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public List<SelectListItem> GetSchemeSelectList()
        {
            List<SelectListItem> list = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };

            using (DataSet ds = _mySqlHelper.ExecuteMutipleSelectCommand("Settings_GetSchemeList", CommandType.StoredProcedure))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        SelectListItem item = new SelectListItem();

                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            item.Text = (dr["SchemeName"]?.ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Value = dr["Id"].ToString();
                        }
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        public List<SchemeViewModel> GetSchemeRecordByNumber(string ApplicationNumber = "", string MobileNumber = "")
        {
            List<SchemeViewModel> list = new List<SchemeViewModel>();

            MySqlParameter[] param = new MySqlParameter[]
             {
                new MySqlParameter(){ ParameterName = "p_ApplicationNumber", Value = ApplicationNumber },
                new MySqlParameter(){ ParameterName = "p_MobileNumber", Value = MobileNumber }
             };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetByNumber", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeViewModel item = new SchemeViewModel();

                        if (!string.IsNullOrEmpty(dr["RecordId"].ToString()))
                        {
                            item.RecordId = Convert.ToInt32(dr["RecordId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            item.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LoanId"].ToString()))
                        {
                            item.LoanId = Convert.ToInt32(dr["LoanId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            item.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                        {
                            item.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Scheme"].ToString()))
                        {
                            item.Scheme = dr["Scheme"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeTa"].ToString()))
                        {
                            item.SchemeTa = dr["SchemeTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                        {
                            item.Status = dr["Status"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusTa"].ToString()))
                        {
                            item.StatusTa = dr["StatusTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            item.Date = Convert.ToDateTime(dr["Date"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsExpired"].ToString()))
                        {
                            item.IsExpired = Convert.ToInt32(dr["IsExpired"]?.ToString()) == 1;
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public void SavePaymentLog(string ResponseString, string PaymentStatus, int ApplicantId)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "p_ResponseString", Value = ResponseString },
                new MySqlParameter(){ ParameterName = "p_PaymentStatus", Value = PaymentStatus },
                new MySqlParameter(){ ParameterName = "p_ApplicantId", Value = ApplicantId },
                new MySqlParameter(){ ParameterName = "p_CreatedDate", Value = DateTime.Now }
              };

            _mySqlHelper.ExecuteNonQuery("Scheme_log_Payment", CommandType.StoredProcedure, param);
        }

        public string GetSchemeCodeById(int SchemeId)
        {
            string SchemeCode = "";
            string Query = "SELECT SchemeCode FROM config_schememaster WHERE Id=" + SchemeId + " LIMIT 1;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            SchemeCode = dr["SchemeCode"].ToString() ?? "";
                        }
                    }
                }
            }
            return SchemeCode;
        }

        public List<ApplicationListModel> GetApplications(string number, string name, string status)
        {
            List<ApplicationListModel> list = new List<ApplicationListModel>();

            MySqlParameter[] param = new MySqlParameter[]
             {
                new MySqlParameter(){ ParameterName = "p_MobileNumber", Value = number },
                new MySqlParameter(){ ParameterName = "p_Name", Value = name },
                new MySqlParameter(){ ParameterName = "p_Status", Value = status }
             };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetApplicationsByFilter", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ApplicationListModel item = new ApplicationListModel();

                        if (!string.IsNullOrEmpty(dr["RecordId"].ToString()))
                        {
                            item.RecordId = Convert.ToInt32(dr["RecordId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictName"].ToString()))
                        {
                            item.DistrictName = dr["DistrictName"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                        {
                            item.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Scheme"].ToString()))
                        {
                            item.Scheme = dr["Scheme"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                        {
                            item.Mobile = dr["Mobile"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                        {
                            item.AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                        {
                            item.Status = dr["Status"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            item.Date= Convert.ToDateTime(dr["Date"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsExpired"].ToString()))
                        {
                            item.IsExpired = Convert.ToInt32(dr["IsExpired"]?.ToString()) == 1;
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }

    }
}
