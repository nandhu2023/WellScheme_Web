using Model;
using MySql.Data.MySqlClient;
using System.Data;
using System.Globalization;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class EDPDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;
        private readonly string _connectionString;

        public EDPDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
            _connectionString = connectionstring;

        }

        public EDPViewModel GetEDPDetailsById(int id)
        {
            EDPViewModel model = new EDPViewModel();
            if (model.Scheme_GeneralDetails == null)
            {
                model.Scheme_GeneralDetails = new Scheme_DetailsViewModel();
            }
            if (model.MasterDetails == null)
            {
                model.MasterDetails = new Scheme_MasterDetails();
            }
            if (model.Scheme_TradeDetails == null)
            {
                model.Scheme_TradeDetails = new Scheme_TradeViewDetails();
            }
            if (model.Scheme_EDP_CostDetails == null)
            {
                model.Scheme_EDP_CostDetails = new Scheme_EDP_CostViewDetails();
            }
            if (model.Scheme_DocumentDetailList == null)
            {
                model.Scheme_DocumentDetailList = new Scheme_DocumentViewDetails();
            }
            if (model.LPModel == null)
            {
                model.LPModel = new LPViewModel();
            }
            if (model.FTPSModel == null)
            {
                model.FTPSModel = new FTPSViewModel();
            }
            if (model.SHGModel == null)
            {
                model.SHGModel = new SHGViewModel();
            }
            if (model.EDUModel == null)
            {
                model.EDUModel = new EDUViewModel();
            }
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = id },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_Get_EDP_SchemeViewDetails", CommandType.StoredProcedure, param))
            {
                if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.MasterDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.MasterDetails.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.MasterDetails.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.MasterDetails.SchemeName = dr["SchemeName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TemporaryPrefix"].ToString()))
                        {
                            model.MasterDetails.TemporaryPrefix = dr["TemporaryPrefix"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TemporaryNumber"].ToString()))
                        {
                            model.MasterDetails.TemporaryNumber = dr["TemporaryNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TemporaryRunningNumber"].ToString()))
                        {
                            model.MasterDetails.TemporaryRunningNumber = Convert.ToInt32(dr["TemporaryRunningNumber"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Prefix"].ToString()))
                        {
                            model.MasterDetails.Prefix = dr["Prefix"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Suffix"].ToString()))
                        {
                            model.MasterDetails.Suffix = dr["Suffix"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationRunningNumber"].ToString()))
                        {
                            model.MasterDetails.ApplicationRunningNumber = Convert.ToInt32(dr["ApplicationRunningNumber"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            model.MasterDetails.ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.MasterDetails.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantImage"].ToString()))
                        {
                            model.MasterDetails.ApplicantImage = dr["ApplicantImage"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantImageFileType"].ToString()))
                        {
                            model.MasterDetails.ApplicantImageFileType = dr["ApplicantImageFileType"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            model.MasterDetails.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                    }
                }
                if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.Scheme_GeneralDetails.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.Scheme_GeneralDetails.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                        {
                            model.Scheme_GeneralDetails.FathersName = dr["FathersName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Caste"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Caste = (dr["Caste"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubCaste"].ToString()))
                        {
                            model.Scheme_GeneralDetails.SubCaste = (dr["SubCaste"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Mobile = dr["Mobile"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                        {
                            model.Scheme_GeneralDetails.AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.EmalId = dr["EmalId"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EducationalQualification"].ToString()))
                        {
                            model.Scheme_GeneralDetails.EducationalQualification = (dr["EducationalQualification"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["EducationIds"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Educations = (dr["EducationIds"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DepartmentName"].ToString()))
                        {
                            model.Scheme_GeneralDetails.DepartmentName = dr["DepartmentName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DifferentialAbilityIds"].ToString()))
                        {
                            model.Scheme_GeneralDetails.DifferentialAbilities = (dr["DifferentialAbilityIds"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsMemberInSGH"].ToString()))
                        {
                            model.Scheme_GeneralDetails.IsMemberInSGH = dr["IsMemberInSGH"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.District = (dr["DistrictId"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TalukId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Taluk = (dr["TalukId"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Village"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Village = dr["Village"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Street1 = dr["Street1"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Street2 = dr["Street2"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Pincode"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Pincode = (dr["Pincode"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["SameAsPermenentAddress"].ToString()))
                        {
                            model.Scheme_GeneralDetails.SameAsPermenentAddress = Convert.ToBoolean(Convert.ToInt32(dr["SameAsPermenentAddress"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["Present_DistrictId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Present_District = (dr["Present_DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Present_TalukId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Present_Taluk = (dr["Present_TalukId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Present_Village"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Present_Village = dr["Present_Village"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Present_Street1"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Present_Street1 = dr["Present_Street1"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Present_Street2"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Present_Street2 = dr["Present_Street2"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Present_Pincode"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Present_Pincode = (dr["Present_Pincode"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["LocationId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Location = dr["LocationId"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LocalBody"].ToString()))
                        {
                            model.Scheme_GeneralDetails.LocalBody = dr["LocalBody"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BlockId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Block = (dr["BlockId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["VillagePanchayatId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.VillagePanchayat = (dr["VillagePanchayatId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MunicipalityId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Municipality = (dr["MunicipalityId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CorporationId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Corporation = (dr["CorporationId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["TownPanchayatId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.TownPanchayat = (dr["TownPanchayatId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["WardId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Ward = (dr["WardId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["AssemblyConstitutionId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.AssemblyConstitution = (dr["AssemblyConstitutionId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ParliamentaryConstitutionId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.ParliamentaryConstitution = (dr["ParliamentaryConstitutionId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["AadharNumber"].ToString()))
                        {
                            model.Scheme_GeneralDetails.AadharNumber = dr["AadharNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FamilyCardNumber"].ToString()))
                        {
                            model.Scheme_GeneralDetails.FamilyCardNumber = dr["FamilyCardNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PANNumber"].ToString()))
                        {
                            model.Scheme_GeneralDetails.PANNumber = dr["PANNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["VoterId"].ToString()))
                        {
                            model.Scheme_GeneralDetails.VoterId = dr["VoterId"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EBNo"].ToString()))
                        {
                            model.Scheme_GeneralDetails.EBNo = dr["EBNo"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Occupation"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Occupation = dr["Occupation"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AnnualIncome"].ToString()))
                        {
                            model.Scheme_GeneralDetails.AnnualIncome = Convert.ToDecimal(dr["AnnualIncome"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["DateofBirth"].ToString()))
                        {
                            model.Scheme_GeneralDetails.DateofBirth = Convert.ToDateTime(dr["DateofBirth"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Age"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Age = Convert.ToInt32(dr["Age"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MakkaludanMudhalvar"].ToString()))
                        {
                            model.Scheme_GeneralDetails.MakkaludanMudhalvar = dr["MakkaludanMudhalvar"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Gender"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Gender = dr["Gender"].ToString() ?? "";
                        }
                        if (dr.Table.Columns.Contains("Tncwwb") && !string.IsNullOrEmpty(dr["Tncwwb"].ToString()))
                        {
                            model.Scheme_GeneralDetails.Tncwwb = dr["Tncwwb"].ToString() ?? "";
                        }
                    }
                }
                if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                {
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Scheme_TradeDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.Scheme_TradeDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["TradeId"].ToString()))
                        {
                            model.Scheme_TradeDetails.Trade = (dr["TradeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DomainString"].ToString()))
                        {
                            model.Scheme_TradeDetails.Domain = dr["DomainString"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SubDomainString"].ToString()))
                        {
                            model.Scheme_TradeDetails.SubDomain = dr["SubDomainString"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SubDomainOthers"].ToString()))
                        {
                            model.Scheme_TradeDetails.SubDomainOthers = dr["SubDomainOthers"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ActivityId"].ToString()))
                        {
                            model.Scheme_TradeDetails.Activity = (dr["ActivityId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ActivityOthers"].ToString()))
                        {
                            model.Scheme_TradeDetails.ActivityOthers = dr["ActivityOthers"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                        {
                            model.Scheme_TradeDetails.ProjectCost = Convert.ToDecimal(dr["ProjectCost"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CostOfLandBuildingRawMaterial"].ToString()))
                        {
                            model.Scheme_TradeDetails.CostOfLandBuildingRawMaterial = Convert.ToDecimal(dr["CostOfLandBuildingRawMaterial"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CostOfMachinery"].ToString()))
                        {
                            model.Scheme_TradeDetails.CostOfMachinery = Convert.ToDecimal(dr["CostOfMachinery"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CostofFixedAssets"].ToString()))
                        {
                            model.Scheme_TradeDetails.CostofFixedAssets = Convert.ToDecimal(dr["CostofFixedAssets"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MiscellaneousCost"].ToString()))
                        {
                            model.Scheme_TradeDetails.MiscellaneousCost = Convert.ToDecimal(dr["MiscellaneousCost"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["WorkingCapital"].ToString()))
                        {
                            model.Scheme_TradeDetails.WorkingCapital = Convert.ToDecimal(dr["WorkingCapital"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Total"].ToString()))
                        {
                            model.Scheme_TradeDetails.Total = Convert.ToDecimal(dr["Total"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["TradeLocation_DistrictId"].ToString()))
                        {
                            model.Scheme_TradeDetails.TradeLocation_District = (dr["TradeLocation_DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["TradeLocation_TalukId"].ToString()))
                        {
                            model.Scheme_TradeDetails.TradeLocation_Taluk = (dr["TradeLocation_TalukId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["TradeLocation_Village"].ToString()))
                        {
                            model.Scheme_TradeDetails.TradeLocation_Village = dr["TradeLocation_Village"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TradeLocation_Street1"].ToString()))
                        {
                            model.Scheme_TradeDetails.TradeLocation_Street1 = dr["TradeLocation_Street1"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TradeLocation_Street2"].ToString()))
                        {
                            model.Scheme_TradeDetails.TradeLocation_Street2 = dr["TradeLocation_Street2"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TradeLocation_Pincode"].ToString()))
                        {
                            model.Scheme_TradeDetails.TradeLocation_Pincode = (dr["TradeLocation_Pincode"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                        {
                            model.Scheme_TradeDetails.SkillRequirement = dr["SkillRequirement"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["IsTrainedUnderNSKFDC"].ToString()))
                        {
                            model.Scheme_TradeDetails.IsTrainedUnderNSKFDC = dr["IsTrainedUnderNSKFDC"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BeneficiaryCategory"].ToString()))
                        {
                            model.Scheme_TradeDetails.BeneficiaryCategory = dr["BeneficiaryCategory"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["MSIdNo"].ToString()))
                        {
                            model.Scheme_TradeDetails.MSIdNo = dr["MSIdNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RelationWithSafaiKaramachari"].ToString()))
                        {
                            model.Scheme_TradeDetails.RelationWithSafaiKaramachari = dr["RelationWithSafaiKaramachari"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanDetails"].ToString()))
                        {
                            model.Scheme_TradeDetails.PreviousNSKFDCLoanDetails = dr["PreviousNSKFDCLoanDetails"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAvailedFor"].ToString()))
                        {
                            model.Scheme_TradeDetails.PreviousNSKFDCLoanAvailedFor = dr["PreviousNSKFDCLoanAvailedFor"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanTradeAndYear"].ToString()))
                        {
                            model.Scheme_TradeDetails.PreviousNSKFDCLoanTradeAndYear = dr["PreviousNSKFDCLoanTradeAndYear"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAmount"].ToString()))
                        {
                            model.Scheme_TradeDetails.PreviousNSKFDCLoanAmount = dr["PreviousNSKFDCLoanAmount"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTheOrganizationApplicantWorking"].ToString()))
                        {
                            model.Scheme_TradeDetails.NameOfTheOrganizationApplicantWorking = dr["NameOfTheOrganizationApplicantWorking"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WorkingOrganizationAddress"].ToString()))
                        {
                            model.Scheme_TradeDetails.WorkingOrganizationAddress = dr["WorkingOrganizationAddress"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsPriorExperienceInRelevantField"].ToString()))
                        {
                            model.Scheme_TradeDetails.IsPriorExperienceInRelevantField = dr["IsPriorExperienceInRelevantField"].ToString() ?? "";
                        }
                    }
                }
                if (ds.Tables.Count > 3 && ds.Tables[3] != null)
                {
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_PromotorsCost"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Finance_PromotorsCost = Convert.ToDecimal(dr["Finance_PromotorsCost"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Finance_Loan = Convert.ToDecimal(dr["Finance_Loan"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Total"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Finance_Total = Convert.ToDecimal(dr["Finance_Total"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["BankId"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Bank = (dr["BankId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["BranchId"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Branch = (dr["BranchId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IFSC"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.IFSC = dr["IFSC"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BranchAddress"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.BranchAddress = dr["BranchAddress"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ProjectOrQuotationAmount"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.ProjectOrQuotationAmount = Convert.ToDecimal(dr["ProjectOrQuotationAmount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Date = Convert.ToDateTime(dr["Date"].ToString()).ToString("dd/MM/yyyy");
                        }
                        if (!string.IsNullOrEmpty(dr["Authority"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Authority = dr["Authority"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CompanyName"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.CompanyName = dr["CompanyName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CompanyGST"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.CompanyGST = dr["CompanyGST"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Amount"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.Amount = Convert.ToDecimal(dr["Amount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.SubsidyCost = Convert.ToDecimal(dr["SubsidyAmount"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MarginMoneyLoan"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.MarginMoneyLoan = Convert.ToDecimal(dr["MarginMoneyLoan"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["NSDFC"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.NSDFC = Convert.ToDecimal(dr["NSDFC"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["NSTFDC"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.NSTFDC = Convert.ToDecimal(dr["NSTFDC"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["NSKFDC"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.NSKFDC = Convert.ToDecimal(dr["NSKFDC"].ToString());
                        }

                        if (!string.IsNullOrEmpty(dr["TINNo"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.TINNo = dr["TINNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SalesRevenue"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.SalesRevenue = Convert.ToDecimal(dr["SalesRevenue"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ExpenditureForNormalYearOfOpre"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.ExpenditureForNormalYearOfOpre = Convert.ToDecimal(dr["ExpenditureForNormalYearOfOpre"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.SkillRequirement = dr["SkillRequirement"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RawMaterialRequirment"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.RawMaterialRequirment = dr["RawMaterialRequirment"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PowerRequirment"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.PowerRequirment = dr["PowerRequirment"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["QuotationFile_Saved_FileName"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.QuotationFile_Saved_FileName = dr["QuotationFile_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["QuotationFile_Original_FileName"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.QuotationFile_Original_FileName = dr["QuotationFile_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["QuotationFile_FileExtention"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.QuotationFile_FileExtention = dr["QuotationFile_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccountNumber"].ToString()))
                        {
                            model.Scheme_EDP_CostDetails.AccountNumber = dr["AccountNumber"].ToString() ?? "";
                        }
                    }
                }
                if (ds.Tables.Count > 4 && ds.Tables[4] != null)
                {
                    if (model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList == null)
                    {
                        model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList = new List<Scheme_DocumentViewDetails>();
                    }
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        Scheme_DocumentViewDetails documentDetails = new Scheme_DocumentViewDetails();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            documentDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            documentDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentCategoryId"].ToString()))
                        {
                            documentDetails.DocumentCategory = (dr["DocumentCategoryId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentGroup"].ToString()))
                        {
                            documentDetails.DocumentType = dr["DocumentGroup"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentCategoryName"].ToString()))
                        {
                            documentDetails.DocumentCategoryName = dr["DocumentCategoryName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentId"].ToString()))
                        {
                            documentDetails.DocumentId = (dr["DocumentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                        {
                            documentDetails.IsRequired = Convert.ToBoolean(Convert.ToInt32(dr["IsRequired"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["DocOrCertNumber"].ToString()))
                        {
                            documentDetails.DocOrCertNumber = dr["DocOrCertNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IssueAuthority"].ToString()))
                        {
                            documentDetails.IssueAuthority = dr["IssueAuthority"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IssueDate"].ToString()))
                        {
                            documentDetails.IssueDate = Convert.ToDateTime(dr["IssueDate"].ToString()).ToString("dd/MM/yyyy");
                        }
                        if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                        {
                            documentDetails.OriginalFileName = dr["OriginalFileName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                        {
                            documentDetails.SavedFileName = dr["SavedFileName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FileType"].ToString()))
                        {
                            documentDetails.FileType = dr["FileType"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentName"].ToString()))
                        {
                            documentDetails.DocumentName = dr["DocumentName"]?.ToString() ?? "";
                        }
                        model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList.Add(documentDetails);
                    }
                }
                if (ds.Tables.Count > 5 && ds.Tables[5] != null)
                {
                    if (model.Scheme_DocumentDetailList.DocumentMapping == null)
                    {
                        model.Scheme_DocumentDetailList.DocumentMapping = new List<DocumentMapping>();
                    }
                    foreach (DataRow dr in ds.Tables[5].Rows)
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
                        model.Scheme_DocumentDetailList.DocumentMapping.Add(det);
                    }
                }
                if (ds.Tables.Count > 6 && ds.Tables[6] != null)
                {
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.LPModel.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.LPModel.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DetailsOfLandOwner"].ToString()))
                        {
                            model.LPModel.DetailsOfLandOwner = dr["DetailsOfLandOwner"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ClassificationOfLand"].ToString()))
                        {
                            model.LPModel.ClassificationOfLand = (dr["ClassificationOfLand"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["District"].ToString()))
                            model.LPModel.District = dr["District"].ToString();

                        // 🧩 Check if Taluk column has value and log it
                        if (dr.Table.Columns.Contains("Taluk"))
                        {
                            if (!string.IsNullOrEmpty(dr["Taluk"]?.ToString()))
                            {
                                model.LPModel.Taluk = dr["Taluk"].ToString();
                                Console.WriteLine("✅ Taluk value from DB: " + dr["Taluk"]);  // debug check
                            }
                            else
                            {
                                Console.WriteLine("⚠️ Taluk is empty for MasterId: " + dr["MasterId"]);
                            }
                        }
                        else
                        {
                            Console.WriteLine("❌ Taluk column not found in ds.Tables[6]");
                        }

                        if (!string.IsNullOrEmpty(dr["Village"].ToString()))
                        {
                            model.LPModel.Village = dr["Village"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SurveyNumber"].ToString()))
                        {
                            model.LPModel.SurveyNumber = dr["SurveyNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Extend"].ToString()))
                        {
                            model.LPModel.Extend = dr["Extend"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DetailsOfDevelopmentActivities"].ToString()))
                        {
                            model.LPModel.DetailsOfDevelopmentActivities = dr["DetailsOfDevelopmentActivities"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OwnerName"].ToString()))
                        {
                            model.LPModel.OwnerName = dr["OwnerName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                        {
                            model.LPModel.Street1 = dr["Street1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                        {
                            model.LPModel.Street2 = dr["Street2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["VillageOrCity"].ToString()))
                        {
                            model.LPModel.VillageOrCity = dr["VillageOrCity"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OwnerVillage"].ToString()))
                        {
                            model.LPModel.OwnerVillage = dr["OwnerVillage"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OwnerSurveyNumber"].ToString()))
                        {
                            model.LPModel.OwnerSurveyNumber = dr["OwnerSurveyNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OwnerDistrict"].ToString()))
                        {
                            model.LPModel.OwnerDistrict = (dr["OwnerDistrict"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OwnerTaluk"].ToString()))
                        {
                            model.LPModel.OwnerTaluk = (dr["OwnerTaluk"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Pincode"].ToString()))
                        {
                            model.LPModel.Pincode = (dr["Pincode"].ToString()) ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                        {
                            model.LPModel.ProjectCost = Convert.ToInt32(dr["ProjectCost"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["GuidelineValue"]?.ToString()))
                        {
                            model.LPModel.GuidelineValue = Convert.ToDecimal(dr["GuidelineValue"]);
                        }
                        if (!string.IsNullOrEmpty(dr["MarketValue"]?.ToString()))
                        {
                            model.LPModel.MarketValue = Convert.ToDecimal(dr["MarketValue"]);
                        }
                        if (!string.IsNullOrEmpty(dr["FairValue"]?.ToString()))
                        {
                            model.LPModel.FairValue = Convert.ToDecimal(dr["FairValue"]);
                        }
                        if (!string.IsNullOrEmpty(dr["ForcedValue"]?.ToString()))
                        {
                            model.LPModel.ForcedValue = Convert.ToDecimal(dr["ForcedValue"]);
                        }
                    }
                }
                if (ds.Tables.Count > 7 && ds.Tables[7] != null)
                {
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.FTPSModel.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.FTPSModel.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SurveyNumber"].ToString()))
                        {
                            model.FTPSModel.SurveyNumber = dr["SurveyNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LandPattaNo"].ToString()))
                        {
                            model.FTPSModel.LandPattaNo = dr["LandPattaNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WellOrBoreWell"].ToString()))
                        {
                            model.FTPSModel.WellOrBoreWell = dr["WellOrBoreWell"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EBRegistrationNumber"].ToString()))
                        {
                            model.FTPSModel.EBRegistrationNumber = dr["EBRegistrationNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AreaEBOfficeApplicantRegistered"].ToString()))
                        {
                            model.FTPSModel.AreaEBOfficeApplicantRegistered = dr["AreaEBOfficeApplicantRegistered"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WaitingListNumber"].ToString()))
                        {
                            model.FTPSModel.WaitingListNumber = dr["WaitingListNumber"].ToString() ?? ""; ;
                        }
                        if (!string.IsNullOrEmpty(dr["ConcernEBOffice"].ToString()))
                        {
                            model.FTPSModel.ConcernEBOffice = dr["ConcernEBOffice"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EBLoadApplied"].ToString()))
                        {
                            model.FTPSModel.EBLoadApplied = dr["EBLoadApplied"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTheVillageEBConnection"].ToString()))
                        {
                            model.FTPSModel.NameOfTheVillageEBConnection = dr["NameOfTheVillageEBConnection"].ToString() ?? "";
                        }
                    }
                }
                if (ds.Tables.Count > 8 && ds.Tables[8] != null)
                {
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.SHGModel.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.SHGModel.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["NameOftheSGH"].ToString()))
                        {
                            model.SHGModel.NameOftheSGH = dr["NameOftheSGH"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NoOfMembers"].ToString()))
                        {
                            model.SHGModel.NoOfMembers = Convert.ToInt32(dr["NoOfMembers"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["NameOftheSGH"].ToString()))
                        {
                            model.SHGModel.NameOftheSGH = dr["NameOftheSGH"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CertificationGrade"].ToString()))
                        {
                            model.SHGModel.CertificationGrade = dr["CertificationGrade"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DatetofIssue"].ToString()))
                        {
                            model.SHGModel.DatetofIssue = dr["DatetofIssue"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BankAccountNumber"].ToString()))
                        {
                            model.SHGModel.BankAccountNumber = dr["BankAccountNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DateOFOpeningOfBankAccount"].ToString()))
                        {
                            model.SHGModel.DateOFOpeningOfBankAccount = dr["DateOFOpeningOfBankAccount"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsGroupReccomended"].ToString()))
                        {
                            model.SHGModel.IsGroupReccomended = dr["IsGroupReccomended"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AcitivityforWhichFinancial"].ToString()))
                        {
                            model.SHGModel.AcitivityforWhichFinancial = dr["AcitivityforWhichFinancial"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                        {
                            model.SHGModel.SkillRequirement = dr["SkillRequirement"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Year1"].ToString()))
                        {
                            model.SHGModel.Year1 = Convert.ToDecimal(dr["Year1"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Year1NetProfit"].ToString()))
                        {
                            model.SHGModel.Year1NetProfit = Convert.ToDecimal(dr["Year1NetProfit"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Year2"].ToString()))
                        {
                            model.SHGModel.Year2 = Convert.ToDecimal(dr["Year2"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Year2NetProfit"].ToString()))
                        {
                            model.SHGModel.Year2NetProfit = Convert.ToDecimal(dr["Year2NetProfit"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Year3"].ToString()))
                        {
                            model.SHGModel.Year3 = Convert.ToDecimal(dr["Year3"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Year3NetProfit"].ToString()))
                        {
                            model.SHGModel.Year3NetProfit = Convert.ToDecimal(dr["Year3NetProfit"].ToString());
                        }
                    }
                }
                if (ds.Tables.Count > 9 && ds.Tables[9] != null)
                {
                    model.SHGModel.SGHMemberDetailsList = new List<SGHMemberDetailsViewModel>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        SGHMemberDetailsViewModel shg_member = new SGHMemberDetailsViewModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            shg_member.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            shg_member.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SGHId"].ToString()))
                        {
                            shg_member.SGHId = Convert.ToInt32(dr["SGHId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            shg_member.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            shg_member.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                        {
                            shg_member.FathersName = dr["FathersName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DOB"].ToString()))
                        {
                            shg_member.DOB = dr["DOB"]?.ToString() ?? "";
                        }

                        model.SHGModel.SGHMemberDetailsList.Add(shg_member);
                    }
                }
                if (ds.Tables.Count > 10 && ds.Tables[10] != null)
                {
                    EDUViewModel model_edu = new EDUViewModel();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        #region EDUDetail_Read

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model_edu.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model_edu.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Study"].ToString()))
                        {
                            model_edu.Study = dr["Study"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WhetherUnder"].ToString()))
                        {
                            model_edu.WhetherUnder = dr["WhetherUnder"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Course"].ToString()))
                        {
                            model_edu.Course = (dr["Course"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CourseCategory"].ToString()))
                        {
                            model_edu.CourseCategory = (dr["CourseCategory"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CourseDuration"].ToString()))
                        {
                            model_edu.CourseDuration = dr["CourseDuration"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AdmissionOfConfirmationYear"].ToString()))
                        {
                            model_edu.AdmissionOfConfirmationYear = dr["AdmissionOfConfirmationYear"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfCommencementOfCourse"].ToString()))
                        {
                            model_edu.DateOfCommencementOfCourse = Convert.ToDateTime(dr["DateOfCommencementOfCourse"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfCompletionOfCourse"].ToString()))
                        {
                            model_edu.DateOfCompletionOfCourse = Convert.ToDateTime(dr["DateOfCompletionOfCourse"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTheCollege"].ToString()))
                        {
                            model_edu.NameOfTheCollege = dr["NameOfTheCollege"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApprovedBy"].ToString()))
                        {
                            model_edu.ApprovedBy = dr["ApprovedBy"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AddressOfTheInstitution"].ToString()))
                        {
                            model_edu.AddressOfTheInstitution = dr["AddressOfTheInstitution"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadharNumber"].ToString()))
                        {
                            model_edu.ApplicantAadharNumber = dr["ApplicantAadharNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadhar_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantAadhar_Saved_FileName = dr["ApplicantAadhar_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadhar_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantAadhar_Original_FileName = dr["ApplicantAadhar_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadhar_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantAadhar_FileExtention = dr["ApplicantAadhar_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCardNumber"].ToString()))
                        {
                            model_edu.ApplicantFamilyCardNumber = dr["ApplicantFamilyCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantFamilyCard_Saved_FileName = dr["ApplicantFamilyCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantFamilyCard_Original_FileName = dr["ApplicantFamilyCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantFamilyCard_FileExtention = dr["ApplicantFamilyCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterIdNumber"].ToString()))
                        {
                            model_edu.ApplicantVoterIdNumber = dr["ApplicantVoterIdNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterId_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantVoterId_Saved_FileName = dr["ApplicantVoterId_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterId_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantVoterId_Original_FileName = dr["ApplicantVoterId_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterId_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantVoterId_FileExtention = dr["ApplicantVoterId_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCardNumber"].ToString()))
                        {
                            model_edu.ApplicantPANCardNumber = dr["ApplicantPANCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCard_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantPANCard_Saved_FileName = dr["ApplicantPANCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCard_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantPANCard_Original_FileName = dr["ApplicantPANCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCard_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantPANCard_FileExtention = dr["ApplicantPANCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SOBHTCCOCGHOIYPOE"].ToString()))
                        {
                            model_edu.SOBHTCCOCGHOIYPOE = dr["SOBHTCCOCGHOIYPOE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ExpectedIncomePerMonth"].ToString()))
                        {
                            model_edu.ExpectedIncomePerMonth = dr["ExpectedIncomePerMonth"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AnticipatedExpensesPerMonth"].ToString()))
                        {
                            model_edu.AnticipatedExpensesPerMonth = dr["AnticipatedExpensesPerMonth"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AmountAvailableForRepaymentOfLoanPerMonth"].ToString()))
                        {
                            model_edu.AmountAvailableForRepaymentOfLoanPerMonth = dr["AmountAvailableForRepaymentOfLoanPerMonth"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RelationhipToApplicant"].ToString()))
                        {
                            model_edu.RelationhipToApplicant = dr["RelationhipToApplicant"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssFirstName"].ToString()))
                        {
                            model_edu.CoBorrowerssFirstName = dr["CoBorrowerssFirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssLastName"].ToString()))
                        {
                            model_edu.CoBorrowerssLastName = dr["CoBorrowerssLastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FatherName"].ToString()))
                        {
                            model_edu.FatherName = dr["FatherName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssCommunity"].ToString()))
                        {
                            model_edu.CoBorrowerssCommunity = (dr["CoBorrowerssCommunity"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssCast"].ToString()))
                        {
                            model_edu.CoBorrowerssCast = (dr["CoBorrowerssCast"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssMobile"].ToString()))
                        {
                            model_edu.CoBorrowerssMobile = dr["CoBorrowerssMobile"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssEmailId"].ToString()))
                        {
                            model_edu.CoBorrowerssEmailId = dr["CoBorrowerssEmailId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssDOB"].ToString()))
                        {
                            model_edu.CoBorrowerssDOB = dr["CoBorrowerssDOB"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssAge"].ToString()))
                        {
                            model_edu.CoBorrowerssAge = dr["CoBorrowerssAge"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssGender"].ToString()))
                        {
                            model_edu.CoBorrowerssGender = dr["CoBorrowerssGender"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssStreet1"].ToString()))
                        {
                            model_edu.CoBorrowerssStreet1 = dr["CoBorrowerssStreet1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssStreet2"].ToString()))
                        {
                            model_edu.CoBorrowerssStreet2 = dr["CoBorrowerssStreet2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssVillageOrCity"].ToString()))
                        {
                            model_edu.CoBorrowerssVillageOrCity = dr["CoBorrowerssVillageOrCity"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssDistrict"].ToString()))
                        {
                            model_edu.CoBorrowerssDistrict = (dr["CoBorrowerssDistrict"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssTaluk"].ToString()))
                        {
                            model_edu.CoBorrowerssTaluk = (dr["CoBorrowerssTaluk"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssPincode"].ToString()))
                        {
                            model_edu.CoBorrowerssPincode = dr["CoBorrowerssPincode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadharNumber"].ToString()))
                        {
                            model_edu.CoApplicantAadharNumber = dr["CoApplicantAadharNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantAadhar_Saved_FileName = dr["CoApplicantAadhar_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantAadhar_Original_FileName = dr["CoApplicantAadhar_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantAadhar_FileExtention = dr["CoApplicantAadhar_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCardNumber"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCardNumber = dr["CoApplicantFamilyCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCard_Saved_FileName = dr["CoApplicantFamilyCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCard_Original_FileName = dr["CoApplicantFamilyCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCard_FileExtention = dr["CoApplicantFamilyCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterIdNumber"].ToString()))
                        {
                            model_edu.CoApplicantVoterIdNumber = dr["CoApplicantVoterIdNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantVoterId_Saved_FileName = dr["CoApplicantVoterId_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantVoterId_Original_FileName = dr["CoApplicantVoterId_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantVoterId_FileExtention = dr["CoApplicantVoterId_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCardNumber"].ToString()))
                        {
                            model_edu.CoApplicantPANCardNumber = dr["CoApplicantPANCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantPANCard_Saved_FileName = dr["CoApplicantPANCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantPANCard_Original_FileName = dr["CoApplicantPANCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantPANCard_FileExtention = dr["CoApplicantPANCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantOccupation"].ToString()))
                        {
                            model_edu.ApplicantOccupation = dr["ApplicantOccupation"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantOccupationOthers"].ToString()))
                        {
                            model_edu.ApplicantOccupationOthers = dr["ApplicantOccupationOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SelfEmployedOrProfession"].ToString()))
                        {
                            model_edu.SelfEmployedOrProfession = dr["SelfEmployedOrProfession"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SelfEmployedOrProfessionOthers"].ToString()))
                        {
                            model_edu.SelfEmployedOrProfessionOthers = dr["SelfEmployedOrProfessionOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Salaried"].ToString()))
                        {
                            model_edu.Salaried = dr["Salaried"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SalariedOthers"].ToString()))
                        {
                            model_edu.SalariedOthers = dr["SalariedOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AnnualIncomeFromAllSources"].ToString()))
                        {
                            model_edu.AnnualIncomeFromAllSources = dr["AnnualIncomeFromAllSources"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FamilyMembersIncomeOrEarnings"].ToString()))
                        {
                            model_edu.FamilyMembersIncomeOrEarnings = dr["FamilyMembersIncomeOrEarnings"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NoOfDepends"].ToString()))
                        {
                            model_edu.NoOfDepends = Convert.ToInt32(dr["NoOfDepends"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusOfCurrentResidence"].ToString()))
                        {
                            model_edu.StatusOfCurrentResidence = dr["StatusOfCurrentResidence"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PresentBank"].ToString()))
                        {
                            model_edu.PresentBank = dr["PresentBank"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PresentBankBranch"].ToString()))
                        {
                            model_edu.PresentBankBranch = dr["PresentBankBranch"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PresentBankAccountNo"].ToString()))
                        {
                            model_edu.PresentBankAccountNo = dr["PresentBankAccountNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DetailOdEduLoneIfAnyAvailedAlready"].ToString()))
                        {
                            model_edu.DetailOdEduLoneIfAnyAvailedAlready = dr["DetailOdEduLoneIfAnyAvailedAlready"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Name"].ToString()))
                        {
                            model_edu.Surety_Name = dr["Surety_Name"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Age"].ToString()))
                        {
                            model_edu.Surety_Age = Convert.ToInt32(dr["Surety_Age"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_DoB"].ToString()))
                        {
                            model_edu.Surety_DoB = dr["Surety_DoB"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Address"].ToString()))
                        {
                            model_edu.Surety_Address = dr["Surety_Address"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Mobile"].ToString()))
                        {
                            model_edu.Surety_Mobile = dr["Surety_Mobile"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Email"].ToString()))
                        {
                            model_edu.Surety_Email = dr["Surety_Email"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Employed"].ToString()))
                        {
                            model_edu.Surety_Employed = dr["Surety_Employed"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Designation"].ToString()))
                        {
                            model_edu.Surety_Designation = dr["Surety_Designation"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_WorkingAs"].ToString()))
                        {
                            model_edu.Surety_WorkingAs = dr["Surety_WorkingAs"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_WorkPlaceAddress"].ToString()))
                        {
                            model_edu.Surety_WorkPlaceAddress = dr["Surety_WorkPlaceAddress"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SuretyAadharNumber"].ToString()))
                        {
                            model_edu.SuretyAadharNumber = dr["SuretyAadharNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyAadhar_Saved_FileName"].ToString()))
                        {
                            model_edu.SuretyAadhar_Saved_FileName = dr["SuretyAadhar_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyAadhar_Original_FileName"].ToString()))
                        {
                            model_edu.SuretyAadhar_Original_FileName = dr["SuretyAadhar_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyAadhar_FileExtention"].ToString()))
                        {
                            model_edu.SuretyAadhar_FileExtention = dr["SuretyAadhar_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SuretyPANCardNumber"].ToString()))
                        {
                            model_edu.SuretyPANCardNumber = dr["SuretyPANCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPANCard_Saved_FileName"].ToString()))
                        {
                            model_edu.SuretyPANCard_Saved_FileName = dr["SuretyPANCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPANCard_Original_FileName"].ToString()))
                        {
                            model_edu.SuretyPANCard_Original_FileName = dr["SuretyPANCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPANCard_FileExtention"].ToString()))
                        {
                            model_edu.SuretyPANCard_FileExtention = dr["SuretyPANCard_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SuretyPaySlip_Saved_FileName"].ToString()))
                        {
                            model_edu.SuretyPaySlip_Saved_FileName = dr["SuretyPaySlip_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPaySlip_Original_FileName"].ToString()))
                        {
                            model_edu.SuretyPaySlip_Original_FileName = dr["SuretyPaySlip_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPaySlip_FileExtention"].ToString()))
                        {
                            model_edu.SuretyPaySlip_FileExtention = dr["SuretyPaySlip_FileExtention"].ToString() ?? "";
                        }


                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_Saved_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfUniversity_Saved_FileName = dr["AccreditationStatusOfUniversity_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_Original_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfUniversity_Original_FileName = dr["AccreditationStatusOfUniversity_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_FileExtention"].ToString()))
                        {
                            model_edu.AccreditationStatusOfUniversity_FileExtention = dr["AccreditationStatusOfUniversity_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_Saved_FileName"].ToString()))
                        {
                            model_edu.ConfirmationAdmission_Saved_FileName = dr["ConfirmationAdmission_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_Original_FileName"].ToString()))
                        {
                            model_edu.ConfirmationAdmission_Original_FileName = dr["ConfirmationAdmission_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_FileExtention"].ToString()))
                        {
                            model_edu.ConfirmationAdmission_FileExtention = dr["ConfirmationAdmission_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_Saved_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfTheCourse_Saved_FileName = dr["AccreditationStatusOfTheCourse_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_Original_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfTheCourse_Original_FileName = dr["AccreditationStatusOfTheCourse_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_FileExtention"].ToString()))
                        {
                            model_edu.AccreditationStatusOfTheCourse_FileExtention = dr["AccreditationStatusOfTheCourse_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["BonafideCertificate_Saved_FileName"].ToString()))
                        {
                            model_edu.BonafideCertificate_Saved_FileName = dr["BonafideCertificate_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BonafideCertificate_Original_FileName"].ToString()))
                        {
                            model_edu.BonafideCertificate_Original_FileName = dr["BonafideCertificate_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BonafideCertificate_FileExtention"].ToString()))
                        {
                            model_edu.BonafideCertificate_FileExtention = dr["BonafideCertificate_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Saved_FileName = dr["FixedDepositDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Original_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Original_FileName = dr["FixedDepositDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_FileExtention"].ToString()))
                        {
                            model_edu.FixedDepositDocument_FileExtention = dr["FixedDepositDocument_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Saved_FileName = dr["CollateralSecurityDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Original_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Original_FileName = dr["CollateralSecurityDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_FileExtention"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_FileExtention = dr["CollateralSecurityDocument_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Saved_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Saved_FileName = dr["InsuranceWithStudent_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Original_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Original_FileName = dr["InsuranceWithStudent_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_FileExtention"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_FileExtention = dr["InsuranceWithStudent_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Saved_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Saved_FileName = dr["ParentAggrementExecuted_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Original_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Original_FileName = dr["ParentAggrementExecuted_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_FileExtention"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_FileExtention = dr["ParentAggrementExecuted_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Saved_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Saved_FileName = dr["InsuranceWithStudent_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Original_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Original_FileName = dr["InsuranceWithStudent_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_FileExtention"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_FileExtention = dr["InsuranceWithStudent_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Saved_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Saved_FileName = dr["ParentAggrementExecuted_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Original_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Original_FileName = dr["ParentAggrementExecuted_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_FileExtention"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_FileExtention = dr["ParentAggrementExecuted_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["FeesStructure_Saved_FileName"].ToString()))
                        {
                            model_edu.FeesStructure_Saved_FileName = dr["FeesStructure_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FeesStructure_Original_FileName"].ToString()))
                        {
                            model_edu.FeesStructure_Original_FileName = dr["FeesStructure_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FeesStructure_FileExtention"].ToString()))
                        {
                            model_edu.FeesStructure_FileExtention = dr["FeesStructure_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["LoanRequired_Saved_FileName"].ToString()))
                        {
                            model_edu.LoanRequired_Saved_FileName = dr["LoanRequired_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LoanRequired_Original_FileName"].ToString()))
                        {
                            model_edu.LoanRequired_Original_FileName = dr["LoanRequired_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LoanRequired_FileExtention"].ToString()))
                        {
                            model_edu.LoanRequired_FileExtention = dr["LoanRequired_FileExtention"].ToString() ?? "";
                        }


                        if (!string.IsNullOrEmpty(dr["FixedDepositOrCollateralSecurity"].ToString()))
                        {
                            model_edu.FixedDepositOrCollateralSecurity = dr["FixedDepositOrCollateralSecurity"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Installment"].ToString()))
                        {
                            model_edu.Installment = dr["Installment"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FDRNo"].ToString()))
                        {
                            model_edu.FDRNo = dr["FDRNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfBank"].ToString()))
                        {
                            model_edu.NameOfBank = dr["NameOfBank"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ValueOfLand"].ToString()))
                        {
                            model_edu.ValueOfLand = dr["ValueOfLand"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PropertyTitleToTAHDCORegNo"].ToString()))
                        {
                            model_edu.PropertyTitleToTAHDCORegNo = dr["PropertyTitleToTAHDCORegNo"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Saved_FileName = dr["CollateralSecurityDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Original_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Original_FileName = dr["CollateralSecurityDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_FileExtention"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_FileExtention = dr["CollateralSecurityDocument_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Saved_FileName = dr["FixedDepositDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Original_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Original_FileName = dr["FixedDepositDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_FileExtention"].ToString()))
                        {
                            model_edu.FixedDepositDocument_FileExtention = dr["FixedDepositDocument_FileExtention"].ToString() ?? "";
                        }

                        #endregion EDUDetail_Read
                    }

                    model.EDUModel = model_edu;
                }

            }
            return model;
        }
        public EDPModel GetEDPDetailsById(EDPModel model, string AppNumber)
        {
            if (model.Scheme_GeneralDetails == null)
            {
                model.Scheme_GeneralDetails = new Scheme_DetailsModel();
            }
            if (model.MasterDetails == null)
            {
                model.MasterDetails = new Scheme_MasterDetails();
            }
            if (model.Scheme_TradeDetails == null)
            {
                model.Scheme_TradeDetails = new Scheme_TradeDetails();
            }
            if (model.Scheme_EDP_CostDetails == null)
            {
                model.Scheme_EDP_CostDetails = new Scheme_EDP_CostDetails();
            }
            if (model.Scheme_DocumentDetailList == null)
            {
                model.Scheme_DocumentDetailList = new Scheme_DocumentDetails();
            }
            if (model.Scheme_TermsandConditions == null)
            {
                model.Scheme_TermsandConditions = new Scheme_TermsandConditions();
            }
            if (model.LPModel == null)
            {
                model.LPModel = new LPModel();
            }
            if (model.FTPSModel == null)
            {
                model.FTPSModel = new FTPSModel();
            }
            if (model.SHGModel == null)
            {
                model.SHGModel = new SHGModel();
            }
            if (model.EDUModel == null)
            {
                model.EDUModel = new EDUModel();
            }
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_Number", Value = AppNumber },
                new MySqlParameter(){ ParameterName = "p_SchmeId", Value = model.MasterDetails.SchemeId },
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_Get_EDP_SchemeDetails", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        model.Scheme_GeneralDetails.CommunityList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[0]);
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        model.Scheme_GeneralDetails.CasteList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[1]);
                    }
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        model.Scheme_GeneralDetails.EducationalQualificationList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[2]);
                    }
                    if (ds.Tables.Count > 3 && ds.Tables[3] != null)
                    {
                        model.Scheme_GeneralDetails.EducationsList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[3], true);
                    }
                    if (ds.Tables.Count > 4 && ds.Tables[4] != null)
                    {
                        model.Scheme_GeneralDetails.DifferentialAbilityList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[4], true);
                    }
                    if (ds.Tables.Count > 5 && ds.Tables[5] != null)
                    {
                        model.Scheme_GeneralDetails.DistrictList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[5]);
                        model.LPModel.DistrictList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[5]);
                    }
                    if (ds.Tables.Count > 6 && ds.Tables[6] != null)
                    {
                        //model.Scheme_GeneralDetails.TalukList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[6]);
                        //model.LPModel.TalukList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[5]);
                    }
                    if (ds.Tables.Count > 7 && ds.Tables[7] != null)
                    {
                        model.Scheme_GeneralDetails.BlockList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[7]);
                    }
                    if (ds.Tables.Count > 8 && ds.Tables[8] != null)
                    {
                        //model.Scheme_GeneralDetails.VillagePanchayatList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[8]);
                    }
                    if (ds.Tables.Count > 9 && ds.Tables[9] != null)
                    {
                        //model.Scheme_GeneralDetails.AssemblyConstitutionList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[9]);
                    }
                    if (ds.Tables.Count > 10 && ds.Tables[10] != null)
                    {
                        //model.Scheme_TradeDetails.TradeList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[10]);
                    }
                    if (ds.Tables.Count > 11 && ds.Tables[11] != null)
                    {
                        model.Scheme_TradeDetails.DomainList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[11]);
                    }
                    if (ds.Tables.Count > 12 && ds.Tables[12] != null)
                    {
                        //model.Scheme_TradeDetails.SubDomainList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[12]);
                    }
                    if (ds.Tables.Count > 13 && ds.Tables[13] != null)
                    {
                        //model.Scheme_TradeDetails.ActivityList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[13]);
                    }
                    if (ds.Tables.Count > 14 && ds.Tables[14] != null)
                    {
                        model.Scheme_EDP_CostDetails.BankList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[14]);
                    }
                    if (ds.Tables.Count > 15 && ds.Tables[15] != null)
                    {
                        //model.Scheme_EDP_CostDetails.BranchList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[15]);
                    }
                    if (ds.Tables.Count > 16 && ds.Tables[16] != null)
                    {
                        model.Scheme_DocumentDetailList.DocumentTypeList = CommonFunctionsDAL.GenerateCategoryListItemFromTable(ds.Tables[16]);
                    }
                    if (ds.Tables.Count > 17 && ds.Tables[17] != null)
                    {
                        foreach (DataRow dr in ds.Tables[17].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.MasterDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                            {
                                model.MasterDetails.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.MasterDetails.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.MasterDetails.SchemeName = dr["SchemeName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TemporaryPrefix"].ToString()))
                            {
                                model.MasterDetails.TemporaryPrefix = dr["TemporaryPrefix"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TemporaryNumber"].ToString()))
                            {
                                model.MasterDetails.TemporaryNumber = dr["TemporaryNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TemporaryRunningNumber"].ToString()))
                            {
                                model.MasterDetails.TemporaryRunningNumber = Convert.ToInt32(dr["TemporaryRunningNumber"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Prefix"].ToString()))
                            {
                                model.MasterDetails.Prefix = dr["Prefix"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Suffix"].ToString()))
                            {
                                model.MasterDetails.Suffix = dr["Suffix"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationRunningNumber"].ToString()))
                            {
                                model.MasterDetails.ApplicationRunningNumber = Convert.ToInt32(dr["ApplicationRunningNumber"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.MasterDetails.ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                            {
                                model.MasterDetails.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantImage"].ToString()))
                            {
                                model.MasterDetails.ApplicantImage = dr["ApplicantImage"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantImageFileType"].ToString()))
                            {
                                model.MasterDetails.ApplicantImageFileType = dr["ApplicantImageFileType"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                            {
                                model.MasterDetails.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                            }
                            if (dr.Table.Columns.Contains("SubmittedDate") && !string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.MasterDetails.SubmittedDate = Convert.ToDateTime(dr["SubmittedDate"].ToString());
                            }
                        }
                    }
                    if (ds.Tables.Count > 18 && ds.Tables[18] != null)
                    {
                        foreach (DataRow dr in ds.Tables[18].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.Scheme_GeneralDetails.FirstName = dr["FirstName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.Scheme_GeneralDetails.LastName = dr["LastName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                            {
                                model.Scheme_GeneralDetails.FathersName = dr["FathersName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Caste"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Caste = Convert.ToInt32(dr["Caste"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubCaste"].ToString()))
                            {
                                model.Scheme_GeneralDetails.SubCaste = Convert.ToInt32(dr["SubCaste"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Mobile = dr["Mobile"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                            {
                                model.Scheme_GeneralDetails.AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.EmalId = dr["EmalId"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EducationalQualification"].ToString()))
                            {
                                model.Scheme_GeneralDetails.EducationalQualification = Convert.ToInt32(dr["EducationalQualification"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["EducationIds"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Educations = Convert.ToInt32(dr["EducationIds"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DepartmentName"].ToString()))
                            {
                                model.Scheme_GeneralDetails.DepartmentName = dr["DepartmentName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DifferentialAbilityIds"].ToString()))
                            {
                                model.Scheme_GeneralDetails.DifferentialAbilities = Convert.ToInt32(dr["DifferentialAbilityIds"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IsMemberInSGH"].ToString()))
                            {
                                model.Scheme_GeneralDetails.IsMemberInSGH = dr["IsMemberInSGH"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TalukId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.TalukId = Convert.ToInt32(dr["TalukId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Village"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Village = dr["Village"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Street1 = dr["Street1"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Street2 = dr["Street2"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Pincode"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Pincode = Convert.ToInt32(dr["Pincode"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["SameAsPermenentAddress"].ToString()))
                            {
                                model.Scheme_GeneralDetails.SameAsPermenentAddress = Convert.ToBoolean(Convert.ToInt32(dr["SameAsPermenentAddress"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["Present_DistrictId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Present_DistrictId = Convert.ToInt32(dr["Present_DistrictId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Present_TalukId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Present_TalukId = Convert.ToInt32(dr["Present_TalukId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Present_Village"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Present_Village = dr["Present_Village"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Present_Street1"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Present_Street1 = dr["Present_Street1"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Present_Street2"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Present_Street2 = dr["Present_Street2"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Present_Pincode"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Present_Pincode = Convert.ToInt32(dr["Present_Pincode"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["LocationId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.LocationId = dr["LocationId"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LocalBody"].ToString()))
                            {
                                model.Scheme_GeneralDetails.LocalBody = dr["LocalBody"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BlockId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.BlockId = Convert.ToInt32(dr["BlockId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["VillagePanchayatId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.VillagePanchayatId = Convert.ToInt32(dr["VillagePanchayatId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MunicipalityId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.MunicipalityId = Convert.ToInt32(dr["MunicipalityId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CorporationId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.CorporationId = Convert.ToInt32(dr["CorporationId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TownPanchayatId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.TownPanchayatId = Convert.ToInt32(dr["TownPanchayatId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["WardId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.WardId = Convert.ToInt32(dr["WardId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["AssemblyConstitutionId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.AssemblyConstitutionId = Convert.ToInt32(dr["AssemblyConstitutionId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ParliamentaryConstitutionId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.ParliamentaryConstitutionId = Convert.ToInt32(dr["ParliamentaryConstitutionId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["AadharNumber"].ToString()))
                            {
                                model.Scheme_GeneralDetails.AadharNumber = dr["AadharNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FamilyCardNumber"].ToString()))
                            {
                                model.Scheme_GeneralDetails.FamilyCardNumber = dr["FamilyCardNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PANNumber"].ToString()))
                            {
                                model.Scheme_GeneralDetails.PANNumber = dr["PANNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["VoterId"].ToString()))
                            {
                                model.Scheme_GeneralDetails.VoterId = dr["VoterId"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EBNo"].ToString()))
                            {
                                model.Scheme_GeneralDetails.EBNo = dr["EBNo"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Occupation"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Occupation = dr["Occupation"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AnnualIncome"].ToString()))
                            {
                                model.Scheme_GeneralDetails.AnnualIncome = Convert.ToDecimal(dr["AnnualIncome"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["DateofBirth"].ToString()))
                            {
                                model.Scheme_GeneralDetails.DateofBirth = Convert.ToDateTime(dr["DateofBirth"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Age"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Age = Convert.ToInt32(dr["Age"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MakkaludanMudhalvar"].ToString()))
                            {
                                model.Scheme_GeneralDetails.MakkaludanMudhalvar = dr["MakkaludanMudhalvar"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Gender"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Gender = Convert.ToInt32(dr["Gender"].ToString() ?? "0");
                            }
                            if (dr.Table.Columns.Contains("Tncwwb") && !string.IsNullOrEmpty(dr["Tncwwb"].ToString()))
                            {
                                model.Scheme_GeneralDetails.Tncwwb = dr["Tncwwb"].ToString() ?? "";
                            }
                        }
                    }
                    if (ds.Tables.Count > 19 && ds.Tables[19] != null)
                    {
                        foreach (DataRow dr in ds.Tables[19].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Scheme_TradeDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.Scheme_TradeDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TradeId"].ToString()))
                            {
                                model.Scheme_TradeDetails.TradeId = Convert.ToInt32(dr["TradeId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DomainString"].ToString()))
                            {
                                model.Scheme_TradeDetails.DomainString = dr["DomainString"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DomainId"].ToString()))
                            {
                                model.Scheme_TradeDetails.DomainId = Convert.ToInt32(dr["DomainId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubDomainString"].ToString()))
                            {
                                model.Scheme_TradeDetails.SubDomainString = dr["SubDomainString"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubDomainId"].ToString()))
                            {
                                model.Scheme_TradeDetails.SubDomainId = Convert.ToInt32(dr["SubDomainId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubDomainOthers"].ToString()))
                            {
                                model.Scheme_TradeDetails.SubDomainOthers = dr["SubDomainOthers"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ActivityId"].ToString()))
                            {
                                model.Scheme_TradeDetails.ActivityId = Convert.ToInt32(dr["ActivityId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ActivityOthers"].ToString()))
                            {
                                model.Scheme_TradeDetails.ActivityOthers = dr["ActivityOthers"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                            {
                                model.Scheme_TradeDetails.ProjectCost = Convert.ToDecimal(dr["ProjectCost"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CostOfLandBuildingRawMaterial"].ToString()))
                            {
                                model.Scheme_TradeDetails.CostOfLandBuildingRawMaterial = Convert.ToDecimal(dr["CostOfLandBuildingRawMaterial"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CostOfMachinery"].ToString()))
                            {
                                model.Scheme_TradeDetails.CostOfMachinery = Convert.ToDecimal(dr["CostOfMachinery"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CostofFixedAssets"].ToString()))
                            {
                                model.Scheme_TradeDetails.CostofFixedAssets = Convert.ToDecimal(dr["CostofFixedAssets"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MiscellaneousCost"].ToString()))
                            {
                                model.Scheme_TradeDetails.MiscellaneousCost = Convert.ToDecimal(dr["MiscellaneousCost"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["WorkingCapital"].ToString()))
                            {
                                model.Scheme_TradeDetails.WorkingCapital = Convert.ToDecimal(dr["WorkingCapital"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Total"].ToString()))
                            {
                                model.Scheme_TradeDetails.Total = Convert.ToDecimal(dr["Total"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["TradeLocation_DistrictId"].ToString()))
                            {
                                model.Scheme_TradeDetails.TradeLocation_DistrictId = Convert.ToInt32(dr["TradeLocation_DistrictId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TradeLocation_TalukId"].ToString()))
                            {
                                model.Scheme_TradeDetails.TradeLocation_TalukId = Convert.ToInt32(dr["TradeLocation_TalukId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["TradeLocation_Village"].ToString()))
                            {
                                model.Scheme_TradeDetails.TradeLocation_Village = dr["TradeLocation_Village"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TradeLocation_Street1"].ToString()))
                            {
                                model.Scheme_TradeDetails.TradeLocation_Street1 = dr["TradeLocation_Street1"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TradeLocation_Street2"].ToString()))
                            {
                                model.Scheme_TradeDetails.TradeLocation_Street2 = dr["TradeLocation_Street2"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TradeLocation_Pincode"].ToString()))
                            {
                                model.Scheme_TradeDetails.TradeLocation_Pincode = Convert.ToInt32(dr["TradeLocation_Pincode"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                            {
                                model.Scheme_TradeDetails.SkillRequirement = dr["SkillRequirement"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["IsTrainedUnderNSKFDC"].ToString()))
                            {
                                model.Scheme_TradeDetails.IsTrainedUnderNSKFDC = dr["IsTrainedUnderNSKFDC"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BeneficiaryCategory"].ToString()))
                            {
                                model.Scheme_TradeDetails.BeneficiaryCategory = dr["BeneficiaryCategory"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MSIdNo"].ToString()))
                            {
                                model.Scheme_TradeDetails.MSIdNo = dr["MSIdNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RelationWithSafaiKaramachari"].ToString()))
                            {
                                model.Scheme_TradeDetails.RelationWithSafaiKaramachari = dr["RelationWithSafaiKaramachari"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanDetails"].ToString()))
                            {
                                model.Scheme_TradeDetails.PreviousNSKFDCLoanDetails = dr["PreviousNSKFDCLoanDetails"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAvailedFor"].ToString()))
                            {
                                model.Scheme_TradeDetails.PreviousNSKFDCLoanAvailedFor = dr["PreviousNSKFDCLoanAvailedFor"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanTradeAndYear"].ToString()))
                            {
                                model.Scheme_TradeDetails.PreviousNSKFDCLoanTradeAndYear = dr["PreviousNSKFDCLoanTradeAndYear"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAmount"].ToString()))
                            {
                                model.Scheme_TradeDetails.PreviousNSKFDCLoanAmount = dr["PreviousNSKFDCLoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfTheOrganizationApplicantWorking"].ToString()))
                            {
                                model.Scheme_TradeDetails.NameOfTheOrganizationApplicantWorking = dr["NameOfTheOrganizationApplicantWorking"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WorkingOrganizationAddress"].ToString()))
                            {
                                model.Scheme_TradeDetails.WorkingOrganizationAddress = dr["WorkingOrganizationAddress"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsPriorExperienceInRelevantField"].ToString()))
                            {
                                model.Scheme_TradeDetails.IsPriorExperienceInRelevantField = dr["IsPriorExperienceInRelevantField"].ToString() ?? "";
                            }
                        }
                    }
                    if (ds.Tables.Count > 20 && ds.Tables[20] != null)
                    {
                        foreach (DataRow dr in ds.Tables[20].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_PromotorsCost"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.Finance_PromotorsCost = Convert.ToDecimal(dr["Finance_PromotorsCost"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.Finance_Loan = Convert.ToDecimal(dr["Finance_Loan"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_Total"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.Finance_Total = Convert.ToDecimal(dr["Finance_Total"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["BankId"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.BankId = Convert.ToInt32(dr["BankId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["BranchId"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.BranchId = Convert.ToInt32(dr["BranchId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IFSC"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.IFSC = dr["IFSC"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BranchAddress"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.BranchAddress = dr["BranchAddress"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ProjectOrQuotationAmount"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.ProjectOrQuotationAmount = Convert.ToDecimal(dr["ProjectOrQuotationAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.Date = Convert.ToDateTime(dr["Date"].ToString()).ToString("dd/MM/yyyy");
                            }
                            if (!string.IsNullOrEmpty(dr["Authority"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.Authority = dr["Authority"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CompanyName"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.CompanyName = dr["CompanyName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CompanyGST"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.CompanyGST = dr["CompanyGST"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Amount"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.Amount = Convert.ToDecimal(dr["Amount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.SubsidyCost = Convert.ToDecimal(dr["SubsidyAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MarginMoneyLoan"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.MarginMoneyLoan = Convert.ToDecimal(dr["MarginMoneyLoan"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["NSDFC"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.NSDFC = Convert.ToDecimal(dr["NSDFC"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["NSTFDC"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.NSTFDC = Convert.ToDecimal(dr["NSTFDC"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["NSKFDC"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.NSKFDC = Convert.ToDecimal(dr["NSKFDC"].ToString());
                            }

                            if (!string.IsNullOrEmpty(dr["TINNo"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.TINNo = dr["TINNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SalesRevenue"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.SalesRevenue = Convert.ToDecimal(dr["SalesRevenue"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ExpenditureForNormalYearOfOpre"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.ExpenditureForNormalYearOfOpre = Convert.ToDecimal(dr["ExpenditureForNormalYearOfOpre"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.SkillRequirement = dr["SkillRequirement"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RawMaterialRequirment"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.RawMaterialRequirment = dr["RawMaterialRequirment"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PowerRequirment"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.PowerRequirment = dr["PowerRequirment"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["QuotationFile_Saved_FileName"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.QuotationFile_Saved_FileName = dr["QuotationFile_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["QuotationFile_Original_FileName"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.QuotationFile_Original_FileName = dr["QuotationFile_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["QuotationFile_FileExtention"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.QuotationFile_FileExtention = dr["QuotationFile_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AccountNumber"].ToString()))
                            {
                                model.Scheme_EDP_CostDetails.AccountNumber = dr["AccountNumber"].ToString() ?? "";
                            }
                        }
                    }
                    if (ds.Tables.Count > 21 && ds.Tables[21] != null)
                    {
                        if (model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList == null)
                        {
                            model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList = new List<Scheme_DocumentDetails>();
                        }
                        foreach (DataRow dr in ds.Tables[21].Rows)
                        {
                            Scheme_DocumentDetails documentDetails = new Scheme_DocumentDetails();
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                documentDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                documentDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentCategoryId"].ToString()))
                            {
                                documentDetails.DocumentCategoryId = Convert.ToInt32(dr["DocumentCategoryId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentGroup"].ToString()))
                            {
                                documentDetails.DocumentType = dr["DocumentGroup"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentCategoryName"].ToString()))
                            {
                                documentDetails.DocumentCategoryName = dr["DocumentCategoryName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentId"].ToString()))
                            {
                                documentDetails.DocumentId = Convert.ToInt32(dr["DocumentId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                            {
                                documentDetails.IsRequired = Convert.ToBoolean(Convert.ToInt32(dr["IsRequired"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["DocOrCertNumber"].ToString()))
                            {
                                documentDetails.DocOrCertNumber = dr["DocOrCertNumber"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IssueAuthority"].ToString()))
                            {
                                documentDetails.IssueAuthority = dr["IssueAuthority"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IssueDate"].ToString()))
                            {
                                documentDetails.IssueDate = Convert.ToDateTime(dr["IssueDate"].ToString()).ToString("dd/MM/yyyy");
                            }
                            if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                            {
                                documentDetails.OriginalFileName = dr["OriginalFileName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                            {
                                documentDetails.SavedFileName = dr["SavedFileName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FileType"].ToString()))
                            {
                                documentDetails.FileType = dr["FileType"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentName"].ToString()))
                            {
                                documentDetails.DocumentName = dr["DocumentName"]?.ToString() ?? "";
                            }
                            model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList.Add(documentDetails);
                        }
                    }
                    if (ds.Tables.Count > 22 && ds.Tables[22] != null)
                    {
                        foreach (DataRow dr in ds.Tables[22].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Scheme_TermsandConditions.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.Scheme_TermsandConditions.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["UserId"].ToString()))
                            {
                                model.Scheme_TermsandConditions.UserId = Convert.ToInt32(dr["UserId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["IsAgreed"].ToString()))
                            {
                                model.Scheme_TermsandConditions.IsAgreed = Convert.ToBoolean(Convert.ToInt32(dr["IsAgreed"].ToString()));
                            }
                            if (!string.IsNullOrEmpty(dr["AgreedDateTime"].ToString()))
                            {
                                model.Scheme_TermsandConditions.AgreedDateTime = Convert.ToDateTime(dr["AgreedDateTime"].ToString());
                            }
                        }
                    }
                    if (ds.Tables.Count > 23 && ds.Tables[23] != null)
                    {
                        if (model.Scheme_DocumentDetailList.DocumentMapping == null)
                        {
                            model.Scheme_DocumentDetailList.DocumentMapping = new List<DocumentMapping>();
                        }
                        foreach (DataRow dr in ds.Tables[23].Rows)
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
                            model.Scheme_DocumentDetailList.DocumentMapping.Add(det);
                        }
                    }
                    if (ds.Tables.Count > 24 && ds.Tables[24] != null)
                    {
                        foreach (DataRow dr in ds.Tables[24].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.LPModel.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.LPModel.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["DetailsOfLandOwner"].ToString()))
                            {
                                model.LPModel.DetailsOfLandOwner = dr["DetailsOfLandOwner"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ClassificationOfLand"].ToString()))
                            {
                                model.LPModel.ClassificationOfLand = Convert.ToInt32(dr["ClassificationOfLand"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["District"]?.ToString()))
                                model.LPModel.District = Convert.ToInt32(dr["District"]);

                            if (!string.IsNullOrEmpty(dr["Taluk"]?.ToString()))
                                model.LPModel.Taluk = Convert.ToInt32(dr["Taluk"]);
                            if (!string.IsNullOrEmpty(dr["Village"].ToString()))
                            {
                                model.LPModel.Village = dr["Village"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SurveyNumber"].ToString()))
                            {
                                model.LPModel.SurveyNumber = dr["SurveyNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Extend"].ToString()))
                            {
                                model.LPModel.Extend = dr["Extend"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DetailsOfDevelopmentActivities"].ToString()))
                            {
                                model.LPModel.DetailsOfDevelopmentActivities = dr["DetailsOfDevelopmentActivities"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerName"].ToString()))
                            {
                                model.LPModel.OwnerName = dr["OwnerName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                            {
                                model.LPModel.Street1 = dr["Street1"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                            {
                                model.LPModel.Street2 = dr["Street2"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["VillageOrCity"].ToString()))
                            {
                                model.LPModel.VillageOrCity = dr["VillageOrCity"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerVillage"].ToString()))
                            {
                                model.LPModel.OwnerVillage = dr["OwnerVillage"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerSurveyNumber"].ToString()))
                            {
                                model.LPModel.OwnerSurveyNumber = dr["OwnerSurveyNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerDistrict"].ToString()))
                            {
                                model.LPModel.OwnerDistrict = Convert.ToInt32(dr["OwnerDistrict"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerTaluk"].ToString()))
                            {
                                model.LPModel.OwnerTaluk = Convert.ToInt32(dr["OwnerTaluk"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Pincode"].ToString()))
                            {
                                model.LPModel.Pincode = Convert.ToInt32(dr["Pincode"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                            {
                                model.LPModel.ProjectCost = Convert.ToInt32(dr["ProjectCost"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["GuidelineValue"]?.ToString()))
                            {
                                model.LPModel.GuidelineValue = Convert.ToDecimal(dr["GuidelineValue"]);
                            }
                            if (!string.IsNullOrEmpty(dr["MarketValue"]?.ToString()))
                            {
                                model.LPModel.MarketValue = Convert.ToDecimal(dr["MarketValue"]);
                            }
                            if (!string.IsNullOrEmpty(dr["FairValue"]?.ToString()))
                            {
                                model.LPModel.FairValue = Convert.ToDecimal(dr["FairValue"]);
                            }
                            if (!string.IsNullOrEmpty(dr["ForcedValue"]?.ToString()))
                            {
                                model.LPModel.ForcedValue = Convert.ToDecimal(dr["ForcedValue"]);
                            }
                        }
                    }
                    if (ds.Tables.Count > 25 && ds.Tables[25] != null)
                    {
                        foreach (DataRow dr in ds.Tables[25].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.FTPSModel.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.FTPSModel.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SurveyNumber"].ToString()))
                            {
                                model.FTPSModel.SurveyNumber = dr["SurveyNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LandPattaNo"].ToString()))
                            {
                                model.FTPSModel.LandPattaNo = dr["LandPattaNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WellOrBoreWell"].ToString()))
                            {
                                model.FTPSModel.WellOrBoreWell = dr["WellOrBoreWell"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EBRegistrationNumber"].ToString()))
                            {
                                model.FTPSModel.EBRegistrationNumber = dr["EBRegistrationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AreaEBOfficeApplicantRegistered"].ToString()))
                            {
                                model.FTPSModel.AreaEBOfficeApplicantRegistered = dr["AreaEBOfficeApplicantRegistered"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WaitingListNumber"].ToString()))
                            {
                                model.FTPSModel.WaitingListNumber = dr["WaitingListNumber"].ToString() ?? ""; ;
                            }
                            if (!string.IsNullOrEmpty(dr["ConcernEBOffice"].ToString()))
                            {
                                model.FTPSModel.ConcernEBOffice = dr["ConcernEBOffice"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EBLoadApplied"].ToString()))
                            {
                                model.FTPSModel.EBLoadApplied = dr["EBLoadApplied"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfTheVillageEBConnection"].ToString()))
                            {
                                model.FTPSModel.NameOfTheVillageEBConnection = dr["NameOfTheVillageEBConnection"].ToString() ?? "";
                            }
                        }
                    }
                    if (ds.Tables.Count > 26 && ds.Tables[26] != null)
                    {
                        foreach (DataRow dr in ds.Tables[26].Rows)
                        {
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.SHGModel.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.SHGModel.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["NameOftheSGH"].ToString()))
                            {
                                model.SHGModel.NameOftheSGH = dr["NameOftheSGH"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NoOfMembers"].ToString()))
                            {
                                model.SHGModel.NoOfMembers = Convert.ToInt32(dr["NoOfMembers"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["NameOftheSGH"].ToString()))
                            {
                                model.SHGModel.NameOftheSGH = dr["NameOftheSGH"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CertificationGrade"].ToString()))
                            {
                                model.SHGModel.CertificationGrade = dr["CertificationGrade"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DatetofIssue"].ToString()))
                            {
                                model.SHGModel.DatetofIssue = dr["DatetofIssue"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BankAccountNumber"].ToString()))
                            {
                                model.SHGModel.BankAccountNumber = dr["BankAccountNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DateOFOpeningOfBankAccount"].ToString()))
                            {
                                model.SHGModel.DateOFOpeningOfBankAccount = dr["DateOFOpeningOfBankAccount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsGroupReccomended"].ToString()))
                            {
                                model.SHGModel.IsGroupReccomended = dr["IsGroupReccomended"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AcitivityforWhichFinancial"].ToString()))
                            {
                                model.SHGModel.AcitivityforWhichFinancial = dr["AcitivityforWhichFinancial"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                            {
                                model.SHGModel.SkillRequirement = dr["SkillRequirement"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Year1"].ToString()))
                            {
                                model.SHGModel.Year1 = Convert.ToDecimal(dr["Year1"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Year1NetProfit"].ToString()))
                            {
                                model.SHGModel.Year1NetProfit = Convert.ToDecimal(dr["Year1NetProfit"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Year2"].ToString()))
                            {
                                model.SHGModel.Year2 = Convert.ToDecimal(dr["Year2"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Year2NetProfit"].ToString()))
                            {
                                model.SHGModel.Year2NetProfit = Convert.ToDecimal(dr["Year2NetProfit"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Year3"].ToString()))
                            {
                                model.SHGModel.Year3 = Convert.ToDecimal(dr["Year3"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Year3NetProfit"].ToString()))
                            {
                                model.SHGModel.Year3NetProfit = Convert.ToDecimal(dr["Year3NetProfit"].ToString());
                            }
                        }
                    }
                    if (ds.Tables.Count > 27 && ds.Tables[27] != null)
                    {
                        model.SHGModel.SGHMemberDetailsList = new List<SGHMemberDetailsModel>();

                        foreach (DataRow dr in ds.Tables[27].Rows)
                        {
                            SGHMemberDetailsModel shg_member = new SGHMemberDetailsModel();

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                shg_member.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                shg_member.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SGHId"].ToString()))
                            {
                                shg_member.SGHId = Convert.ToInt32(dr["SGHId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                shg_member.FirstName = dr["FirstName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                shg_member.LastName = dr["LastName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                            {
                                shg_member.FathersName = dr["FathersName"]?.ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DOB"].ToString()))
                            {
                                shg_member.DOB = dr["DOB"]?.ToString() ?? "";
                            }

                            model.SHGModel.SGHMemberDetailsList.Add(shg_member);
                        }
                    }
                    if (ds.Tables.Count > 28 && ds.Tables[28] != null)
                    {
                        EDUModel model_edu = new EDUModel();

                        foreach (DataRow dr in ds.Tables[28].Rows)
                        {
                            #region EDUDetail_Read

                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model_edu.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model_edu.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Study"].ToString()))
                            {
                                model_edu.Study = dr["Study"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WhetherUnder"].ToString()))
                            {
                                model_edu.WhetherUnder = dr["WhetherUnder"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Course"].ToString()))
                            {
                                model_edu.Course = Convert.ToInt32(dr["Course"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CourseCategory"].ToString()))
                            {
                                model_edu.CourseCategory = Convert.ToInt32(dr["CourseCategory"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CourseDuration"].ToString()))
                            {
                                model_edu.CourseDuration = dr["CourseDuration"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AdmissionOfConfirmationYear"].ToString()))
                            {
                                model_edu.AdmissionOfConfirmationYear = dr["AdmissionOfConfirmationYear"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DateOfCommencementOfCourse"].ToString()))
                            {
                                model_edu.DateOfCommencementOfCourse = Convert.ToDateTime(dr["DateOfCommencementOfCourse"].ToString() ?? "");
                            }
                            if (!string.IsNullOrEmpty(dr["DateOfCompletionOfCourse"].ToString()))
                            {
                                model_edu.DateOfCompletionOfCourse = Convert.ToDateTime(dr["DateOfCompletionOfCourse"].ToString() ?? "");
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfTheCollege"].ToString()))
                            {
                                model_edu.NameOfTheCollege = dr["NameOfTheCollege"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApprovedBy"].ToString()))
                            {
                                model_edu.ApprovedBy = dr["ApprovedBy"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AddressOfTheInstitution"].ToString()))
                            {
                                model_edu.AddressOfTheInstitution = dr["AddressOfTheInstitution"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantAadharNumber"].ToString()))
                            {
                                model_edu.ApplicantAadharNumber = dr["ApplicantAadharNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantAadhar_Saved_FileName"].ToString()))
                            {
                                model_edu.ApplicantAadhar_Saved_FileName = dr["ApplicantAadhar_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantAadhar_Original_FileName"].ToString()))
                            {
                                model_edu.ApplicantAadhar_Original_FileName = dr["ApplicantAadhar_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantAadhar_FileExtention"].ToString()))
                            {
                                model_edu.ApplicantAadhar_FileExtention = dr["ApplicantAadhar_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantFamilyCardNumber"].ToString()))
                            {
                                model_edu.ApplicantFamilyCardNumber = dr["ApplicantFamilyCardNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_Saved_FileName"].ToString()))
                            {
                                model_edu.ApplicantFamilyCard_Saved_FileName = dr["ApplicantFamilyCard_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_Original_FileName"].ToString()))
                            {
                                model_edu.ApplicantFamilyCard_Original_FileName = dr["ApplicantFamilyCard_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_FileExtention"].ToString()))
                            {
                                model_edu.ApplicantFamilyCard_FileExtention = dr["ApplicantFamilyCard_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantVoterIdNumber"].ToString()))
                            {
                                model_edu.ApplicantVoterIdNumber = dr["ApplicantVoterIdNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantVoterId_Saved_FileName"].ToString()))
                            {
                                model_edu.ApplicantVoterId_Saved_FileName = dr["ApplicantVoterId_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantVoterId_Original_FileName"].ToString()))
                            {
                                model_edu.ApplicantVoterId_Original_FileName = dr["ApplicantVoterId_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantVoterId_FileExtention"].ToString()))
                            {
                                model_edu.ApplicantVoterId_FileExtention = dr["ApplicantVoterId_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantPANCardNumber"].ToString()))
                            {
                                model_edu.ApplicantPANCardNumber = dr["ApplicantPANCardNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantPANCard_Saved_FileName"].ToString()))
                            {
                                model_edu.ApplicantPANCard_Saved_FileName = dr["ApplicantPANCard_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantPANCard_Original_FileName"].ToString()))
                            {
                                model_edu.ApplicantPANCard_Original_FileName = dr["ApplicantPANCard_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantPANCard_FileExtention"].ToString()))
                            {
                                model_edu.ApplicantPANCard_FileExtention = dr["ApplicantPANCard_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SOBHTCCOCGHOIYPOE"].ToString()))
                            {
                                model_edu.SOBHTCCOCGHOIYPOE = dr["SOBHTCCOCGHOIYPOE"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ExpectedIncomePerMonth"].ToString()))
                            {
                                model_edu.ExpectedIncomePerMonth = dr["ExpectedIncomePerMonth"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AnticipatedExpensesPerMonth"].ToString()))
                            {
                                model_edu.AnticipatedExpensesPerMonth = dr["AnticipatedExpensesPerMonth"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AmountAvailableForRepaymentOfLoanPerMonth"].ToString()))
                            {
                                model_edu.AmountAvailableForRepaymentOfLoanPerMonth = dr["AmountAvailableForRepaymentOfLoanPerMonth"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RelationhipToApplicant"].ToString()))
                            {
                                model_edu.RelationhipToApplicant = dr["RelationhipToApplicant"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssFirstName"].ToString()))
                            {
                                model_edu.CoBorrowerssFirstName = dr["CoBorrowerssFirstName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssLastName"].ToString()))
                            {
                                model_edu.CoBorrowerssLastName = dr["CoBorrowerssLastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FatherName"].ToString()))
                            {
                                model_edu.FatherName = dr["FatherName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssCommunity"].ToString()))
                            {
                                model_edu.CoBorrowerssCommunity = Convert.ToInt32(dr["CoBorrowerssCommunity"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssCast"].ToString()))
                            {
                                model_edu.CoBorrowerssCast = Convert.ToInt32(dr["CoBorrowerssCast"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssMobile"].ToString()))
                            {
                                model_edu.CoBorrowerssMobile = dr["CoBorrowerssMobile"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssEmailId"].ToString()))
                            {
                                model_edu.CoBorrowerssEmailId = dr["CoBorrowerssEmailId"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssDOB"].ToString()))
                            {
                                model_edu.CoBorrowerssDOB = dr["CoBorrowerssDOB"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssAge"].ToString()))
                            {
                                model_edu.CoBorrowerssAge = dr["CoBorrowerssAge"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssGender"].ToString()))
                            {
                                model_edu.CoBorrowerssGender = dr["CoBorrowerssGender"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssStreet1"].ToString()))
                            {
                                model_edu.CoBorrowerssStreet1 = dr["CoBorrowerssStreet1"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssStreet2"].ToString()))
                            {
                                model_edu.CoBorrowerssStreet2 = dr["CoBorrowerssStreet2"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssVillageOrCity"].ToString()))
                            {
                                model_edu.CoBorrowerssVillageOrCity = dr["CoBorrowerssVillageOrCity"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssDistrict"].ToString()))
                            {
                                model_edu.CoBorrowerssDistrict = Convert.ToInt32(dr["CoBorrowerssDistrict"].ToString() ?? "0");
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssTaluk"].ToString()))
                            {
                                model_edu.CoBorrowerssTaluk = Convert.ToInt32(dr["CoBorrowerssTaluk"].ToString() ?? "0");
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssPincode"].ToString()))
                            {
                                model_edu.CoBorrowerssPincode = dr["CoBorrowerssPincode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantAadharNumber"].ToString()))
                            {
                                model_edu.CoApplicantAadharNumber = dr["CoApplicantAadharNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_Saved_FileName"].ToString()))
                            {
                                model_edu.CoApplicantAadhar_Saved_FileName = dr["CoApplicantAadhar_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_Original_FileName"].ToString()))
                            {
                                model_edu.CoApplicantAadhar_Original_FileName = dr["CoApplicantAadhar_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_FileExtention"].ToString()))
                            {
                                model_edu.CoApplicantAadhar_FileExtention = dr["CoApplicantAadhar_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCardNumber"].ToString()))
                            {
                                model_edu.CoApplicantFamilyCardNumber = dr["CoApplicantFamilyCardNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_Saved_FileName"].ToString()))
                            {
                                model_edu.CoApplicantFamilyCard_Saved_FileName = dr["CoApplicantFamilyCard_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_Original_FileName"].ToString()))
                            {
                                model_edu.CoApplicantFamilyCard_Original_FileName = dr["CoApplicantFamilyCard_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_FileExtention"].ToString()))
                            {
                                model_edu.CoApplicantFamilyCard_FileExtention = dr["CoApplicantFamilyCard_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantVoterIdNumber"].ToString()))
                            {
                                model_edu.CoApplicantVoterIdNumber = dr["CoApplicantVoterIdNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_Saved_FileName"].ToString()))
                            {
                                model_edu.CoApplicantVoterId_Saved_FileName = dr["CoApplicantVoterId_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_Original_FileName"].ToString()))
                            {
                                model_edu.CoApplicantVoterId_Original_FileName = dr["CoApplicantVoterId_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_FileExtention"].ToString()))
                            {
                                model_edu.CoApplicantVoterId_FileExtention = dr["CoApplicantVoterId_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantPANCardNumber"].ToString()))
                            {
                                model_edu.CoApplicantPANCardNumber = dr["CoApplicantPANCardNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_Saved_FileName"].ToString()))
                            {
                                model_edu.CoApplicantPANCard_Saved_FileName = dr["CoApplicantPANCard_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_Original_FileName"].ToString()))
                            {
                                model_edu.CoApplicantPANCard_Original_FileName = dr["CoApplicantPANCard_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_FileExtention"].ToString()))
                            {
                                model_edu.CoApplicantPANCard_FileExtention = dr["CoApplicantPANCard_FileExtention"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantOccupation"].ToString()))
                            {
                                model_edu.ApplicantOccupation = dr["ApplicantOccupation"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicantOccupationOthers"].ToString()))
                            {
                                model_edu.ApplicantOccupationOthers = dr["ApplicantOccupationOthers"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SelfEmployedOrProfession"].ToString()))
                            {
                                model_edu.SelfEmployedOrProfession = dr["SelfEmployedOrProfession"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SelfEmployedOrProfessionOthers"].ToString()))
                            {
                                model_edu.SelfEmployedOrProfessionOthers = dr["SelfEmployedOrProfessionOthers"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Salaried"].ToString()))
                            {
                                model_edu.Salaried = dr["Salaried"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SalariedOthers"].ToString()))
                            {
                                model_edu.SalariedOthers = dr["SalariedOthers"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AnnualIncomeFromAllSources"].ToString()))
                            {
                                model_edu.AnnualIncomeFromAllSources = dr["AnnualIncomeFromAllSources"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FamilyMembersIncomeOrEarnings"].ToString()))
                            {
                                model_edu.FamilyMembersIncomeOrEarnings = dr["FamilyMembersIncomeOrEarnings"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NoOfDepends"].ToString()))
                            {
                                model_edu.NoOfDepends = Convert.ToInt32(dr["NoOfDepends"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["StatusOfCurrentResidence"].ToString()))
                            {
                                model_edu.StatusOfCurrentResidence = dr["StatusOfCurrentResidence"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PresentBank"].ToString()))
                            {
                                model_edu.PresentBank = dr["PresentBank"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PresentBankBranch"].ToString()))
                            {
                                model_edu.PresentBankBranch = dr["PresentBankBranch"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PresentBankAccountNo"].ToString()))
                            {
                                model_edu.PresentBankAccountNo = dr["PresentBankAccountNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DetailOdEduLoneIfAnyAvailedAlready"].ToString()))
                            {
                                model_edu.DetailOdEduLoneIfAnyAvailedAlready = dr["DetailOdEduLoneIfAnyAvailedAlready"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_Name"].ToString()))
                            {
                                model_edu.Surety_Name = dr["Surety_Name"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_Age"].ToString()))
                            {
                                model_edu.Surety_Age = Convert.ToInt32(dr["Surety_Age"].ToString() ?? "0");
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_DoB"].ToString()))
                            {
                                model_edu.Surety_DoB = dr["Surety_DoB"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_Address"].ToString()))
                            {
                                model_edu.Surety_Address = dr["Surety_Address"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_Mobile"].ToString()))
                            {
                                model_edu.Surety_Mobile = dr["Surety_Mobile"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_Email"].ToString()))
                            {
                                model_edu.Surety_Email = dr["Surety_Email"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_Employed"].ToString()))
                            {
                                model_edu.Surety_Employed = dr["Surety_Employed"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_Designation"].ToString()))
                            {
                                model_edu.Surety_Designation = dr["Surety_Designation"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_WorkingAs"].ToString()))
                            {
                                model_edu.Surety_WorkingAs = dr["Surety_WorkingAs"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Surety_WorkPlaceAddress"].ToString()))
                            {
                                model_edu.Surety_WorkPlaceAddress = dr["Surety_WorkPlaceAddress"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["SuretyAadharNumber"].ToString()))
                            {
                                model_edu.SuretyAadharNumber = dr["SuretyAadharNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyAadhar_Saved_FileName"].ToString()))
                            {
                                model_edu.SuretyAadhar_Saved_FileName = dr["SuretyAadhar_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyAadhar_Original_FileName"].ToString()))
                            {
                                model_edu.SuretyAadhar_Original_FileName = dr["SuretyAadhar_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyAadhar_FileExtention"].ToString()))
                            {
                                model_edu.SuretyAadhar_FileExtention = dr["SuretyAadhar_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["SuretyPANCardNumber"].ToString()))
                            {
                                model_edu.SuretyPANCardNumber = dr["SuretyPANCardNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyPANCard_Saved_FileName"].ToString()))
                            {
                                model_edu.SuretyPANCard_Saved_FileName = dr["SuretyPANCard_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyPANCard_Original_FileName"].ToString()))
                            {
                                model_edu.SuretyPANCard_Original_FileName = dr["SuretyPANCard_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyPANCard_FileExtention"].ToString()))
                            {
                                model_edu.SuretyPANCard_FileExtention = dr["SuretyPANCard_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["SuretyPaySlip_Saved_FileName"].ToString()))
                            {
                                model_edu.SuretyPaySlip_Saved_FileName = dr["SuretyPaySlip_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyPaySlip_Original_FileName"].ToString()))
                            {
                                model_edu.SuretyPaySlip_Original_FileName = dr["SuretyPaySlip_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SuretyPaySlip_FileExtention"].ToString()))
                            {
                                model_edu.SuretyPaySlip_FileExtention = dr["SuretyPaySlip_FileExtention"].ToString() ?? "";
                            }


                            if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_Saved_FileName"].ToString()))
                            {
                                model_edu.AccreditationStatusOfUniversity_Saved_FileName = dr["AccreditationStatusOfUniversity_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_Original_FileName"].ToString()))
                            {
                                model_edu.AccreditationStatusOfUniversity_Original_FileName = dr["AccreditationStatusOfUniversity_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_FileExtention"].ToString()))
                            {
                                model_edu.AccreditationStatusOfUniversity_FileExtention = dr["AccreditationStatusOfUniversity_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_Saved_FileName"].ToString()))
                            {
                                model_edu.ConfirmationAdmission_Saved_FileName = dr["ConfirmationAdmission_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_Original_FileName"].ToString()))
                            {
                                model_edu.ConfirmationAdmission_Original_FileName = dr["ConfirmationAdmission_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_FileExtention"].ToString()))
                            {
                                model_edu.ConfirmationAdmission_FileExtention = dr["ConfirmationAdmission_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_Saved_FileName"].ToString()))
                            {
                                model_edu.AccreditationStatusOfTheCourse_Saved_FileName = dr["AccreditationStatusOfTheCourse_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_Original_FileName"].ToString()))
                            {
                                model_edu.AccreditationStatusOfTheCourse_Original_FileName = dr["AccreditationStatusOfTheCourse_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_FileExtention"].ToString()))
                            {
                                model_edu.AccreditationStatusOfTheCourse_FileExtention = dr["AccreditationStatusOfTheCourse_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["BonafideCertificate_Saved_FileName"].ToString()))
                            {
                                model_edu.BonafideCertificate_Saved_FileName = dr["BonafideCertificate_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BonafideCertificate_Original_FileName"].ToString()))
                            {
                                model_edu.BonafideCertificate_Original_FileName = dr["BonafideCertificate_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BonafideCertificate_FileExtention"].ToString()))
                            {
                                model_edu.BonafideCertificate_FileExtention = dr["BonafideCertificate_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Saved_FileName"].ToString()))
                            {
                                model_edu.FixedDepositDocument_Saved_FileName = dr["FixedDepositDocument_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Original_FileName"].ToString()))
                            {
                                model_edu.FixedDepositDocument_Original_FileName = dr["FixedDepositDocument_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FixedDepositDocument_FileExtention"].ToString()))
                            {
                                model_edu.FixedDepositDocument_FileExtention = dr["FixedDepositDocument_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Saved_FileName"].ToString()))
                            {
                                model_edu.CollateralSecurityDocument_Saved_FileName = dr["CollateralSecurityDocument_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Original_FileName"].ToString()))
                            {
                                model_edu.CollateralSecurityDocument_Original_FileName = dr["CollateralSecurityDocument_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_FileExtention"].ToString()))
                            {
                                model_edu.CollateralSecurityDocument_FileExtention = dr["CollateralSecurityDocument_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Saved_FileName"].ToString()))
                            {
                                model_edu.InsuranceWithStudent_Saved_FileName = dr["InsuranceWithStudent_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Original_FileName"].ToString()))
                            {
                                model_edu.InsuranceWithStudent_Original_FileName = dr["InsuranceWithStudent_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_FileExtention"].ToString()))
                            {
                                model_edu.InsuranceWithStudent_FileExtention = dr["InsuranceWithStudent_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Saved_FileName"].ToString()))
                            {
                                model_edu.ParentAggrementExecuted_Saved_FileName = dr["ParentAggrementExecuted_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Original_FileName"].ToString()))
                            {
                                model_edu.ParentAggrementExecuted_Original_FileName = dr["ParentAggrementExecuted_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_FileExtention"].ToString()))
                            {
                                model_edu.ParentAggrementExecuted_FileExtention = dr["ParentAggrementExecuted_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Saved_FileName"].ToString()))
                            {
                                model_edu.InsuranceWithStudent_Saved_FileName = dr["InsuranceWithStudent_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Original_FileName"].ToString()))
                            {
                                model_edu.InsuranceWithStudent_Original_FileName = dr["InsuranceWithStudent_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_FileExtention"].ToString()))
                            {
                                model_edu.InsuranceWithStudent_FileExtention = dr["InsuranceWithStudent_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Saved_FileName"].ToString()))
                            {
                                model_edu.ParentAggrementExecuted_Saved_FileName = dr["ParentAggrementExecuted_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Original_FileName"].ToString()))
                            {
                                model_edu.ParentAggrementExecuted_Original_FileName = dr["ParentAggrementExecuted_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_FileExtention"].ToString()))
                            {
                                model_edu.ParentAggrementExecuted_FileExtention = dr["ParentAggrementExecuted_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["FeesStructure_Saved_FileName"].ToString()))
                            {
                                model_edu.FeesStructure_Saved_FileName = dr["FeesStructure_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FeesStructure_Original_FileName"].ToString()))
                            {
                                model_edu.FeesStructure_Original_FileName = dr["FeesStructure_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FeesStructure_FileExtention"].ToString()))
                            {
                                model_edu.FeesStructure_FileExtention = dr["FeesStructure_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["LoanRequired_Saved_FileName"].ToString()))
                            {
                                model_edu.LoanRequired_Saved_FileName = dr["LoanRequired_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanRequired_Original_FileName"].ToString()))
                            {
                                model_edu.LoanRequired_Original_FileName = dr["LoanRequired_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanRequired_FileExtention"].ToString()))
                            {
                                model_edu.LoanRequired_FileExtention = dr["LoanRequired_FileExtention"].ToString() ?? "";
                            }


                            if (!string.IsNullOrEmpty(dr["FixedDepositOrCollateralSecurity"].ToString()))
                            {
                                model_edu.FixedDepositOrCollateralSecurity = dr["FixedDepositOrCollateralSecurity"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Installment"].ToString()))
                            {
                                model_edu.Installment = dr["Installment"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FDRNo"].ToString()))
                            {
                                model_edu.FDRNo = dr["FDRNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfBank"].ToString()))
                            {
                                model_edu.NameOfBank = dr["NameOfBank"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ValueOfLand"].ToString()))
                            {
                                model_edu.ValueOfLand = dr["ValueOfLand"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PropertyTitleToTAHDCORegNo"].ToString()))
                            {
                                model_edu.PropertyTitleToTAHDCORegNo = dr["PropertyTitleToTAHDCORegNo"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Saved_FileName"].ToString()))
                            {
                                model_edu.CollateralSecurityDocument_Saved_FileName = dr["CollateralSecurityDocument_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Original_FileName"].ToString()))
                            {
                                model_edu.CollateralSecurityDocument_Original_FileName = dr["CollateralSecurityDocument_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_FileExtention"].ToString()))
                            {
                                model_edu.CollateralSecurityDocument_FileExtention = dr["CollateralSecurityDocument_FileExtention"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Saved_FileName"].ToString()))
                            {
                                model_edu.FixedDepositDocument_Saved_FileName = dr["FixedDepositDocument_Saved_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Original_FileName"].ToString()))
                            {
                                model_edu.FixedDepositDocument_Original_FileName = dr["FixedDepositDocument_Original_FileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FixedDepositDocument_FileExtention"].ToString()))
                            {
                                model_edu.FixedDepositDocument_FileExtention = dr["FixedDepositDocument_FileExtention"].ToString() ?? "";
                            }

                            #endregion EDUDetail_Read
                        }

                        model.EDUModel = model_edu;
                    }

                }

                return model;
            }
        }
        public int SaveTnegaRequestLog(esevairefModel model)
        {

            MySqlParameter[] param = new MySqlParameter[]
           {
                new MySqlParameter("p_UserId", model.UserId ?? string.Empty),
                new MySqlParameter("p_Password", model.Password ?? string.Empty),
                new MySqlParameter("p_OprCode", model.OprCode ?? string.Empty),
                new MySqlParameter("p_UniqueId", model.UniqueId ?? string.Empty),
                new MySqlParameter("p_REQID", model.REQID ?? string.Empty),
                new MySqlParameter("p_ServiceID", model.ServiceID ?? string.Empty),
                new MySqlParameter("p_DepartmentID", model.DepartmentID ?? string.Empty),
                new MySqlParameter("p_CentreCode", model.CentreCode ?? string.Empty),
                new MySqlParameter("p_CentreType", model.CentreType ?? string.Empty),
                new MySqlParameter("p_Checksum", model.Checksum ?? string.Empty),
                new MySqlParameter("p_Service", model.Service ?? string.Empty),
                new MySqlParameter("p_ServiceCode", model.ServiceCode ?? string.Empty),
                new MySqlParameter("p_PaidAmount", model.PaidAmount ?? string.Empty),
                new MySqlParameter("p_UserCharge", model.UserCharge ?? string.Empty),
                new MySqlParameter("p_ApplicationReferenceNo", model.ApplicationReferenceNo ?? string.Empty),
                new MySqlParameter("p_CustomerName", model.CustomerName ?? string.Empty), 
                new MySqlParameter("p_CustomerContactNo", model.CustomerContactNo ?? string.Empty),
                new MySqlParameter("p_CenterType", model.CenterType ?? string.Empty),
                new MySqlParameter("p_TYPE", model.TYPE ?? string.Empty),
                new MySqlParameter("p_TRANNO", model.TRANNO ?? string.Empty),
                new MySqlParameter("p_PayMode", model.PayMode ?? string.Empty),
                new MySqlParameter("p_CreatedBy", model.ApplicationReferenceNo ?? string.Empty),
                new MySqlParameter("p_CreatedByUserName", model.CustomerName ?? string.Empty),
                new MySqlParameter("p_PaymentStatus", "0" ?? string.Empty)
           };

            string res = _mySqlHelper.ExecuteScalar("TnegaRequestLog_Save", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public async Task<Scheme_MasterDetails> GetMasterDetails(int MasterId)
        {
            Scheme_MasterDetails model = new Scheme_MasterDetails();

            string Query = @"SELECT Id,SchemeId,SchemeCode,SchemeName,TemporaryNumber,ApplicationNumber,
                            StatusCode, ParentId FROM scheme_masterdetails WHERE Id=" + MasterId + ";";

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
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = dr["SchemeName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TemporaryNumber"].ToString()))
                        {
                            model.TemporaryNumber = dr["TemporaryNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            model.ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            model.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                    }
                }
            }

            return model;
        }

        public async Task<int> SaveMasterDetails(Scheme_MasterDetails model)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pTemporaryPrefix", Value = Convert.ToString(model.TemporaryPrefix) },
                new MySqlParameter(){ ParameterName = "pTemporaryRunningNumber", Value = Convert.ToString(model.TemporaryRunningNumber) },
                new MySqlParameter(){ ParameterName = "pTemporaryNumber", Value = Convert.ToString(model.TemporaryNumber) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = Convert.ToString(model.SchemeId) },
                new MySqlParameter(){ ParameterName = "pSchemeCode", Value = Convert.ToString(model.SchemeCode) },
                new MySqlParameter(){ ParameterName = "pSchemeName", Value = Convert.ToString(model.SchemeName) },
                new MySqlParameter(){ ParameterName = "pPrefix", Value = Convert.ToString(model.Prefix) },
                new MySqlParameter(){ ParameterName = "pSuffix", Value = Convert.ToString(model.Suffix) },
                new MySqlParameter(){ ParameterName = "pApplicationRunningNumber", Value = Convert.ToString(model.ApplicationRunningNumber) },
                new MySqlParameter(){ ParameterName = "pApplicationNumber", Value = Convert.ToString(model.ApplicationNumber) },
                new MySqlParameter(){ ParameterName = "pStatusCode", Value = Convert.ToString(model.StatusCode) },
                new MySqlParameter(){ ParameterName = "pIsSubmitted", Value =  Convert.ToInt32( model.IsSubmitted) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now },
                new MySqlParameter(){ ParameterName = "pDistrictId", Value = model.DistrictId_temp },
                new MySqlParameter(){ ParameterName = "pParentId", Value = model.ParentId },
                new MySqlParameter(){ ParameterName = "pValidationGuid", Value = model.ValidationGuid }
              };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveMasterDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);

        }
        public int SaveGeneralDetails(Scheme_DetailsModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pGeneralDetailId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pFirstName", Value = Convert.ToString(model.FirstName) },
                new MySqlParameter(){ ParameterName = "pLastName", Value = Convert.ToString(model.LastName) },
                new MySqlParameter(){ ParameterName = "pFathersName", Value = Convert.ToString(model.FathersName) },
                new MySqlParameter(){ ParameterName = "pCaste", Value = Convert.ToString(model.Caste) },
                new MySqlParameter(){ ParameterName = "pSubCaste", Value = Convert.ToString(model.SubCaste) },
                new MySqlParameter(){ ParameterName = "pMobile", Value = Convert.ToString(model.Mobile) },
                new MySqlParameter(){ ParameterName = "pAlternateMobile", Value = Convert.ToString(model.AlternateMobile) },
                new MySqlParameter(){ ParameterName = "pEmalId", Value = Convert.ToString(model.EmalId) },
                new MySqlParameter(){ ParameterName = "pEducationalQualification", Value = Convert.ToString(model.EducationalQualification) },
                new MySqlParameter(){ ParameterName = "pEducationIds", Value =  model.Educations},
                new MySqlParameter(){ ParameterName = "pDepartmentName", Value = Convert.ToString(model.DepartmentName) },
                new MySqlParameter(){ ParameterName = "pDifferentialAbilityIds", Value = model.DifferentialAbilities },
                new MySqlParameter(){ ParameterName = "pIsMemberInSGH", Value = Convert.ToString(model.IsMemberInSGH) },

                new MySqlParameter(){ ParameterName = "pDistrictId", Value = Convert.ToString(model.DistrictId) },
                new MySqlParameter(){ ParameterName = "pTalukId", Value = Convert.ToString(model.TalukId) },
                new MySqlParameter(){ ParameterName = "pVillage", Value = Convert.ToString(model.Village) },
                new MySqlParameter(){ ParameterName = "pStreet1", Value = Convert.ToString(model.Street1) },
                new MySqlParameter(){ ParameterName = "pStreet2", Value = Convert.ToString(model.Street2) },
                new MySqlParameter(){ ParameterName = "pPincode", Value = Convert.ToString(model.Pincode) },

                new MySqlParameter(){ ParameterName = "pSameAsPermenentAddress", Value = Convert.ToInt32(model.SameAsPermenentAddress) },

                new MySqlParameter(){ ParameterName = "pPresent_DistrictId", Value = Convert.ToString(model.Present_DistrictId) },
                new MySqlParameter(){ ParameterName = "pPresent_TalukId", Value = Convert.ToString(model.Present_TalukId) },
                new MySqlParameter(){ ParameterName = "pPresent_Village", Value = Convert.ToString(model.Present_Village) },
                new MySqlParameter(){ ParameterName = "pPresent_Street1", Value = Convert.ToString(model.Present_Street1) },
                new MySqlParameter(){ ParameterName = "pPresent_Street2", Value = Convert.ToString(model.Present_Street2) },
                new MySqlParameter(){ ParameterName = "pPresent_Pincode", Value = Convert.ToString(model.Present_Pincode) },

                new MySqlParameter(){ ParameterName = "pLocationId", Value = Convert.ToString(model.LocationId) },
                new MySqlParameter(){ ParameterName = "pLocalBody", Value = Convert.ToString(model.LocalBody) },
                new MySqlParameter(){ ParameterName = "pBlockId", Value = Convert.ToString(model.BlockId) },
                new MySqlParameter(){ ParameterName = "pVillagePanchayatId", Value = Convert.ToString(model.VillagePanchayatId) },
                new MySqlParameter(){ ParameterName = "pMunicipalityId", Value = Convert.ToString(model.MunicipalityId) },
                new MySqlParameter(){ ParameterName = "pCorporationId", Value = Convert.ToString(model.CorporationId) },
                new MySqlParameter(){ ParameterName = "pTownPanchayatId", Value = Convert.ToString(model.TownPanchayatId) },
                new MySqlParameter(){ ParameterName = "pWardId", Value = Convert.ToString(model.WardId ?? 0) },
                new MySqlParameter(){ ParameterName = "pAssemblyConstitutionId", Value = Convert.ToString(model.AssemblyConstitutionId) },
                new MySqlParameter(){ ParameterName = "pParliamentaryConstitutionId", Value = Convert.ToString(model.ParliamentaryConstitutionId) },
                new MySqlParameter(){ ParameterName = "pAadharNumber", Value = Convert.ToString(model.AadharNumber) },
                new MySqlParameter(){ ParameterName = "pFamilyCardNumber", Value = Convert.ToString(model.FamilyCardNumber) },
                new MySqlParameter(){ ParameterName = "pVoterId", Value = Convert.ToString(model.VoterId) },
                new MySqlParameter(){ ParameterName = "pEBNo", Value = Convert.ToString(model.EBNo) },
                new MySqlParameter(){ ParameterName = "pPANNumber", Value = Convert.ToString(model.PANNumber) },
                new MySqlParameter(){ ParameterName = "pOccupation", Value = Convert.ToString(model.Occupation) },
                new MySqlParameter(){ ParameterName = "pAnnualIncome", Value = Convert.ToString(model.AnnualIncome) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now },

                new MySqlParameter(){ ParameterName = "pGender", Value = model.Gender },
                new MySqlParameter(){ ParameterName = "pReligion", Value = model.Religion },
                new MySqlParameter(){ ParameterName = "pIsSanitaryworker", Value = model.IsSanitaryworker },
                new MySqlParameter(){ ParameterName = "pIsAvailedAnyAssistance", Value = model.IsAvailedAnyAssistance },
                new MySqlParameter(){ ParameterName = "pRefNo", Value = model.RefNo },

                new MySqlParameter(){ ParameterName = "pAge", Value = model.Age },
                new MySqlParameter(){ ParameterName = "pDateofBirth", Value = model.DateofBirth },
                new MySqlParameter(){ ParameterName = "pNoOfMembersinSHG", Value = model.NoOfMembersinSHG },
                new MySqlParameter(){ ParameterName = "pMakkaludanMudhalvar", Value = model.MakkaludanMudhalvar },
                new MySqlParameter(){ ParameterName = "pTncwwb", Value = Convert.ToString(model.Tncwwb) },
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveGeneralDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveTermsAndConditions(Scheme_TermsandConditions model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pTermsandConditionId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pUserId", Value = Convert.ToString(model.UserId) },
                new MySqlParameter(){ ParameterName = "pIsAgreed", Value = model.IsAgreed },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
                 };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveTermsAndConditions", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveApprovalStatus(Scheme_ApprovalDetails model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pApprovalDetailsId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = Convert.ToString(model.SchemeId) },
                new MySqlParameter(){ ParameterName = "pStatus", Value = Convert.ToString(model.Status) },
                new MySqlParameter(){ ParameterName = "pStatusCodeFrom", Value = model.StatusCodeFrom },
                new MySqlParameter(){ ParameterName = "pStatusCodeTo", Value = model.StatusCodeTo },
                new MySqlParameter(){ ParameterName = "pApprovalComment", Value = model.ApprovalComment },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = model.CreatedBy },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now },
                new MySqlParameter(){ ParameterName = "pReason", Value = model.Reason },

                new MySqlParameter(){ ParameterName = "pSavedFileName", Value = model.SavedFileName },
                new MySqlParameter(){ ParameterName = "pOriginalFileName", Value = model.OriginalFileName },
                new MySqlParameter(){ ParameterName = "pFileType", Value = model.FileType },
                new MySqlParameter(){ ParameterName = "pValidationCheck", Value = model.ValidationCheck },
                new MySqlParameter(){ ParameterName = "pIsBulkApproval", Value = model.IsBulkApproval },
                 };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveApprovalDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public List<Scheme_ApprovalDocument> GetApprovalDocumentConfig(int SchemeId, string StatusCode)
        {
            List<Scheme_ApprovalDocument> list = new List<Scheme_ApprovalDocument>();

            if (SchemeId <= 0 || string.IsNullOrEmpty(StatusCode))
            {
                return list;
            }

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = SchemeId },
                new MySqlParameter(){ ParameterName = "pStatusCode", Value = StatusCode },
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetApprovalDocumentConfig", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Scheme_ApprovalDocument model = new Scheme_ApprovalDocument();

                        if (!string.IsNullOrEmpty(dr["DocumentCode"].ToString()))
                        {
                            model.DocumentCode = dr["DocumentCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentName"].ToString()))
                        {
                            model.DocumentName = dr["DocumentName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentNameTa"].ToString()))
                        {
                            model.DocumentNameTa = dr["DocumentNameTa"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                        {
                            model.IsRequired = Convert.ToBoolean(dr["IsRequired"]);
                        }
                        if (!string.IsNullOrEmpty(dr["NeedGeoLocation"].ToString()))
                        {
                            model.NeedGeoLocation = Convert.ToBoolean(dr["NeedGeoLocation"]);
                        }
                        if (!string.IsNullOrEmpty(dr["AllowedExtensions"].ToString()))
                        {
                            model.AllowedExtensions = dr["AllowedExtensions"].ToString() ?? ".pdf,.png,.jpg,.jpeg";
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }

        public int GetLastApprovalCommentId(int MasterId)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = MasterId }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_GetLastApprovalCommentId", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public int SaveApprovalDocument(Scheme_ApprovalDocument model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pApprovalCommentId", Value = model.ApprovalCommentId },
                new MySqlParameter(){ ParameterName = "pMasterId", Value = model.MasterId },
                new MySqlParameter(){ ParameterName = "pDocumentCode", Value = model.DocumentCode },
                new MySqlParameter(){ ParameterName = "pDocumentName", Value = model.DocumentName },
                new MySqlParameter(){ ParameterName = "pSavedFileName", Value = model.SavedFileName },
                new MySqlParameter(){ ParameterName = "pOriginalFileName", Value = model.OriginalFileName },
                new MySqlParameter(){ ParameterName = "pFileType", Value = model.FileType },
                new MySqlParameter(){ ParameterName = "pHasGeoLocation", Value = model.HasGeoLocation },
                new MySqlParameter(){ ParameterName = "pGeoLocationAddress", Value = model.GeoLocationAddress ?? "" },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = model.CreatedBy },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
                 };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveApprovalDocument", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public List<Scheme_ApprovalDocument> GetApprovalDocumentsByMasterId(int MasterId)
        {
            List<Scheme_ApprovalDocument> list = new List<Scheme_ApprovalDocument>();

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = MasterId },
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetApprovalDocumentsByMasterId", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Scheme_ApprovalDocument model = new Scheme_ApprovalDocument();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ApprovalCommentId"].ToString()))
                        {
                            model.ApprovalCommentId = Convert.ToInt32(dr["ApprovalCommentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentCode"].ToString()))
                        {
                            model.DocumentCode = dr["DocumentCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentName"].ToString()))
                        {
                            model.DocumentName = dr["DocumentName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                        {
                            model.SavedFileName = dr["SavedFileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                        {
                            model.OriginalFileName = dr["OriginalFileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FileType"].ToString()))
                        {
                            model.FileType = dr["FileType"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["HasGeoLocation"].ToString()))
                        {
                            model.HasGeoLocation = Convert.ToBoolean(dr["HasGeoLocation"]);
                        }
                        if (!string.IsNullOrEmpty(dr["GeoLocationAddress"].ToString()))
                        {
                            model.GeoLocationAddress = dr["GeoLocationAddress"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }
        public int SaveTradeDetails(Scheme_TradeDetails model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pTradeDetailsId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pTradeId", Value = Convert.ToString(model.TradeId) },
                new MySqlParameter(){ ParameterName = "pDomainId", Value = Convert.ToString(model.DomainId) },
                new MySqlParameter(){ ParameterName = "pSubDomainId", Value = Convert.ToString(model.SubDomainId) },
                new MySqlParameter(){ ParameterName = "pSubDomainOthers", Value = Convert.ToString(model.SubDomainOthers) },
                new MySqlParameter(){ ParameterName = "pActivityId", Value = Convert.ToString(model.ActivityId) },
                new MySqlParameter(){ ParameterName = "pActivityOthers", Value = Convert.ToString(model.ActivityOthers) },
                new MySqlParameter(){ ParameterName = "pProjectCost", Value = Convert.ToString(model.ProjectCost) },
                new MySqlParameter(){ ParameterName = "pCostofFixedAssets", Value = Convert.ToString(model.CostofFixedAssets) },
                new MySqlParameter(){ ParameterName = "pCostOfLandBuildingRawMaterial", Value = Convert.ToString(model.CostOfLandBuildingRawMaterial) },
                new MySqlParameter(){ ParameterName = "pCostOfMachinery", Value = Convert.ToString(model.CostOfMachinery) },
                new MySqlParameter(){ ParameterName = "pMiscellaneousCost", Value = Convert.ToString(model.MiscellaneousCost) },
                new MySqlParameter(){ ParameterName = "pWorkingCapital", Value = Convert.ToString(model.WorkingCapital) },
                new MySqlParameter(){ ParameterName = "pTotal", Value = Convert.ToString(model.Total) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now },

                new MySqlParameter(){ ParameterName = "pTradeLocation_DistrictId", Value = Convert.ToString(model.TradeLocation_DistrictId) },
                new MySqlParameter(){ ParameterName = "pTradeLocation_TalukId", Value = Convert.ToString(model.TradeLocation_TalukId) },
                new MySqlParameter(){ ParameterName = "pTradeLocation_Village", Value = Convert.ToString(model.TradeLocation_Village) },
                new MySqlParameter(){ ParameterName = "pTradeLocation_Street1", Value = Convert.ToString(model.TradeLocation_Street1) },
                new MySqlParameter(){ ParameterName = "pTradeLocation_Street2", Value = Convert.ToString(model.TradeLocation_Street2) },
                new MySqlParameter(){ ParameterName = "pTradeLocation_Pincode", Value = Convert.ToString(model.TradeLocation_Pincode) },

                new MySqlParameter(){ ParameterName = "pSkillRequirement", Value = Convert.ToString(model.SkillRequirement) },

                new MySqlParameter(){ ParameterName = "pIsTrainedUnderNSKFDC", Value = Convert.ToString(model.IsTrainedUnderNSKFDC) },
                new MySqlParameter(){ ParameterName = "pBeneficiaryCategory", Value = Convert.ToString(model.BeneficiaryCategory) },
                new MySqlParameter(){ ParameterName = "pMSIdNo", Value = Convert.ToString(model.MSIdNo) },
                new MySqlParameter(){ ParameterName = "pRelationWithSafaiKaramachari", Value = Convert.ToString(model.RelationWithSafaiKaramachari) },
                new MySqlParameter(){ ParameterName = "pPreviousNSKFDCLoanDetails", Value = Convert.ToString(model.PreviousNSKFDCLoanDetails) },
                new MySqlParameter(){ ParameterName = "pPreviousNSKFDCLoanAvailedFor", Value = Convert.ToString(model.PreviousNSKFDCLoanAvailedFor) },
                new MySqlParameter(){ ParameterName = "pPreviousNSKFDCLoanTradeAndYear", Value = Convert.ToString(model.PreviousNSKFDCLoanTradeAndYear) },
                new MySqlParameter(){ ParameterName = "pPreviousNSKFDCLoanAmount", Value = Convert.ToString(model.PreviousNSKFDCLoanAmount) },
                new MySqlParameter(){ ParameterName = "pNameOfTheOrganizationApplicantWorking", Value = Convert.ToString(model.NameOfTheOrganizationApplicantWorking) },
                new MySqlParameter(){ ParameterName = "pWorkingOrganizationAddress", Value = Convert.ToString(model.WorkingOrganizationAddress) },
                new MySqlParameter(){ ParameterName = "pIsPriorExperienceInRelevantField", Value = Convert.ToString(model.IsPriorExperienceInRelevantField) }

                 };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveEDPDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveDocumentDetails(Scheme_DocumentDetails model)
        {
            DateTime IssueDate = DateTime.TryParseExact(
                model.IssueDate,
                new[] { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedIssueDate)
                ? parsedIssueDate
                : DateTime.Now;

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pDocumentDetailId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pDocumentCategoryId", Value = Convert.ToString(model.DocumentCategoryId) },
                new MySqlParameter(){ ParameterName = "pDocumentId", Value = Convert.ToString(model.DocumentId ?? 0) },
                new MySqlParameter(){ ParameterName = "pIsRequired", Value = Convert.ToBoolean(model.IsRequired) },
                new MySqlParameter(){ ParameterName = "pDocumentType", Value = Convert.ToString(model.DocumentType) },
                new MySqlParameter(){ ParameterName = "pDocOrCertNumber", Value = Convert.ToString(model.DocOrCertNumber) },
                new MySqlParameter(){ ParameterName = "pIssueAuthority", Value = Convert.ToString(model.IssueAuthority) },
                new MySqlParameter(){ ParameterName = "pIssueDate", Value = IssueDate },
                new MySqlParameter(){ ParameterName = "pOriginalFileName", Value = Convert.ToString(model.OriginalFileName) },
                new MySqlParameter(){ ParameterName = "pSavedFileName", Value = Convert.ToString(model.SavedFileName) },
                new MySqlParameter(){ ParameterName = "pDocumentGroup", Value = Convert.ToString(model.DocumentType) },
                new MySqlParameter(){ ParameterName = "pFileType", Value = Convert.ToString(model.FileType) },
                new MySqlParameter(){ ParameterName = "pMemberId", Value = Convert.ToString(model.MemberId) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
                 };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveDocumentDetails", CommandType.StoredProcedure, param);

            int.TryParse(res, out int documentDetailId);
            return documentDetailId;
        }
        public bool saveChangesToReport(int id)
        {

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(id) },
                 };
            return _mySqlHelper.ExecuteNonQuery("Generate_ApplicationInfoReport", CommandType.StoredProcedure, param);
        }
        public int SaveCostDetails(Scheme_EDP_CostDetails model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pCostDetailsId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pFinance_PromotorsCost", Value = Convert.ToString(model.Finance_PromotorsCost) },
                new MySqlParameter(){ ParameterName = "pFinance_Loan", Value = Convert.ToString(model.Finance_Loan) },
                new MySqlParameter(){ ParameterName = "pFinance_Total", Value = Convert.ToString(model.Finance_Total) },
                new MySqlParameter(){ ParameterName = "pAccountNumber", Value = Convert.ToString(model.AccountNumber) },
                new MySqlParameter(){ ParameterName = "pBankId", Value = Convert.ToString(model.BankId) },
                new MySqlParameter(){ ParameterName = "pBranchId", Value = Convert.ToString(model.BranchId) },
                new MySqlParameter(){ ParameterName = "pIFSC", Value = Convert.ToString(model.IFSC) },
                new MySqlParameter(){ ParameterName = "pBranchAddress", Value = Convert.ToString(model.BranchAddress) },
                new MySqlParameter(){ ParameterName = "pProjectOrQuotationAmount", Value = Convert.ToString(model.ProjectOrQuotationAmount ?? 0) },
                new MySqlParameter(){ ParameterName = "pDate", Value = DateTime.Now  },
                new MySqlParameter(){ ParameterName = "pAuthority", Value = Convert.ToString(model.Authority) },
                new MySqlParameter(){ ParameterName = "pCompanyName", Value = Convert.ToString(model.CompanyName) },
                new MySqlParameter(){ ParameterName = "pCompanyGST", Value = Convert.ToString(model.CompanyGST) },
                new MySqlParameter(){ ParameterName = "pAmount", Value = Convert.ToString(model.Amount) },
                new MySqlParameter(){ ParameterName = "pMarginMoneyLoan", Value = Convert.ToString(model.MarginMoneyLoan) },
                new MySqlParameter(){ ParameterName = "pNSDFC", Value = Convert.ToString(model.NSDFC) },
                new MySqlParameter(){ ParameterName = "pNSTFDC", Value = Convert.ToString(model.NSTFDC) },
                new MySqlParameter(){ ParameterName = "pNSKFDC", Value = Convert.ToString(model.NSKFDC) },

                new MySqlParameter(){ ParameterName = "pTINNo", Value = Convert.ToString(model.TINNo) },
                new MySqlParameter(){ ParameterName = "pSalesRevenue", Value = Convert.ToString(model.SalesRevenue) },
                new MySqlParameter(){ ParameterName = "pExpenditureForNormalYearOfOpre", Value = Convert.ToString(model.ExpenditureForNormalYearOfOpre) },
                new MySqlParameter(){ ParameterName = "pSkillRequirement", Value = Convert.ToString(model.SkillRequirement) },
                new MySqlParameter(){ ParameterName = "pRawMaterialRequirment", Value = Convert.ToString(model.RawMaterialRequirment) },
                new MySqlParameter(){ ParameterName = "pPowerRequirment", Value = Convert.ToString(model.PowerRequirment) },

                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now },
                new MySqlParameter(){ ParameterName = "pSubsidyAmount", Value = Convert.ToString(model.SubsidyCost) },

                new MySqlParameter(){ ParameterName = "pQuotationFile_Saved_FileName", Value =model.QuotationFile_Saved_FileName },
                new MySqlParameter(){ ParameterName = "pQuotationFile_Original_FileName", Value =model.QuotationFile_Original_FileName },
                new MySqlParameter(){ ParameterName = "pQuotationFile_FileExtention", Value =model.QuotationFile_FileExtention },

               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveCostDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveLPDetails(LPModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "plpId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pDetailsOfLandOwner", Value = Convert.ToString(model.DetailsOfLandOwner) },
                new MySqlParameter(){ ParameterName = "pClassificationOfLand", Value = Convert.ToInt32(model.ClassificationOfLand) },
                new MySqlParameter(){ ParameterName = "pDistrict", Value = Convert.ToString(model.District) },
                new MySqlParameter(){ ParameterName = "pTaluk", Value = Convert.ToString(model.Taluk) },
                new MySqlParameter(){ ParameterName = "pVillage", Value = Convert.ToString(model.Village) },
                new MySqlParameter(){ ParameterName = "pSurveyNumber", Value = Convert.ToString(model.SurveyNumber) },
                new MySqlParameter(){ ParameterName = "pExtend", Value = Convert.ToString(model.Extend) },
                new MySqlParameter(){ ParameterName = "pDetailsOfDevelopmentActivities", Value = Convert.ToString(model.DetailsOfDevelopmentActivities) },
                new MySqlParameter(){ ParameterName = "pOwnerName", Value = Convert.ToString(model.OwnerName) },
                new MySqlParameter(){ ParameterName = "pStreet1", Value = Convert.ToString(model.Street1) },
                new MySqlParameter(){ ParameterName = "pStreet2", Value = Convert.ToString(model.Street2) },
                new MySqlParameter(){ ParameterName = "pVillageOrCity", Value = Convert.ToString(model.VillageOrCity) },
                new MySqlParameter(){ ParameterName = "pOwnerVillage", Value = Convert.ToString(model.OwnerVillage) },
                new MySqlParameter(){ ParameterName = "pOwnerSurveyNumber", Value = Convert.ToString(model.OwnerSurveyNumber) },
                new MySqlParameter(){ ParameterName = "pOwnerDistrict", Value = Convert.ToString(model.OwnerDistrict) },
                new MySqlParameter(){ ParameterName = "pOwnerTaluk", Value = Convert.ToString(model.OwnerTaluk) },
                new MySqlParameter(){ ParameterName = "pPincode", Value = Convert.ToString(model.Pincode) },
                new MySqlParameter(){ ParameterName = "pProjectCost", Value = Convert.ToString(model.ProjectCost) },
                new MySqlParameter(){ ParameterName = "pGuidelineValue", Value = model.GuidelineValue ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pMarketValue", Value = model.MarketValue ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pFairValue", Value = model.FairValue ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pForcedValue", Value = model.ForcedValue ?? (object)DBNull.Value },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveLPDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveFtpsDetails(FTPSModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pftpsId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSurveyNumber", Value = Convert.ToString(model.SurveyNumber) },
                new MySqlParameter(){ ParameterName = "pLandPattaNo", Value = Convert.ToString(model.LandPattaNo) },
                new MySqlParameter(){ ParameterName = "pWellOrBoreWell", Value = Convert.ToString(model.WellOrBoreWell) },
                new MySqlParameter(){ ParameterName = "pEBRegistrationNumber", Value = Convert.ToString(model.EBRegistrationNumber) },
                new MySqlParameter(){ ParameterName = "pAreaEBOfficeApplicantRegistered", Value = Convert.ToString(model.AreaEBOfficeApplicantRegistered) },
                new MySqlParameter(){ ParameterName = "pWaitingListNumber", Value = Convert.ToString(model.WaitingListNumber) },
                new MySqlParameter(){ ParameterName = "pConcernEBOffice", Value = Convert.ToString(model.ConcernEBOffice) },
                new MySqlParameter(){ ParameterName = "pEBLoadApplied", Value =Convert.ToString(model.EBLoadApplied) },
                new MySqlParameter(){ ParameterName = "pNameOfTheVillageEBConnection", Value = Convert.ToString(model.NameOfTheVillageEBConnection) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveFTPSDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveSGHDetails(SHGModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "pshgId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pNameOftheSGH", Value = Convert.ToString(model.NameOftheSGH) },
                new MySqlParameter(){ ParameterName = "pNoOfMembers", Value = Convert.ToString(model.NoOfMembers) },
                new MySqlParameter(){ ParameterName = "pCertificationGrade", Value = Convert.ToString(model.CertificationGrade) },
                new MySqlParameter(){ ParameterName = "pDatetofIssue", Value = Convert.ToString(model.DatetofIssue) },
                new MySqlParameter(){ ParameterName = "pBankAccountNumber", Value = Convert.ToString(model.BankAccountNumber) },
                new MySqlParameter(){ ParameterName = "pDateOFOpeningOfBankAccount", Value = Convert.ToString(model.DateOFOpeningOfBankAccount) },
                new MySqlParameter(){ ParameterName = "pIsGroupReccomended", Value = Convert.ToString(model.IsGroupReccomended) },
                new MySqlParameter(){ ParameterName = "pAcitivityforWhichFinancial", Value = Convert.ToString(model.AcitivityforWhichFinancial) },

                new MySqlParameter(){ ParameterName = "pSkillRequirement", Value = Convert.ToString(model.SkillRequirement) },
                new MySqlParameter(){ ParameterName = "pYear1", Value = Convert.ToString(model.Year1) },
                new MySqlParameter(){ ParameterName = "pYear1NetProfit", Value = Convert.ToString(model.Year1NetProfit) },
                new MySqlParameter(){ ParameterName = "pYear2", Value = Convert.ToString(model.Year2) },
                new MySqlParameter(){ ParameterName = "pYear2NetProfit", Value = Convert.ToString(model.Year2NetProfit) },
                new MySqlParameter(){ ParameterName = "pYear3", Value = Convert.ToString(model.Year3) },
                new MySqlParameter(){ ParameterName = "pYear3NetProfit", Value = Convert.ToString(model.Year3NetProfit) },

                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId },
                new MySqlParameter(){ ParameterName = "pSavedDate", Value = DateTime.Now }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveSHGDetails", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public int SaveEDUDetails(EDUModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_Id", Value = model.Id },
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = model.MasterId },
                new MySqlParameter(){ ParameterName = "p_Study", Value = model.Study },
                new MySqlParameter(){ ParameterName = "p_WhetherUnder", Value = model.WhetherUnder },
                new MySqlParameter(){ ParameterName = "p_Course", Value = model.Course },
                new MySqlParameter(){ ParameterName = "p_CourseCategory", Value = model.CourseCategory },
                new MySqlParameter(){ ParameterName = "p_CourseDuration", Value = model.CourseDuration },
                new MySqlParameter(){ ParameterName = "p_AdmissionOfConfirmationYear", Value = model.AdmissionOfConfirmationYear },
                new MySqlParameter(){ ParameterName = "p_DateOfCommencementOfCourse", Value = model.DateOfCommencementOfCourse },
                new MySqlParameter(){ ParameterName = "p_DateOfCompletionOfCourse", Value = model.DateOfCompletionOfCourse },
                new MySqlParameter(){ ParameterName = "p_NameOfTheCollege", Value =  model.NameOfTheCollege },
                new MySqlParameter(){ ParameterName = "p_ApprovedBy", Value = model.ApprovedBy },
                new MySqlParameter(){ ParameterName = "p_AddressOfTheInstitution", Value = model.AddressOfTheInstitution },
                new MySqlParameter(){ ParameterName = "p_ApplicantAadharNumber", Value = model.ApplicantAadharNumber },
                new MySqlParameter(){ ParameterName = "p_ApplicantFamilyCardNumber", Value = model.ApplicantFamilyCardNumber },
                new MySqlParameter(){ ParameterName = "p_ApplicantVoterIdNumber", Value = model.ApplicantVoterIdNumber },
                new MySqlParameter(){ ParameterName = "p_ApplicantPANCardNumber", Value = model.ApplicantPANCardNumber },
                new MySqlParameter(){ ParameterName = "p_SOBHTCCOCGHOIYPOE", Value = model.SOBHTCCOCGHOIYPOE },
                new MySqlParameter(){ ParameterName = "p_ExpectedIncomePerMonth", Value = model.ExpectedIncomePerMonth },
                new MySqlParameter(){ ParameterName = "p_AnticipatedExpensesPerMonth", Value = model.AnticipatedExpensesPerMonth },
                new MySqlParameter(){ ParameterName = "p_AmountAvailableForRepaymentOfLoanPerMonth", Value = model.AmountAvailableForRepaymentOfLoanPerMonth },
                new MySqlParameter(){ ParameterName = "p_RelationhipToApplicant", Value = model.RelationhipToApplicant },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssFirstName", Value = model.CoBorrowerssFirstName },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssLastName", Value = model.CoBorrowerssLastName },
                new MySqlParameter(){ ParameterName = "p_FatherName", Value = model.FatherName },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssCommunity", Value = model.CoBorrowerssCommunity },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssCast", Value = model.CoBorrowerssCast },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssMobile", Value = model.CoBorrowerssMobile },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssEmailId", Value = model.CoBorrowerssEmailId },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssDOB", Value = model.CoBorrowerssDOB },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssAge", Value = model.CoBorrowerssAge },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssGender", Value = model.CoBorrowerssGender },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssStreet1", Value = model.CoBorrowerssStreet1 },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssStreet2", Value = model.CoBorrowerssStreet2 },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssVillageOrCity", Value = model.CoBorrowerssVillageOrCity },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssDistrict", Value = model.CoBorrowerssDistrict },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssTaluk", Value = model.CoBorrowerssTaluk },
                new MySqlParameter(){ ParameterName = "p_CoBorrowerssPincode", Value = model.CoBorrowerssPincode },
                new MySqlParameter(){ ParameterName = "p_CoApplicantAadharNumber", Value = model.CoApplicantAadharNumber },
                new MySqlParameter(){ ParameterName = "p_CoApplicantFamilyCardNumber", Value = model.CoApplicantFamilyCardNumber },
                new MySqlParameter(){ ParameterName = "p_CoApplicantVoterIdNumber", Value = model.CoApplicantVoterIdNumber },
                new MySqlParameter(){ ParameterName = "p_CoApplicantPANCardNumber", Value = model.CoApplicantPANCardNumber },
                new MySqlParameter(){ ParameterName = "p_ApplicantOccupation", Value = model.ApplicantOccupation },
                new MySqlParameter(){ ParameterName = "p_ApplicantOccupationOthers", Value = model.ApplicantOccupationOthers },
                new MySqlParameter(){ ParameterName = "p_SelfEmployedOrProfession", Value = model.SelfEmployedOrProfession },
                new MySqlParameter(){ ParameterName = "p_SelfEmployedOrProfessionOthers", Value = model.SelfEmployedOrProfessionOthers },
                new MySqlParameter(){ ParameterName = "p_Salaried", Value = model.Salaried },
                new MySqlParameter(){ ParameterName = "p_SalariedOthers", Value = model.SalariedOthers },
                new MySqlParameter(){ ParameterName = "p_AnnualIncomeFromAllSources", Value = model.AnnualIncomeFromAllSources },
                new MySqlParameter(){ ParameterName = "p_FamilyMembersIncomeOrEarnings", Value = model.FamilyMembersIncomeOrEarnings },
                new MySqlParameter(){ ParameterName = "p_NoOfDepends", Value = model.NoOfDepends },
                new MySqlParameter(){ ParameterName = "p_StatusOfCurrentResidence", Value = model.StatusOfCurrentResidence },
                new MySqlParameter(){ ParameterName = "p_PresentBank", Value = model.PresentBank },
                new MySqlParameter(){ ParameterName = "p_PresentBankBranch", Value = model.PresentBankBranch },
                new MySqlParameter(){ ParameterName = "p_PresentBankAccountNo", Value = model.PresentBankAccountNo },
                new MySqlParameter(){ ParameterName = "p_DetailOdEduLoneIfAnyAvailedAlready", Value = model.DetailOdEduLoneIfAnyAvailedAlready },
                new MySqlParameter(){ ParameterName = "p_Surety_Name", Value = model.Surety_Name },
                new MySqlParameter(){ ParameterName = "p_Surety_Age", Value = model.Surety_Age },
                new MySqlParameter(){ ParameterName = "p_Surety_DoB", Value = model.Surety_DoB },
                new MySqlParameter(){ ParameterName = "p_Surety_Address", Value = model.Surety_Address },
                new MySqlParameter(){ ParameterName = "p_Surety_Mobile", Value = model.Surety_Mobile },
                new MySqlParameter(){ ParameterName = "p_Surety_Email", Value = model.Surety_Email },
                new MySqlParameter(){ ParameterName = "p_Surety_Employed", Value = model.Surety_Employed },
                new MySqlParameter(){ ParameterName = "p_Surety_Designation", Value = model.Surety_Designation },
                new MySqlParameter(){ ParameterName = "p_Surety_WorkingAs", Value = model.Surety_WorkingAs },
                new MySqlParameter(){ ParameterName = "p_Surety_WorkPlaceAddress", Value = model.Surety_WorkPlaceAddress },
                new MySqlParameter(){ ParameterName = "p_SuretyAadharNumber", Value = model.SuretyAadharNumber },
                new MySqlParameter(){ ParameterName = "p_SuretyPANCardNumber", Value =model.SuretyPANCardNumber },

                new MySqlParameter(){ ParameterName = "p_FixedDepositOrCollateralSecurity", Value =model.FixedDepositOrCollateralSecurity },
                new MySqlParameter(){ ParameterName = "p_Installment", Value =model.Installment },
                new MySqlParameter(){ ParameterName = "p_FDRNo", Value =model.FDRNo },
                new MySqlParameter(){ ParameterName = "p_NameOfBank", Value =model.NameOfBank },
                new MySqlParameter(){ ParameterName = "p_ValueOfLand", Value =model.ValueOfLand },
                new MySqlParameter(){ ParameterName = "p_PropertyTitleToTAHDCORegNo", Value =model.PropertyTitleToTAHDCORegNo },


                new MySqlParameter(){ ParameterName = "p_FeesStructure_Saved_FileName", Value =model.FeesStructure_Saved_FileName },
                new MySqlParameter(){ ParameterName = "p_FeesStructure_Original_FileName", Value =model.FeesStructure_Original_FileName },
                new MySqlParameter(){ ParameterName = "p_FeesStructure_FileExtention", Value =model.FeesStructure_FileExtention },

                new MySqlParameter(){ ParameterName = "p_LoanRequired_Saved_FileName", Value =model.LoanRequired_Saved_FileName },
                new MySqlParameter(){ ParameterName = "p_LoanRequired_Original_FileName", Value =model.LoanRequired_Original_FileName },
                new MySqlParameter(){ ParameterName = "p_LoanRequired_FileExtention", Value =model.LoanRequired_FileExtention },



               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_SaveEDUDetail", CommandType.StoredProcedure, param);

            if (model.EducationDocumentList?.Count > 0)
            {
                if (model.IsCopy)
                {
                    model.EducationDocumentList.ForEach(x => { x.Id = 0; x.MasterId = model.MasterId; });
                    Save_EDU_Documents_Record(model.EducationDocumentList);
                }
                else
                {
                    Save_EDU_Documents_Record(model.EducationDocumentList);
                }
            }
            if (model.LoanAmountDetail?.Count > 0)
            {
                if (model.IsCopy)
                {
                    model.LoanAmountDetail.ForEach(x => x.MasterId = model.MasterId);
                    Save_EDU_Loan_Amount_Detail(model.LoanAmountDetail);
                }
                else
                {
                    Save_EDU_Loan_Amount_Detail(model.LoanAmountDetail);
                }
            }

            return Convert.ToInt32(res);


        }
        public bool SaveEDUSecurityDetails(EDUModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = model.MasterId },
                new MySqlParameter(){ ParameterName = "p_Surety_Name", Value = model.Surety_Name },
                new MySqlParameter(){ ParameterName = "p_Surety_Age", Value = model.Surety_Age },
                new MySqlParameter(){ ParameterName = "p_Surety_DoB", Value = model.Surety_DoB },
                new MySqlParameter(){ ParameterName = "p_Surety_Address", Value = model.Surety_Address },
                new MySqlParameter(){ ParameterName = "p_Surety_Mobile", Value = model.Surety_Mobile },
                new MySqlParameter(){ ParameterName = "p_Surety_Email", Value = model.Surety_Email },
                new MySqlParameter(){ ParameterName = "p_Surety_Employed", Value = model.Surety_Employed },
                new MySqlParameter(){ ParameterName = "p_Surety_Designation", Value = model.Surety_Designation },
                new MySqlParameter(){ ParameterName = "p_Surety_WorkingAs", Value = model.Surety_WorkingAs },
                new MySqlParameter(){ ParameterName = "p_Surety_WorkPlaceAddress", Value = model.Surety_WorkPlaceAddress },
                new MySqlParameter(){ ParameterName = "p_SuretyAadharNumber", Value = model.SuretyAadharNumber },
                new MySqlParameter(){ ParameterName = "p_SuretyPANCardNumber", Value =model.SuretyPANCardNumber },

                new MySqlParameter(){ ParameterName = "p_FixedDepositOrCollateralSecurity", Value =model.FixedDepositOrCollateralSecurity },
                new MySqlParameter(){ ParameterName = "p_Installment", Value =model.Installment },
                new MySqlParameter(){ ParameterName = "p_FDRNo", Value =model.FDRNo },
                new MySqlParameter(){ ParameterName = "p_NameOfBank", Value =model.NameOfBank },
                new MySqlParameter(){ ParameterName = "p_ValueOfLand", Value =model.ValueOfLand },
                new MySqlParameter(){ ParameterName = "p_PropertyTitleToTAHDCORegNo", Value =model.PropertyTitleToTAHDCORegNo }
            };

            return _mySqlHelper.ExecuteNonQuery("Scheme_SaveEDUSecurityDetails", CommandType.StoredProcedure, param);
        }
        public bool CopyEDUDetailFromParentToChild(int ParentMasterId, int ChildMasterId)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
            new MySqlParameter(){ ParameterName = "pParentMasterId", Value = ParentMasterId },
            new MySqlParameter(){ ParameterName = "pChildMasterId", Value = ChildMasterId }
            };

            return _mySqlHelper.ExecuteNonQuery("Scheme_EDU_CopyDetails", CommandType.StoredProcedure, param);
        }
        public EDUModel CreateEDURecord(int MasterId)
        {
            MySqlParameter[] param2 = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = Convert.ToString(MasterId) }
            };

            EDUModel model = new EDUModel();

            model.MasterId = MasterId;
            model.Id = Convert.ToInt32(_mySqlHelper.ExecuteScalar("Scheme_CreateEDUDetailRecord", CommandType.StoredProcedure, param2));

            return model;
        }
        public EDUFileUploadModel SaveEDUUpload(EDUFileUploadModel model)
        {
            if (model.UploadType == "UC_UPLOAD")
            {
                UCUploadModel u_model = new UCUploadModel();

                u_model.Id = model.Id;
                u_model.MasterId = model.MasterId;
                u_model.Document_Saved_FileName = model.Saved_FileName;
                u_model.Document_Original_FileName = model.Original_FileName;
                u_model.Document_FileExtention = model.FileExtention;

                Save_EDU_UC_Details(u_model);
            }
            else if (model.UploadType == "QUOTATION_UPLOAD")
            {
                string Query = "";

                if (model.MasterId > 0)
                {
                    Query = "UPDATE scheme_edp_costdetails SET " + model.InputFieldName + "_Saved_FileName='" + model.Saved_FileName + "'," + model.InputFieldName + "_Original_FileName='" + model.Original_FileName + "'," + model.InputFieldName + "_FileExtention='" + model.FileExtention + "' WHERE MasterId=" + model.MasterId + ";";

                    bool res = _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
                }
            }
            else
            {
                List<string> EduRecordId = model.InputFieldName.Split("-").ToList();

                if (EduRecordId.Count > 1)
                {
                    string Query = "";

                    if (model.Id > 0)
                    {
                        Query = "UPDATE Scheme_EDU_Education_document SET Document_Saved_FileName='" + model.Saved_FileName + "', Document_Original_FileName='" + model.Original_FileName + "', Document_FileExtention='" + model.FileExtention + "' WHERE Id=" + EduRecordId[1];

                        bool res = _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
                    }
                }
                else
                {
                    string Query = "";

                    if (model.Id > 0)
                    {
                        Query = "UPDATE scheme_nses_DocumentDetails SET " + model.InputFieldName + "_Saved_FileName='" + model.Saved_FileName + "'," + model.InputFieldName + "_Original_FileName='" + model.Original_FileName + "'," + model.InputFieldName + "_FileExtention='" + model.FileExtention + "' WHERE MasterId=" + model.MasterId + ";";

                        bool res = _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
                    }
                }
            }

            return model;
        }
        public EDUModel GetEDUDetails(int MasterId)
        {
            EDUModel model_edu = new EDUModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = MasterId},
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetEDUDetail", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model_edu.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model_edu.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Study"].ToString()))
                        {
                            model_edu.Study = dr["Study"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WhetherUnder"].ToString()))
                        {
                            model_edu.WhetherUnder = dr["WhetherUnder"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Course"].ToString()))
                        {
                            model_edu.Course = Convert.ToInt32(dr["Course"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CourseCategory"].ToString()))
                        {
                            model_edu.CourseCategory = Convert.ToInt32(dr["CourseCategory"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CourseDuration"].ToString()))
                        {
                            model_edu.CourseDuration = dr["CourseDuration"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AdmissionOfConfirmationYear"].ToString()))
                        {
                            model_edu.AdmissionOfConfirmationYear = dr["AdmissionOfConfirmationYear"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfCommencementOfCourse"].ToString()))
                        {
                            model_edu.DateOfCommencementOfCourse = Convert.ToDateTime(dr["DateOfCommencementOfCourse"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfCompletionOfCourse"].ToString()))
                        {
                            model_edu.DateOfCompletionOfCourse = Convert.ToDateTime(dr["DateOfCompletionOfCourse"].ToString() ?? "");
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTheCollege"].ToString()))
                        {
                            model_edu.NameOfTheCollege = dr["NameOfTheCollege"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApprovedBy"].ToString()))
                        {
                            model_edu.ApprovedBy = dr["ApprovedBy"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AddressOfTheInstitution"].ToString()))
                        {
                            model_edu.AddressOfTheInstitution = dr["AddressOfTheInstitution"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadharNumber"].ToString()))
                        {
                            model_edu.ApplicantAadharNumber = dr["ApplicantAadharNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadhar_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantAadhar_Saved_FileName = dr["ApplicantAadhar_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadhar_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantAadhar_Original_FileName = dr["ApplicantAadhar_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantAadhar_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantAadhar_FileExtention = dr["ApplicantAadhar_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCardNumber"].ToString()))
                        {
                            model_edu.ApplicantFamilyCardNumber = dr["ApplicantFamilyCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantFamilyCard_Saved_FileName = dr["ApplicantFamilyCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantFamilyCard_Original_FileName = dr["ApplicantFamilyCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantFamilyCard_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantFamilyCard_FileExtention = dr["ApplicantFamilyCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterIdNumber"].ToString()))
                        {
                            model_edu.ApplicantVoterIdNumber = dr["ApplicantVoterIdNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterId_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantVoterId_Saved_FileName = dr["ApplicantVoterId_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterId_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantVoterId_Original_FileName = dr["ApplicantVoterId_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantVoterId_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantVoterId_FileExtention = dr["ApplicantVoterId_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCardNumber"].ToString()))
                        {
                            model_edu.ApplicantPANCardNumber = dr["ApplicantPANCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCard_Saved_FileName"].ToString()))
                        {
                            model_edu.ApplicantPANCard_Saved_FileName = dr["ApplicantPANCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCard_Original_FileName"].ToString()))
                        {
                            model_edu.ApplicantPANCard_Original_FileName = dr["ApplicantPANCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantPANCard_FileExtention"].ToString()))
                        {
                            model_edu.ApplicantPANCard_FileExtention = dr["ApplicantPANCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SOBHTCCOCGHOIYPOE"].ToString()))
                        {
                            model_edu.SOBHTCCOCGHOIYPOE = dr["SOBHTCCOCGHOIYPOE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ExpectedIncomePerMonth"].ToString()))
                        {
                            model_edu.ExpectedIncomePerMonth = dr["ExpectedIncomePerMonth"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AnticipatedExpensesPerMonth"].ToString()))
                        {
                            model_edu.AnticipatedExpensesPerMonth = dr["AnticipatedExpensesPerMonth"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AmountAvailableForRepaymentOfLoanPerMonth"].ToString()))
                        {
                            model_edu.AmountAvailableForRepaymentOfLoanPerMonth = dr["AmountAvailableForRepaymentOfLoanPerMonth"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RelationhipToApplicant"].ToString()))
                        {
                            model_edu.RelationhipToApplicant = dr["RelationhipToApplicant"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssFirstName"].ToString()))
                        {
                            model_edu.CoBorrowerssFirstName = dr["CoBorrowerssFirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssLastName"].ToString()))
                        {
                            model_edu.CoBorrowerssLastName = dr["CoBorrowerssLastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FatherName"].ToString()))
                        {
                            model_edu.FatherName = dr["FatherName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssCommunity"].ToString()))
                        {
                            model_edu.CoBorrowerssCommunity = Convert.ToInt32(dr["CoBorrowerssCommunity"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssCast"].ToString()))
                        {
                            model_edu.CoBorrowerssCast = Convert.ToInt32(dr["CoBorrowerssCast"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssMobile"].ToString()))
                        {
                            model_edu.CoBorrowerssMobile = dr["CoBorrowerssMobile"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssEmailId"].ToString()))
                        {
                            model_edu.CoBorrowerssEmailId = dr["CoBorrowerssEmailId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssDOB"].ToString()))
                        {
                            model_edu.CoBorrowerssDOB = dr["CoBorrowerssDOB"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssAge"].ToString()))
                        {
                            model_edu.CoBorrowerssAge = dr["CoBorrowerssAge"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssGender"].ToString()))
                        {
                            model_edu.CoBorrowerssGender = dr["CoBorrowerssGender"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssStreet1"].ToString()))
                        {
                            model_edu.CoBorrowerssStreet1 = dr["CoBorrowerssStreet1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssStreet2"].ToString()))
                        {
                            model_edu.CoBorrowerssStreet2 = dr["CoBorrowerssStreet2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssVillageOrCity"].ToString()))
                        {
                            model_edu.CoBorrowerssVillageOrCity = dr["CoBorrowerssVillageOrCity"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssDistrict"].ToString()))
                        {
                            model_edu.CoBorrowerssDistrict = Convert.ToInt32(dr["CoBorrowerssDistrict"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssTaluk"].ToString()))
                        {
                            model_edu.CoBorrowerssTaluk = Convert.ToInt32(dr["CoBorrowerssTaluk"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssPincode"].ToString()))
                        {
                            model_edu.CoBorrowerssPincode = dr["CoBorrowerssPincode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadharNumber"].ToString()))
                        {
                            model_edu.CoApplicantAadharNumber = dr["CoApplicantAadharNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantAadhar_Saved_FileName = dr["CoApplicantAadhar_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantAadhar_Original_FileName = dr["CoApplicantAadhar_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadhar_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantAadhar_FileExtention = dr["CoApplicantAadhar_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCardNumber"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCardNumber = dr["CoApplicantFamilyCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCard_Saved_FileName = dr["CoApplicantFamilyCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCard_Original_FileName = dr["CoApplicantFamilyCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCard_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantFamilyCard_FileExtention = dr["CoApplicantFamilyCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterIdNumber"].ToString()))
                        {
                            model_edu.CoApplicantVoterIdNumber = dr["CoApplicantVoterIdNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantVoterId_Saved_FileName = dr["CoApplicantVoterId_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantVoterId_Original_FileName = dr["CoApplicantVoterId_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterId_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantVoterId_FileExtention = dr["CoApplicantVoterId_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCardNumber"].ToString()))
                        {
                            model_edu.CoApplicantPANCardNumber = dr["CoApplicantPANCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_Saved_FileName"].ToString()))
                        {
                            model_edu.CoApplicantPANCard_Saved_FileName = dr["CoApplicantPANCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_Original_FileName"].ToString()))
                        {
                            model_edu.CoApplicantPANCard_Original_FileName = dr["CoApplicantPANCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCard_FileExtention"].ToString()))
                        {
                            model_edu.CoApplicantPANCard_FileExtention = dr["CoApplicantPANCard_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantOccupation"].ToString()))
                        {
                            model_edu.ApplicantOccupation = dr["ApplicantOccupation"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantOccupationOthers"].ToString()))
                        {
                            model_edu.ApplicantOccupationOthers = dr["ApplicantOccupationOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SelfEmployedOrProfession"].ToString()))
                        {
                            model_edu.SelfEmployedOrProfession = dr["SelfEmployedOrProfession"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SelfEmployedOrProfessionOthers"].ToString()))
                        {
                            model_edu.SelfEmployedOrProfessionOthers = dr["SelfEmployedOrProfessionOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Salaried"].ToString()))
                        {
                            model_edu.Salaried = dr["Salaried"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SalariedOthers"].ToString()))
                        {
                            model_edu.SalariedOthers = dr["SalariedOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AnnualIncomeFromAllSources"].ToString()))
                        {
                            model_edu.AnnualIncomeFromAllSources = dr["AnnualIncomeFromAllSources"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FamilyMembersIncomeOrEarnings"].ToString()))
                        {
                            model_edu.FamilyMembersIncomeOrEarnings = dr["FamilyMembersIncomeOrEarnings"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NoOfDepends"].ToString()))
                        {
                            model_edu.NoOfDepends = Convert.ToInt32(dr["NoOfDepends"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["StatusOfCurrentResidence"].ToString()))
                        {
                            model_edu.StatusOfCurrentResidence = dr["StatusOfCurrentResidence"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PresentBank"].ToString()))
                        {
                            model_edu.PresentBank = dr["PresentBank"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PresentBankBranch"].ToString()))
                        {
                            model_edu.PresentBankBranch = dr["PresentBankBranch"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PresentBankAccountNo"].ToString()))
                        {
                            model_edu.PresentBankAccountNo = dr["PresentBankAccountNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DetailOdEduLoneIfAnyAvailedAlready"].ToString()))
                        {
                            model_edu.DetailOdEduLoneIfAnyAvailedAlready = dr["DetailOdEduLoneIfAnyAvailedAlready"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Name"].ToString()))
                        {
                            model_edu.Surety_Name = dr["Surety_Name"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Age"].ToString()))
                        {
                            model_edu.Surety_Age = Convert.ToInt32(dr["Surety_Age"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_DoB"].ToString()))
                        {
                            model_edu.Surety_DoB = dr["Surety_DoB"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Address"].ToString()))
                        {
                            model_edu.Surety_Address = dr["Surety_Address"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Mobile"].ToString()))
                        {
                            model_edu.Surety_Mobile = dr["Surety_Mobile"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Email"].ToString()))
                        {
                            model_edu.Surety_Email = dr["Surety_Email"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Employed"].ToString()))
                        {
                            model_edu.Surety_Employed = dr["Surety_Employed"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_Designation"].ToString()))
                        {
                            model_edu.Surety_Designation = dr["Surety_Designation"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_WorkingAs"].ToString()))
                        {
                            model_edu.Surety_WorkingAs = dr["Surety_WorkingAs"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Surety_WorkPlaceAddress"].ToString()))
                        {
                            model_edu.Surety_WorkPlaceAddress = dr["Surety_WorkPlaceAddress"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SuretyAadharNumber"].ToString()))
                        {
                            model_edu.SuretyAadharNumber = dr["SuretyAadharNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyAadhar_Saved_FileName"].ToString()))
                        {
                            model_edu.SuretyAadhar_Saved_FileName = dr["SuretyAadhar_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyAadhar_Original_FileName"].ToString()))
                        {
                            model_edu.SuretyAadhar_Original_FileName = dr["SuretyAadhar_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyAadhar_FileExtention"].ToString()))
                        {
                            model_edu.SuretyAadhar_FileExtention = dr["SuretyAadhar_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SuretyPANCardNumber"].ToString()))
                        {
                            model_edu.SuretyPANCardNumber = dr["SuretyPANCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPANCard_Saved_FileName"].ToString()))
                        {
                            model_edu.SuretyPANCard_Saved_FileName = dr["SuretyPANCard_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPANCard_Original_FileName"].ToString()))
                        {
                            model_edu.SuretyPANCard_Original_FileName = dr["SuretyPANCard_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPANCard_FileExtention"].ToString()))
                        {
                            model_edu.SuretyPANCard_FileExtention = dr["SuretyPANCard_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["SuretyPaySlip_Saved_FileName"].ToString()))
                        {
                            model_edu.SuretyPaySlip_Saved_FileName = dr["SuretyPaySlip_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPaySlip_Original_FileName"].ToString()))
                        {
                            model_edu.SuretyPaySlip_Original_FileName = dr["SuretyPaySlip_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SuretyPaySlip_FileExtention"].ToString()))
                        {
                            model_edu.SuretyPaySlip_FileExtention = dr["SuretyPaySlip_FileExtention"].ToString() ?? "";
                        }


                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_Saved_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfUniversity_Saved_FileName = dr["AccreditationStatusOfUniversity_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_Original_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfUniversity_Original_FileName = dr["AccreditationStatusOfUniversity_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfUniversity_FileExtention"].ToString()))
                        {
                            model_edu.AccreditationStatusOfUniversity_FileExtention = dr["AccreditationStatusOfUniversity_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_Saved_FileName"].ToString()))
                        {
                            model_edu.ConfirmationAdmission_Saved_FileName = dr["ConfirmationAdmission_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_Original_FileName"].ToString()))
                        {
                            model_edu.ConfirmationAdmission_Original_FileName = dr["ConfirmationAdmission_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ConfirmationAdmission_FileExtention"].ToString()))
                        {
                            model_edu.ConfirmationAdmission_FileExtention = dr["ConfirmationAdmission_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_Saved_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfTheCourse_Saved_FileName = dr["AccreditationStatusOfTheCourse_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_Original_FileName"].ToString()))
                        {
                            model_edu.AccreditationStatusOfTheCourse_Original_FileName = dr["AccreditationStatusOfTheCourse_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AccreditationStatusOfTheCourse_FileExtention"].ToString()))
                        {
                            model_edu.AccreditationStatusOfTheCourse_FileExtention = dr["AccreditationStatusOfTheCourse_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["BonafideCertificate_Saved_FileName"].ToString()))
                        {
                            model_edu.BonafideCertificate_Saved_FileName = dr["BonafideCertificate_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BonafideCertificate_Original_FileName"].ToString()))
                        {
                            model_edu.BonafideCertificate_Original_FileName = dr["BonafideCertificate_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BonafideCertificate_FileExtention"].ToString()))
                        {
                            model_edu.BonafideCertificate_FileExtention = dr["BonafideCertificate_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Saved_FileName = dr["FixedDepositDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Original_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Original_FileName = dr["FixedDepositDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_FileExtention"].ToString()))
                        {
                            model_edu.FixedDepositDocument_FileExtention = dr["FixedDepositDocument_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Saved_FileName = dr["CollateralSecurityDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Original_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Original_FileName = dr["CollateralSecurityDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_FileExtention"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_FileExtention = dr["CollateralSecurityDocument_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Saved_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Saved_FileName = dr["InsuranceWithStudent_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Original_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Original_FileName = dr["InsuranceWithStudent_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_FileExtention"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_FileExtention = dr["InsuranceWithStudent_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Saved_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Saved_FileName = dr["ParentAggrementExecuted_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Original_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Original_FileName = dr["ParentAggrementExecuted_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_FileExtention"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_FileExtention = dr["ParentAggrementExecuted_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Saved_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Saved_FileName = dr["InsuranceWithStudent_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_Original_FileName"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_Original_FileName = dr["InsuranceWithStudent_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["InsuranceWithStudent_FileExtention"].ToString()))
                        {
                            model_edu.InsuranceWithStudent_FileExtention = dr["InsuranceWithStudent_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Saved_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Saved_FileName = dr["ParentAggrementExecuted_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_Original_FileName"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_Original_FileName = dr["ParentAggrementExecuted_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentAggrementExecuted_FileExtention"].ToString()))
                        {
                            model_edu.ParentAggrementExecuted_FileExtention = dr["ParentAggrementExecuted_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["FeesStructure_Saved_FileName"].ToString()))
                        {
                            model_edu.FeesStructure_Saved_FileName = dr["FeesStructure_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FeesStructure_Original_FileName"].ToString()))
                        {
                            model_edu.FeesStructure_Original_FileName = dr["FeesStructure_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FeesStructure_FileExtention"].ToString()))
                        {
                            model_edu.FeesStructure_FileExtention = dr["FeesStructure_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["LoanRequired_Saved_FileName"].ToString()))
                        {
                            model_edu.LoanRequired_Saved_FileName = dr["LoanRequired_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LoanRequired_Original_FileName"].ToString()))
                        {
                            model_edu.LoanRequired_Original_FileName = dr["LoanRequired_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LoanRequired_FileExtention"].ToString()))
                        {
                            model_edu.LoanRequired_FileExtention = dr["LoanRequired_FileExtention"].ToString() ?? "";
                        }


                        if (!string.IsNullOrEmpty(dr["FixedDepositOrCollateralSecurity"].ToString()))
                        {
                            model_edu.FixedDepositOrCollateralSecurity = dr["FixedDepositOrCollateralSecurity"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Installment"].ToString()))
                        {
                            model_edu.Installment = dr["Installment"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FDRNo"].ToString()))
                        {
                            model_edu.FDRNo = dr["FDRNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfBank"].ToString()))
                        {
                            model_edu.NameOfBank = dr["NameOfBank"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ValueOfLand"].ToString()))
                        {
                            model_edu.ValueOfLand = dr["ValueOfLand"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PropertyTitleToTAHDCORegNo"].ToString()))
                        {
                            model_edu.PropertyTitleToTAHDCORegNo = dr["PropertyTitleToTAHDCORegNo"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Saved_FileName = dr["CollateralSecurityDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_Original_FileName"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_Original_FileName = dr["CollateralSecurityDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CollateralSecurityDocument_FileExtention"].ToString()))
                        {
                            model_edu.CollateralSecurityDocument_FileExtention = dr["CollateralSecurityDocument_FileExtention"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Saved_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Saved_FileName = dr["FixedDepositDocument_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_Original_FileName"].ToString()))
                        {
                            model_edu.FixedDepositDocument_Original_FileName = dr["FixedDepositDocument_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FixedDepositDocument_FileExtention"].ToString()))
                        {
                            model_edu.FixedDepositDocument_FileExtention = dr["FixedDepositDocument_FileExtention"].ToString() ?? "";
                        }
                    }
                }
            }

            return model_edu;
        }

        public EsevaResponseModel ProcessPaymentEseva(esevairefModel model)
        {
            EsevaResponseModel response = new EsevaResponseModel();

            using (var conn = new MySqlConnection(_connectionString))
            using (var cmd = new MySqlCommand("Eseva_PaymentProcess", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("p_ApplicationReferenceNo", model.ApplicationReferenceNo);
                cmd.Parameters.AddWithValue("p_OprCode", model.OprCode);
                cmd.Parameters.AddWithValue("p_PayMode", model.PayMode);
                cmd.Parameters.AddWithValue("p_TYPE", model.TYPE);
                cmd.Parameters.AddWithValue("p_UserCharge", model.UserCharge);
                cmd.Parameters.AddWithValue("p_PaidAmount", model.PaidAmount);
                cmd.Parameters.AddWithValue("p_TRANNO", model.TRANNO);
                cmd.Parameters.AddWithValue("p_UserId", model.UserId);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        response.RESCODE = reader["RESCODE"] != DBNull.Value ? Convert.ToInt32(reader["RESCODE"]) : 0;
                        response.RESPMSG = reader["RESPMSG"]?.ToString();
                        response.EDISTTXNNO = reader["EDISTTXNNO"]?.ToString();
                        response.RECEIPTDATA = reader["RECEIPTDATA"]?.ToString();
                    }
                    else
                    {
                        response.RESCODE = 1;
                        response.RESPMSG = "No data returned from procedure";
                    }
                }
            }

            return response;
        }



        public List<SchemeEDUEducationDocumentModel> Create_EDU_Documents_Record(int MasterId)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = MasterId },
            };

            _mySqlHelper.ExecuteNonQuery("Scheme_Create_EDU_Documents_Record", CommandType.StoredProcedure, param);

            return Scheme_Get_EDU_Documents_Record(MasterId);
        }
        public void Save_EDU_Documents_Record(List<SchemeEDUEducationDocumentModel> list)
        {
            if (list.Count > 0)
            {
                foreach (SchemeEDUEducationDocumentModel model in list)
                {
                    MySqlParameter[] param = new MySqlParameter[]
                    {
                        new MySqlParameter(){ ParameterName = "p_Id", Value = model.Id },
                        new MySqlParameter(){ ParameterName = "p_MasterId", Value = model.MasterId },
                        new MySqlParameter(){ ParameterName = "p_Examination", Value = model.Examination },
                        new MySqlParameter(){ ParameterName = "p_BoardOrInstitutionOrUniversity", Value = model.BoardOrInstitutionOrUniversity },
                        new MySqlParameter(){ ParameterName = "p_DocCertNo", Value = model.DocCertNo },
                        new MySqlParameter(){ ParameterName = "p_YearOfPassing", Value = model.YearOfPassing },
                        new MySqlParameter(){ ParameterName = "p_PercentageOfMark", Value = model.PercentageOfMark },
                        //new MySqlParameter(){ ParameterName = "p_Document_Saved_FileName", Value = model.Document_Saved_FileName },
                        //new MySqlParameter(){ ParameterName = "p_Document_Original_FileName", Value = model.Document_Original_FileName },
                        //new MySqlParameter(){ ParameterName = "p_Document_FileExtention", Value = model.Document_FileExtention },
                    };

                    _mySqlHelper.ExecuteNonQuery("Scheme_Save_EDU_Documents_Record", CommandType.StoredProcedure, param);
                }
            }
        }
        public List<SchemeEDUEducationDocumentModel> Scheme_Get_EDU_Documents_Record(int MasterId)
        {
            List<SchemeEDUEducationDocumentModel> list = new List<SchemeEDUEducationDocumentModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = MasterId},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_Get_EDU_Documents_Record", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        SchemeEDUEducationDocumentModel model = new SchemeEDUEducationDocumentModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Examination"].ToString()))
                        {
                            model.Examination = dr["Examination"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BoardOrInstitutionOrUniversity"].ToString()))
                        {
                            model.BoardOrInstitutionOrUniversity = dr["BoardOrInstitutionOrUniversity"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocCertNo"].ToString()))
                        {
                            model.DocCertNo = dr["DocCertNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["YearOfPassing"].ToString()))
                        {
                            model.YearOfPassing = dr["YearOfPassing"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PercentageOfMark"].ToString()))
                        {
                            model.PercentageOfMark = dr["PercentageOfMark"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Document_Saved_FileName"].ToString()))
                        {
                            model.Document_Saved_FileName = dr["Document_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Document_Original_FileName"].ToString()))
                        {
                            model.Document_Original_FileName = dr["Document_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Document_FileExtention"].ToString()))
                        {
                            model.Document_FileExtention = dr["Document_FileExtention"].ToString() ?? "";
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }

        public bool Save_EDU_Loan_Amount_Detail(List<EDULoanAmountDetailModel> list)
        {
            if (list.Count > 0)
            {
                foreach (EDULoanAmountDetailModel model in list)
                {
                    decimal Actual_TotalAmount = (model.Actual_TuitionFees ?? 0) + (model.Actual_ExaminationFees ?? 0) + (model.Actual_BookOrStationaryOrEquipmentFees ?? 0) + (model.Actual_HostelFees ?? 0) + (model.Actual_MessFees ?? 0) + (model.Actual_OtherFees ?? 0);
                    decimal Required_TotalAmount = (model.Required_TuitionFees ?? 0) + (model.Required_ExaminationFees ?? 0) + (model.Required_BookOrStationaryOrEquipmentFees ?? 0) + (model.Required_HostelFees ?? 0) + (model.Required_MessFees ?? 0) + (model.Required_OtherFees ?? 0);

                    if (Actual_TotalAmount > 0 || Required_TotalAmount > 0 || model.Id == 0 || true)
                    {
                        MySqlParameter[] param = new MySqlParameter[]
                        {
                            new MySqlParameter(){ ParameterName = "p_Id", Value = model.Id },
                            new MySqlParameter(){ ParameterName = "p_MasterId", Value = model.MasterId },

                            new MySqlParameter(){ ParameterName = "p_Actual_TuitionFees", Value = model.Actual_TuitionFees },
                            new MySqlParameter(){ ParameterName = "p_Actual_ExaminationFees", Value = model.Actual_ExaminationFees },
                            new MySqlParameter(){ ParameterName = "p_Actual_BookOrStationaryOrEquipmentFees", Value = model.Actual_BookOrStationaryOrEquipmentFees },
                            new MySqlParameter(){ ParameterName = "p_Actual_HostelFees", Value = model.Actual_HostelFees },
                            new MySqlParameter(){ ParameterName = "p_Actual_MessFees", Value = model.Actual_MessFees },
                            new MySqlParameter(){ ParameterName = "p_Actual_OtherFees", Value = model.Actual_OtherFees },

                            new MySqlParameter(){ ParameterName = "p_Required_TuitionFees", Value = model.Required_TuitionFees },
                            new MySqlParameter(){ ParameterName = "p_Required_ExaminationFees", Value = model.Required_ExaminationFees },
                            new MySqlParameter(){ ParameterName = "p_Required_BookOrStationaryOrEquipmentFees", Value = model.Required_BookOrStationaryOrEquipmentFees },
                            new MySqlParameter(){ ParameterName = "p_Required_HostelFees", Value = model.Required_HostelFees },
                            new MySqlParameter(){ ParameterName = "p_Required_MessFees", Value = model.Required_MessFees },
                            new MySqlParameter(){ ParameterName = "p_Required_OtherFees", Value = model.Required_OtherFees },
                        };

                        _mySqlHelper.ExecuteNonQuery("Scheme_Save_EDU_Loan_Amount_Detail", CommandType.StoredProcedure, param);
                    }
                }
            }
            return true;
        }
        public List<EDULoanAmountDetailModel> Get_EDU_Loan_Amount_Detail(int MasterId)
        {
            List<EDULoanAmountDetailModel> list = new List<EDULoanAmountDetailModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = MasterId},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_Get_EDU_Loan_Amount_Detail", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        EDULoanAmountDetailModel model = new EDULoanAmountDetailModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }


                        if (!string.IsNullOrEmpty(dr["Particulars"].ToString()))
                        {
                            model.Particulars = dr["Particulars"].ToString() ?? "";
                        }


                        if (!string.IsNullOrEmpty(dr["Actual_TuitionFees"].ToString()))
                        {
                            model.Actual_TuitionFees = Convert.ToDecimal(dr["Actual_TuitionFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Actual_ExaminationFees"].ToString()))
                        {
                            model.Actual_ExaminationFees = Convert.ToDecimal(dr["Actual_ExaminationFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Actual_BookOrStationaryOrEquipmentFees"].ToString()))
                        {
                            model.Actual_BookOrStationaryOrEquipmentFees = Convert.ToDecimal(dr["Actual_BookOrStationaryOrEquipmentFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Actual_HostelFees"].ToString()))
                        {
                            model.Actual_HostelFees = Convert.ToDecimal(dr["Actual_HostelFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Actual_MessFees"].ToString()))
                        {
                            model.Actual_MessFees = Convert.ToDecimal(dr["Actual_MessFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Actual_OtherFees"].ToString()))
                        {
                            model.Actual_OtherFees = Convert.ToDecimal(dr["Actual_OtherFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Actual_TuitionFees"].ToString()))
                        {
                            model.Actual_TuitionFees = Convert.ToDecimal(dr["Actual_TuitionFees"].ToString() ?? "0");
                        }


                        if (!string.IsNullOrEmpty(dr["Required_TuitionFees"].ToString()))
                        {
                            model.Required_TuitionFees = Convert.ToDecimal(dr["Required_TuitionFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Required_ExaminationFees"].ToString()))
                        {
                            model.Required_ExaminationFees = Convert.ToDecimal(dr["Required_ExaminationFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Required_BookOrStationaryOrEquipmentFees"].ToString()))
                        {
                            model.Required_BookOrStationaryOrEquipmentFees = Convert.ToDecimal(dr["Required_BookOrStationaryOrEquipmentFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Required_HostelFees"].ToString()))
                        {
                            model.Required_HostelFees = Convert.ToDecimal(dr["Required_HostelFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Required_MessFees"].ToString()))
                        {
                            model.Required_MessFees = Convert.ToDecimal(dr["Required_MessFees"].ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["Required_OtherFees"].ToString()))
                        {
                            model.Required_OtherFees = Convert.ToDecimal(dr["Required_OtherFees"].ToString() ?? "0");
                        }

                        model.Actual_TotalFees = (model.Actual_TuitionFees ?? 0) + (model.Actual_ExaminationFees ?? 0) + (model.Actual_BookOrStationaryOrEquipmentFees ?? 0) + (model.Actual_HostelFees ?? 0) + (model.Actual_MessFees ?? 0) + (model.Actual_OtherFees ?? 0);
                        model.Required_TotalFees = (model.Required_TuitionFees ?? 0) + (model.Required_ExaminationFees ?? 0) + (model.Required_BookOrStationaryOrEquipmentFees ?? 0) + (model.Required_HostelFees ?? 0) + (model.Required_MessFees ?? 0) + (model.Required_OtherFees ?? 0);

                        if (model.Actual_TotalFees > 0 && model.Required_TotalFees > 0)
                        {
                            model.IsValid = true;
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }


        public bool Save_EDU_UC_Details(UCUploadModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_Id", Value = model.Id },
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = model.MasterId },
                new MySqlParameter(){ ParameterName = "p_Document_Saved_FileName", Value = model.Document_Saved_FileName },
                new MySqlParameter(){ ParameterName = "p_Document_Original_FileName", Value = model.Document_Original_FileName },
                new MySqlParameter(){ ParameterName = "p_Document_FileExtention", Value = model.Document_FileExtention },
                new MySqlParameter(){ ParameterName = "p_UploadComment", Value = model.UploadComment },
                new MySqlParameter(){ ParameterName = "p_IsSubmit", Value = model.IsSubmit },
                new MySqlParameter(){ ParameterName = "p_NextStatus", Value = model.NextStatus }
               };
            bool res = _mySqlHelper.ExecuteNonQuery("Scheme_Save_EDU_UC_Detail", CommandType.StoredProcedure, param);

            return res;
        }
        public UCUploadModel Get_EDU_UC_Details(int MasterId)
        {
            UCUploadModel model = new UCUploadModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = MasterId},
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_Get_EDU_UC_Detail", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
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
                        if (!string.IsNullOrEmpty(dr["Document_Saved_FileName"].ToString()))
                        {
                            model.Document_Saved_FileName = dr["Document_Saved_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Document_Original_FileName"].ToString()))
                        {
                            model.Document_Original_FileName = dr["Document_Original_FileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Document_FileExtention"].ToString()))
                        {
                            model.Document_FileExtention = dr["Document_FileExtention"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["UploadComment"].ToString()))
                        {
                            model.UploadComment = dr["UploadComment"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["TemporaryNumber"].ToString()))
                        {
                            model.TemporaryNumber = dr["TemporaryNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = dr["SchemeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            model.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                    }
                }
            }

            return model;
        }



        public Scheme_MasterDetails Scheme_GetSchemeMasterDetById(int p_Id)
        {
            Scheme_MasterDetails model = new Scheme_MasterDetails();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = p_Id},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_GetSchemeMasterDetById", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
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
                            model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = dr["SchemeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TemporaryNumber"].ToString()))
                        {
                            model.TemporaryNumber = dr["TemporaryNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                        {
                            model.ParentId = Convert.ToInt32(dr["ParentId"].ToString());
                        }
                    }
                }
            }

            return model;
        }

        public int SaveApplicantImage(SchemeImageUploadModel model)
        {
            if (model.MasterId > 0)
            {
                string Query = "UPDATE scheme_masterdetails SET ApplicantImage='" + model.SavedName + "', ApplicantImageFileType='" + model.FileType + "' WHERE Id=" + model.MasterId;

                bool res = _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
            }

            return 1;
        }

        public List<Scheme_ApprovalDetails> GetApprovalHistory(int MasterId)
        {
            List<Scheme_ApprovalDetails> list = new List<Scheme_ApprovalDetails>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pMasterId", Value = MasterId},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_GetApprovalHistory", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Scheme_ApprovalDetails model = new Scheme_ApprovalDetails();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                        {
                            model.Status = dr["Status"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApprovalComment"].ToString()))
                        {
                            model.ApprovalComment = dr["ApprovalComment"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCodeFrom"].ToString()))
                        {
                            model.StatusCodeFrom = dr["StatusCodeFrom"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCodeTo"].ToString()))
                        {
                            model.StatusCodeTo = dr["StatusCodeTo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                        {
                            model.SavedFileName = dr["SavedFileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                        {
                            model.OriginalFileName = dr["OriginalFileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FileType"].ToString()))
                        {
                            model.FileType = dr["FileType"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                        {
                            model.ApprovedDateTime = Convert.ToDateTime(dr["CreatedDate"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["CreatedBy"].ToString()))
                        {
                            model.CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["UserFirstAndLastName"].ToString()))
                        {
                            model.UserFirstAndLastName = dr["UserFirstAndLastName"].ToString() ?? "";
                        }

                        list.Add(model);
                    }
                }
            }

            return list;
        }

        public ApplicationMailnfoModel Get_ApplicationMailInfo(int MasterId)
        {
            ApplicationMailnfoModel model = new ApplicationMailnfoModel();

            string Query = @"SELECT SM.Id,SM.SchemeId,SM.SchemeCode,SM.SchemeName,SM.TemporaryNumber,SM.ApplicationNumber,
                            SM.StatusCode,SG.FirstName,SG.LastName,SG.EmalId,SG.Mobile,SG.DistrictId,CS.StatusName
                            FROM scheme_masterdetails SM 
                            INNER JOIN config_statusmaster CS ON CS.StatusCode=SM.StatusCode
                            INNER JOIN scheme_generaldetails SG ON SG.MasterId=SM.Id
                            WHERE SM.Id=" + MasterId + ";";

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
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                        {
                            model.DistrictId = Convert.ToInt32(dr["DistrictId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.SchemeCode = dr["SchemeCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = dr["SchemeName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TemporaryNumber"].ToString()))
                        {
                            model.TemporaryNumber = dr["TemporaryNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            model.ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            model.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            model.StatusName = dr["StatusName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                        {
                            model.EmalId = dr["EmalId"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                        {
                            model.Mobile = dr["Mobile"]?.ToString() ?? "";
                        }
                    }
                }
            }

            return model;
        }


        public int CheckApplicationExist(int schemeId, int userId, int ApplicationId, string mobileNumber, string aadharNumber, string familyCardNumber)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_SchemeId", Value = Convert.ToString(schemeId) },
                new MySqlParameter(){ ParameterName = "p_UserId", Value = Convert.ToString(userId) },
                new MySqlParameter(){ ParameterName = "p_ApplicationId", Value = Convert.ToString(ApplicationId) },
                new MySqlParameter(){ ParameterName = "p_MobileNumber", Value = Convert.ToString(mobileNumber) },
                new MySqlParameter(){ ParameterName = "p_AadharNumber", Value = Convert.ToString(aadharNumber) },
                new MySqlParameter(){ ParameterName = "p_FamilyCardNumber", Value = Convert.ToString(familyCardNumber) }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_CheckApplicationExist", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }


        #region SGH Member

        public int Save_SGH_Member(SGHMemberDetailsModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_Id", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "p_SGHId", Value = Convert.ToString(model.SGHId) },
                new MySqlParameter(){ ParameterName = "p_MasterId", Value = Convert.ToString(model.MasterId) },
                new MySqlParameter(){ ParameterName = "p_FirstName", Value = Convert.ToString(model.FirstName) },
                new MySqlParameter(){ ParameterName = "p_LastName", Value = Convert.ToString(model.LastName) },
                new MySqlParameter(){ ParameterName = "p_FathersName", Value = Convert.ToString(model.FathersName) },
                new MySqlParameter(){ ParameterName = "p_DOB", Value = Convert.ToString(model.DOB) },
                new MySqlParameter(){ ParameterName = "p_SavedBy", Value = _currentUserId }
                 };

            string res = _mySqlHelper.ExecuteScalar("Scheme_Save_Sgh_Members", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public bool Delete_SGH_Member(int Id)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd");
            string Query = "UPDATE scheme_sgh_members SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + Id + ";";
            bool res = _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
            return res;
        }
        public List<SGHMemberDetailsModel> Get_SGH_Member(int Id = 0, int MemberId = 0)
        {
            List<SGHMemberDetailsModel> list = new List<SGHMemberDetailsModel>();

            string Query = "SELECT Id, SGHId, FirstName, LastName, FathersName, DOB, MasterId FROM scheme_sgh_members WHERE Ifnull(Deletedby, 0)=0 AND ";

            if (Id > 0)
            {
                Query += "Id=" + Id + " AND ";
            }
            if (MemberId > 0)
            {
                Query += "MasterId=" + MemberId + " AND ";
            }

            Query = Query.Remove(Query.Length - 4);

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SGHMemberDetailsModel item = new SGHMemberDetailsModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            item.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SGHId"].ToString()))
                        {
                            item.SGHId = Convert.ToInt32(dr["SGHId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            item.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                        {
                            item.FathersName = dr["FathersName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DOB"].ToString()))
                        {
                            item.DOB = dr["DOB"]?.ToString() ?? "";
                        }

                        list.Add(item);
                    }
                }
            }

            return list;
        }
        public SGHMemberDetailsModel Get_SGH_Member_ById(int Id, int MasterId)
        {
            SGHMemberDetailsModel model = new SGHMemberDetailsModel();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "pMemberId", Value = Id},
                new MySqlParameter(){ ParameterName = "pMasterId", Value = MasterId},
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId }
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Scheme_Get_Member_Details", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SGHId"].ToString()))
                        {
                            model.SGHId = Convert.ToInt32(dr["SGHId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                        {
                            model.FathersName = dr["FathersName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DOB"].ToString()))
                        {
                            model.DOB = dr["DOB"]?.ToString() ?? "";
                        }
                    }
                }
                if (ds != null && ds.Tables.Count > 1 && ds.Tables[1] != null)
                {
                    model.SGHDetailsList = new List<Scheme_DocumentDetails>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        Scheme_DocumentDetails documentDetails = new Scheme_DocumentDetails();
                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            documentDetails.Id = Convert.ToInt32(dr["Id"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            documentDetails.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MemberId"].ToString()))
                        {
                            documentDetails.MemberId = Convert.ToInt32(dr["MemberId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentCategoryId"].ToString()))
                        {
                            documentDetails.DocumentCategoryId = Convert.ToInt32(dr["DocumentCategoryId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentGroup"].ToString()))
                        {
                            documentDetails.DocumentType = dr["DocumentGroup"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentCategoryName"].ToString()))
                        {
                            documentDetails.DocumentCategoryName = dr["DocumentCategoryName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentId"].ToString()))
                        {
                            documentDetails.DocumentId = Convert.ToInt32(dr["DocumentId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                        {
                            documentDetails.IsRequired = Convert.ToBoolean(Convert.ToInt32(dr["IsRequired"].ToString()));
                        }
                        if (!string.IsNullOrEmpty(dr["DocOrCertNumber"].ToString()))
                        {
                            documentDetails.DocOrCertNumber = dr["DocOrCertNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IssueAuthority"].ToString()))
                        {
                            documentDetails.IssueAuthority = dr["IssueAuthority"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IssueDate"].ToString()))
                        {
                            documentDetails.IssueDate = Convert.ToDateTime(dr["IssueDate"].ToString()).ToString("dd/MM/yyyy");
                        }
                        if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                        {
                            documentDetails.OriginalFileName = dr["OriginalFileName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                        {
                            documentDetails.SavedFileName = dr["SavedFileName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FileType"].ToString()))
                        {
                            documentDetails.FileType = dr["FileType"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DocumentName"].ToString()))
                        {
                            documentDetails.DocumentName = dr["DocumentName"]?.ToString() ?? "";
                        }

                        model.SGHDetailsList.Add(documentDetails);
                    }
                }

            }

            return model;
        }
        #endregion SGH Member

        public PaymentTempValueModel Get_ApplicationPaymentLog(int ApplicationId)
        {
            PaymentTempValueModel model = new PaymentTempValueModel();

            string Query = @"SELECT PaymentOrderIdTempLog, PaymentTempLog FROM scheme_masterdetails WHERE Id=" + ApplicationId + ";";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["PaymentOrderIdTempLog"].ToString()))
                        {
                            model.PaymentOrderIdTempLog = dr["PaymentOrderIdTempLog"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PaymentTempLog"].ToString()))
                        {
                            model.PaymentTempLog = dr["PaymentTempLog"]?.ToString() ?? "";
                        }
                    }
                }
            }
            model.ApplicationId = ApplicationId;
            return model;
        }

        public bool Save_ApplicationPaymentLog(PaymentTempValueModel model)
        {
            string Query = @"UPDATE scheme_masterdetails SET PaymentOrderIdTempLog='" + model.PaymentOrderIdTempLog + "', PaymentTempLog='" + model.PaymentTempLog + "' WHERE Id=" + model.ApplicationId + ";";
            return _mySqlHelper.ExecuteNonQuery(Query, CommandType.Text);
        }

        public decimal Scheme_GetLoanMaxApprovalPercentage(string SchemeCode, decimal loanAmount)
        {
            MySqlParameter[] param = new MySqlParameter[]
            {
            new MySqlParameter(){ ParameterName = "pSchemeCode", Value = Convert.ToString(SchemeCode) },
            new MySqlParameter(){ ParameterName = "pLoanAmount", Value = Convert.ToString(loanAmount) }
            };
            string res = _mySqlHelper.ExecuteScalar("Scheme_GetLoanMaxApprovalPercentage", CommandType.StoredProcedure, param);

            return Convert.ToDecimal(res);
        }

        public Scheme_Loandetails GetLoanDetails(int MasterId)
        {
            Scheme_Loandetails model_edu = new Scheme_Loandetails();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_Id", Value = MasterId},
            };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetCostDetails", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["ID"].ToString()))
                        {
                            model_edu.Id = Convert.ToInt32(dr["ID"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                        {
                            model_edu.MasterId = Convert.ToInt32(dr["MasterId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Caste"].ToString()))
                        {
                            model_edu.Caste = Convert.ToInt32(dr["Caste"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                        {
                            model_edu.Finance_Loan = Convert.ToDecimal(dr["Finance_Loan"].ToString());
                        }
                    }
                }
            }
            return model_edu;
        }

        public SchemeSubsidyConfigurationModel Scheme_GetSubsidyAmountByCommunity(int Id, int SchemeId)
        {
            string Query = "SELECT ifnull(SubsidyCost,0) as SubsidyCost, ifnull(SubsidyPercentage,0) as SubsidyPercentage FROM config_scheme_subsidy_configuration WHERE SchemeId=" + SchemeId + " and CommunityId=IFNULL((SELECT Caste FROM scheme_generaldetails WHERE MasterId= " + Id + " LIMIT 1),0);";
            SchemeSubsidyConfigurationModel model = new SchemeSubsidyConfigurationModel();
            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["SubsidyCost"].ToString()))
                        {
                            model.SubsidyCost = Convert.ToDecimal(dr["SubsidyCost"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyPercentage"].ToString()))
                        {
                            model.SubsidyPercentage = Convert.ToDecimal(dr["SubsidyPercentage"]?.ToString() ?? "0");
                        }
                    }
                }
            }

            return model;
        }




        public int SaveScheme_Utilisation_Certificate(SchemeUtilisationCertificateModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = Convert.ToString(model.SchemeId) },
                new MySqlParameter(){ ParameterName = "pApplicationId", Value = Convert.ToString(model.ApplicationId) },
                new MySqlParameter(){ ParameterName = "pNameAndAddress", Value = Convert.ToString(model.NameAndAddress) },
                new MySqlParameter(){ ParameterName = "pNameOfTrade", Value = Convert.ToString(model.NameOfTrade) },
                new MySqlParameter(){ ParameterName = "pNodalNumber", Value = Convert.ToString(model.NodalNumber) },
                new MySqlParameter(){ ParameterName = "pSubsidy", Value = Convert.ToString(model.Subsidy) },
                new MySqlParameter(){ ParameterName = "pPromotorContribution", Value = Convert.ToString(model.PromotorContribution) },
                new MySqlParameter(){ ParameterName = "pBankLoan", Value = Convert.ToString(model.BankLoan) },
                new MySqlParameter(){ ParameterName = "pTotalAmountReleased", Value =Convert.ToString(model.TotalAmountReleased) },
                new MySqlParameter(){ ParameterName = "pDateOfLoanSanction", Value = model.DateOfLoanSanction },
                new MySqlParameter(){ ParameterName = "pDateOfDisbursement", Value = model.DateOfDisbursement },
                new MySqlParameter(){ ParameterName = "pDateOfAssetCreated", Value = model.DateOfAssetCreated },
                new MySqlParameter(){ ParameterName = "pDateOfAssetVerified", Value = model.DateOfAssetVerified },
                new MySqlParameter(){ ParameterName = "pLoanAccountNumber", Value = Convert.ToString(model.LoanAccountNumber) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_Utilisation_Certificate_SaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }
        public List<SchemeUtilisationCertificateModel> Get_Utilisation_Certificate(int Id = 0, int ApplicationId = 0)
        {
            List<SchemeUtilisationCertificateModel> list = new List<SchemeUtilisationCertificateModel>();
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(Id) },
                new MySqlParameter(){ ParameterName = "pApplicationId", Value = Convert.ToString(ApplicationId) },
               };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_Utilisation_Certificate_SaveUpdate_Get", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeUtilisationCertificateModel model = new SchemeUtilisationCertificateModel();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationId"].ToString()))
                        {
                            model.ApplicationId = Convert.ToInt32(dr["ApplicationId"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["NameAndAddress"].ToString()))
                        {
                            model.NameAndAddress = dr["NameAndAddress"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTrade"].ToString()))
                        {
                            model.NameOfTrade = dr["NameOfTrade"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NodalNumber"].ToString()))
                        {
                            model.NodalNumber = dr["NodalNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Subsidy"].ToString()))
                        {
                            model.Subsidy = Convert.ToDecimal(dr["Subsidy"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["PromotorContribution"].ToString()))
                        {
                            model.PromotorContribution = Convert.ToDecimal(dr["PromotorContribution"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["BankLoan"].ToString()))
                        {
                            model.BankLoan = Convert.ToDecimal(dr["BankLoan"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["TotalAmountReleased"].ToString()))
                        {
                            model.TotalAmountReleased = Convert.ToDecimal(dr["TotalAmountReleased"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfLoanSanction"].ToString()))
                        {
                            model.DateOfLoanSanction = Convert.ToDateTime(dr["DateOfLoanSanction"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfDisbursement"].ToString()))
                        {
                            model.DateOfDisbursement = Convert.ToDateTime(dr["DateOfDisbursement"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfAssetCreated"].ToString()))
                        {
                            model.DateOfAssetCreated = Convert.ToDateTime(dr["DateOfAssetCreated"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["DateOfAssetVerified"].ToString()))
                        {
                            model.DateOfAssetVerified = Convert.ToDateTime(dr["DateOfAssetVerified"]?.ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["LoanAccountNumber"].ToString()))
                        {
                            model.LoanAccountNumber = dr["LoanAccountNumber"]?.ToString() ?? "";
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

                        list.Add(model);
                    }
                }
            }

            return list;
        }
        public int Delete_Utilisation_Certificate(int Id)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd");

            string Query = "UPDATE Scheme_Utilisation_Certificate SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + Id;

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
        public int SaveScheme_Scheme_Form_3(SchemeForm3Model model)
        {
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(model.Id) },
                new MySqlParameter(){ ParameterName = "pSchemeId", Value = Convert.ToString(model.SchemeId) },
                new MySqlParameter(){ ParameterName = "pApplicationId", Value = Convert.ToString(model.ApplicationId) },
                new MySqlParameter(){ ParameterName = "pNameAndAddress", Value = Convert.ToString(model.NameAndAddress) },
                new MySqlParameter(){ ParameterName = "pNameOfTrade", Value = Convert.ToString(model.NameOfTrade) },
                new MySqlParameter(){ ParameterName = "pTAHDCORefNumber", Value = Convert.ToString(model.TAHDCORefNumber) },
                new MySqlParameter(){ ParameterName = "pSubsidy", Value = Convert.ToString(model.Subsidy) },
                new MySqlParameter(){ ParameterName = "pPromotorContribution", Value = Convert.ToString(model.PromotorContribution) },
                new MySqlParameter(){ ParameterName = "pBankLoan", Value = Convert.ToString(model.BankLoan) },
                new MySqlParameter(){ ParameterName = "pTotalUtilCost", Value =Convert.ToString(model.TotalUtilCost) },
                new MySqlParameter(){ ParameterName = "pSavedBy", Value = _currentUserId }
               };
            string res = _mySqlHelper.ExecuteScalar("Scheme_Form_3_SaveUpdate", CommandType.StoredProcedure, param);

            return Convert.ToInt32(res);
        }

        public List<SchemeForm3Model> Get_Scheme_Form_3(int Id = 0, int ApplicationId = 0)
        {
            List<SchemeForm3Model> list = new List<SchemeForm3Model>();
            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "pId", Value = Convert.ToString(Id) },
                new MySqlParameter(){ ParameterName = "pApplicationId", Value = Convert.ToString(ApplicationId) },
               };
            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_Form_3_Get", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchemeForm3Model model = new SchemeForm3Model();

                        if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                        {
                            model.Id = Convert.ToInt32(dr["Id"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            model.SchemeId = Convert.ToInt32(dr["SchemeId"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationId"].ToString()))
                        {
                            model.ApplicationId = Convert.ToInt32(dr["ApplicationId"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["NameAndAddress"].ToString()))
                        {
                            model.NameAndAddress = dr["NameAndAddress"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTrade"].ToString()))
                        {
                            model.NameOfTrade = dr["NameOfTrade"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TAHDCORefNumber"].ToString()))
                        {
                            model.TAHDCORefNumber = dr["TAHDCORefNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Subsidy"].ToString()))
                        {
                            model.Subsidy = Convert.ToDecimal(dr["Subsidy"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["PromotorContribution"].ToString()))
                        {
                            model.PromotorContribution = Convert.ToDecimal(dr["PromotorContribution"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["BankLoan"].ToString()))
                        {
                            model.BankLoan = Convert.ToDecimal(dr["BankLoan"]?.ToString() ?? "0");
                        }
                        if (!string.IsNullOrEmpty(dr["TotalUtilCost"].ToString()))
                        {
                            model.TotalUtilCost = Convert.ToDecimal(dr["TotalUtilCost"]?.ToString());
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

                        list.Add(model);
                    }
                }
            }

            return list;
        }
        public int Delete_Form3(int Id)
        {
            string DateString = DateTime.Now.ToString("yyyy-MM-dd");

            string Query = "UPDATE Scheme_Form_3 SET Deletedby=" + _currentUserId + ", DeletedDate='" + DateString + "' WHERE Id=" + Id;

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

        public FtpsConfigurationModel GetSubsidyAmountAndBeneficiaryContribution(int HP)
        {
            string Query = "SELECT Subsidy, BeneficiaryContribution FROM ftps_configuration WHERE HorsePower = " + HP + ";";
            FtpsConfigurationModel model = new FtpsConfigurationModel();

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    if (!string.IsNullOrEmpty(dr["Subsidy"].ToString()))
                    {
                        model.Subsidy = Convert.ToDouble(dr["Subsidy"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dr["BeneficiaryContribution"].ToString()))
                    {
                        model.BeneficiaryContribution = Convert.ToDouble(dr["BeneficiaryContribution"].ToString());
                    }
                }
            }

            return model;
        }

        public int checkApplicationDuplicate(Guid validationChck)
        {
            if (validationChck == Guid.Empty)
            {
                return 0;
            }

            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pValidationGuid", Value =validationChck }
              };
            string res = _mySqlHelper.ExecuteScalar("Scheme_checkApplicationDuplicate", CommandType.StoredProcedure, param);

            int.TryParse(res, out int duplicateMasterId);
            return duplicateMasterId;

        }

        public int checkApprovalDuplicate(Guid validationChck)
        {
            if (validationChck == Guid.Empty)
            {
                return 0;
            }

            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "pValidationGuid", Value =validationChck }
              };
            string res = _mySqlHelper.ExecuteScalar("Scheme_checkApprovalDuplicate", CommandType.StoredProcedure, param);

            int.TryParse(res, out int duplicateApprovalId);
            return duplicateApprovalId;

        }

        public List<DocumentListModel> GetDocumetListbyId(int masterId)
        {
            List<DocumentListModel> list = new List<DocumentListModel>();

            MySqlParameter[] param = new MySqlParameter[]
             {
                new MySqlParameter(){ ParameterName = "p_Id", Value = masterId },
             };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Scheme_GetDocumetListbyId", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        DocumentListModel model = new DocumentListModel();
                        if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                        {
                            model.OriginalFileName = dr["OriginalFileName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                        {
                            model.SavedFileName = dr["SavedFileName"].ToString() ?? "";
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }

        public List<ApplicantGenderUpdateModel> GetApplicationToUpdateGender()
        {
            List<ApplicantGenderUpdateModel> list = new List<ApplicantGenderUpdateModel>();

            string Query = @"
                        SELECT 
                        SM.Id AS MasterTableId, 
                        SM.SchemeId,
                        SG.Id AS GeneralTableId, 
                        SM.ApplicantImage,
                        SM.ApplicantImageFileType,
                        (case when ifnull(SM.ApplicationNumber,'')='' then  SM.TemporaryNumber else SM.ApplicationNumber end) AS RecordNumber,
                        SG.FirstName AS FirstName, 
                        SG.LastName AS LastName,
                        SG.Gender,
                        csm.StatusName,
                        SM.StatusCode
                        FROM scheme_masterdetails SM
                        INNER JOIN scheme_generaldetails SG ON SG.MasterId = SM.Id
                        INNER JOIN config_statusmaster csm ON csm.StatusCode = SM.StatusCode
                        WHERE (CASE WHEN SM.StatusCode='SAVED' AND DATEDIFF(CURDATE(), SM.UpdatedDate) > 7 THEN 1 ELSE 0 END) = 0 ORDER BY SM.Id
                ";

            using (DataTable dt = _mySqlHelper.ExecuteSelectCommand(Query, CommandType.Text))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ApplicantGenderUpdateModel item = new ApplicantGenderUpdateModel();

                        if (!string.IsNullOrEmpty(dr["MasterTableId"].ToString()))
                        {
                            item.MasterTableId = Convert.ToInt32(dr["MasterTableId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["GeneralTableId"].ToString()))
                        {
                            item.GeneralTableId = Convert.ToInt32(dr["GeneralTableId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeId"].ToString()))
                        {
                            item.SchemeId = Convert.ToInt32(dr["SchemeId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["Gender"].ToString()))
                        {
                            item.Gender = Convert.ToInt32(dr["Gender"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantImage"].ToString()))
                        {
                            item.ApplicantImage = dr["ApplicantImage"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicantImageFileType"].ToString()))
                        {
                            item.ApplicantImageFileType = dr["ApplicantImageFileType"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RecordNumber"].ToString()))
                        {
                            item.RecordNumber = dr["RecordNumber"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            item.FirstName = dr["FirstName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            item.LastName = dr["LastName"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusCode"].ToString()))
                        {
                            item.StatusCode = dr["StatusCode"]?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            item.StatusName = dr["StatusName"]?.ToString() ?? "";
                        }
                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public int UpdateApplicantGender(int GenderId, int GeneralTableId)
        {
            string Query = "UPDATE scheme_generaldetails SET Gender=" + GenderId + " WHERE Id=" + GeneralTableId;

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
