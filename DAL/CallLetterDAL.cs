using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using System.Data;
using System.Globalization;
using System.Text;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class CallLetterDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;

        // ACTIVE / CANCELED / DELETED

        public CallLetterDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }

        public RegistrationFilterResponseModel<CallLetterModel> GetCallLetters(CallletterDataTableAjaxPostModel model)
        {
            List<CallLetterModel> callLetters = new List<CallLetterModel>();
            RegistrationFilterResponseModel<CallLetterModel> res_model = new RegistrationFilterResponseModel<CallLetterModel>();

            StringBuilder sb = new StringBuilder();

            sb.Append(@"SELECT SCL.Id, SCL.SchemeId, SCL.DistrictId, SCL.MeetingDate, SCL.MeetingTimeFrom,
                        SCL.MeetingTimeTo,SCL.Comments,SCL.MeetingStatus,SCL.CreatedBy,SCL.CreatedDate,SCL.Updatedby,SCL.UpdatedDate,
                        SCL.Deletedby,SCL.DeletedDate,concat(CV.Value) DistrictName,concat(CSM.SchemeName) SchemeName,
                        (Exists(select 1 from scheme_callletter_applications where CallLetterId = SCL.Id and IsSent = 0) = 0) as 'IsMessageSentForAll'
                        FROM Scheme_CallLetter SCL 
                        INNER JOIN config_schememaster CSM ON CSM.Id = SCL.SchemeId
	                    INNER JOIN master_configuration_values CV ON CV.Id = SCL.DistrictId AND CV.CategoryId = (SELECT Id FROM master_configuration_category CC WHERE CC.CategoryCode = 'DISTRICT' and IsGeneral = 1 LIMIT 1)
                        WHERE 
                        ((SCL.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND SCL.DistrictId IN(
		                    SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'D'
	                    )))
                        AND
                        ((SCL.SchemeId = p_SchemeId AND p_SchemeId > 0) OR (p_SchemeId = 0 AND SCL.SchemeId IN(
		                    SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'S'
	                    )))
                        AND 
                        ((SCL.Id = p_Id AND p_Id > 0) OR (p_Id = 0 AND 1=1))
                        AND
                        (SCL.MeetingStatus = 'ACTIVE' OR SCL.MeetingStatus = 'CANCELED')
                        AND
                        Ifnull(SCL.Deletedby, 0)=0 AND <p_search_string_placeholder> <p_order_placeholder> LIMIT p_OffSet , p_Next");

            sb.Replace("p_DistrictId", model.DistrictId.ToString());
            sb.Replace("p_UserId", model.UserId.ToString());
            sb.Replace("p_SchemeId", model.SchemeId.ToString());
            sb.Replace("p_Id", model.Id.ToString());
            sb.Replace("p_OffSet", model.start.ToString());
            sb.Replace("p_Next", model.length.ToString());

            var sortcolun = model?.order?[0]?.column ?? 10;
            var sortdirection = model?.order?[0]?.dir ?? "desc";
            if (sortcolun == 0)
            {
                sortcolun = 1;
                sortdirection = "desc";
            }
            var sortingstring = CallLetterCommonModel.appColumns.FirstOrDefault(x => x.OrderId == sortcolun)?.Sortingstring;
            sortingstring = sortingstring?.Replace("<sortorder>", sortdirection);

            if (!string.IsNullOrEmpty(sortingstring))
            {
                sb.Replace("<p_order_placeholder>", sortingstring);
            }
            else
            {
                sb.Replace("<p_order_placeholder>", "");
            }

            if (!string.IsNullOrWhiteSpace(model?.search?.value ?? ""))
            {
                string searchString = model?.search?.value ?? "";

                string searchCondition = " (";
                List<string> columnsToSearch = new List<string>() {
                        "CSM.SchemeName", "CV.Value",
                        "SCL.MeetingStatus",
                        "DATE_FORMAT(SCL.MeetingDate, '%d/%m/%Y')",
                        "DATE_FORMAT(SCL.MeetingTimeFrom, '%H:%i:%s')",
                        "DATE_FORMAT(SCL.MeetingTimeTo, '%H:%i:%s')"
                    };
                foreach (var column in columnsToSearch)
                {
                    if (!string.IsNullOrEmpty(column))
                    {
                        searchCondition += column + " LIKE " + "'%" + searchString + "%' OR ";
                    }
                }
                searchCondition = searchCondition.Remove(searchCondition.Length - 3);
                searchCondition += ") ";

                sb.Replace("<p_search_string_placeholder>", searchCondition);
            }
            else
            {
                sb.Replace("<p_search_string_placeholder>", " (1=1) ");
            }

            StringBuilder csb = new StringBuilder();

            csb.Append(@"SELECT COUNT(1) FROM Scheme_CallLetter SCL 
                        INNER JOIN config_schememaster CSM ON CSM.Id = SCL.SchemeId
	                    INNER JOIN master_configuration_values CV ON CV.Id = SCL.DistrictId AND CV.CategoryId = (SELECT Id FROM master_configuration_category CC WHERE CC.CategoryCode = 'DISTRICT' and IsGeneral = 1 LIMIT 1)
                        WHERE 
                        ((SCL.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND SCL.DistrictId IN(
		                    SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'D'
	                    )))
                        AND
                        ((SCL.SchemeId = p_SchemeId AND p_SchemeId > 0) OR (p_SchemeId = 0 AND SCL.SchemeId IN(
		                    SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'S'
	                    )))
                        AND 
                        ((SCL.Id = p_Id AND p_Id > 0) OR (p_Id = 0 AND 1=1))
                        AND
                        (SCL.MeetingStatus = 'ACTIVE' OR SCL.MeetingStatus = 'CANCELED')
                        AND
                        Ifnull(SCL.Deletedby, 0)=0 AND <p_search_string_placeholder> ");

            csb.Replace("p_DistrictId", model.DistrictId.ToString());
            csb.Replace("p_UserId", model.UserId.ToString());
            csb.Replace("p_SchemeId", model.SchemeId.ToString());
            csb.Replace("p_Id", model.Id.ToString());

            if (!string.IsNullOrWhiteSpace(model?.search?.value ?? ""))
            {
                string searchString = model?.search?.value ?? "";

                string searchCondition = " (";
                List<string> columnsToSearch = new List<string>() {
                        "CSM.SchemeName", "CV.Value",
                        "SCL.MeetingStatus",
                        "DATE_FORMAT(SCL.MeetingDate, '%d/%m/%Y')",
                        "DATE_FORMAT(SCL.MeetingTimeFrom, '%H:%i:%s')",
                        "DATE_FORMAT(SCL.MeetingTimeTo, '%H:%i:%s')"
                    };
                foreach (var column in columnsToSearch)
                {
                    if (!string.IsNullOrEmpty(column))
                    {
                        searchCondition += column + " LIKE " + "'%" + searchString + "%' OR ";
                    }
                }
                searchCondition = searchCondition.Remove(searchCondition.Length - 3);
                searchCondition += ") ";

                csb.Replace("<p_search_string_placeholder>", searchCondition);
            }
            else
            {
                csb.Replace("<p_search_string_placeholder>", " (1=1) ");
            }

            res_model.TotalRecords = GetCallLetterTotalCount(csb.ToString());

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(sb.ToString(), CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        CallLetterModel callLetter = new CallLetterModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            callLetter.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            callLetter.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            callLetter.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MeetingDate"].ToString()))
                        {
                            callLetter.MeetingDate = Convert.ToDateTime(dr["MeetingDate"].ToString());
                            callLetter.MeetingDateString = Convert.ToDateTime(dr["MeetingDate"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                        }
                        if (!string.IsNullOrEmpty(dr["MeetingTimeFrom"].ToString()))
                        {
                            callLetter.MeetingTimeFrom = Convert.ToDateTime(dr["MeetingTimeFrom"].ToString());
                            callLetter.MeetingTimeFromString = Convert.ToDateTime(dr["MeetingTimeFrom"].ToString()).ToString("hh:mm tt");
                        }
                        if (!string.IsNullOrEmpty(dr["MeetingTimeTo"].ToString()))
                        {
                            callLetter.MeetingTimeTo = Convert.ToDateTime(dr["MeetingTimeTo"].ToString());
                            callLetter.MeetingTimeToString = Convert.ToDateTime(dr["MeetingTimeTo"].ToString()).ToString("hh:mm tt");
                        }
                        if (!string.IsNullOrEmpty(dr["Comments"].ToString()))
                        {
                            callLetter.Comments = dr["Comments"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["MeetingStatus"].ToString()))
                        {
                            callLetter.MeetingStatus = dr["MeetingStatus"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            callLetter.CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            callLetter.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                        {
                            callLetter.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsMessageSentForAll"].ToString()))
                        {
                            callLetter.IsMessageSentForAll = Convert.ToBoolean(dr["IsMessageSentForAll"]);
                        }
                        if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                        {
                            callLetter.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Deletedby"].ToString()))
                        {
                            callLetter.Deletedby = Convert.ToInt32(dr["Deletedby"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DeletedDate"].ToString()))
                        {
                            callLetter.DeletedDate = Convert.ToDateTime(dr["DeletedDate"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["DistrictName"].ToString()))
                        {
                            callLetter.DistrictName = dr["DistrictName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            callLetter.SchemeName = dr["SchemeName"]?.ToString() ?? "";
                        }

                        callLetters.Add(callLetter);
                    }
                }
            }

            res_model.Records = callLetters;

            return res_model;
        }
        
        public int GetCallLetterTotalCount(string query)
        {
           MySqlParameter[] param = new MySqlParameter[]{};
           return Convert.ToInt32(_mySqlHelper.ExecuteScalar(query, CommandType.Text, param));
        }

        public CallLetterModel GetCallLetter(int UserId, int Id = 0, int SchemeId = 0, int DistrictId = 0, bool IsForForm = false)
        {
            CallLetterModel callLetter = new CallLetterModel();
            List<CallLetterApplicationModel> callLettersApplications = new List<CallLetterApplicationModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Id },
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_UserId", Value = UserId }
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("CallLetter_Get", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null && Id > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                callLetter.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                callLetter.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                            {
                                callLetter.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MeetingDate"].ToString()))
                            {
                                callLetter.MeetingDate = Convert.ToDateTime(dr["MeetingDate"].ToString());
                                callLetter.MeetingDateString = Convert.ToDateTime(dr["MeetingDate"].ToString()).ToString("dd/MM/yyyy");
                            }
                            if (!string.IsNullOrEmpty(dr["MeetingTimeFrom"].ToString()))
                            {
                                callLetter.MeetingTimeFrom = Convert.ToDateTime(dr["MeetingTimeFrom"].ToString());
                                callLetter.MeetingTimeFromString = Convert.ToDateTime(dr["MeetingTimeFrom"].ToString()).ToString("hh:mm tt");
                            }
                            if (!string.IsNullOrEmpty(dr["MeetingTimeTo"].ToString()))
                            {
                                callLetter.MeetingTimeTo = Convert.ToDateTime(dr["MeetingTimeTo"].ToString());
                                callLetter.MeetingTimeToString = Convert.ToDateTime(dr["MeetingTimeTo"].ToString()).ToString("hh:mm tt");
                            }
                            if (!string.IsNullOrEmpty(dr["Comments"].ToString()))
                            {
                                callLetter.Comments = dr["Comments"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MeetingStatus"].ToString()))
                            {
                                callLetter.MeetingStatus = dr["MeetingStatus"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                            {
                                callLetter.CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                callLetter.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                            {
                                callLetter.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                            {
                                callLetter.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Deletedby"].ToString()))
                            {
                                callLetter.Deletedby = Convert.ToInt32(dr["Deletedby"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DeletedDate"].ToString()))
                            {
                                callLetter.DeletedDate = Convert.ToDateTime(dr["DeletedDate"].ToString());
                            }
                        }
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0 && Id > 0)
                    {
                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            CallLetterApplicationModel application = new CallLetterApplicationModel();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                application.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CallLetterId"].ToString()))
                            {
                                application.CallLetterId = Convert.ToInt32(dr["CallLetterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationId"].ToString()))
                            {
                                application.ApplicationId = Convert.ToInt32(dr["ApplicationId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                application.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                            {
                                application.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Comments"].ToString()))
                            {
                                application.Comments = dr["Comments"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsSent"].ToString()))
                            {
                                application.IsSent = Convert.ToBoolean(Convert.ToInt32(dr["IsSent"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["IsSelected"].ToString()))
                            {
                                application.IsSelected = Convert.ToBoolean(Convert.ToInt32(dr["IsSelected"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["IsPresent"].ToString()))
                            {
                                application.IsPresent = Convert.ToBoolean(Convert.ToInt32(dr["IsPresent"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                            {
                                application.CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                application.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Updatedby"].ToString()))
                            {
                                application.Updatedby = Convert.ToInt32(dr["Updatedby"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["UpdatedDate"].ToString()))
                            {
                                application.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Deletedby"].ToString()))
                            {
                                application.Deletedby = Convert.ToInt32(dr["Deletedby"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DeletedDate"].ToString()))
                            {
                                application.DeletedDate = Convert.ToDateTime(dr["DeletedDate"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                application.FirstName = dr["FirstName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                application.LastName = dr["LastName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                application.ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantName"].ToString()))
                            {
                                application.ApplicantName = dr["ApplicantName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                            {
                                application.EmalId = dr["EmalId"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                            {
                                application.Mobile = dr["Mobile"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                            {
                                application.AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                            {
                                application.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["MeetingDate"].ToString()))
                            {
                                application.MeetingDate = Convert.ToDateTime(dr["MeetingDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MeetingTimeFrom"].ToString()))
                            {
                                application.MeetingTimeFrom = Convert.ToDateTime(dr["MeetingTimeFrom"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MeetingTimeTo"].ToString()))
                            {
                                application.MeetingTimeTo = Convert.ToDateTime(dr["MeetingTimeTo"].ToString());
                            }

                            callLettersApplications.Add(application);
                        }

                        callLetter.Applications = callLettersApplications;

                        callLetter.ApplicationList = new List<SelectListItem>();
                        callLetter.ApplicationList = GetCallLetter_Applications_Form(callLetter.DistrictId, callLetter.SchemeId).Select(x => new SelectListItem()
                        {
                            Text = x.ApplicationNumber,
                            Value = x.ApplicationId.ToString(),
                            Selected = callLettersApplications.Select(i => i.ApplicationId).ToList().Contains(x.ApplicationId)

                        }).ToList();
                    }

                    if (ds.Tables.Count > 2 && ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                    {
                        callLetter.DistrictList = new List<SelectListItem>();
                        callLetter.DistrictList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[2], false);
                    }

                    if (ds.Tables.Count > 3 && ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0)
                    {
                        List<SelectListItem> schemeSelect = new List<SelectListItem>()
                            {
                                new SelectListItem()
                                {
                                    Text = "Select",
                                    Value = ""
                                }
                            };

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            SelectListItem schemeSelectItem = new SelectListItem();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                schemeSelectItem.Value = dr["Id"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                schemeSelectItem.Text = dr["SchemeName"]?.ToString() ?? "";
                            }

                            schemeSelect.Add(schemeSelectItem);
                        }

                        callLetter.SchemeList = schemeSelect;
                    }

                }
            }
            return callLetter;
        }

        public int DeleteCallLetter(int CallLetterId)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string Query = "UPDATE Scheme_CallLetter SET MeetingStatus='DELETED', Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + CallLetterId;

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

        public int SaveCallLetter(CallLetterModel model)
        {
            if (model == null || model.ApplicationIds == null || model.ApplicationIds.Count == 0)
            {
                return 0;
            }

            if (!DateTime.TryParseExact(
                    model.MeetingDateString?.Trim(),
                    new[] { "dd/MM/yyyy", "dd/MM/yyyy hh:mm tt", "dd-MM-yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime MeetingDate))
            {
                return 0;
            }

            string meetingDateOnly = MeetingDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            if (!DateTime.TryParseExact(
                    meetingDateOnly + " " + (model.MeetingTimeFromString ?? "").Trim(),
                    new[] { "dd/MM/yyyy hh:mm tt", "dd/MM/yyyy h:mm tt", "dd/MM/yyyy HH:mm" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime MeetingTimeFrom))
            {
                return 0;
            }

            if (!DateTime.TryParseExact(
                    meetingDateOnly + " " + (model.MeetingTimeToString ?? "").Trim(),
                    new[] { "dd/MM/yyyy hh:mm tt", "dd/MM/yyyy h:mm tt", "dd/MM/yyyy HH:mm" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime MeetingTimeTo))
            {
                return 0;
            }

            model.MeetingStatus = "ACTIVE";

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = model.SchemeId },
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = model.DistrictId },
                new MySqlParameter(){ ParameterName = "p_ApplicationIds", Value = string.Join(",", model.ApplicationIds) },
                new MySqlParameter(){ ParameterName = "p_MeetingDate", Value = MeetingDate },
                new MySqlParameter(){ ParameterName = "p_MeetingTimeFrom", Value = MeetingTimeFrom },
                new MySqlParameter(){ ParameterName = "p_MeetingTimeTo", Value = MeetingTimeTo },
                new MySqlParameter(){ ParameterName = "p_Comments", Value = model.Comments ?? string.Empty },
                new MySqlParameter(){ ParameterName = "p_MeetingStatus", Value = model.MeetingStatus },
                new MySqlParameter(){ ParameterName = "p_SavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "p_SavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("CallLetter_Save", CommandType.StoredProcedure, param);

            if (!int.TryParse(res, out int CallLetterId) || CallLetterId <= 0)
            {
                return 0;
            }

            List<int> exist_Applications = GetCallLetter_Applications(CallLetterId: CallLetterId).Select(a => a.ApplicationId).ToList();

            if (exist_Applications.Count > 0)
            {
                List<int> delete_Applications = exist_Applications.Where(r => !model.ApplicationIds.Contains(r)).ToList();
                if (delete_Applications.Count > 0)
                {
                    DeleteCallLetter_Applications_Bulk(delete_Applications, CallLetterId);
                }
            }

            if (model.Applications?.Count > 0)
            {
                SaveCallLetter_Applications(model.Applications);
            }
            else
            {
                model.Applications = new List<CallLetterApplicationModel>();

                model.ApplicationIds.Where(k => !exist_Applications.Contains(k)).ToList().ForEach(x =>
                {
                    CallLetterApplicationModel application = new CallLetterApplicationModel();

                    application.ApplicationId = x;
                    application.CallLetterId = CallLetterId;

                    model.Applications.Add(application);
                });

                SaveCallLetter_Applications(model.Applications);
            }

            return CallLetterId;
        }

        public int SaveCallLetter_Applications(List<CallLetterApplicationModel> Applications)
        {
            if (Applications?.Count > 0)
            {
                string DateString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string Query = "";

                // Update
                Applications.Where(x => x.Id > 0).ToList().ForEach(a =>
                {
                    string updateItem = "UPDATE scheme_callletter_applications SET IsSent=" + (a.IsSent ? "1" : "0") + ", IsSelected=" + (a.IsSelected ? "1" : "0") + ", IsPresent=" + (a.IsPresent ? "1" : "0") + ", Updatedby=" + _currentUserId + ", UpdatedDate='" + DateString + "' WHERE CallLetterId=" + a.CallLetterId + " AND ApplicationId=" + a.ApplicationId + ";";
                    Query += updateItem;
                });

                // Insert
                Applications.Where(x => x.Id == 0).ToList().ForEach(a =>
                {
                    string insertItem = "INSERT INTO scheme_callletter_applications(CallLetterId,ApplicationId,IsSent,IsSelected,IsPresent,CreatedBy,CreatedDate) VALUES(" + a.CallLetterId + "," + a.ApplicationId + "," + (a.IsSent ? "1" : "0") + "," + (a.IsSelected ? "1" : "0") + "," + (a.IsPresent ? "1" : "0") + "," + _currentUserId + ",'" + DateString + "');";
                    Query += insertItem;
                });

                if (string.IsNullOrEmpty(Query))
                {
                    return 0;
                }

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

            return 0;
        }

        public int DeleteCallLetter_Applications(int CallLetterId)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string Query = "UPDATE scheme_callletter_applications SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE CallLetterId=" + CallLetterId;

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

        public int DeleteCallLetter_Applications_Bulk(List<int> ApplicationIds, int CallLetterId)
        {
            if (ApplicationIds.Count > 0 && CallLetterId > 0)
            {
                string DateString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string Query = "UPDATE scheme_callletter_applications SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE CallLetterId=" + CallLetterId + " AND ApplicationId IN(" + String.Join(",", ApplicationIds) + ")";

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
            return 0;
        }

        public List<CallLetterApplicationModel> GetCallLetter_Applications(int Id = 0, int CallLetterId = 0, int ApplicationId = 0)
        {
            List<CallLetterApplicationModel> list = new List<CallLetterApplicationModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Id },
                new MySqlParameter(){ ParameterName = "p_CallLetterId", Value = CallLetterId },
                new MySqlParameter(){ ParameterName = "p_ApplicationId", Value = ApplicationId },
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("CallLetter_Applications_Get", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        CallLetterApplicationModel item = new CallLetterApplicationModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CallLetterId"].ToString()))
                        {
                            item.CallLetterId = Convert.ToInt32(dr["CallLetterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationId"].ToString()))
                        {
                            item.ApplicationId = Convert.ToInt32(dr["ApplicationId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            item.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Comments"].ToString()))
                        {
                            item.Comments = dr["Comments"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsSent"].ToString()))
                        {
                            item.IsSent = Convert.ToBoolean(Convert.ToInt32(dr["IsSent"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["IsSelected"].ToString()))
                        {
                            item.IsSelected = Convert.ToBoolean(Convert.ToInt32(dr["IsSelected"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["IsPresent"].ToString()))
                        {
                            item.IsPresent = Convert.ToBoolean(Convert.ToInt32(dr["IsPresent"].ToString()));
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
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            item.ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantName"].ToString()))
                        {
                            item.ApplicantName = dr["ApplicantName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                        {
                            item.EmalId = dr["EmalId"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                        {
                            item.Mobile = dr["Mobile"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                        {
                            item.AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["MeetingDate"].ToString()))
                        {
                            item.MeetingDate = Convert.ToDateTime(dr["MeetingDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MeetingTimeFrom"].ToString()))
                        {
                            item.MeetingTimeFrom = Convert.ToDateTime(dr["MeetingTimeFrom"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MeetingTimeTo"].ToString()))
                        {
                            item.MeetingTimeTo = Convert.ToDateTime(dr["MeetingTimeTo"].ToString());
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public List<CallLetterApplicationModel> GetCallLetter_Applications_Form(int DistrictId, int SchemeId)
        {
            List<CallLetterApplicationModel> list = new List<CallLetterApplicationModel>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = SchemeId },
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("CallLetter_Applications_Get_Form", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        CallLetterApplicationModel item = new CallLetterApplicationModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.ApplicationId = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            item.ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantName"].ToString()))
                        {
                            item.ApplicantName = dr["ApplicantName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                        {
                            item.EmalId = dr["EmalId"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                        {
                            item.Mobile = dr["Mobile"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                        {
                            item.AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "";
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public List<string> GetCallLetter_Statuses(int DistrictId, int SchemeId)
        {
            List<string> list = new List<string>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_DistrictId", Value = DistrictId },
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = SchemeId },
            };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("GetCallLetter_Statuses", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            list.Add(dr["StatusCode"]?.ToString() ?? "");
                        }
                    }
                }
            }

            return list;
        }

        public int Cancel_CallLetter(int CallLetterId)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string Query = "UPDATE Scheme_CallLetter SET MeetingStatus='CANCELED', Updatedby=" + _currentUserId + ", UpdatedDate='" + DateString + "' WHERE Id=" + CallLetterId;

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
        public int Update_Application_Status(int CallLetterId)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string Query = "UPDATE scheme_callletter_applications SET MeetingStatus='CANCELED', Updatedby=" + _currentUserId + ", UpdatedDate='" + DateString + "' WHERE CallLetterId=" + CallLetterId;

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
    }
}
