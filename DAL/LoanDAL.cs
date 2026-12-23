using Model;
using MySql.Data.MySqlClient;
using System.Data;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class LoanDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;
        public LoanDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }

        public LoanPaymentModel GetLoanDetailsById(int id)
        {
            LoanPaymentModel model = new LoanPaymentModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pLoanId", Value = id },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Loan_GetLoanById", CommandType.StoredProcedure, param))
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
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicantionNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.ApplicantName = dr["FirstName"].ToString() ?? "" + " " + dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                            {
                                model.Mobile = dr["Mobile"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanNumber"].ToString()))
                            {
                                model.LoanNumber = dr["LoanNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanScheduledType"].ToString()))
                            {
                                model.LoanScheduletype = dr["LoanScheduledType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.LoanAmount = Convert.ToDecimal(dr["LoanAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["InterestPercentage"].ToString()))
                            {
                                model.InterestRate = Convert.ToDecimal(dr["InterestPercentage"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["EMIAmount"].ToString()))
                            {
                                model.EMI = Convert.ToDecimal(dr["EMIAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.LoanAmount = Convert.ToDecimal(dr["LoanAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TotalPaymentPayable"].ToString()))
                            {
                                model.Principle = Convert.ToDecimal(dr["TotalPaymentPayable"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["BalanceAmount"].ToString()))
                            {
                                model.Balance = Convert.ToDecimal(dr["BalanceAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TotalInterestAmount"].ToString()))
                            {
                                model.TotalInterestAmount = Convert.ToDecimal(dr["TotalInterestAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.LoanTenure = Convert.ToInt32(dr["LoanPaymentTenureChosen"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.LoanPaymentstarted = Convert.ToDateTime(dr["EMIStartsFrom"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["EMIClosedDate"].ToString()))
                            {
                                model.LoanPaymentEnd = Convert.ToDateTime(dr["EMIClosedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyPercentage"].ToString()))
                            {
                                model.SubsidyPercentage = Convert.ToDecimal(dr["SubsidyPercentage"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["PenaltyPercentage"].ToString()))
                            {
                                model.PenaltyPercentage = Convert.ToDecimal(dr["PenaltyPercentage"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["PenaltyAmount"].ToString()))
                            {
                                model.PenaltyAmount = Convert.ToDecimal(dr["PenaltyAmount"].ToString());
                            }
                        }
                    }

                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.loanPayments = new List<LoanPaymentScheduleModel>();
                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            LoanPaymentScheduleModel obj = new LoanPaymentScheduleModel();
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                obj.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ToatalPaid"].ToString()))
                            {
                                obj.TotalPayment = Convert.ToDecimal(dr["ToatalPaid"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanEMI"].ToString()))
                            {
                                obj.EMI = Convert.ToDecimal(dr["LoanEMI"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousDue"].ToString()))
                            {
                                obj.PreviousDue = Convert.ToDecimal(dr["PreviousDue"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Penalty"].ToString()))
                            {
                                obj.Penalty = Convert.ToDecimal(dr["Penalty"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["BalanceAmount"].ToString()))
                            {
                                obj.Balance = Convert.ToDecimal(dr["BalanceAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["PaymentStatus"].ToString()))
                            {
                                obj.PaymentStatus = (dr["PaymentStatus"].ToString() ?? "");
                            }
                            if (!string.IsNullOrEmpty(dr["IsPrepayment"].ToString()))
                            {
                                obj.IsPrepayment = Convert.ToBoolean(Convert.ToInt32(dr["IsPrepayment"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["PaymentMadeDate"].ToString()))
                            {
                                obj.PaymentMadeDate = Convert.ToDateTime(dr["PaymentMadeDate"].ToString());
                                obj.year = obj.PaymentMadeDate.ToString("MMM-yyyy");
                            }
                            model.loanPayments.Add(obj);
                        }
                    }
                }
                return model;
            }

        }
        public int SaveBulkPayment(MakingPaymentModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pToatalPaid", Value = Convert.ToString(model.Amount) },
                new MySqlParameter(){ ParameterName = "pPenalty", Value = Convert.ToString(model.Penalty) },
                new MySqlParameter(){ ParameterName = "pLoanEMI", Value = Convert.ToString(model.LoanEMI) },
                new MySqlParameter(){ ParameterName = "pPreviousDue", Value = Convert.ToString(model.PreviousDue) },
                new MySqlParameter(){ ParameterName = "pPreviousEmiDues", Value = Convert.ToString(model.PreviousEmiDues) },

                new MySqlParameter(){ ParameterName = "pDocument_Saved_FileName", Value = Convert.ToString(model.DDSavedFileName) },
                new MySqlParameter(){ ParameterName = "pDocument_Original_FileName", Value = Convert.ToString(model.DDOriginalFileName) },
                new MySqlParameter(){ ParameterName = "pDocument_FileExtention", Value = Convert.ToString(model.DDFileType) },
                new MySqlParameter(){ ParameterName = "pType", Value = Convert.ToString(model.Type) },
                new MySqlParameter(){ ParameterName = "pDDNumber", Value = Convert.ToString(model.DDNumber) },

                new MySqlParameter(){ ParameterName = "pPaymentType", Value = Convert.ToString(model.PaymentType) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now },
                new MySqlParameter(){ ParameterName = "pPaymentMadeDate", Value = model.EMIDueDate }
              };
            string res = _mySqlHelper.ExecuteScalar("Loan_SaveBulkPayment", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);

        }
        public int UpdatePaymentStatus(int historyId, string status)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pHistoryId", Value = Convert.ToString(historyId) },
                new MySqlParameter(){ ParameterName = "pPaymentStatus", Value = Convert.ToString(status) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
              };
            string res = _mySqlHelper.ExecuteScalar("Loan_UpdatePaymentStatus", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);

        }
        public int SaveEMIPayment(MakingPaymentModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pToatalPaid", Value = Convert.ToString(model.ToatalPaid) },
                new MySqlParameter(){ ParameterName = "pBalanceAmount", Value = Convert.ToString(model.BalanceAmount) },
                new MySqlParameter(){ ParameterName = "pLoanEMI", Value = Convert.ToString(model.LoanEMI) },
                new MySqlParameter(){ ParameterName = "pPreviousDue", Value = Convert.ToString(model.PreviousDue) },
                new MySqlParameter(){ ParameterName = "pPreviousEmiDues", Value = Convert.ToString(model.PreviousEmiDues) },
                new MySqlParameter(){ ParameterName = "pPenalty", Value = Convert.ToString(model.Penalty) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value =  DateTime.Now },
                new MySqlParameter(){ ParameterName = "pPaymentMadeDate", Value = model.EMIDueDate }
              };
            string res = _mySqlHelper.ExecuteScalar("Loan_SaveEMIPayment", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);

        }
        public int SavePaymentApplication(LoanapplicationpaymentmasterModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = Convert.ToString(model.SchemeId) },
                new MySqlParameter(){ ParameterName = "pCommunityId", Value = Convert.ToString(model.CommunityId) },
                new MySqlParameter(){ ParameterName = "pRunningNumber", Value = Convert.ToString(model.RunningNumber) },
                new MySqlParameter(){ ParameterName = "pPrefix", Value = Convert.ToString(model.Prefix) },
                new MySqlParameter(){ ParameterName = "pSuffix", Value = model.Suffix },
                new MySqlParameter(){ ParameterName = "pLoanNumber", Value = model.LoanNumber },
                new MySqlParameter(){ ParameterName = "pLoanSanctionedAmount", Value = model.LoanSanctionedAmount },
                new MySqlParameter(){ ParameterName = "pSubsidyAmount", Value = model.SubsidyAmount },
                new MySqlParameter(){ ParameterName = "pLoanAmount", Value = model.LoanAmount },
                new MySqlParameter(){ ParameterName = "pInterestPercentage", Value = model.InterestPercentage },
                new MySqlParameter(){ ParameterName = "pLoanTenureMax", Value = model.LoanTenureMax },
                new MySqlParameter(){ ParameterName = "pLoanPaymentTenureChosen", Value = model.LoanPaymentTenureChosen },
                new MySqlParameter(){ ParameterName = "pEMIStartsFrom", Value = model.EMIStartsFrom },
                new MySqlParameter(){ ParameterName = "pLoanScheduledType", Value = model.LoanScheduledType },
                new MySqlParameter(){ ParameterName = "pEMIAmount", Value = model.EMIAmount },
                new MySqlParameter(){ ParameterName = "pTotalPaymentPayable", Value = model.TotalPaymentPayable },
                new MySqlParameter(){ ParameterName = "pToatalPaid", Value = model.ToatalPaid },
                new MySqlParameter(){ ParameterName = "pBalanceAmount", Value = model.BalanceAmount },
                new MySqlParameter(){ ParameterName = "pTotalInterestAmount", Value = model.TotalInterestAmount },
                new MySqlParameter(){ ParameterName = "pSubsidyPercentage", Value = model.SubsidyPercentage },
                new MySqlParameter(){ ParameterName = "pPenaltyPercentage", Value = model.PenaltyPercentage },
                new MySqlParameter(){ ParameterName = "pPenaltyAmount", Value = model.PenaltyAmount },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value =  DateTime.Now },
              };
            string res = _mySqlHelper.ExecuteScalar("Loan_SaveApplication", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);

        }
        public List<LoanCalculationConfigurationModel> getSubsidyDetails(int schemeid)
        {
            List<LoanCalculationConfigurationModel> list = new List<LoanCalculationConfigurationModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = schemeid },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Loan_GetLoanCongirationBySchemeId", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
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

                            if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                            {
                                model.RangeList = new List<LoanCalculationConfigInRangeModel>();
                                foreach (DataRow dr1 in ds.Tables[1].Rows)
                                {
                                    LoanCalculationConfigInRangeModel obj = new LoanCalculationConfigInRangeModel();

                                    if (!string.IsNullOrEmpty(dr1["LoanCalculationConfigurationId"].ToString()))
                                    {
                                        obj.LoanCalculationConfigurationId = Convert.ToInt32(dr1["LoanCalculationConfigurationId"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["LoanAmountRangeFrom"].ToString()))
                                    {
                                        obj.LoanAmountRangeFrom = Convert.ToDecimal(dr1["LoanAmountRangeFrom"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["LoanAmountRangeTo"].ToString()))
                                    {
                                        obj.LoanAmountRangeTo = Convert.ToDecimal(dr1["LoanAmountRangeTo"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["SubsidyPercentage"].ToString()))
                                    {
                                        obj.SubsidyPercentage = Convert.ToDecimal(dr1["SubsidyPercentage"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["SubsidyAmount"].ToString()))
                                    {
                                        obj.SubsidyAmount = Convert.ToDecimal(dr1["SubsidyAmount"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["SubsidyFinalAmount"].ToString()))
                                    {
                                        obj.SubsidyFinalAmount = Convert.ToDecimal(dr1["SubsidyFinalAmount"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["LoanInterestSCA"].ToString()))
                                    {
                                        obj.LoanInterestSCA = Convert.ToDecimal(dr1["LoanInterestSCA"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["LoanInterestBeneficiary"].ToString()))
                                    {
                                        obj.LoanInterestBeneficiary = Convert.ToDecimal(dr1["LoanInterestBeneficiary"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["PenaltyPercentage"].ToString()))
                                    {
                                        obj.PenaltyPercentage = Convert.ToDecimal(dr1["PenaltyPercentage"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["PenaltyAmount"].ToString()))
                                    {
                                        obj.PenaltyAmount = Convert.ToDecimal(dr1["PenaltyAmount"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["LoanMaxDuration"].ToString()))
                                    {
                                        obj.LoanMaxDuration = Convert.ToInt32(dr1["LoanMaxDuration"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dr1["PaymentInterval"].ToString()))
                                    {
                                        obj.PaymentInterval = dr1["PaymentInterval"].ToString() ?? "";
                                    }
                                    model.RangeList.Add(obj);
                                }
                            }
                            list.Add(model);
                        }
                    }

                }
                return list;
            }

        }
        public LoanapplicationpaymentmasterModel GetLoanApplicationById(int pLoanId, int masterId)
        {
            LoanapplicationpaymentmasterModel model = new LoanapplicationpaymentmasterModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pLoanId", Value = pLoanId },
                new MySqlParameter(){ ParameterName = "pmasterId", Value = masterId },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Loan_GetLoanApplicationById", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            model.MasterId = masterId;
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["HistoryCount"].ToString()))
                            {
                                model.HistoryCount = Convert.ToInt32(dr["HistoryCount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.ApplicantName = dr["FirstName"].ToString() ?? "" + " " + dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RunningNumber"].ToString()))
                            {
                                model.RunningNumber = Convert.ToInt32(dr["RunningNumber"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Prefix"].ToString()))
                            {
                                model.Prefix = dr["Prefix"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Suffix"].ToString()))
                            {
                                model.Suffix = dr["Suffix"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanSanctionedAmount"].ToString()))
                            {
                                model.LoanSanctionedAmount = Convert.ToDecimal(dr["LoanSanctionedAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                            {
                                model.SubsidyAmount = Convert.ToDecimal(dr["SubsidyAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.LoanAmount = Convert.ToDecimal(dr["LoanAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["InterestPercentage"].ToString()))
                            {
                                model.InterestPercentage = Convert.ToDecimal(dr["InterestPercentage"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanTenureMax"].ToString()))
                            {
                                model.LoanTenureMax = Convert.ToInt32(dr["LoanTenureMax"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.LoanPaymentTenureChosen = Convert.ToInt32(dr["LoanPaymentTenureChosen"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.EMIStartsFrom = Convert.ToDateTime(dr["EMIStartsFrom"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanScheduledType"].ToString()))
                            {
                                model.LoanScheduledType = dr["LoanScheduledType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EMIAmount"].ToString()))
                            {
                                model.EMIAmount = Convert.ToDecimal(dr["EMIAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TotalPaymentPayable"].ToString()))
                            {
                                model.TotalPaymentPayable = Convert.ToDecimal(dr["TotalPaymentPayable"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ToatalPaid"].ToString()))
                            {
                                model.ToatalPaid = Convert.ToDecimal(dr["ToatalPaid"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["BalanceAmount"].ToString()))
                            {
                                model.BalanceAmount = Convert.ToDecimal(dr["BalanceAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["EMIClosedDate"].ToString()))
                            {
                                model.EMIClosedDate = Convert.ToDateTime(dr["EMIClosedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TotalInterestAmount"].ToString()))
                            {
                                model.TotalInterestAmount = Convert.ToDecimal(dr["TotalInterestAmount"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["ApplicationRunningNumber"].ToString()))
                            {
                                model.ApplicationRunningNumber = dr["ApplicationRunningNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                            {
                                model.Mobile = dr["Mobile"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                            {
                                model.EmalId = dr["EmalId"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Caste"].ToString()))
                            {
                                model.CommunityId = Convert.ToInt32(dr["Caste"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["actualFees"].ToString()))
                            {
                                model.ActualFees = Convert.ToDecimal(dr["actualFees"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanFees"].ToString()))
                            {
                                model.LoanApproved = Convert.ToDecimal(dr["LoanFees"].ToString());
                            }
                        }
                    }

                }
                return model;
            }

        }
        public LoanRequestedDetailsModel getLoanRequiredDetails(int MasterId)
        {
            LoanRequestedDetailsModel model = new LoanRequestedDetailsModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = MasterId },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Loan_GetLoanRequestedAmount", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["actualFees"].ToString()))
                            {
                                model.ActualFees = Convert.ToDecimal(dr["actualFees"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["LoanFees"].ToString()))
                            {
                                model.LoanApproved = Convert.ToDecimal(dr["LoanFees"].ToString());
                            }
                        }
                    }
                }
            }
            return model;
        }
    }
}
