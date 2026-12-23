using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using System.Data;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class StatusDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;
        public StatusDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }

        public List<SelectListItem> Settings_GetDropdownListbyCode(string StausCode, int ConfigId, int p_Isgeneral, int p_Scheme)
        {
            List<SelectListItem> list = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "StausCode", Value = StausCode },
                new MySqlParameter(){ ParameterName = "ConfigId", Value = ConfigId },
                new MySqlParameter(){ ParameterName = "p_Isgeneral", Value = p_Isgeneral },
                new MySqlParameter(){ ParameterName = "p_Scheme", Value = p_Scheme },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_GetDropdownListbyCode", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        SelectListItem item = new SelectListItem();

                        if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                        {
                            item.Text = (dr["Value"]?.ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Value = dr["Id"].ToString();
                        }
                        list.Add(item);
                    }
                }
            }
            //if (list.Count > 0)
            //{
            //    list = list.OrderBy(x => x.Text).ToList();
            //}
            return list;
        }
        public List<SelectListItem> Settings_GetDependentDropdownListbyCodeAndSchemeId(string StausCode, int p_Scheme)
        {
            string Query = @"select mdv.Id, mdv.Value, mdv.Value_Ta from master_configuration_dependent_values mdv 
                                inner join master_configuration_category mcc on mcc.Id = mdv.CategoryId
                                where Ifnull(mdv.Deletedby, 0)=0 AND mcc.CategoryCode = '" + StausCode + "' and mdv.SchemeId = "+ p_Scheme + ";";

            List<SelectListItem> list = new List<SelectListItem>();
            
            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SelectListItem item = new SelectListItem();

                        if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                        {
                            item.Text = (dr["Value"]?.ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Value = dr["Id"].ToString();
                        }
                        list.Add(item);
                    }
                }
            }
            //if (list.Count > 0)
            //{
            //    list = list.OrderBy(x => x.Text).ToList();
            //}
            return list;
        }
        public List<SelectListItem> Settings_GetConfigurationDropdownListbyCodeAndSchemeId(string StausCode, int p_Scheme)
        {
            string Query = @"select mdv.Id, mdv.Value, mdv.Value_Ta from master_configuration_values mdv 
                                inner join master_configuration_category mcc on mcc.Id = mdv.CategoryId
                                where mcc.CategoryCode = '" + StausCode + "' and mdv.SchemeId = " + p_Scheme + ";";

            List<SelectListItem> list = new List<SelectListItem>();

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SelectListItem item = new SelectListItem();

                        if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                        {
                            item.Text = (dr["Value"]?.ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Value = dr["Id"].ToString();
                        }
                        list.Add(item);
                    }
                }
            }
            //if (list.Count > 0)
            //{
            //    list = list.OrderBy(x => x.Text).ToList();
            //}
            return list;
        }

        // call Settings_GetBankBranchDropdownListbyCode('BRANCH', 59, 1, -2, 0);
        public List<SelectListItem> Settings_GetBankBranchDropdownListbyCode(string StausCode, int ConfigId, int p_Isgeneral, int p_Scheme, int districtId)
        {
            List<SelectListItem> list = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "StausCode", Value = StausCode },
                new MySqlParameter(){ ParameterName = "ConfigId", Value = ConfigId },
                new MySqlParameter(){ ParameterName = "p_Isgeneral", Value = p_Isgeneral },
                new MySqlParameter(){ ParameterName = "p_Scheme", Value = p_Scheme },
                new MySqlParameter(){ ParameterName = "pDistrictId", Value = districtId },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_GetBankBranchDropdownListbyCode", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        SelectListItem item = new SelectListItem();

                        if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                        {
                            item.Text = (dr["Value"]?.ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Value = dr["Id"].ToString();
                        }
                        list.Add(item);
                    }
                }
            }
            //if (list.Count > 0)
            //{
            //    list = list.OrderBy(x => x.Text).ToList();
            //}
            return list;
        }
        public int Settings_SaveValueChange(int p_Id, int p_IsDependent, string p_Value, string p_ValueTa, string p_Type)
        {
            List<SelectListItem> list = new List<SelectListItem>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = p_Id },
                new MySqlParameter(){ ParameterName = "p_IsDependent", Value = p_IsDependent },
                new MySqlParameter(){ ParameterName = "p_Value", Value = p_Value },
                new MySqlParameter(){ ParameterName = "p_ValueTa", Value = p_ValueTa },
                new MySqlParameter(){ ParameterName = "p_Type", Value = p_Type },
            };
            return Convert.ToInt32(_mySqlHelper.ExecuteScalar("Settings_SaveValueChange", CommandType.StoredProcedure, param));
        }
        public List<ConfigStatusModel> GetStatusList(int SchemeId = 0)
        {
            List<ConfigStatusModel> list = new List<ConfigStatusModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Scheme", Value = SchemeId }
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Settings_GetStatusListBySchemeId", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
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
                        //if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        //{
                        //    item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        //}
                        if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                        {
                            item.OrderNo = Convert.ToInt32(dr["SortOrder"].ToString());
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

        public StatusModel GetNextStatus(string CurrentStatusCode, int SchemeId, bool IsChild = false)
        {
            StatusModel model = new StatusModel();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pStatusCode", Value = CurrentStatusCode },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "pIsChildStatus", Value = IsChild }
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Status_GetNext", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            model.StatusName = dr["StatusName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusNameTa"].ToString()))
                        {
                            model.StatusNameTa = dr["StatusNameTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                        {
                            model.SortOrder = Convert.ToInt32(dr["SortOrder"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsLast"].ToString()))
                        {
                            model.IsLast = Convert.ToInt32(dr["IsLast"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsFirst"].ToString()))
                        {
                            model.IsFirst = Convert.ToInt32(dr["IsFirst"].ToString());
                        }
                    }
                }
            }

            return model;
        }
        public StatusModel Status_GetLast(int SchemeId, int IsChild)
        {
            StatusModel model = new StatusModel();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "IsChild", Value = IsChild }
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Status_GetLast", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            model.StatusName = dr["StatusName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusNameTa"].ToString()))
                        {
                            model.StatusNameTa = dr["StatusNameTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                        {
                            model.SortOrder = Convert.ToInt32(dr["SortOrder"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsLast"].ToString()))
                        {
                            model.IsLast = Convert.ToInt32(dr["IsLast"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsFirst"].ToString()))
                        {
                            model.IsFirst = Convert.ToInt32(dr["IsFirst"].ToString());
                        }
                    }
                }
            }

            return model;
        }
        public StatusModel GetPreviousStatus(string CurrentStatusCode, int SchemeId, bool IsChild = false)
        {
            StatusModel model = new StatusModel();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pStatusCode", Value = CurrentStatusCode },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "pIsChildStatus", Value = IsChild }
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Status_GetPrevious", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            model.StatusName = dr["StatusName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusNameTa"].ToString()))
                        {
                            model.StatusNameTa = dr["StatusNameTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                        {
                            model.SortOrder = Convert.ToInt32(dr["SortOrder"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsLast"].ToString()))
                        {
                            model.IsLast = Convert.ToInt32(dr["IsLast"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsFirst"].ToString()))
                        {
                            model.IsFirst = Convert.ToInt32(dr["IsFirst"].ToString());
                        }
                    }
                }
            }

            return model;
        }
        public StatusModel GetStatusByCode(string StatusCode)
        {
            StatusModel model = new StatusModel();

            if (!string.IsNullOrEmpty(StatusCode))
            {
                string Query = "SELECT * FROM config_statusmaster WHERE StatusCode='" + StatusCode + "';";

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
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.StatusName = dr["StatusName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusNameTa"].ToString()))
                            {
                                model.StatusNameTa = dr["StatusNameTa"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                            {
                                model.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                            }
                        }
                    }
                }
            }

            return model;
        }

    }
}
