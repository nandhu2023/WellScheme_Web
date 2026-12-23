using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using Serilog;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using MySqlHelper = Utils.MySqlHelper;
using Model.Master;
using Utils;
using System;

namespace DAL
{
    public class SettingsDAL
    {
        private readonly string _connectionString;
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;
        public SettingsDAL(string connectionstring, int currentUserId)
        {
            _connectionString = connectionstring;
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }

        #region Configuration
        public List<ConfigCategoryModel> GetCategoryList(int Id = 0, bool IsVisible = false, bool? IsChild = false)
        {
            List<ConfigCategoryModel> list = new List<ConfigCategoryModel>();

            string Query = "SELECT Id, Category, Category_Ta, IsVisible, IsChild, IsDependent, ParentId, IsGeneralCategory, HasCode, CreatedBy, CreatedDate, Updatedby, UpdatedDate, Deletedby, DeletedDate FROM master_configuration_category WHERE Ifnull(Deletedby, 0)=0 AND ";

            if (Id > 0)
            {
                Query += "Id=" + Id + " AND ";
            }
            if (IsVisible)
            {
                Query += "IsVisible = 1 AND ";
            }
            else
            {
                Query += "IsVisible = 0 AND ";
            }
            if (IsChild != null)
            {
                if (IsChild ?? false)
                {
                    Query += "IsChild = 1 AND ";
                }
                else
                {
                    Query += "IsChild = 0 AND ";
                }
            }


            Query = Query.Remove(Query.Length - 4);

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ConfigCategoryModel item = new ConfigCategoryModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Category"].ToString()))
                        {
                            item.Category = dr["Category"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Category_Ta"].ToString()))
                        {
                            item.Category_Ta = dr["Category_Ta"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsVisible"].ToString()))
                        {
                            item.IsVisible = Convert.ToBoolean(Convert.ToInt32(dr["IsVisible"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["IsChild"].ToString()))
                        {
                            item.IsChild = Convert.ToBoolean(Convert.ToInt32(dr["IsChild"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["IsDependent"].ToString()))
                        {
                            item.IsDependent = Convert.ToBoolean(Convert.ToInt32(dr["IsDependent"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["IsGeneralCategory"].ToString()))
                        {
                            item.IsGeneralCategory = Convert.ToBoolean(Convert.ToInt32(dr["IsGeneralCategory"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["HasCode"].ToString()))
                        {
                            item.HasCode = Convert.ToBoolean(Convert.ToInt32(dr["HasCode"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            item.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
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
                        if (!string.IsNullOrEmpty(dr["Deletedby"].ToString()))
                        {
                            item.Deletedby = Convert.ToInt32(dr["Deletedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DeletedDate"].ToString()))
                        {
                            item.DeletedDate = Convert.ToDateTime(dr["DeletedDate"].ToString());
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }
        public List<ConfigurationModel> GetConfiguration(int Id = 0, int CategoryId = 0, int SchemeId = 0, bool IsGeneral = false)
        {
            List<ConfigurationModel> list = new List<ConfigurationModel>();

            string Query = "SELECT Id, CategoryId, Value, Value_Ta, IsGeneral, SchemeId, CreatedBy, CreatedDate, Updatedby, UpdatedDate, Deletedby, DeletedDate, Code FROM master_configuration_values WHERE Ifnull(Deletedby, 0)=0 AND ";

            #region Condition

            if (Id > 0)
            {
                Query += "Id = '" + Id + "' AND ";
            }
            if (CategoryId > 0)
            {
                Query += "CategoryId = '" + CategoryId + "' AND ";
            }
            if (SchemeId > 0)
            {
                Query += "SchemeId = '" + SchemeId + "' AND ";
            }

            Query = Query.Remove(Query.Length - 4);

            #endregion Condition

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ConfigurationModel item = new ConfigurationModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CategoryId"].ToString()))
                        {
                            item.CategoryId = Convert.ToInt32(dr["CategoryId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                        {
                            item.Value = dr["Value"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Value_Ta"].ToString()))
                        {
                            item.Value_Ta = dr["Value_Ta"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Code"].ToString()))
                        {
                            item.Code = dr["Code"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsGeneral"].ToString()))
                        {
                            item.IsGeneral = Convert.ToBoolean(Convert.ToInt32(dr["IsGeneral"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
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
                        if (!string.IsNullOrEmpty(dr["Deletedby"].ToString()))
                        {
                            item.Deletedby = Convert.ToInt32(dr["Deletedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DeletedDate"].ToString()))
                        {
                            item.DeletedDate = Convert.ToDateTime(dr["DeletedDate"].ToString());
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }
        public int SaveConfiguration(ConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pCategoryId", Value = model.CategoryId },
                new MySqlParameter(){ ParameterName = "pValue", Value = model.Value },
                new MySqlParameter(){ ParameterName = "pValue_Ta", Value = model.Value_Ta ?? "" },
                new MySqlParameter(){ ParameterName = "pIsGeneral", Value = (model.SchemeId == -2 ? 1 : 0) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pCode", Value = model.Code }
               };
            string res = _mySqlHelper.ExecuteScalar("Configuration_SaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int DeleteConfiguration(int Id)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd");

            string Query = "UPDATE master_configuration_values SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + Id;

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
        /// <summary>Id of the configuration category with this CategoryCode, 0 when it does not exist.</summary>
        public int GetCategoryIdByCode(string Code)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pCode", Value = Code }
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand(
                "SELECT Id FROM master_configuration_category WHERE CategoryCode = @pCode AND IFNULL(Deletedby, 0) = 0 LIMIT 1",
                CommandType.Text, param))
            {
                if (dt != null && dt.Rows.Count > 0 && int.TryParse(dt.Rows[0]["Id"].ToString(), out int id))
                {
                    return id;
                }
            }
            return 0;
        }
        public List<SelectListItem> GetParentGeneralConfigurationListByCode(string Code)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            string Query = @"SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	                            INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'CODE_REPLACE' and IsGeneral = 1;";

            Query = Query.Replace("CODE_REPLACE", Code);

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

            return list;
        }
        public int CheckConfigurationDuplicatValue(int Id, int CategoryId, string Value, int SchemeId)
        {
            string Query = "";
            int ExistCount = 0;

            if (Id > 0)
            {
                Query = "SELECT Id FROM master_configuration_values WHERE Ifnull(Deletedby, 0)=0 AND Value='" + Value + "' AND Id<>" + Id + " AND CategoryId=" + CategoryId + " AND SchemeId=" + SchemeId;
            }
            else
            {
                Query = "SELECT Id FROM master_configuration_values WHERE Ifnull(Deletedby, 0)=0 AND Value='" + Value + "' AND CategoryId=" + CategoryId + " AND SchemeId=" + SchemeId;
            }

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                ExistCount = dt.Rows.Count;
            }

            return ExistCount;
        }
        public int CheckConfigurationDuplicatCode(int Id, int CategoryId, string Code, int SchemeId)
        {
            string Query = "";
            int ExistCount = 0;

            if (Id > 0)
            {
                Query = "SELECT Id FROM master_configuration_values WHERE Ifnull(Deletedby, 0)=0 AND Code='" + Code + "' AND Id<>" + Id + " AND CategoryId=" + CategoryId + " AND SchemeId=" + SchemeId;
            }
            else
            {
                Query = "SELECT Id FROM master_configuration_values WHERE Ifnull(Deletedby, 0)=0 AND Code='" + Code + "' AND CategoryId=" + CategoryId + " AND SchemeId=" + SchemeId;
            }

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                ExistCount = dt.Rows.Count;
            }

            return ExistCount;
        }
        #endregion Configuration

        #region DependentConfiguration
        public List<DependentConfigurationModel> GetDependentConfiguration(int Id = 0, int CategoryId = 0, int SchemeId = 0, int ConfigurationId = 0, bool IsGeneral = false)
        {
            List<DependentConfigurationModel> list = new List<DependentConfigurationModel>();

            string Query = "SELECT Id, CategoryId, ConfigurationId, IsGeneral, SchemeId, Value, Value_Ta, CreatedBy, CreatedDate, Updatedby, UpdatedDate, Deletedby, DeletedDate, Code FROM master_configuration_dependent_values WHERE Ifnull(Deletedby, 0)=0 AND ";

            #region Condition

            if (Id > 0)
            {
                Query += "Id = '" + Id + "' AND ";
            }
            if (CategoryId > 0)
            {
                Query += "CategoryId = '" + CategoryId + "' AND ";
            }
            if (SchemeId > 0)
            {
                Query += "SchemeId = '" + SchemeId + "' AND ";
            }
            if (ConfigurationId > 0)
            {
                Query += "ConfigurationId = '" + ConfigurationId + "' AND ";
            }

            Query = Query.Remove(Query.Length - 4);

            #endregion Condition

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pId", Value = Id },
                new MySqlParameter(){ ParameterName = "pCategoryId", Value = CategoryId },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "pConfigurationId", Value = ConfigurationId },
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Settings_GetDependentConfiguration", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        DependentConfigurationModel item = new DependentConfigurationModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CategoryId"].ToString()))
                        {
                            item.CategoryId = Convert.ToInt32(dr["CategoryId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ConfigurationId"].ToString()))
                        {
                            item.ConfigurationId = Convert.ToInt32(dr["ConfigurationId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsGeneral"].ToString()))
                        {
                            item.IsGeneral = Convert.ToBoolean(Convert.ToInt32(dr["IsGeneral"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                        {
                            item.Value = dr["Value"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Value_Ta"].ToString()))
                        {
                            item.Value_Ta = dr["Value_Ta"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Code"].ToString()))
                        {
                            item.Code = dr["Code"]?.ToString() ?? "";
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
                        if (!string.IsNullOrEmpty(dr["Deletedby"].ToString()))
                        {
                            item.Deletedby = Convert.ToInt32(dr["Deletedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DeletedDate"].ToString()))
                        {
                            item.DeletedDate = Convert.ToDateTime(dr["DeletedDate"].ToString());
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }
        public int SaveDependentConfiguration(DependentConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pCategoryId", Value = model.CategoryId },
                new MySqlParameter(){ ParameterName = "pConfigurationId", Value = model.ConfigurationId },
                new MySqlParameter(){ ParameterName = "pValue", Value = model.Value },
                new MySqlParameter(){ ParameterName = "pValue_Ta", Value = model.Value_Ta ?? "" },
                new MySqlParameter(){ ParameterName = "pIsGeneral", Value = (model.SchemeId == -2 ? 1 : 0) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now },
                new MySqlParameter(){ ParameterName = "pCode", Value = model.Code }
               };
            string res = _mySqlHelper.ExecuteScalar("Configuration_Dependent_SaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int DeleteDependentConfiguration(int Id)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd");

            string Query = "UPDATE master_configuration_dependent_values SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + Id;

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
        public int CheckDependentConfigurationDuplicatValue(int Id, int CategoryId, string Value, int ConfigurationId, int SchemeId)
        {
            string Query = "";
            int ExistCount = 0;

            if (Id > 0)
            {
                Query = "SELECT Id FROM master_configuration_dependent_values WHERE Ifnull(Deletedby, 0)=0 AND Value='" + Value + "' AND Id<>" + Id + " AND CategoryId=" + CategoryId + " AND ConfigurationId=" + ConfigurationId + " AND SchemeId=" + SchemeId;
            }
            else
            {
                Query = "SELECT Id FROM master_configuration_dependent_values WHERE Ifnull(Deletedby, 0)=0 AND Value='" + Value + "' AND CategoryId=" + CategoryId + " AND ConfigurationId=" + ConfigurationId + " AND SchemeId=" + SchemeId;
            }

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                ExistCount = dt.Rows.Count;
            }

            return ExistCount;
        }
        public int CheckDependentConfigurationDuplicatCode(int Id, int CategoryId, string Code, int ConfigurationId, int SchemeId)
        {
            string Query = "";
            int ExistCount = 0;

            if (Id > 0)
            {
                Query = "SELECT Id FROM master_configuration_dependent_values WHERE Ifnull(Deletedby, 0)=0 AND Code='" + Code + "' AND Id<>" + Id + " AND CategoryId=" + CategoryId + " AND ConfigurationId=" + ConfigurationId + " AND SchemeId=" + SchemeId;
            }
            else
            {
                Query = "SELECT Id FROM master_configuration_dependent_values WHERE Ifnull(Deletedby, 0)=0 AND Code='" + Code + "' AND CategoryId=" + CategoryId + " AND ConfigurationId=" + ConfigurationId + " AND SchemeId=" + SchemeId;
            }

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                ExistCount = dt.Rows.Count;
            }

            return ExistCount;
        }
        #endregion DependentConfiguration

        #region Document
        public DocumentConfigurationModel GetDocumentConfiguration(int Id = 0)
        {
            DocumentConfigurationModel model = new DocumentConfigurationModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Id },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_GetDocumentById", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentGroup"].ToString()))
                            {
                                model.DocumentGroup = dr["DocumentGroup"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentCategory"].ToString()))
                            {
                                model.DocumentCategory = Convert.ToInt32(dr["DocumentCategory"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                            {
                                model.IsRequired = Convert.ToBoolean(Convert.ToInt32(dr["IsRequired"].ToString()));
                            }
                        }
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.SchemeList = CommonFunctionsDAL.GenerateSchemeListItemFromTable(ds.Tables[1]);
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        model.DocumentCategoryList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[2], false);
                    }
                }
            }

            return model;
        }
        public List<DocumentConfigurationModel> GetDocumentConfigurationList(int SchemeID = 0)
        {
            List<DocumentConfigurationModel> list = new List<DocumentConfigurationModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_SchemeID", Value = SchemeID },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_GetDocumentListBySchemeId", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            DocumentConfigurationModel model = new DocumentConfigurationModel();
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentCategory"].ToString()))
                            {
                                model.DocumentCategory = Convert.ToInt32(dr["DocumentCategory"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentGroup"].ToString()))
                            {
                                model.DocumentGroup = dr["DocumentGroup"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                            {
                                model.DocumentCategoryName = dr["Value"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                            {
                                model.IsRequired = Convert.ToBoolean(Convert.ToInt32(dr["IsRequired"].ToString()));
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }
        public int DeleteDocumentConfiguration(int Id)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd");

            string Query = "UPDATE master_configuration_document SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + Id;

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
        public int SaveDocumentConfiguration(DocumentConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "pDocumentGroup", Value = model.DocumentGroup },
                new MySqlParameter(){ ParameterName = "pDocumentCategory", Value = model.DocumentCategory },
                new MySqlParameter(){ ParameterName = "pIsRequired", Value = model.IsRequired },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_SaveDocumentConfiguration", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public DocumentMapping GetDocumentMappingById(int Id = 0)
        {
            DocumentMapping model = new DocumentMapping();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_DocumentCategory", Value = Id },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_GetDocumentMappingById", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["DocumentCategory"].ToString()))
                            {
                                model.DocumentCategory = Convert.ToInt32(dr["DocumentCategory"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["AcceptedDocument"].ToString()))
                            {
                                model.AcceptedDocuments = dr["AcceptedDocument"].ToString()?.Split(',')?.Select(Int32.Parse)?.ToList();
                            }
                        }
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.DocumentCategoryList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[1]);
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        model.AcceptedDocumentsList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[2], true);
                    }
                }
            }

            return model;
        }
        public int SaveDocumentMapping(DocumentMapping model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pDocumentCategory", Value = Convert.ToString(model.DocumentCategory) },
                new MySqlParameter(){ ParameterName = "pAcceptedDocuments", Value =  string.Join(",", model.AcceptedDocuments.Select(n => n.ToString()).ToArray()) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Save_DocumentMapping", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public List<DocumentMapping> GetMappingList()
        {
            List<DocumentMapping> list = new List<DocumentMapping>();

            string Query = "SELECT DocumentCategory,AcceptedDocument FROM master_document_mapping;";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        DocumentMapping det = new DocumentMapping();

                        if (!string.IsNullOrEmpty(dr["DocumentCategory"].ToString()))
                        {
                            det.DocumentCategory = Convert.ToInt32(dr["DocumentCategory"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["AcceptedDocument"].ToString()))
                        {
                            det.AcceptedDocuments = dr["AcceptedDocument"].ToString()?.Split(',')?.Select(Int32.Parse)?.ToList();
                        }

                        list.Add(det);
                    }
                }
            }

            return list;
        }

        #endregion Document

        #region Scheme 
        public SchemeConfigurationModel GetSchemeConfigurationById(int Id = 0)
        {
            SchemeConfigurationModel model = new SchemeConfigurationModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Id },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_GetSchemeConfigurationById", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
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
                            if (!string.IsNullOrEmpty(dr["IsAutoKickOffLoan"].ToString()))
                            {
                                model.IsAutoKickOffLoan = Convert.ToBoolean(Convert.ToInt32(dr["IsAutoKickOffLoan"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["LoanStartsStatus"].ToString()))
                            {
                                model.LoanStartsStatus = Convert.ToInt32(dr["LoanStartsStatus"].ToString());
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
                            if (!string.IsNullOrEmpty(dr["SubsidyPerScheme"].ToString()))
                            {
                                model.SubsidyPerScheme = Convert.ToDecimal(dr["SubsidyPerScheme"].ToString());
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
                        }
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.EligibilityCasteList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[1], true);
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        model.EligibilityReligionList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[2], true);
                    }
                    if (ds.Tables.Count > 3 && ds.Tables[3] != null)
                    {
                        model.EligibilityGenderList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[3], true);
                    }
                    if (ds.Tables.Count > 4 && ds.Tables[4] != null)
                    {
                        model.EligibilityDistrictList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[4], true);
                    }
                    if (ds.Tables.Count > 5 && ds.Tables[5] != null && ds.Tables[5].Rows.Count > 0)
                    {
                        model.DistrictWiseLimits = new List<DistrictWiseLimitModel>();
                        foreach (DataRow dr in ds.Tables[5].Rows)
                        {
                            DistrictWiseLimitModel districtWise = new DistrictWiseLimitModel();
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                districtWise.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                districtWise.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Limit"].ToString()))
                            {
                                districtWise.Limit = Convert.ToDecimal(dr["Limit"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DistrictID"].ToString()))
                            {
                                districtWise.DistrictID = Convert.ToInt32(dr["DistrictID"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                            {
                                districtWise.DistrictName = (dr["Value"]?.ToString() ?? "");
                            }
                            model.DistrictWiseLimits.Add(districtWise);
                        }
                    }
                }
            }

            return model;
        }
        public int SaveSchemeConfiguration(SchemeConfigurationModel model)
        {
            DateTime FinancialYearFrom = DateTime.ParseExact(model.FinancialYearFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime FinancialYearTo = DateTime.ParseExact(model.FinancialYearTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "pIsAlreadyAvailed", Value = model.IsAlreadyAvailed },
                new MySqlParameter(){ ParameterName = "pRefNo", Value = model.RefNo },
                new MySqlParameter(){ ParameterName = "pIsSanitaryWorkerScheme", Value = model.IsSanitaryWorkerScheme },
                new MySqlParameter(){ ParameterName = "pMinimumAge", Value = model.MinimumAge },
                new MySqlParameter(){ ParameterName = "pMaximumAge", Value = model.MaximumAge },
                new MySqlParameter(){ ParameterName = "pMinimumNoOfMembers", Value = model.MinimumNoOfMembers },
                new MySqlParameter(){ ParameterName = "pMaximumNoOfMembers", Value = model.MaximumNoOfMembers },
                new MySqlParameter(){ ParameterName = "pFinancialYearFrom", Value = FinancialYearFrom },
                new MySqlParameter(){ ParameterName = "pFinancialYearTo", Value = FinancialYearTo },
                new MySqlParameter(){ ParameterName = "pOverAllLimit", Value = model.OverAllLimit },
                new MySqlParameter(){ ParameterName = "pYearlyLimit", Value = model.YearlyLimit },
                new MySqlParameter(){ ParameterName = "pSubsidyLimit", Value = model.SubsidyLimit },
                new MySqlParameter(){ ParameterName = "pSubsidyPerScheme", Value = model.SubsidyPerScheme },
                new MySqlParameter(){ ParameterName = "pIsAutoKickOffLoan", Value = model.IsAutoKickOffLoan },
                new MySqlParameter(){ ParameterName = "pLoanStartsStatus", Value = model.LoanStartsStatus },
                new MySqlParameter(){ ParameterName = "pCasteids", Value = string.Join(",", model.EligibilityCastes.Select(n => n.ToString()).ToArray()) },
                new MySqlParameter(){ ParameterName = "pRelgionids", Value = string.Join(",",model.EligibilityReligions.Select(n => n.ToString()).ToArray()) },
                new MySqlParameter(){ ParameterName = "pGenderids", Value = string.Join(",", model.EligibilityGenders.Select(n => n.ToString()).ToArray()) },
                new MySqlParameter(){ ParameterName = "pDistrictids", Value = string.Join(",", model.EligibilityDistricts.Select(n => n.ToString()).ToArray()) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_SaveSchemeConfiguration", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveDistrictLimit(DistrictWiseLimitModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "pLimit", Value = model.Limit },
                new MySqlParameter(){ ParameterName = "pDistrictID", Value = model.DistrictID },
                new MySqlParameter(){ ParameterName = "pCreatedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pCreatedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_SaveDistrictLimit", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public PaymentPrivillageModel GetPaymentPrivillages(int schemeId, int roleId)
        {
            PaymentPrivillageModel model = new PaymentPrivillageModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = schemeId },
                new MySqlParameter(){ ParameterName = "pUserRoleId", Value = roleId }
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Settings_GetPaymentProcessDetail", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusId"].ToString()))
                        {
                            model.StatusId = Convert.ToInt32(dr["StatusId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsAutoKickOffLoan"].ToString()))
                        {
                            model.IsAutoKickOffLoan = Convert.ToBoolean(Convert.ToInt32(dr["IsAutoKickOffLoan"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanMakePayment"].ToString()))
                        {
                            model.CanMakePayment = Convert.ToBoolean(Convert.ToInt32(dr["CanMakePayment"].ToString()));
                        }
                    }
                }
            }
            return model;
        }
        #endregion

        #region RolePrivilege

        public List<RoleModel> GetRoleList()
        {
            List<RoleModel> list = new List<RoleModel>();

            string Query = "SELECT Id, RoleName, RoleNameTa, RoleCode, CreatedBy, CreatedDate, Updatedby, UpdatedDate FROM master_role ";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        RoleModel item = new RoleModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RoleName"].ToString()))
                        {
                            item.RoleName = dr["RoleName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleNameTa"].ToString()))
                        {
                            item.RoleNameTa = dr["RoleNameTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleCode"].ToString()))
                        {
                            item.RoleCode = dr["RoleCode"]?.ToString() ?? "";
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

        public List<RolePrivileagesModel> GetSavedPrivilege(int SchemeId = 0, int RoleId = 0, int StatusId = 0, int Id = 0)
        {
            List<RolePrivileagesModel> list = new List<RolePrivileagesModel>();

            string Query = @"SELECT Id, RoleId, StatusId, SchemeId, CanCreate, CanUpdate, CanView, CanDelete, CanApprove, CreatedBy, 
                             CreatedDate, CanGetMail, CanGetSMS, CanMakePayment,CanReturn, CanViewForm3, CanViewUtilisationCertificate, CanEditUtilisationCertificate, 
                             CanEditForm3, Updatedby, UpdatedDate FROM master_roleprivileages WHERE Ifnull(Id, 0)<>0 AND ";

            if (SchemeId > 0)
            {
                Query += "SchemeId=" + SchemeId + " AND ";
            }
            if (RoleId > 0)
            {
                Query += "RoleId=" + RoleId + " AND ";
            }
            if (StatusId > 0)
            {
                Query += "StatusId=" + StatusId + " AND ";
            }
            if (Id > 0)
            {
                Query += "Id=" + Id + " AND ";
            }

            Query = Query.Remove(Query.Length - 4);

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        RolePrivileagesModel item = new RolePrivileagesModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        {
                            item.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusId"].ToString()))
                        {
                            item.StatusId = Convert.ToInt32(dr["StatusId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CanCreate"].ToString()))
                        {
                            item.CanCreate = Convert.ToBoolean(Convert.ToInt32(dr["CanCreate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanUpdate"].ToString()))
                        {
                            item.CanUpdate = Convert.ToBoolean(Convert.ToInt32(dr["CanUpdate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanView"].ToString()))
                        {
                            item.CanView = Convert.ToBoolean(Convert.ToInt32(dr["CanView"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanDelete"].ToString()))
                        {
                            item.CanDelete = Convert.ToBoolean(Convert.ToInt32(dr["CanDelete"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanApprove"].ToString()))
                        {
                            item.CanApprove = Convert.ToBoolean(Convert.ToInt32(dr["CanApprove"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanGetMail"].ToString()))
                        {
                            item.CanGetMail = Convert.ToBoolean(Convert.ToInt32(dr["CanGetMail"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanGetSMS"].ToString()))
                        {
                            item.CanGetSMS = Convert.ToBoolean(Convert.ToInt32(dr["CanGetSMS"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanMakePayment"].ToString()))
                        {
                            item.CanMakePayment = Convert.ToBoolean(Convert.ToInt32(dr["CanMakePayment"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanReturn"].ToString()))
                        {
                            item.CanReturn = Convert.ToBoolean(Convert.ToInt32(dr["CanReturn"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanViewForm3"].ToString()))
                        {
                            item.CanViewForm3 = Convert.ToBoolean(Convert.ToInt32(dr["CanViewForm3"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanEditForm3"].ToString()))
                        {
                            item.CanEditForm3 = Convert.ToBoolean(Convert.ToInt32(dr["CanEditForm3"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanViewUtilisationCertificate"].ToString()))
                        {
                            item.CanViewUtilisationCertificate = Convert.ToBoolean(Convert.ToInt32(dr["CanViewUtilisationCertificate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanEditUtilisationCertificate"].ToString()))
                        {
                            item.CanEditUtilisationCertificate = Convert.ToBoolean(Convert.ToInt32(dr["CanEditUtilisationCertificate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            item.Createdby = Convert.ToInt32(dr["CreatedBy"].ToString());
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

        public int SaveRolePrivileges(RolePrivileagesModel privileges)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = privileges.Id },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value =  privileges.SchemeId },
                new MySqlParameter(){ ParameterName = "pStatusId", Value =  privileges.StatusId },
                new MySqlParameter(){ ParameterName = "pRoleId", Value =  privileges.RoleId },
                new MySqlParameter(){ ParameterName = "pCanCreate", Value =  privileges.CanCreate },
                new MySqlParameter(){ ParameterName = "pCanUpdate", Value =  privileges.CanUpdate },
                new MySqlParameter(){ ParameterName = "pCanView", Value =  privileges.CanView },
                new MySqlParameter(){ ParameterName = "pCanDelete", Value =  privileges.CanDelete },
                new MySqlParameter(){ ParameterName = "pCanApprove", Value =  privileges.CanApprove },
                new MySqlParameter(){ ParameterName = "pCanGetMail", Value =  privileges.CanGetMail },
                new MySqlParameter(){ ParameterName = "pCanGetSMS", Value =  privileges.CanGetSMS },
                new MySqlParameter(){ ParameterName = "pCanMakePayment", Value =  privileges.CanMakePayment },
                new MySqlParameter(){ ParameterName = "pCanReturn", Value =  privileges.CanReturn },

                new MySqlParameter(){ ParameterName = "pCanViewForm3", Value =  privileges.CanViewForm3 },
                new MySqlParameter(){ ParameterName = "pCanEditForm3", Value =  privileges.CanEditForm3 },
                new MySqlParameter(){ ParameterName = "pCanViewUtilisationCertificate", Value =  privileges.CanViewUtilisationCertificate },
                new MySqlParameter(){ ParameterName = "pCanEditUtilisationCertificate", Value =  privileges.CanEditUtilisationCertificate },

                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_PrivilegeSave", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public List<UserRolePrivileagesModel> GetRolePrivilegeByUserId(int UserId)
        {
            List<UserRolePrivileagesModel> list = new List<UserRolePrivileagesModel>();

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_UserId", Value = UserId }
               };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Settings_GetPrivilegeByUser", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        UserRolePrivileagesModel item = new UserRolePrivileagesModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["RoleId"].ToString()))
                        {
                            item.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CanCreate"].ToString()))
                        {
                            item.CanCreate = Convert.ToBoolean(Convert.ToInt32(dr["CanCreate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanUpdate"].ToString()))
                        {
                            item.CanUpdate = Convert.ToBoolean(Convert.ToInt32(dr["CanUpdate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanView"].ToString()))
                        {
                            item.CanView = Convert.ToBoolean(Convert.ToInt32(dr["CanView"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanDelete"].ToString()))
                        {
                            item.CanDelete = Convert.ToBoolean(Convert.ToInt32(dr["CanDelete"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanApprove"].ToString()))
                        {
                            item.CanApprove = Convert.ToBoolean(Convert.ToInt32(dr["CanApprove"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanGetMail"].ToString()))
                        {
                            item.CanGetMail = Convert.ToBoolean(Convert.ToInt32(dr["CanGetMail"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanGetSMS"].ToString()))
                        {
                            item.CanGetSMS = Convert.ToBoolean(Convert.ToInt32(dr["CanGetSMS"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanMakePayment"].ToString()))
                        {
                            item.CanMakePayment = Convert.ToBoolean(Convert.ToInt32(dr["CanMakePayment"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanReturn"].ToString()))
                        {
                            item.CanReturn = Convert.ToBoolean(Convert.ToInt32(dr["CanReturn"].ToString()));
                        }


                        if (!string.IsNullOrEmpty(dr["CanViewForm3"].ToString()))
                        {
                            item.CanViewForm3 = Convert.ToBoolean(Convert.ToInt32(dr["CanViewForm3"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanEditForm3"].ToString()))
                        {
                            item.CanEditForm3 = Convert.ToBoolean(Convert.ToInt32(dr["CanEditForm3"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanViewUtilisationCertificate"].ToString()))
                        {
                            item.CanViewUtilisationCertificate = Convert.ToBoolean(Convert.ToInt32(dr["CanViewUtilisationCertificate"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["CanEditUtilisationCertificate"].ToString()))
                        {
                            item.CanEditUtilisationCertificate = Convert.ToBoolean(Convert.ToInt32(dr["CanEditUtilisationCertificate"].ToString()));
                        }


                        if (!string.IsNullOrEmpty(dr["StatusId"].ToString()))
                        {
                            item.StatusId = Convert.ToInt32(dr["StatusId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                        {
                            item.SortOrder = Convert.ToInt32(dr["SortOrder"].ToString());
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
                        if (!string.IsNullOrEmpty(dr["RoleName"].ToString()))
                        {
                            item.RoleName = dr["RoleName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleNameTa"].ToString()))
                        {
                            item.RoleNameTa = dr["RoleNameTa"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RoleCode"].ToString()))
                        {
                            item.RoleCode = dr["RoleCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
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

                        list.Add(item);
                    }
                }
            }

            return list;
        }
        #endregion RolePrivilege

        #region Bank/Branch
        public BranchConfigurationModel GetBranchInfo(int BranchId)
        {
            BranchConfigurationModel model = new BranchConfigurationModel();

            string Query = "SELECT Id, BankId, BranchId, IFSC, DistrictId, Address, AddressTa, email, CreatedBy, CreatedDate, Updatedby, UpdatedDate  FROM master_configuration_bank WHERE BranchId=" + BranchId;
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
                        if (!string.IsNullOrEmpty(dr["BankId"].ToString()))
                        {
                            model.BankId = Convert.ToInt32(dr["BankId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["BranchId"].ToString()))
                        {
                            model.BranchId = Convert.ToInt32(dr["BranchId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            model.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IFSC"].ToString()))
                        {
                            model.IFSC = dr["IFSC"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Address"].ToString()))
                        {
                            model.Address = dr["Address"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AddressTa"].ToString()))
                        {
                            model.AddressTa = dr["AddressTa"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["email"].ToString()))
                        {
                            model.Email = dr["email"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            model.CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString());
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
                    }
                }
            }
            return model;
        }
        public int SaveBankBranch(BranchConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pBankId", Value = model.BankId },
                new MySqlParameter(){ ParameterName = "pBranchId", Value = model.BranchId },
                new MySqlParameter(){ ParameterName = "pIFSC", Value = model.IFSC },
                new MySqlParameter(){ ParameterName = "pDistrictId", Value = model.DistrictId },
                new MySqlParameter(){ ParameterName = "pAddress", Value = model.Address },
                new MySqlParameter(){ ParameterName = "pAddressTa", Value = model.AddressTa ?? "" },
                new MySqlParameter(){ ParameterName = "pemail", Value = model.Email ?? "" },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_SaveBankConfiguration", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        #endregion Bank/Branch

        #region Loan
        public List<LoanCalculationConfigurationModel> GetLoanCofigListBySchemeId(int id)
        {
            List<LoanCalculationConfigurationModel> list = new List<LoanCalculationConfigurationModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
            new MySqlParameter(){ ParameterName = "pSchemeId", Value = Convert.ToString(id) }
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Loan_GetLoanCofigListBySchemeId", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        LoanCalculationConfigurationModel model = new LoanCalculationConfigurationModel();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Community"].ToString()))
                        {
                            model.CommunityName = (dr["Community"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CommunityId"].ToString()))
                        {
                            model.CommunityId = Convert.ToInt32(dr["CommunityId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ValidFrom"].ToString()))
                        {
                            model.ValidFrom = Convert.ToDateTime(dr["ValidFrom"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ValidTo"].ToString()))
                        {
                            model.ValidTo = Convert.ToDateTime(dr["ValidTo"].ToString());
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }
        public List<LoanCalculationConfigInRangeModel> GetLoanRangeCofigListByLoanCofigId(int id)
        {
            List<LoanCalculationConfigInRangeModel> list = new List<LoanCalculationConfigInRangeModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
            new MySqlParameter(){ ParameterName = "pLoanCalculationConfigurationId", Value = Convert.ToString(id) }
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Loan_GetLoanRangeCofigListByLoanCofigId", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        LoanCalculationConfigInRangeModel model = new LoanCalculationConfigInRangeModel();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.SchemeCode = Convert.ToString(dr["SchemeCode"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["LoanCalculationConfigurationId"].ToString()))
                        {
                            model.LoanCalculationConfigurationId = Convert.ToInt32(dr["LoanCalculationConfigurationId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanAmountRangeFrom"].ToString()))
                        {
                            model.LoanAmountRangeFrom = Convert.ToDecimal(dr["LoanAmountRangeFrom"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanAmountRangeTo"].ToString()))
                        {
                            model.LoanAmountRangeTo = Convert.ToDecimal(dr["LoanAmountRangeTo"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyPercentage"].ToString()))
                        {
                            model.SubsidyPercentage = Convert.ToDecimal(dr["SubsidyPercentage"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                        {
                            model.SubsidyAmount = Convert.ToDecimal(dr["SubsidyAmount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyFinalAmount"].ToString()))
                        {
                            model.SubsidyFinalAmount = Convert.ToDecimal(dr["SubsidyFinalAmount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanInterestSCA"].ToString()))
                        {
                            model.LoanInterestSCA = Convert.ToDecimal(dr["LoanInterestSCA"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanInterestBeneficiary"].ToString()))
                        {
                            model.LoanInterestBeneficiary = Convert.ToDecimal(dr["LoanInterestBeneficiary"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanMaxDuration"].ToString()))
                        {
                            model.LoanMaxDuration = Convert.ToInt32(dr["LoanMaxDuration"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["PaymentInterval"].ToString()))
                        {
                            model.PaymentInterval = Convert.ToString(dr["PaymentInterval"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["PenaltyPercentage"].ToString()))
                        {
                            model.PenaltyPercentage = Convert.ToDecimal(dr["PenaltyPercentage"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Gender"].ToString()))
                        {
                            model.Gender = Convert.ToString(dr["Gender"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["LoanMaxApprovalPercentage"].ToString()))
                        {
                            model.LoanMaxApprovalPercentage = Convert.ToDecimal(dr["LoanMaxApprovalPercentage"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["PenaltyAmount"].ToString()))
                        {
                            model.PenaltyAmount = Convert.ToDecimal(dr["PenaltyAmount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["PenaltyFinalAmount"].ToString()))
                        {
                            model.PenaltyFinalAmount = Convert.ToDecimal(dr["PenaltyFinalAmount"].ToString());
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }

        public int SaveLoanCofiguration(LoanCalculationConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "pCommunityId", Value = model.CommunityId },
                new MySqlParameter(){ ParameterName = "pValidFrom", Value = model.ValidFrom },
                new MySqlParameter(){ ParameterName = "pValidTo", Value = model.ValidTo },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Loan_SaveLoanCofiguration", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public int SaveLoanCofigurationInRange(LoanCalculationConfigInRangeModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pLoanCalculationConfigurationId", Value = model.LoanCalculationConfigurationId },
                new MySqlParameter(){ ParameterName = "pLoanAmountRangeFrom", Value = model.LoanAmountRangeFrom },
                new MySqlParameter(){ ParameterName = "pLoanAmountRangeTo", Value = model.LoanAmountRangeTo },
                new MySqlParameter(){ ParameterName = "pSubsidyPercentage", Value = model.SubsidyPercentage },
                new MySqlParameter(){ ParameterName = "pSubsidyAmount", Value = model.SubsidyAmount },
                new MySqlParameter(){ ParameterName = "pSubsidyFinalAmount", Value = model.SubsidyFinalAmount },
                new MySqlParameter(){ ParameterName = "pLoanInterestSCA", Value = model.LoanInterestSCA },
                new MySqlParameter(){ ParameterName = "pLoanInterestBeneficiary", Value = model.LoanInterestBeneficiary },
                new MySqlParameter(){ ParameterName = "pLoanMaxDuration", Value = model.LoanMaxDuration },
                new MySqlParameter(){ ParameterName = "pPaymentInterval", Value = model.PaymentInterval },
                new MySqlParameter(){ ParameterName = "pPenaltyPercentage", Value = model.PenaltyPercentage },
                new MySqlParameter(){ ParameterName = "pPenaltyAmount", Value = model.PenaltyAmount },
                new MySqlParameter(){ ParameterName = "pPenaltyFinalAmount", Value = model.PenaltyFinalAmount },
                new MySqlParameter(){ ParameterName = "pGender", Value = model.Gender },
                new MySqlParameter(){ ParameterName = "pLoanMaxApprovalPercentage", Value = model.LoanMaxApprovalPercentage },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Loan_SaveLoanCofigurationInRange", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public bool DeleteLoanDetails(int id, string type)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pId", Value = id },
                new MySqlParameter(){ ParameterName = "ptype", Value = Convert.ToString(type) },
                new MySqlParameter(){ ParameterName = "pDeletedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pDeletedDate", Value =  DateTime.Now },
              };

            return _mySqlHelper.ExecuteNonQuery("Loan_DeleteLoanDetails", CommandType.StoredProcedure, param);

        }
        public int GetValidFromToExists(LoanCalculationConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "pCommunityId", Value = model.CommunityId },
                new MySqlParameter(){ ParameterName = "pValidFrom", Value = model.ValidFrom },
                new MySqlParameter(){ ParameterName = "pValidTo", Value = model.ValidTo },
               };
            string res = _mySqlHelper.ExecuteScalar("Loan_GetValidFromToExists", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int GetValidRangeChoosen(int id, int configid, decimal from, decimal to, string gender)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(id) },
                new MySqlParameter(){ ParameterName = "pLoanCalculationConfigurationIdId", Value =configid },
                new MySqlParameter(){ ParameterName = "pGender", Value =gender },
                new MySqlParameter(){ ParameterName = "pRangeFrom", Value = from },
                new MySqlParameter(){ ParameterName = "pRangeTo", Value = to },
               };
            string res = _mySqlHelper.ExecuteScalar("Loan_GetValidRangeChoosen", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public List<LoanOverallPlanTableModel> Get_LoanOverallPlanTable(string SchemeCodeListString)
        {
            List<LoanOverallPlanTableModel> list = new List<LoanOverallPlanTableModel>();

            string Query = @"select 
                                lcc.Id, 
                                lccr.LoanAmountRangeFrom, 
                                lccr.LoanAmountRangeTo, 
                                lccr.LoanInterestBeneficiary,
                                lccr.LoanInterestSCA,
                                lccr.LoanMaxApprovalPercentage, 
                                ((lccr.LoanAmountRangeTo/100) * IFNULL(lccr.LoanMaxApprovalPercentage,0)) LoanMaxAmount,
                                lccr.LoanMaxDuration,
                                lccr.PaymentInterval,
                                lcc.SchemeId, 
                                cs.SchemeName, 
                                cs.SchemeCode, 
                                cs.SchemeName_Ta  
                                from loan_calculationconfiguration lcc
                                inner join config_schememaster cs on cs.Id = lcc.SchemeId
                                inner join loan_calculationconfiginrange lccr on lccr.LoanCalculationConfigurationId = lcc.Id WHERE cs.SchemeCode IN(" + SchemeCodeListString + ")";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        LoanOverallPlanTableModel model = new LoanOverallPlanTableModel();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanAmountRangeFrom"].ToString()))
                        {
                            model.LoanAmountRangeFrom = Convert.ToDecimal(dr["LoanAmountRangeFrom"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanAmountRangeTo"].ToString()))
                        {
                            model.LoanAmountRangeTo = Convert.ToDecimal(dr["LoanAmountRangeTo"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanMaxApprovalPercentage"].ToString()))
                        {
                            model.LoanMaxApprovalPercentage = Convert.ToDecimal(dr["LoanMaxApprovalPercentage"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanMaxAmount"].ToString()))
                        {
                            model.LoanMaxAmount = Convert.ToDecimal(dr["LoanMaxAmount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanInterestBeneficiary"].ToString()))
                        {
                            model.LoanInterestBeneficiary = Convert.ToDecimal(dr["LoanInterestBeneficiary"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanInterestSCA"].ToString()))
                        {
                            model.LoanInterestSCA = Convert.ToDecimal(dr["LoanInterestSCA"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanMaxDuration"].ToString()))
                        {
                            model.LoanMaxDuration = Convert.ToInt32(dr["LoanMaxDuration"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["PaymentInterval"].ToString()))
                        {
                            model.PaymentInterval = Convert.ToString(dr["PaymentInterval"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.SchemeCode = Convert.ToString(dr["SchemeCode"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = Convert.ToString(dr["SchemeName"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName_Ta"].ToString()))
                        {
                            model.SchemeName_Ta = Convert.ToString(dr["SchemeName_Ta"].ToString() ?? "");
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }
        #endregion

        #region Scheme Group

        public List<SchemeGroupModel> GetSchemeGroupList(int groupId = 0, string groupCode = "")
        {
            List<SchemeGroupModel> list = new List<SchemeGroupModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pGroupId", Value = groupId },
                new MySqlParameter(){ ParameterName = "pGroupCode", Value = groupCode },
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Settings_SchemeGroupGet", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeGroupModel det = new SchemeGroupModel();

                        if (!string.IsNullOrEmpty(dr["GroupId"].ToString()))
                        {
                            det.GroupId = Convert.ToInt32(dr["GroupId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["GroupCode"].ToString()))
                        {
                            det.GroupCode = dr["GroupCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GroupName"].ToString()))
                        {
                            det.GroupName = dr["GroupName"].ToString() ?? "";
                        }
                        if (dr.Table.Columns.Contains("GroupNameTamil") && !string.IsNullOrEmpty(dr["GroupNameTamil"].ToString()))
                        {
                            det.GroupNameTamil = dr["GroupNameTamil"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IconName"].ToString()))
                        {
                            det.IconName = dr["IconName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Detail"].ToString()))
                        {
                            det.Detail = dr["Detail"].ToString() ?? "";
                        }
                        if (dr.Table.Columns.Contains("DetailTamil") && !string.IsNullOrEmpty(dr["DetailTamil"].ToString()))
                        {
                            det.DetailTamil = dr["DetailTamil"].ToString() ?? "";
                        }
                        if (dr.Table.Columns.Contains("Benefit") && !string.IsNullOrEmpty(dr["Benefit"].ToString()))
                        {
                            det.Benefit = dr["Benefit"].ToString() ?? "";
                        }

                        if (dr.Table.Columns.Contains("BenefitTamil") && !string.IsNullOrEmpty(dr["BenefitTamil"].ToString()))
                        {
                            det.BenefitTamil = dr["BenefitTamil"].ToString() ?? "";
                        }
                        if (dr.Table.Columns.Contains("Eligibility") && !string.IsNullOrEmpty(dr["Eligibility"].ToString()))
                        {
                            det.Eligibility = dr["Eligibility"].ToString() ?? "";
                        }

                        if (dr.Table.Columns.Contains("EligibilityTamil") && !string.IsNullOrEmpty(dr["EligibilityTamil"].ToString()))
                        {
                            det.EligibilityTamil = dr["EligibilityTamil"].ToString() ?? "";
                        }

                        if (dr.Table.Columns.Contains("Documents") && !string.IsNullOrEmpty(dr["Documents"].ToString()))
                        {
                            det.Documents = dr["Documents"].ToString() ?? "";
                        }

                        if (dr.Table.Columns.Contains("DocumentsTamil") && !string.IsNullOrEmpty(dr["DocumentsTamil"].ToString()))
                        {
                            det.DocumentsTamil = dr["DocumentsTamil"].ToString() ?? "";
                        }
                        list.Add(det);
                    }
                }
            }

            return list;
        }

        public int SaveSchemeGroup(SchemeGroupModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pGroupId", Value = Convert.ToString(model.GroupId) },
                new MySqlParameter(){ ParameterName = "pGroupCode", Value = model.GroupCode },
                new MySqlParameter(){ ParameterName = "pGroupName", Value = model.GroupName },
                new MySqlParameter(){ ParameterName = "pGroupNameTamil", Value = model.GroupNameTamil ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pIconName", Value = model.IconName },
                new MySqlParameter(){ ParameterName = "pDetail", Value = model.Detail },
                new MySqlParameter(){ ParameterName = "pDetailTamil", Value = model.DetailTamil ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pBenefit", Value = model.Benefit ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pBenefitTamil", Value = model.BenefitTamil ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pEligibility", Value = model.Eligibility ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pEligibilityTamil", Value = model.EligibilityTamil ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pDocuments", Value = model.Documents ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pDocumentsTamil", Value = model.DocumentsTamil ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pCreatedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pCreatedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_SchemeGroupSaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public int DeleteSchemeGroup(string GroupCode)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pGroupCode", Value = GroupCode },
                new MySqlParameter(){ ParameterName = "pDeletedby", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pDeletedDate", Value = DateTime.Now }
               };
            bool res = _mySqlHelper.ExecuteNonQuery("Settings_DeleteSchemeGroup", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public int CheckGroupNameExist(string GroupName, int GroupId)
        {
            string Query = "";
            int ExistCount = 0;

            if (GroupId > 0)
            {
                Query = "SELECT GroupId FROM config_scheme_group_master WHERE Ifnull(Deletedby, 0)=0 AND GroupName='" + GroupName + "' AND GroupId<>" + GroupId;
            }
            else
            {
                Query = "SELECT GroupId FROM config_scheme_group_master WHERE Ifnull(Deletedby, 0)=0 AND GroupName='" + GroupName + "'";
            }

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                ExistCount = dt.Rows.Count;
            }

            return ExistCount;
        }
        public int CheckGroupCodeExist(string GroupCode, int GroupId)
        {
            string Query = "";
            int ExistCount = 0;

            if (GroupId > 0)
            {
                Query = "SELECT GroupId FROM config_scheme_group_master WHERE Ifnull(Deletedby, 0)=0 AND GroupCode='" + GroupCode + "' AND GroupId<>" + GroupId;
            }
            else
            {
                Query = "SELECT GroupId FROM config_scheme_group_master WHERE Ifnull(Deletedby, 0)=0  AND GroupCode='" + GroupCode + "'";
            }

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                ExistCount = dt.Rows.Count;
            }

            return ExistCount;
        }


        public List<SchemeDetailModel> GetSchemeDetailList(int SchemeDetailId)
        {
            List<SchemeDetailModel> list = new List<SchemeDetailModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pSchemeDetailId", Value = SchemeDetailId },
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Settings_GetSchemeDetails", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeDetailModel det = new SchemeDetailModel();

                        if (!string.IsNullOrEmpty(dr["SchemeDetailId"].ToString()))
                        {
                            det.SchemeDetailId = Convert.ToInt32(dr["SchemeDetailId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            det.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["GroupCode"].ToString()))
                        {
                            det.GroupCode = dr["GroupCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            det.SchemeName = dr["SchemeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName_Ta"].ToString()))
                        {
                            det.SchemeName_Ta = dr["SchemeName_Ta"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            det.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["KeyFeature"].ToString()))
                        {
                            det.KeyFeature = dr["KeyFeature"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AmountAvail"].ToString()))
                        {
                            det.AmountAvail = dr["AmountAvail"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Subsidy"].ToString()))
                        {
                            det.Subsidy = dr["Subsidy"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Interest"].ToString()))
                        {
                            det.Interest = dr["Interest"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PaybackPeriod"].ToString()))
                        {
                            det.PaybackPeriod = dr["PaybackPeriod"].ToString() ?? "";
                        }

                        list.Add(det);
                    }
                }
            }

            return list;
        }

        public int SaveSchemeDetail(SchemeDetailModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pSchemeDetailId", Value = Convert.ToString(model.SchemeDetailId) },
                new MySqlParameter(){ ParameterName = "pGroupCode", Value = model.GroupCode },
                new MySqlParameter(){ ParameterName = "pSchemeCode", Value = model.SchemeCode },
                new MySqlParameter(){ ParameterName = "pKeyFeature", Value = model.KeyFeature },
                new MySqlParameter(){ ParameterName = "pAmountAvail", Value = model.AmountAvail },
                new MySqlParameter(){ ParameterName = "pSubsidy", Value = model.Subsidy },
                new MySqlParameter(){ ParameterName = "pInterest", Value = model.Interest },
                new MySqlParameter(){ ParameterName = "pPaybackPeriod", Value = model.PaybackPeriod },
                new MySqlParameter(){ ParameterName = "pCreatedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pCreatedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_SchemeDetailsSaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        #endregion Scheme Group

        #region Infogrpahics
        public InfographicModel GetInfographicsRecordByGroupId(int GroupId)
        {
            InfographicModel model = new InfographicModel();

            string Query = "SELECT Id, ParentNodeId, NodeName, IsLeaf, IsFromGroup, IsParentasLeaf, Schemes FROM Infographics WHERE GroupId=" + GroupId;

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.InfographicId = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ParentNodeId"].ToString()))
                        {
                            model.ParentId = Convert.ToInt32(dr["ParentNodeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["NodeName"].ToString()))
                        {
                            model.NodeName = dr["NodeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsLeaf"].ToString()))
                        {
                            model.IsLeafNode = Convert.ToBoolean(Convert.ToInt32(dr["IsLeaf"]));
                        }
                        if (!string.IsNullOrEmpty(dr["IsFromGroup"].ToString()))
                        {
                            model.IsFromGroup = Convert.ToBoolean(Convert.ToInt32(dr["IsFromGroup"]));
                        }
                        if (!string.IsNullOrEmpty(dr["IsParentasLeaf"].ToString()))
                        {
                            model.IsParentasLeaf = Convert.ToBoolean(Convert.ToInt32(dr["IsParentasLeaf"]));
                        }
                        if (!string.IsNullOrEmpty(dr["Schemes"].ToString()))
                        {
                            model.SchemeIds = (dr["Schemes"].ToString() ?? "")?.Split(",")?.ToList();
                        }
                    }
                }
            }
            return model;
        }
        public List<InfographicModel> GetInfographicsList(int Id = 0, int ParentId = 0)
        {
            List<InfographicModel> list = new List<InfographicModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pId", Value = Id },
                new MySqlParameter(){ ParameterName = "pParentNodeId", Value = ParentId }
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Infographics_getList", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        InfographicModel model = new InfographicModel();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.InfographicId = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ParentNodeId"].ToString()))
                        {
                            model.ParentId = Convert.ToInt32(dr["ParentNodeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["NodeName"].ToString()))
                        {
                            model.NodeName = dr["NodeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentNodeName"].ToString()))
                        {
                            model.ParentNodeName = dr["ParentNodeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsLeaf"].ToString()))
                        {
                            model.IsLeafNode = Convert.ToBoolean(Convert.ToInt32(dr["IsLeaf"]));
                        }
                        if (!string.IsNullOrEmpty(dr["IsFromGroup"].ToString()))
                        {
                            model.IsFromGroup = Convert.ToBoolean(Convert.ToInt32(dr["IsFromGroup"]));
                        }
                        if (!string.IsNullOrEmpty(dr["IsParentasLeaf"].ToString()))
                        {
                            model.IsParentasLeaf = Convert.ToBoolean(Convert.ToInt32(dr["IsParentasLeaf"]));
                        }
                        if (!string.IsNullOrEmpty(dr["Schemes"].ToString()))
                        {
                            model.SchemeIds = (dr["Schemes"].ToString() ?? "")?.Split(",")?.ToList();
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }
        public int SaveInfographics(InfographicModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.InfographicId) },
                new MySqlParameter(){ ParameterName = "pNodeName", Value = model.NodeName },
                new MySqlParameter(){ ParameterName = "pParentNodeId", Value = model.ParentId },
                new MySqlParameter(){ ParameterName = "pIsLeaf", Value = model.IsLeafNode },
                new MySqlParameter(){ ParameterName = "pIsFromGroup", Value = model.IsFromGroup },
                new MySqlParameter(){ ParameterName = "pIsParentasLeaf", Value = model.IsParentasLeaf },
                new MySqlParameter(){ ParameterName = "pSchemes", Value = string.Join(',', model.SchemeIds )},
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Infographics_SaveChild", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int DeleteInfographics(int id)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(id) },
               };
            string res = _mySqlHelper.ExecuteScalar("Infographics_Delete", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public List<InfographicSchemeIdModel> GetAllInfographicRecords()
        {
            List<InfographicSchemeIdModel> list = new List<InfographicSchemeIdModel>();

            string Query = "select Id, ParentNodeId, IsLeaf, Schemes, IsFromGroup, GroupId, IsParentasLeaf from infographics;";
            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        InfographicSchemeIdModel model = new InfographicSchemeIdModel();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ParentNodeId"].ToString()))
                        {
                            model.ParentNodeId = Convert.ToInt32(dr["ParentNodeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["GroupId"].ToString()))
                        {
                            model.GroupId = Convert.ToInt32(dr["GroupId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["GroupId"].ToString()))
                        {
                            model.Schemes = dr["Schemes"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsLeaf"].ToString()))
                        {
                            model.IsLeaf = Convert.ToBoolean(Convert.ToInt32(dr["IsLeaf"]));
                        }
                        if (!string.IsNullOrEmpty(dr["IsFromGroup"].ToString()))
                        {
                            model.IsFromGroup = Convert.ToBoolean(Convert.ToInt32(dr["IsFromGroup"]));
                        }
                        if (!string.IsNullOrEmpty(dr["IsParentasLeaf"].ToString()))
                        {
                            model.IsParentasLeaf = Convert.ToBoolean(Convert.ToInt32(dr["IsParentasLeaf"]));
                        }
                        if (!string.IsNullOrEmpty(dr["Schemes"].ToString()))
                        {
                            model.SchemesIds = (dr["Schemes"].ToString() ?? "")?.Split(",")?.Select(x => Convert.ToInt32(x)).ToList();
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }
        #endregion

        #region Common
        public DomainSubDomainModel GetDomainSubDomainByTrade(int tradeId)
        {
            string Query = @"select activity.Id as ActivityId, activity.Value as Activity, 
                            subDomain.Id as SubDomainId, subDomain.Value as SubDomain, 
                            domain.Id as DomainId, domain.Value as Domain from master_configuration_dependent_values as activity 
                            inner join master_configuration_dependent_values as subDomain on subDomain.Id = activity.ConfigurationId
                            inner join master_configuration_values as domain on domain.Id = subDomain.ConfigurationId
                            where Ifnull(activity.Deletedby, 0)=0 and Ifnull(subDomain.Deletedby, 0)=0 and Ifnull(domain.Deletedby, 0)=0 and activity.Id =" + tradeId;

            DomainSubDomainModel model = new DomainSubDomainModel();

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["DomainId"].ToString()))
                        {
                            model.DomainId = Convert.ToInt32(dr["DomainId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Domain"].ToString()))
                        {
                            model.DomainName = dr["Domain"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SubDomainId"].ToString()))
                        {
                            model.SubDomainId = Convert.ToInt32(dr["SubDomainId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubDomain"].ToString()))
                        {
                            model.SubDomainName = dr["SubDomain"]?.ToString() ?? "";
                        }
                    }
                }
            }

            return model;
        }
        #endregion



        #region Bank/Branch
        public List<SchemeSubsidyConfigurationModel> GetSubsidyConfiguration(int schemeId, int communityId)
        {
            List<SchemeSubsidyConfigurationModel> list = new List<SchemeSubsidyConfigurationModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = schemeId },
                new MySqlParameter(){ ParameterName = "pCommunityId", Value = communityId },
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("GetSchemeSubsidyConfiguration", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeSubsidyConfigurationModel model = new SchemeSubsidyConfigurationModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CommunityId"].ToString()))
                        {
                            model.CommunityId = Convert.ToInt32(dr["CommunityId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyCost"].ToString()))
                        {
                            model.SubsidyCost = Convert.ToDecimal(dr["SubsidyCost"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyPercentage"].ToString()))
                        {
                            model.SubsidyPercentage = Convert.ToDecimal(dr["SubsidyPercentage"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = dr["SchemeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                        {
                            model.CommunityName = dr["Value"].ToString() ?? "";
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }
        public int SubsidyConfigurationSave(SchemeSubsidyConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSubsidyCost", Value = model.SubsidyCost },
                new MySqlParameter(){ ParameterName = "pSubsidyPercentage", Value = model.SubsidyPercentage },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId }
               };
            string res = _mySqlHelper.ExecuteScalar("SaveSchemeSubsidyConfiguration", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        #endregion Bank/Branch

        #region FTPS Configuration

        public List<FtpsConfigurationModel> GetFtpsList(int Id = 0)
        {

            List<FtpsConfigurationModel> list = new List<FtpsConfigurationModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pId", Value = Id }
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("ftps_list", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        FtpsConfigurationModel model = new FtpsConfigurationModel();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["HorsePower"].ToString()))
                        {
                            model.HorsePower = Convert.ToInt32(dr["HorsePower"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Subsidy"].ToString()))
                        {
                            model.Subsidy = Convert.ToDouble(dr["Subsidy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["BeneficiaryContribution"].ToString()))
                        {
                            model.BeneficiaryContribution = Convert.ToDouble(dr["BeneficiaryContribution"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["TotalAmount"].ToString()))
                        {
                            model.TotalAmount = Convert.ToDouble(dr["TotalAmount"].ToString());
                        }
                        list.Add(model);
                    }

                }
            }
            return list;
        }
        public int CreateAndUpdateFtps(FtpsConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ParameterName = "pId",Value=Convert.ToString(model.Id)},
                new MySqlParameter(){ParameterName = "pHorsePower",Value=model.HorsePower},
                new MySqlParameter(){ParameterName = "pSubsidy",Value=model.Subsidy},
                new MySqlParameter(){ParameterName = "pBeneficiaryContribution",Value=model.BeneficiaryContribution},
                new MySqlParameter(){ParameterName = "pTotalAmount",Value=model.TotalAmount},
                new MySqlParameter(){ParameterName = "pCreatedBy", Value = _currentUserId },
                new MySqlParameter(){ParameterName = "pCreatedDate", Value = DateTime.Now }
            };
            string result = _mySqlHelper.ExecuteScalar("ftps_save_update", CommandType.StoredProcedure, param);
            return Convert.ToInt32(result);
        }

        public bool DeleteFtps(int Id)
        {
            MySqlParameter[] param = new MySqlParameter[]
           {
                new MySqlParameter(){ParameterName = "pId",Value=Convert.ToString(Id)},
                new MySqlParameter(){ParameterName = "pDeletedBy",Value=_currentUserId},
                new MySqlParameter(){ParameterName = "pDeletedDate",Value=DateTime.Now}

           };

            bool result = _mySqlHelper.ExecuteNonQuery("ftps_Delete", CommandType.StoredProcedure, param);
            return result;

        }

        public List<int> GetHorsePower()
        {
            List<int> HorsePower = new List<int>();
            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand("ftps_HorsePower", CommandType.StoredProcedure))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["HorsePower"].ToString()))
                        {
                            int horsepower = Convert.ToInt32(dr["HorsePower"].ToString());
                            HorsePower.Add(horsepower);
                        }
                    }
                }
            }

            return HorsePower;
        }

        #endregion

        #region General Configuration 
        public List<GeneralConfigurationModel> GetGeneralConfig()
        {
            List<GeneralConfigurationModel> list = new List<GeneralConfigurationModel>();

            string Query = "SELECT Id, ConfigKey, ConfigValue FROM config_general";
            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        GeneralConfigurationModel model = new GeneralConfigurationModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ConfigKey"].ToString()))
                        {
                            model.ConfigKey = dr["ConfigKey"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ConfigValue"].ToString()))
                        {
                            model.ConfigValue = dr["ConfigValue"].ToString() ?? "";
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }
        public DistrictInfoModel GetDistrictInfo(int districtId)
        {
            DistrictInfoModel model = new DistrictInfoModel();

            string Query = @"select 
                            (select count(*) from master_configuration_dependent_values 
                            where CategoryId IN(select Id from master_configuration_category where Category='Corporation') 
                            and ConfigurationId = <DISTRICTID>) as 'CorporationCount',
                            (select count(*) from master_configuration_dependent_values 
                            where CategoryId IN(select Id from master_configuration_category where Category='Town Panchayat') 
                            and ConfigurationId = <DISTRICTID>) as 'TownPanchayatCount',
                            (select count(*) from master_configuration_dependent_values 
                            where CategoryId IN(select Id from master_configuration_category where Category='Municipality') 
                            and ConfigurationId = <DISTRICTID>) as 'MunicipalityCount';";

            Query = Query.Replace("<DISTRICTID>", districtId.ToString());

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["CorporationCount"].ToString()))
                        {
                            model.IsCorporationAvailable = Convert.ToInt32(dr["CorporationCount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MunicipalityCount"].ToString()))
                        {
                            model.IsMunicipalityAvailable = Convert.ToInt32(dr["MunicipalityCount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["TownPanchayatCount"].ToString()))
                        {
                            model.IsTownPanchayatAvailable = Convert.ToInt32(dr["TownPanchayatCount"].ToString());
                        }
                    }
                }
            }
            return model;
        }
        public int SaveGeneralConfig(GeneralConfigurationModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pConfigValue", Value = model.ConfigValue },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId }
               };
            string res = _mySqlHelper.ExecuteScalar("config_general_SaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        /// <summary>
        /// Saves one General Configuration value by key. Existing rows are updated through
        /// config_general_SaveUpdate; a missing key is created through config_general_Insert.
        /// </summary>
        public int SaveGeneralConfigByKey(string configKey, string configValue)
        {
            GeneralConfigurationModel? existing = GetGeneralConfig()
                .FirstOrDefault(x => string.Equals(x.ConfigKey?.Trim(), configKey, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                return SaveGeneralConfig(new GeneralConfigurationModel() { Id = existing.Id, ConfigKey = configKey, ConfigValue = configValue });
            }

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pConfigKey", Value = configKey },
                new MySqlParameter(){ ParameterName = "pConfigValue", Value = configValue },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId }
               };
            string res = _mySqlHelper.ExecuteScalar("config_general_Insert", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        #endregion General Configuration

        #region Help Document Configuration
        public int SaveHelpDocumentConfig(ConfigHelpDocumentModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pDocType", Value = model.DocType },
                new MySqlParameter(){ ParameterName = "pDocTypeId", Value = model.DocTypeId },
                new MySqlParameter(){ ParameterName = "pDocMainType", Value = model.DocMainType },
                new MySqlParameter(){ ParameterName = "pDocName", Value = model.DocName },
                new MySqlParameter(){ ParameterName = "pFileType", Value = model.FileType },
                new MySqlParameter(){ ParameterName = "pOriginalFileName", Value = model.OriginalFileName },
                new MySqlParameter(){ ParameterName = "pSavedFileName", Value = model.SavedFileName },
                new MySqlParameter(){ ParameterName = "pSavedLocation", Value = model.SavedLocation },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Settings_HelpDocumentConfig_Save", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public bool DeleteHelpDocumentConfig(int Id)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(Id) }
               };
            bool res = _mySqlHelper.ExecuteNonQuery("Settings_HelpDocumentConfig_Delete", CommandType.StoredProcedure, param);
            return res;
        }
        public ConfigHelpDocumentViewModel GetHelpDocumentConfig(ConfigHelpDocumentModel model)
        {
            ConfigHelpDocumentViewModel Config = new ConfigHelpDocumentViewModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pDocType", Value = model.DocType },
                new MySqlParameter(){ ParameterName = "pDocTypeId", Value = model.DocTypeId },
                new MySqlParameter(){ ParameterName = "pDocMainType", Value = model.DocMainType },
                new MySqlParameter(){ ParameterName = "pDocName", Value = model.DocName },
                new MySqlParameter(){ ParameterName = "pFileType", Value = model.FileType },
                new MySqlParameter(){ ParameterName = "pOriginalFileName", Value = model.OriginalFileName },
                new MySqlParameter(){ ParameterName = "pSavedFileName", Value = model.SavedFileName },
                new MySqlParameter(){ ParameterName = "pSavedLocation", Value = model.SavedLocation },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Settings_HelpDocumentConfig_Get", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        Config.ConfigurationList = new List<ConfigHelpDocumentModel>();

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ConfigHelpDocumentModel item = new ConfigHelpDocumentModel();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                item.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DocType"].ToString()))
                            {
                                item.DocType = dr["DocType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocMainType"].ToString()))
                            {
                                item.DocMainType = dr["DocMainType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FileType"].ToString()))
                            {
                                item.FileType = dr["FileType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocName"].ToString()))
                            {
                                item.DocName = dr["DocName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                            {
                                item.OriginalFileName = dr["OriginalFileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                            {
                                item.SavedFileName = dr["SavedFileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SavedLocation"].ToString()))
                            {
                                item.SavedLocation = dr["SavedLocation"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocTypeId"].ToString()))
                            {
                                item.DocTypeId = Convert.ToInt32(dr["DocTypeId"].ToString());
                            }

                            Config.ConfigurationList.Add(item);
                        }
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                    {
                        Config.SchemeList = new List<KeyValuePairs>();

                        foreach (DataRow dr in ds.Tables[1].Rows)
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

                            Config.SchemeList.Add(kvp);
                        }

                        Config.SchemeList = Config.SchemeList.OrderBy(x => x.String_Key).ToList();
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                    {
                        Config.RoleList = new List<KeyValuePairs>();

                        foreach (DataRow dr in ds.Tables[2].Rows)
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

                            Config.RoleList.Add(kvp);
                        }

                        Config.RoleList = Config.RoleList.OrderBy(x => x.String_Key).ToList();
                    }
                }
            }

            return Config;
        }
        #endregion Help Document Configuration

        #region Status Mapping
        public List<SchemeStatusMappingModel> GetAllStatusList(int schemeId = 0)
        {
            List<SchemeStatusMappingModel> list = new List<SchemeStatusMappingModel>();
            string Query = string.Empty;
            if (schemeId > 0)
            {
                Query = @"select csm.Id, csm.StatusName, csm.StatusCode, ssm.Id as MappingId, ssm.SortOrder  from config_statusmaster csm
                            left join config_schemestatusmapping ssm on ssm.StatusId = csm.Id and SchemeId = <SCHEMEIDREPLACE>
                            ;"; // where csm.StatusCode not in('REJECTED')
                Query = Query.Replace("<SCHEMEIDREPLACE>", schemeId.ToString());
            }
            else
            {
                Query = "select Id, StatusName, StatusCode, 0 as MappingId, 0 SortOrder from config_statusmaster";
            }
            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeStatusMappingModel item = new SchemeStatusMappingModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MappingId"].ToString()))
                        {
                            item.MappingId = Convert.ToInt32(dr["MappingId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SortOrder"].ToString()))
                        {
                            item.SortOrder = Convert.ToInt32(dr["SortOrder"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            item.StatusName = dr["StatusName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"].ToString() ?? "";
                        }

                        list.Add(item);
                    }
                }
            }
            return list;
        }
        public void Config_StatusMapping_Delete(List<SchemeStatusOrderSaveModel> list)
        {
            if (list.Count > 0)
            {
                int SchemeId = list.First().SchemeId;
                List<int> statusIds = list.Select(x => x.StatusId).ToList();

                string Query = "DELETE FROM config_schemestatusmapping WHERE SchemeId = " + SchemeId + " AND StatusId NOT IN(" + string.Join(',', statusIds) + ")";

                _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
            }
        }
        public int Config_StatusMapping_Save(SchemeStatusOrderSaveModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pShortOrder", Value = model.ShortOrder },
                new MySqlParameter(){ ParameterName = "pMappingId", Value = model.MappingId },
                new MySqlParameter(){ ParameterName = "pStatusId", Value = model.StatusId },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = model.SchemeId }
            };

            string dt = _mySqlHelper.ExecuteScalar("Config_StatusMapping_Save", CommandType.StoredProcedure, param);

            return Convert.ToInt32(dt);
        }
        #endregion Status Mapping

        // ✅ Get all districts from master_configuration_values where CategoryId = 5
        public List<DistrictModel> GetDistrictList()
        {
            var result = new List<DistrictModel>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT Id AS DistrictId, Value AS DistrictName
                             FROM master_configuration_values
                             WHERE CategoryId = 5
                             ORDER BY Value";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new DistrictModel
                            {
                                DistrictId = Convert.ToInt32(reader["DistrictId"]),
                                DistrictName = reader["DistrictName"].ToString()
                            });
                        }
                    }
                }
            }

            return result;
        }

        // ✅ Get Taluks based on DistrictId (assuming TalukMaster exists)
        public List<TalukModel> GetTalukListByDistrict(int districtId)
        {
            var result = new List<TalukModel>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT Id AS TalukId, Value AS TalukName
                         FROM master_configuration_dependent_values
                         WHERE CategoryId = 24 AND ConfigurationId = @DistrictId
                         ORDER BY Value";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DistrictId", districtId);
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new TalukModel
                            {
                                TalukId = Convert.ToInt32(reader["TalukId"]),
                                TalukName = reader["TalukName"].ToString()
                            });
                        }
                    }
                }
            }

            return result;
        }


    }
}
