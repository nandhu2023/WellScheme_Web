using Model;
using MySql.Data.MySqlClient;
using System.Data;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class EligibilityDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;
        public EligibilityDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }
        public EligibilityCriteriaModel GetConfigurationDetailsById(EligibilityCriteriaModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = 0 },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_GetEligibilityCriteria", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        model.EligibilityCasteList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[0]);
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.EligibilityReligionList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[1]);
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        model.EligibilityGenderList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[2]);
                    }
                    if (ds.Tables.Count > 3 && ds.Tables[3] != null)
                    {
                        model.EligibilityDistrictList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[3]);
                    }
                }
            }

            return model;
        }

        public List<SchemeConfigurationModel> GetSchemeConfigurationById(int Id = 0)
        {
            List<SchemeConfigurationModel> list = new List<SchemeConfigurationModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Id },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Eligibility_GetSchemedetails", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            SchemeConfigurationModel model = new SchemeConfigurationModel();
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IsAlreadyAvailed"].ToString()))
                            {
                                model.IsAlreadyAvailed = dr["IsAlreadyAvailed"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RefNo"].ToString()))
                            {
                                model.RefNo = dr["RefNo"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsSanitaryWorkerScheme"].ToString()))
                            {
                                model.IsSanitaryWorkerScheme = dr["IsSanitaryWorkerScheme"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MinimumAge"].ToString()))
                            {
                                model.MinimumAge = Convert.ToInt32(dr["MinimumAge"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MaximumAge"].ToString()))
                            {
                                model.MaximumAge = Convert.ToInt32(dr["MaximumAge"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MinimumNoOfMembers"].ToString()))
                            {
                                model.MinimumNoOfMembers = Convert.ToInt32(dr["MinimumNoOfMembers"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MaximumNoOfMembers"].ToString()))
                            {
                                model.MaximumNoOfMembers = Convert.ToInt32(dr["MaximumNoOfMembers"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["FinancialYearFrom"].ToString()))
                            {
                                model.FinancialYearFrom = Convert.ToDateTime(dr["FinancialYearFrom"].ToString()).ToString("dd/MM/yyyy");
                            }
                            if (!string.IsNullOrEmpty(dr["FinancialYearTo"].ToString()))
                            {
                                model.FinancialYearTo = Convert.ToDateTime(dr["FinancialYearTo"].ToString()).ToString("dd/MM/yyyy");
                            }
                            if (!string.IsNullOrEmpty(dr["OverAllLimit"].ToString()))
                            {
                                model.OverAllLimit = Convert.ToDecimal(dr["OverAllLimit"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["YearlyLimit"].ToString()))
                            {
                                model.YearlyLimit = Convert.ToDecimal(dr["YearlyLimit"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyLimit"].ToString()))
                            {
                                model.SubsidyLimit = Convert.ToDecimal(dr["SubsidyLimit"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["Casteids"].ToString()))
                            {
                                model.EligibilityCastes = dr["Casteids"].ToString()?.Split(',')?.Select(Int32.Parse)?.ToList();
                            }
                            if (!string.IsNullOrEmpty(dr["Relgionids"].ToString()))
                            {
                                model.EligibilityReligions = dr["Relgionids"].ToString()?.Split(',')?.Select(Int32.Parse)?.ToList();
                            }
                            if (!string.IsNullOrEmpty(dr["Genderids"].ToString()))
                            {
                                model.EligibilityGenders = dr["Genderids"].ToString()?.Split(',')?.Select(Int32.Parse)?.ToList();
                            }
                            if (!string.IsNullOrEmpty(dr["Districtids"].ToString()))
                            {
                                model.EligibilityDistricts = dr["Districtids"].ToString()?.Split(',')?.Select(Int32.Parse)?.ToList();
                            }

                            if (!string.IsNullOrEmpty(dr["GroupCode"].ToString()))
                            {
                                model.GroupCode = dr["GroupCode"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["GroupName"].ToString()))
                            {
                                model.GroupName = dr["GroupName"]?.ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName_Ta"].ToString()))
                            {
                                model.SchemeName_Ta = dr["SchemeName_Ta"]?.ToString() ?? "";
                            }

                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public int IsApplicationCanbeSubmitted(int SchemeId)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "pCurrentdate", Value = DateTime.Now },
            };
            return (Convert.ToInt32(_mySqlHelper.ExecuteScalar("Eligibility_IsApplicationCanReceive", CommandType.StoredProcedure, param)));
        }
    }
}
