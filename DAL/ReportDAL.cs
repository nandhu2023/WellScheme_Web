using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using System.Data;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class ReportDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        private readonly int _currentUserId;

        // ACTIVE / CANCELED / DELETED

        public ReportDAL(string connectionstring, int currentUserId)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
            _currentUserId = currentUserId;
        }
        public List<ReportApplicationInfoModel> ApplicationInfo(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportApplicationInfoModel> list = new List<ReportApplicationInfoModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationInfo", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportApplicationInfoModel model = new ReportApplicationInfoModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.FirstName = dr["FirstName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.LastName = dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                            {
                                model.FathersName = dr["FathersName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["caste"].ToString()))
                            {
                                model.Community = dr["caste"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                            {
                                model.EmailId = dr["EmalId"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["religion"].ToString()))
                            {
                                model.Religion = dr["religion"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["gender"].ToString()))
                            {
                                model.Gender = dr["gender"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsAvailedAnyAssistance"].ToString()))
                            {
                                model.PastAssistanceFromTahdco = (Convert.ToBoolean(Convert.ToInt32(dr["IsAvailedAnyAssistance"]))) == true ? "YES" : "NO";
                            }
                            if (!string.IsNullOrEmpty(dr["RefNo"].ToString()))
                            {
                                model.Refnumber = dr["RefNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["subcaste"].ToString()))
                            {
                                model.Caste = dr["subcaste"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                            {
                                model.Mobile = dr["Mobile"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                            {
                                model.AlternateMobile = dr["AlternateMobile"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                            {
                                model.EmailId = dr["EmalId"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["genAge"].ToString()))
                            {
                                model.Age = dr["genAge"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["genDOB"].ToString()))
                            {
                                model.DateOfBirth = dr["genDOB"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EducationalQualification"].ToString()))
                            {
                                model.EducationalQualification = dr["EducationalQualification"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EducationIds"].ToString()))
                            {
                                model.EducationalQualificationMajor = dr["EducationIds"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DepartmentName"].ToString()))
                            {
                                model.OtherDepartmentName = dr["DepartmentName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DifferentialAbilityIds"].ToString()))
                            {
                                model.DifferentlyAbled = dr["DifferentialAbilityIds"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsMemberInSGH"].ToString()))
                            {
                                model.IApplicantMember = dr["IsMemberInSGH"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["gendistrict"].ToString()))
                            {
                                model.District = dr["gendistrict"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["gentaluk"].ToString()))
                            {
                                model.Taluk = dr["gentaluk"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["genvillage"].ToString()))
                            {
                                model.Village = dr["genvillage"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                            {
                                model.Address1 = dr["Street1"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                            {
                                model.Address2 = dr["Street2"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Pincode"].ToString()))
                            {
                                model.Pincode = dr["Pincode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LocationId"].ToString()))
                            {
                                model.Location = dr["LocationId"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Blocks"].ToString()))
                            {
                                model.Block = dr["Blocks"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Villagepanchayat"].ToString()))
                            {
                                model.VillagePanchayat = dr["Villagepanchayat"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ward"].ToString()))
                            {
                                model.Ward = dr["ward"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["assemblyconstitution"].ToString()))
                            {
                                model.AssemblyConsitution = dr["assemblyconstitution"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Corporation"].ToString()))
                            {
                                model.Corporation = dr["Corporation"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AadharNumber"].ToString()))
                            {
                                model.AadharNumber = dr["AadharNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FamilyCardNumber"].ToString()))
                            {
                                model.FamilyCardNumber = dr["FamilyCardNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["VoterId"].ToString()))
                            {
                                model.VoterID = dr["VoterId"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EBNo"].ToString()))
                            {
                                model.EBNumber = dr["EBNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Occupation"].ToString()))
                            {
                                model.ApplicantOccupation = dr["Occupation"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AnnualIncome"].ToString()))
                            {
                                model.FamilyIncome = dr["AnnualIncome"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Municipality"].ToString()))
                            {
                                model.Municipality = dr["Municipality"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TownPanchayat"].ToString()))
                            {
                                model.TownPanchayat = dr["TownPanchayat"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_PromotorsCost"].ToString()))
                            {
                                model.PromotersContribution = dr["Finance_PromotorsCost"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                            {
                                model.BankLoanOthers = dr["Finance_Loan"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyPerScheme"].ToString()))
                            {
                                model.TahdcoSubsidy = dr["SubsidyPerScheme"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_Total"].ToString()))
                            {
                                model.Total = dr["Finance_Total"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Bank"].ToString()))
                            {
                                model.NameOftheBank = dr["Bank"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Branch"].ToString()))
                            {
                                model.NameOftheBranch = dr["Branch"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IFSC"].ToString()))
                            {
                                model.BranchIFSCCode = dr["IFSC"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ProjectOrQuotationAmount"].ToString()))
                            {
                                model.QuotationAmount = dr["ProjectOrQuotationAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                            {
                                model.QuotationDate = dr["Date"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Authority"].ToString()))
                            {
                                model.QuotationAuthority = dr["Authority"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CompanyGST"].ToString()))
                            {
                                model.CompanyGST = dr["CompanyGST"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Amount"].ToString()))
                            {
                                model.QuotationAmount = dr["Amount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BranchAddress"].ToString()))
                            {
                                model.BranchAddress = dr["BranchAddress"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Domain"].ToString()))
                            {
                                model.DomainName = dr["Domain"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubDomain"].ToString()))
                            {
                                model.SubDomainName = dr["SubDomain"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Activity"].ToString()))
                            {
                                model.Activity = dr["Activity"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubDomainOthers"].ToString()))
                            {
                                model.SubDomainOthers = dr["SubDomainOthers"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ActivityOthers"].ToString()))
                            {
                                model.ActivityOthers = dr["ActivityOthers"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                            {
                                model.ProjectCost = dr["ProjectCost"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CostOfLandBuildingRawMaterial"].ToString()))
                            {
                                model.CostOfLAndBuilding = dr["CostOfLandBuildingRawMaterial"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CostOfMachinery"].ToString()))
                            {
                                model.CostOfMachinery = dr["CostOfMachinery"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CostofFixedAssets"].ToString()))
                            {
                                model.CostofFixedAssets = dr["CostofFixedAssets"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MiscellaneousCost"].ToString()))
                            {
                                model.CostOfMiscilleneous = dr["MiscellaneousCost"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WorkingCapital"].ToString()))
                            {
                                model.WorkingCapital = dr["WorkingCapital"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Total"].ToString()))
                            {
                                model.Totalrs = dr["Total"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DetailsOfLandOwner"].ToString()))
                            {
                                model.LandDetails = dr["DetailsOfLandOwner"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ClassificationOfLand"].ToString()))
                            {
                                model.LandClassification = dr["ClassificationOfLand"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Taluk"].ToString()))
                            {
                                model.TradeTaluk = dr["Taluk"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Village"].ToString()))
                            {
                                model.TradeVillage = dr["Village"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Extend"].ToString()))
                            {
                                model.Extend = dr["Extend"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DetailsOfDevelopmentActivities"].ToString()))
                            {
                                model.DetailsOfDevelopmentActivities = dr["DetailsOfDevelopmentActivities"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerName"].ToString()))
                            {
                                model.OwnerName = dr["OwnerName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                            {
                                model.TradeAddress1 = dr["Street1"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                            {
                                model.TradeAddress2 = dr["Street2"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerVillage"].ToString()))
                            {
                                model.LandVillage = dr["OwnerVillage"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                            {
                                model.ProjectCost = dr["ProjectCost"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerDistrict"].ToString()))
                            {
                                model.LandDistrict = dr["OwnerDistrict"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OwnerTaluk"].ToString()))
                            {
                                model.LandTaluk = dr["OwnerTaluk"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["landpincode"].ToString()))
                            {
                                model.LandPincode = dr["landpincode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SurveyNumber"].ToString()))
                            {
                                model.LandSurveyNumber = dr["SurveyNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LandPattaNo"].ToString()))
                            {
                                model.LandPattaNumber = dr["LandPattaNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WellOrBoreWell"].ToString()))
                            {
                                model.WellOrBoreWell = dr["WellOrBoreWell"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EBRegistrationNumber"].ToString()))
                            {
                                model.EbRegistrationNumber = dr["EBRegistrationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["AreaEBOfficeApplicantRegistered"].ToString()))
                            {
                                model.AreaEBOfficeApplicantRegistered = dr["AreaEBOfficeApplicantRegistered"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WaitingListNumber"].ToString()))
                            {
                                model.EbRegistrationWaitingListNumber = dr["WaitingListNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ConcernEBOffice"].ToString()))
                            {
                                model.EbRegistrationConcernedEBOffice = dr["ConcernEBOffice"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EBLoadApplied"].ToString()))
                            {
                                model.EBLoadApplied = dr["EBLoadApplied"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfTheVillageEBConnection"].ToString()))
                            {
                                model.NameOftheVillageEBConnctionReq = dr["NameOfTheVillageEBConnection"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["RelationhipToApplicant"].ToString()))
                            {
                                model.EduCoApplicant_Relationship = dr["RelationhipToApplicant"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssFirstName"].ToString()))
                            {
                                model.EduCoApplicant_FirstName = dr["CoBorrowerssFirstName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssLastName"].ToString()))
                            {
                                model.EduCoApplicant_LastName = dr["CoBorrowerssLastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FatherName"].ToString()))
                            {
                                model.EduCoApplicant_FathersName = dr["FatherName"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["CoBorrowerssCommunity"].ToString()))
                            {
                                model.EduCoApplicant_Community = dr["CoBorrowerssCommunity"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssCast"].ToString()))
                            {
                                model.EduCoApplicant_Caste = dr["CoBorrowerssCast"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoBorrowerssMobile"].ToString()))
                            {
                                model.EduCoApplicant_Mobile = dr["CoBorrowerssMobile"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["CoApplicantPANCardNumber"].ToString()))
                            {
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantVoterIdNumber"].ToString()))
                            {
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCardNumber"].ToString()))
                            {
                                model.EduCoApplicant_FamilyCardNo = dr["CoApplicantFamilyCardNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CoApplicantAadharNumber"].ToString()))
                            {
                                model.EduCoApplicant_Aadhar = dr["CoApplicantAadharNumber"].ToString() ?? "";
                            }

                            if (!string.IsNullOrEmpty(dr["FixedDepositOrCollateralSecurity"].ToString()))
                            {
                                model.EduSecurity = dr["FixedDepositOrCollateralSecurity"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MarginMoneyLoan"].ToString()))
                            {
                                model.Margin_Money_loan = dr["MarginMoneyLoan"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TINNo"].ToString()))
                            {
                                model.Quotation_TIN_No = dr["TINNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SalesRevenue"].ToString()))
                            {
                                model.Sale_revenue = dr["SalesRevenue"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ExpenditureForNormalYearOfOpre"].ToString()))
                            {
                                model.Expenditure_for_year = dr["ExpenditureForNormalYearOfOpre"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RawMaterialRequirment"].ToString()))
                            {
                                model.Raw_Material_requirment = dr["RawMaterialRequirment"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PowerRequirment"].ToString()))
                            {
                                model.Power_requirement = dr["PowerRequirment"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsPriorExperienceInRelevantField"].ToString()))
                            {
                            }
                            if (!string.IsNullOrEmpty(dr["IsTrainedUnderNSKFDC"].ToString()))
                            {
                                model.Trained_under_NSKFDC_Scheme = dr["IsTrainedUnderNSKFDC"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BeneficiaryCategory"].ToString()))
                            {
                                model.Beneficiary_Category = dr["BeneficiaryCategory"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MSIdNo"].ToString()))
                            {
                                model.MS_Id = dr["MSIdNo"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["RelationWithSafaiKaramachari"].ToString()))
                            {
                                model.Relation_with_Safai_KaramachariManual_Scavenger = dr["RelationWithSafaiKaramachari"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanDetails"].ToString()))
                            {
                                model.Previous_NSKFDC_Loan_Details = dr["PreviousNSKFDCLoanDetails"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAvailedFor"].ToString()))
                            {
                                model.Previous_NSKFDC_Loan_availed_for_ = dr["PreviousNSKFDCLoanAvailedFor"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanTradeAndYear"].ToString()))
                            {
                                model.Previous_NSKFDC_Loan_Trade_and_year = dr["PreviousNSKFDCLoanTradeAndYear"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAmount"].ToString()))
                            {
                                model.Previous_NSKFDC_Loan_amount = dr["PreviousNSKFDCLoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfTheOrganizationApplicantWorking"].ToString()))
                            {
                                model.Name_of_the_Organization_applicant_working = dr["NameOfTheOrganizationApplicantWorking"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["WorkingOrganizationAddress"].ToString()))
                            {
                                model.Working_Organization_Address = dr["WorkingOrganizationAddress"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                            {
                                model.Skill_requirement = dr["SkillRequirement"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Year1"].ToString()))
                            {
                                model.SHGProfitability1styear = dr["Year1"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Year1NetProfit"].ToString()))
                            {
                                model.SHGNetProfit1styear = dr["Year1NetProfit"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Year2"].ToString()))
                            {
                                model.SHGProfitability2styear = dr["Year2"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Year2NetProfit"].ToString()))
                            {
                                model.SHGNetProfit2styear = dr["Year2NetProfit"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Year3"].ToString()))
                            {
                                model.SHGProfitability3rdyear = dr["Year3"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Year3NetProfit"].ToString()))
                            {
                                model.SHGNetProfit3rdyear = dr["Year3NetProfit"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["MakkaludanMudhalvar"].ToString()))
                            {
                                model.MakkaludanMudhalvar = dr["MakkaludanMudhalvar"].ToString() ?? "";
                            }

                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public RegistrationFilterResponseModel<ReportApplicationInfoModel> ApplicationInfo1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportApplicationInfoModel> list = new List<ReportApplicationInfoModel>();
            RegistrationFilterResponseModel<ReportApplicationInfoModel> modesl = new RegistrationFilterResponseModel<ReportApplicationInfoModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet dS = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationInfo_Paging", CommandType.StoredProcedure, param))
            {
                if (dS != null && dS.Tables.Count >= 0 && dS.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dS.Tables[0].Rows)
                    {
                        ReportApplicationInfoModel model = new ReportApplicationInfoModel();
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = dr["SchemeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                        {
                            model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                        {
                            model.FirstName = dr["FirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                        {
                            model.LastName = dr["LastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                        {
                            model.FathersName = dr["FathersName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgcasteId"].ToString()))
                        {
                            model.sgcasteId = dr["sgcasteId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                        {
                            model.EmailId = dr["EmalId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgreligionId"].ToString()))
                        {
                            model.sgreligionId = dr["sgreligionId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sggenderId"].ToString()))
                        {
                            model.sggenderId = dr["sggenderId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsAvailedAnyAssistance"].ToString()))
                        {
                            model.PastAssistanceFromTahdco = (Convert.ToBoolean(Convert.ToInt32(dr["IsAvailedAnyAssistance"]))) == true ? "YES" : "NO";
                        }
                        if (!string.IsNullOrEmpty(dr["RefNo"].ToString()))
                        {
                            model.Refnumber = dr["RefNo"].ToString() ?? "";
                        }
                        // cate is subcasteid. religion is casteid
                        if (!string.IsNullOrEmpty(dr["sgSubCasteId"].ToString()))
                        {
                            model.sgSubCasteId = dr["sgSubCasteId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Mobile"].ToString()))
                        {
                            model.Mobile = dr["Mobile"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AlternateMobile"].ToString()))
                        {
                            model.AlternateMobile = dr["AlternateMobile"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EmalId"].ToString()))
                        {
                            model.EmailId = dr["EmalId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["genAge"].ToString()))
                        {
                            model.Age = dr["genAge"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["genDOB"].ToString()))
                        {
                            model.DateOfBirth = dr["genDOB"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgeducationalQualificationID"].ToString()))
                        {
                            model.EducationalQualification = dr["sgeducationalQualificationID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EducationIds"].ToString()))
                        {
                            model.EducationalQualificationMajor = dr["EducationIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DepartmentName"].ToString()))
                        {
                            model.OtherDepartmentName = dr["DepartmentName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DifferentialAbilityIds"].ToString()))
                        {
                            model.DifferentlyAbled = dr["DifferentialAbilityIds"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsMemberInSGH"].ToString()))
                        {
                            model.IApplicantMember = dr["IsMemberInSGH"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgDistrictId"].ToString()))
                        {
                            model.sgDistrictId = dr["sgDistrictId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgTalukId"].ToString()))
                        {
                            model.sgTalukId = dr["sgTalukId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgVillage"].ToString()))
                        {
                            model.sgVillage = dr["sgVillage"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                        {
                            model.Address1 = dr["Street1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                        {
                            model.Address2 = dr["Street2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Pincode"].ToString()))
                        {
                            model.Pincode = dr["Pincode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LocationId"].ToString()))
                        {
                            model.Location = dr["LocationId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgBlockId"].ToString()))
                        {
                            model.sgBlockId = dr["sgBlockId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgVillagePanchayatId"].ToString()))
                        {
                            model.sgVillagePanchayatId = dr["sgVillagePanchayatId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ward"].ToString()))
                        {
                            model.Ward = dr["ward"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgAssemblyConstitutionId"].ToString()))
                        {
                            model.sgAssemblyConstitutionId = dr["sgAssemblyConstitutionId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgCorporationId"].ToString()))
                        {
                            model.sgCorporationId = dr["sgCorporationId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AadharNumber"].ToString()))
                        {
                            model.AadharNumber = dr["AadharNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FamilyCardNumber"].ToString()))
                        {
                            model.FamilyCardNumber = dr["FamilyCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["VoterId"].ToString()))
                        {
                            model.VoterID = dr["VoterId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EBNo"].ToString()))
                        {
                            model.EBNumber = dr["EBNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Occupation"].ToString()))
                        {
                            model.ApplicantOccupation = dr["Occupation"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AnnualIncome"].ToString()))
                        {
                            model.FamilyIncome = dr["AnnualIncome"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgMunicipalityId"].ToString()))
                        {
                            model.sgMunicipalityId = dr["sgMunicipalityId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["sgTownPanchayatId"].ToString()))
                        {
                            model.sgTownPanchayatId = dr["sgTownPanchayatId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_PromotorsCost"].ToString()))
                        {
                            model.PromotersContribution = dr["Finance_PromotorsCost"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                        {
                            model.BankLoanOthers = dr["Finance_Loan"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SubsidyPerScheme"].ToString()))
                        {
                            model.TahdcoSubsidy = dr["SubsidyPerScheme"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Finance_Total"].ToString()))
                        {
                            model.Total = dr["Finance_Total"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["scBankId"].ToString()))
                        {
                            model.scBankId = dr["scBankId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["scBranchId"].ToString()))
                        {
                            model.scBranchId = dr["scBranchId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IFSC"].ToString()))
                        {
                            model.BranchIFSCCode = dr["IFSC"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ProjectOrQuotationAmount"].ToString()))
                        {
                            model.QuotationAmount = dr["ProjectOrQuotationAmount"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Date"].ToString()))
                        {
                            model.QuotationDate = dr["Date"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Authority"].ToString()))
                        {
                            model.QuotationAuthority = dr["Authority"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CompanyGST"].ToString()))
                        {
                            model.CompanyGST = dr["CompanyGST"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Amount"].ToString()))
                        {
                            model.QuotationAmount = dr["Amount"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BranchAddress"].ToString()))
                        {
                            model.BranchAddress = dr["BranchAddress"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["staDomainId"].ToString()))
                        {
                            model.staDomainId = dr["staDomainId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["staSubDomainId"].ToString()))
                        {
                            model.staSubDomainId = dr["staSubDomainId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["staActivityId"].ToString()))
                        {
                            model.staActivityId = dr["staActivityId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SubDomainOthers"].ToString()))
                        {
                            model.SubDomainOthers = dr["SubDomainOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ActivityOthers"].ToString()))
                        {
                            model.ActivityOthers = dr["ActivityOthers"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                        {
                            model.ProjectCost = dr["ProjectCost"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CostOfLandBuildingRawMaterial"].ToString()))
                        {
                            model.CostOfLAndBuilding = dr["CostOfLandBuildingRawMaterial"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CostOfMachinery"].ToString()))
                        {
                            model.CostOfMachinery = dr["CostOfMachinery"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CostofFixedAssets"].ToString()))
                        {
                            model.CostofFixedAssets = dr["CostofFixedAssets"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["MiscellaneousCost"].ToString()))
                        {
                            model.CostOfMiscilleneous = dr["MiscellaneousCost"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WorkingCapital"].ToString()))
                        {
                            model.WorkingCapital = dr["WorkingCapital"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Total"].ToString()))
                        {
                            model.Totalrs = dr["Total"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DetailsOfLandOwner"].ToString()))
                        {
                            model.LandDetails = dr["DetailsOfLandOwner"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["slClassificationOfLandId"].ToString()))
                        {
                            model.slClassificationOfLandId = dr["slClassificationOfLandId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["staTradeLocation_DistrictId"].ToString()))
                        {
                            model.staTradeLocation_DistrictId = dr["staTradeLocation_DistrictId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["staTradeLocation_TalukId"].ToString()))
                        {
                            model.staTradeLocation_TalukId = dr["staTradeLocation_TalukId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["staTradeLocation_Village"].ToString()))
                        {
                            model.staTradeLocation_Village = dr["staTradeLocation_Village"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Extend"].ToString()))
                        {
                            model.Extend = dr["Extend"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["DetailsOfDevelopmentActivities"].ToString()))
                        {
                            model.DetailsOfDevelopmentActivities = dr["DetailsOfDevelopmentActivities"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OwnerName"].ToString()))
                        {
                            model.OwnerName = dr["OwnerName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street1"].ToString()))
                        {
                            model.TradeAddress1 = dr["Street1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Street2"].ToString()))
                        {
                            model.TradeAddress2 = dr["Street2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["OwnerVillage"].ToString()))
                        {
                            model.LandVillage = dr["OwnerVillage"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ProjectCost"].ToString()))
                        {
                            model.ProjectCost = dr["ProjectCost"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["slOwnerDistrict"].ToString()))
                        {
                            model.slOwnerDistrict = dr["slOwnerDistrict"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["slOwnerTaluk"].ToString()))
                        {
                            model.slOwnerTaluk = dr["slOwnerTaluk"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["landpincode"].ToString()))
                        {
                            model.LandPincode = dr["landpincode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SurveyNumber"].ToString()))
                        {
                            model.LandSurveyNumber = dr["SurveyNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LandPattaNo"].ToString()))
                        {
                            model.LandPattaNumber = dr["LandPattaNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WellOrBoreWell"].ToString()))
                        {
                            model.WellOrBoreWell = dr["WellOrBoreWell"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EBRegistrationNumber"].ToString()))
                        {
                            model.EbRegistrationNumber = dr["EBRegistrationNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["AreaEBOfficeApplicantRegistered"].ToString()))
                        {
                            model.AreaEBOfficeApplicantRegistered = dr["AreaEBOfficeApplicantRegistered"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WaitingListNumber"].ToString()))
                        {
                            model.EbRegistrationWaitingListNumber = dr["WaitingListNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ConcernEBOffice"].ToString()))
                        {
                            model.EbRegistrationConcernedEBOffice = dr["ConcernEBOffice"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["EBLoadApplied"].ToString()))
                        {
                            model.EBLoadApplied = dr["EBLoadApplied"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTheVillageEBConnection"].ToString()))
                        {
                            model.NameOftheVillageEBConnctionReq = dr["NameOfTheVillageEBConnection"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["RelationhipToApplicant"].ToString()))
                        {
                            model.EduCoApplicant_Relationship = dr["RelationhipToApplicant"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssFirstName"].ToString()))
                        {
                            model.EduCoApplicant_FirstName = dr["CoBorrowerssFirstName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssLastName"].ToString()))
                        {
                            model.EduCoApplicant_LastName = dr["CoBorrowerssLastName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FatherName"].ToString()))
                        {
                            model.EduCoApplicant_FathersName = dr["FatherName"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["eduqCoBorrowerssCommunityId"].ToString()))
                        {
                            model.eduqCoBorrowerssCommunityId = dr["eduqCoBorrowerssCommunityId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["eduqCoBorrowerssCasteId"].ToString()))
                        {
                            model.eduqCoBorrowerssCasteId = dr["eduqCoBorrowerssCasteId"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoBorrowerssMobile"].ToString()))
                        {
                            model.EduCoApplicant_Mobile = dr["CoBorrowerssMobile"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["CoApplicantPANCardNumber"].ToString()))
                        {
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantVoterIdNumber"].ToString()))
                        {
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCardNumber"].ToString()))
                        {
                            model.EduCoApplicant_FamilyCardNo = dr["CoApplicantFamilyCardNumber"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["CoApplicantAadharNumber"].ToString()))
                        {
                            model.EduCoApplicant_Aadhar = dr["CoApplicantAadharNumber"].ToString() ?? "";
                        }

                        if (!string.IsNullOrEmpty(dr["FixedDepositOrCollateralSecurity"].ToString()))
                        {
                            model.EduSecurity = dr["FixedDepositOrCollateralSecurity"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["MarginMoneyLoan"].ToString()))
                        {
                            model.Margin_Money_loan = dr["MarginMoneyLoan"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TINNo"].ToString()))
                        {
                            model.Quotation_TIN_No = dr["TINNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SalesRevenue"].ToString()))
                        {
                            model.Sale_revenue = dr["SalesRevenue"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ExpenditureForNormalYearOfOpre"].ToString()))
                        {
                            model.Expenditure_for_year = dr["ExpenditureForNormalYearOfOpre"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RawMaterialRequirment"].ToString()))
                        {
                            model.Raw_Material_requirment = dr["RawMaterialRequirment"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PowerRequirment"].ToString()))
                        {
                            model.Power_requirement = dr["PowerRequirment"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["IsPriorExperienceInRelevantField"].ToString()))
                        {
                        }
                        if (!string.IsNullOrEmpty(dr["IsTrainedUnderNSKFDC"].ToString()))
                        {
                            model.Trained_under_NSKFDC_Scheme = dr["IsTrainedUnderNSKFDC"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["BeneficiaryCategory"].ToString()))
                        {
                            model.Beneficiary_Category = dr["BeneficiaryCategory"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["MSIdNo"].ToString()))
                        {
                            model.MS_Id = dr["MSIdNo"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["RelationWithSafaiKaramachari"].ToString()))
                        {
                            model.Relation_with_Safai_KaramachariManual_Scavenger = dr["RelationWithSafaiKaramachari"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanDetails"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_Details = dr["PreviousNSKFDCLoanDetails"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAvailedFor"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_availed_for_ = dr["PreviousNSKFDCLoanAvailedFor"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanTradeAndYear"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_Trade_and_year = dr["PreviousNSKFDCLoanTradeAndYear"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["PreviousNSKFDCLoanAmount"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_amount = dr["PreviousNSKFDCLoanAmount"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["NameOfTheOrganizationApplicantWorking"].ToString()))
                        {
                            model.Name_of_the_Organization_applicant_working = dr["NameOfTheOrganizationApplicantWorking"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["WorkingOrganizationAddress"].ToString()))
                        {
                            model.Working_Organization_Address = dr["WorkingOrganizationAddress"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SkillRequirement"].ToString()))
                        {
                            model.Skill_requirement = dr["SkillRequirement"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Year1"].ToString()))
                        {
                            model.SHGProfitability1styear = dr["Year1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Year1NetProfit"].ToString()))
                        {
                            model.SHGNetProfit1styear = dr["Year1NetProfit"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Year2"].ToString()))
                        {
                            model.SHGProfitability2styear = dr["Year2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Year2NetProfit"].ToString()))
                        {
                            model.SHGNetProfit2styear = dr["Year2NetProfit"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Year3"].ToString()))
                        {
                            model.SHGProfitability3rdyear = dr["Year3"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["Year3NetProfit"].ToString()))
                        {
                            model.SHGNetProfit3rdyear = dr["Year3NetProfit"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["MakkaludanMudhalvar"].ToString()))
                        {
                            model.MakkaludanMudhalvar = dr["MakkaludanMudhalvar"].ToString() ?? "";
                        }

                        list.Add(model);
                    }
                    modesl.Records = list;
                }
                if (dS != null && dS.Tables.Count > 0 && dS.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in dS.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }

            return modesl;
        }


        public RegistrationFilterResponseModel<ReportApplicationInfoModel> ApplicationInfo2(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";
            string CommunityIds = sd.reportFilterModel?.Communities != null
    ? string.Join(',', sd.reportFilterModel?.Communities ?? new List<int>())
    : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportApplicationInfoModel> list = new List<ReportApplicationInfoModel>();
            RegistrationFilterResponseModel<ReportApplicationInfoModel> modesl = new RegistrationFilterResponseModel<ReportApplicationInfoModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_CommunityIds",  Value = CommunityIds }, // NEW
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet dS = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationInfo_Paging1", CommandType.StoredProcedure, param))
            {
                if (dS != null && dS.Tables.Count >= 0 && dS.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dS.Tables[0].Rows)
                    {
                        ReportApplicationInfoModel model = new ReportApplicationInfoModel();
                        if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                        {
                            model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                        {
                            model.SchemeName = dr["SchemeName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()) || !string.IsNullOrEmpty(dr["TEMPORARYNUMBER"].ToString()))
                        {
                            model.ApplicationNumber = !string.IsNullOrEmpty(dr["ApplicationNumber"]?.ToString() ?? "") ? dr["ApplicationNumber"].ToString() : dr["TEMPORARYNUMBER"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                        {
                            model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["ApprovedDate"].ToString()))
                        {
                            model.ApprovedDate = dr["ApprovedDate"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                        {
                            model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["FORM3COUNT"].ToString()))
                        {
                            model.FORM3COUNT = Convert.ToInt16(dr["FORM3COUNT"]);
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_FIRSTNAME"].ToString()))
                        {
                            model.FirstName = dr["GEN_FIRSTNAME"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_LASTNAME"].ToString()))
                        {
                            model.LastName = dr["GEN_LASTNAME"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_FATHERSNAME"].ToString()))
                        {
                            model.FathersName = dr["GEN_FATHERSNAME"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_CASTE"].ToString()))
                        {
                            model.Community = dr["GEN_CASTE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_EMALID"].ToString()))
                        {
                            model.EmailId = dr["GEN_EMALID"].ToString() ?? "";
                        }
                        // cate is subcasteid. religion is casteid
                        if (!string.IsNullOrEmpty(dr["GEN_SUBCASTE"].ToString()))
                        {
                            model.Caste = dr["GEN_SUBCASTE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_GENDER"].ToString()))
                        {
                            model.Gender = dr["GEN_GENDER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_ISAVAILEDANYASSISTANCE"].ToString()))
                        {
                            //model.PastAssistanceFromTahdco = (Convert.ToBoolean(Convert.ToInt32(dr["GEN_ISAVAILEDANYASSISTANCE"]))) == true ? "YES" : "NO";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_REFNO"].ToString()))
                        {
                            model.Refnumber = dr["GEN_REFNO"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_MOBILE"].ToString()))
                        {
                            model.Mobile = dr["GEN_MOBILE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_ALTERNATEMOBILE"].ToString()))
                        {
                            model.AlternateMobile = dr["GEN_ALTERNATEMOBILE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_AGE"].ToString()))
                        {
                            model.Age = dr["GEN_AGE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_DATEOFBIRTH"].ToString()))
                        {
                            model.DateOfBirth = dr["GEN_DATEOFBIRTH"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_EDUCATIONALQUALIFICATION"].ToString()))
                        {
                            model.EducationalQualification = dr["GEN_EDUCATIONALQUALIFICATION"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_EDUCATIONIDS"].ToString()))
                        {
                            model.EducationalQualificationMajor = dr["GEN_EDUCATIONIDS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_DIFFERENTIALABILITYIDS"].ToString()))
                        {
                            model.DifferentlyAbled = dr["GEN_DIFFERENTIALABILITYIDS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_ISMEMBERINSGH"].ToString()))
                        {
                            model.IApplicantMember = dr["GEN_ISMEMBERINSGH"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_DISTRICTID"].ToString()))
                        {
                            model.District = dr["GEN_DISTRICTID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_TALUKID"].ToString()))
                        {
                            model.Taluk = dr["GEN_TALUKID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_VILLAGE"].ToString()))
                        {
                            model.Village = dr["GEN_VILLAGE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_STREET1"].ToString()))
                        {
                            model.Address1 = dr["GEN_STREET1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_STREET2"].ToString()))
                        {
                            model.Address2 = dr["GEN_STREET2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_PINCODE"].ToString()))
                        {
                            model.Pincode = dr["GEN_PINCODE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_LOCATIONID"].ToString()))
                        {
                            model.Location = dr["GEN_LOCATIONID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_BLOCKID"].ToString()))
                        {
                            model.Block = dr["GEN_BLOCKID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_VILLAGEPANCHAYATID"].ToString()))
                        {
                            model.VillagePanchayat = dr["GEN_VILLAGEPANCHAYATID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_WARDID"].ToString()))
                        {
                            model.Ward = dr["GEN_WARDID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_ASSEMBLYCONSTITUTIONID"].ToString()))
                        {
                            model.AssemblyConsitution = dr["GEN_ASSEMBLYCONSTITUTIONID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_CORPORATIONID"].ToString()))
                        {
                            model.Corporation = dr["GEN_CORPORATIONID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_AADHARNUMBER"].ToString()))
                        {
                            model.AadharNumber = dr["GEN_AADHARNUMBER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_FAMILYCARDNUMBER"].ToString()))
                        {
                            model.FamilyCardNumber = dr["GEN_FAMILYCARDNUMBER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_VOTERID"].ToString()))
                        {
                            model.VoterID = dr["GEN_VOTERID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_OCCUPATION"].ToString()))
                        {
                            model.ApplicantOccupation = dr["GEN_OCCUPATION"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_ANNUALINCOME"].ToString()))
                        {
                            model.FamilyIncome = dr["GEN_ANNUALINCOME"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_MUNICIPALITYID"].ToString()))
                        {
                            model.Municipality = dr["GEN_MUNICIPALITYID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_TOWNPANCHAYATID"].ToString()))
                        {
                            model.TownPanchayat = dr["GEN_TOWNPANCHAYATID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_FINANCE_PROMOTORSCOST"].ToString()))
                        {
                            model.PromotersContribution = dr["COST_FINANCE_PROMOTORSCOST"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_FINANCE_LOAN"].ToString()))
                        {
                            model.BankLoanOthers = dr["COST_FINANCE_LOAN"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_SUBSIDYPERSCHEME"].ToString()))
                        {
                            model.TahdcoSubsidy = dr["COST_SUBSIDYPERSCHEME"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_FINANCE_TOTAL"].ToString()))
                        {
                            model.Total = dr["COST_FINANCE_TOTAL"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_BANKID"].ToString()))
                        {
                            model.NameOftheBank = dr["COST_BANKID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_BRANCHID"].ToString()))
                        {
                            model.NameOftheBranch = dr["COST_BRANCHID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_IFSC"].ToString()))
                        {
                            model.BranchIFSCCode = dr["COST_IFSC"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_ACCOUNTNUMBER"].ToString()))
                        {
                            model.BankAccountNumber = dr["COST_ACCOUNTNUMBER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_PROJECTORQUOTATIONAMOUNT"].ToString()))
                        {
                            model.QuotationAmount = dr["COST_PROJECTORQUOTATIONAMOUNT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_DATE"].ToString()))
                        {
                            model.QuotationDate = dr["COST_DATE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_AUTHORITY"].ToString()))
                        {
                            model.QuotationAuthority = dr["COST_AUTHORITY"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_COMPANYGST"].ToString()))
                        {
                            model.CompanyGST = dr["COST_COMPANYGST"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_AMOUNT"].ToString()))
                        {
                            model.QuotationAmount = dr["COST_AMOUNT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_BRANCHADDRESS"].ToString()))
                        {
                            model.BranchAddress = dr["COST_BRANCHADDRESS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_DOMAINID"].ToString()))
                        {
                            model.DomainName = dr["TRADE_DOMAINID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_SUBDOMAINID"].ToString()))
                        {
                            model.SubDomainName = dr["TRADE_SUBDOMAINID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_ACTIVITYID"].ToString()))
                        {
                            model.Activity = dr["TRADE_ACTIVITYID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_SUBDOMAINOTHERS"].ToString()))
                        {
                            model.SubDomainOthers = dr["TRADE_SUBDOMAINOTHERS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_ACTIVITYOTHERS"].ToString()))
                        {
                            model.ActivityOthers = dr["TRADE_ACTIVITYOTHERS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_PROJECTCOST"].ToString()))
                        {
                            model.ProjectCost = dr["TRADE_PROJECTCOST"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_COSTOFLANDBUILDINGRAWMATERIAL"].ToString()))
                        {
                            model.CostOfLAndBuilding = dr["TRADE_COSTOFLANDBUILDINGRAWMATERIAL"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COSTOFMACHINERY"].ToString()))
                        {
                            model.CostOfMachinery = dr["COSTOFMACHINERY"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_COSTOFFIXEDASSETS"].ToString()))
                        {
                            model.CostofFixedAssets = dr["TRADE_COSTOFFIXEDASSETS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_MISCELLANEOUSCOST"].ToString()))
                        {
                            model.CostOfMiscilleneous = dr["TRADE_MISCELLANEOUSCOST"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_WORKINGCAPITAL"].ToString()))
                        {
                            model.WorkingCapital = dr["TRADE_WORKINGCAPITAL"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_TOTAL"].ToString()))
                        {
                            model.Totalrs = dr["TRADE_TOTAL"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_DETAILSOFLANDOWNER"].ToString()))
                        {
                            model.LandDetails = dr["LAND_DETAILSOFLANDOWNER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_CLASSIFICATIONOFLAND"].ToString()))
                        {
                            model.LandClassification = dr["LAND_CLASSIFICATIONOFLAND"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADELOCATION_DISTRICTID"].ToString()))
                        {
                            model.TradeDistrict = dr["TRADELOCATION_DISTRICTID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_TRADELOCATION_TALUKID"].ToString()))
                        {
                            model.TradeTaluk = dr["TRADE_TRADELOCATION_TALUKID"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_TRADELOCATION_VILLAGE"].ToString()))
                        {
                            model.TradeVillage = dr["TRADE_TRADELOCATION_VILLAGE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_EXTEND"].ToString()))
                        {
                            model.Extend = dr["LAND_EXTEND"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_DETAILSOFDEVELOPMENTACTIVITIES"].ToString()))
                        {
                            model.DetailsOfDevelopmentActivities = dr["LAND_DETAILSOFDEVELOPMENTACTIVITIES"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_OWNERNAME"].ToString()))
                        {
                            model.OwnerName = dr["LAND_OWNERNAME"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_STREET1"].ToString()))
                        {
                            model.TradeAddress1 = dr["LAND_STREET1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_STREET2"].ToString()))
                        {
                            model.TradeAddress2 = dr["LAND_STREET2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_OWNERVILLAGE"].ToString()))
                        {
                            model.LandVillage = dr["LAND_OWNERVILLAGE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_PROJECTCOST"].ToString()))
                        {
                            model.ProjectCost = dr["LAND_PROJECTCOST"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_OWNERDISTRICT"].ToString()))
                        {
                            model.slOwnerDistrict = dr["LAND_OWNERDISTRICT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_OWNERTALUK"].ToString()))
                        {
                            model.slOwnerTaluk = dr["LAND_OWNERTALUK"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_PINCODE"].ToString()))
                        {
                            model.LandPincode = dr["LAND_PINCODE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["LAND_OWNERSURVEYNUMBER"].ToString()))
                        {
                            model.LandSurveyNumber = dr["LAND_OWNERSURVEYNUMBER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_LANDPATTANO"].ToString()))
                        {
                            model.LandPattaNumber = dr["POWER_LANDPATTANO"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_WELLORBOREWELL"].ToString()))
                        {
                            model.WellOrBoreWell = dr["POWER_WELLORBOREWELL"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_EBREGISTRATIONNUMBER"].ToString()))
                        {
                            model.EbRegistrationNumber = dr["POWER_EBREGISTRATIONNUMBER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_AREAEBOFFICEAPPLICANTREGISTERED"].ToString()))
                        {
                            model.AreaEBOfficeApplicantRegistered = dr["POWER_AREAEBOFFICEAPPLICANTREGISTERED"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_WAITINGLISTNUMBER"].ToString()))
                        {
                            model.EbRegistrationWaitingListNumber = dr["POWER_WAITINGLISTNUMBER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_CONCERNEBOFFICE"].ToString()))
                        {
                            model.EbRegistrationConcernedEBOffice = dr["POWER_CONCERNEBOFFICE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_EBLOADAPPLIED"].ToString()))
                        {
                            model.EBLoadApplied = dr["POWER_EBLOADAPPLIED"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["POWER_NAMEOFTHEVILLAGEEBCONNECTION"].ToString()))
                        {
                            model.NameOftheVillageEBConnctionReq = dr["POWER_NAMEOFTHEVILLAGEEBCONNECTION"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_NAMEOFTHESGH"].ToString()))
                        {
                            model.SGHName = dr["SGH_NAMEOFTHESGH"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_NOOFMEMBERS"].ToString()))
                        {
                            model.SGHNoOfMembers = dr["SGH_NOOFMEMBERS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_CERTIFICATIONGRADE"].ToString()))
                        {
                            model.SGHCertification = dr["SGH_CERTIFICATIONGRADE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_DATETOFISSUE"].ToString()))
                        {
                            model.SGHCertificationDateofIssue = dr["SGH_DATETOFISSUE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_BANKACCOUNTNUMBER"].ToString()))
                        {
                            model.SGHAccoountNumber = dr["SGH_BANKACCOUNTNUMBER"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_DATEOFOPENINGOFBANKACCOUNT"].ToString()))
                        {
                            model.SGHAccoountOpenDate = dr["SGH_DATEOFOPENINGOFBANKACCOUNT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_ISGROUPRECCOMENDED"].ToString()))
                        {
                            model.SGHIsReccomendedforFinanceAssist = dr["SGH_ISGROUPRECCOMENDED"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_ACITIVITYFORWHICHFINANCIAL"].ToString()))
                        {
                            model.SGHActivityFinanceAssist = dr["SGH_ACITIVITYFORWHICHFINANCIAL"].ToString() ?? "";
                        }

                        //if (!string.IsNullOrEmpty(dr["RelationhipToApplicant"].ToString()))
                        //{
                        //    model.EduCoApplicant_Relationship = dr["RelationhipToApplicant"].ToString() ?? "";
                        //}
                        //if (!string.IsNullOrEmpty(dr["CoBorrowerssFirstName"].ToString()))
                        //{
                        //    model.EduCoApplicant_FirstName = dr["CoBorrowerssFirstName"].ToString() ?? "";
                        //}
                        //if (!string.IsNullOrEmpty(dr["CoBorrowerssLastName"].ToString()))
                        //{
                        //    model.EduCoApplicant_LastName = dr["CoBorrowerssLastName"].ToString() ?? "";
                        //}
                        //if (!string.IsNullOrEmpty(dr["FatherName"].ToString()))
                        //{
                        //    model.EduCoApplicant_FathersName = dr["FatherName"].ToString() ?? "";
                        //}

                        //if (!string.IsNullOrEmpty(dr["eduqCoBorrowerssCommunityId"].ToString()))
                        //{
                        //    model.eduqCoBorrowerssCommunityId = dr["eduqCoBorrowerssCommunityId"].ToString() ?? "";
                        //}
                        //if (!string.IsNullOrEmpty(dr["eduqCoBorrowerssCasteId"].ToString()))
                        //{
                        //    model.eduqCoBorrowerssCasteId = dr["eduqCoBorrowerssCasteId"].ToString() ?? "";
                        //}
                        //if (!string.IsNullOrEmpty(dr["CoBorrowerssMobile"].ToString()))
                        //{
                        //    model.EduCoApplicant_Mobile = dr["CoBorrowerssMobile"].ToString() ?? "";
                        //}

                        //if (!string.IsNullOrEmpty(dr["CoApplicantPANCardNumber"].ToString()))
                        //{
                        //}
                        //if (!string.IsNullOrEmpty(dr["CoApplicantVoterIdNumber"].ToString()))
                        //{
                        //}
                        //if (!string.IsNullOrEmpty(dr["CoApplicantFamilyCardNumber"].ToString()))
                        //{
                        //    model.EduCoApplicant_FamilyCardNo = dr["CoApplicantFamilyCardNumber"].ToString() ?? "";
                        //}
                        //if (!string.IsNullOrEmpty(dr["CoApplicantAadharNumber"].ToString()))
                        //{
                        //    model.EduCoApplicant_Aadhar = dr["CoApplicantAadharNumber"].ToString() ?? "";
                        //}

                        //if (!string.IsNullOrEmpty(dr["FixedDepositOrCollateralSecurity"].ToString()))
                        //{
                        //    model.EduSecurity = dr["FixedDepositOrCollateralSecurity"].ToString() ?? "";
                        //}
                        //if (!string.IsNullOrEmpty(dr["MarginMoneyLoan"].ToString()))
                        //{
                        //    model.Margin_Money_loan = dr["MarginMoneyLoan"].ToString() ?? "";
                        //}
                        if (!string.IsNullOrEmpty(dr["COST_TINNO"].ToString()))
                        {
                            model.Quotation_TIN_No = dr["COST_TINNO"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_SALESREVENUE"].ToString()))
                        {
                            model.Sale_revenue = dr["COST_SALESREVENUE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_EXPENDITUREFORNORMALYEAROFOPRE"].ToString()))
                        {
                            model.Expenditure_for_year = dr["COST_EXPENDITUREFORNORMALYEAROFOPRE"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_RAWMATERIALREQUIRMENT"].ToString()))
                        {
                            model.Raw_Material_requirment = dr["COST_RAWMATERIALREQUIRMENT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["COST_POWERREQUIRMENT"].ToString()))
                        {
                            model.Power_requirement = dr["COST_POWERREQUIRMENT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_ISTRAINEDUNDERNSKFDC"].ToString()))
                        {
                            model.Trained_under_NSKFDC_Scheme = dr["TRADE_ISTRAINEDUNDERNSKFDC"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_BENEFICIARYCATEGORY"].ToString()))
                        {
                            model.Beneficiary_Category = dr["TRADE_BENEFICIARYCATEGORY"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_MSIDNO"].ToString()))
                        {
                            model.MS_Id = dr["TRADE_MSIDNO"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_RELATIONWITHSAFAIKARAMACHARI"].ToString()))
                        {
                            model.Relation_with_Safai_KaramachariManual_Scavenger = dr["TRADE_RELATIONWITHSAFAIKARAMACHARI"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_PREVIOUSNSKFDCLOANDETAILS"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_Details = dr["TRADE_PREVIOUSNSKFDCLOANDETAILS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_PREVIOUSNSKFDCLOANAVAILEDFOR"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_availed_for_ = dr["TRADE_PREVIOUSNSKFDCLOANAVAILEDFOR"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_PREVIOUSNSKFDCLOANTRADEANDYEAR"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_Trade_and_year = dr["TRADE_PREVIOUSNSKFDCLOANTRADEANDYEAR"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_PREVIOUSNSKFDCLOANAMOUNT"].ToString()))
                        {
                            model.Previous_NSKFDC_Loan_amount = dr["TRADE_PREVIOUSNSKFDCLOANAMOUNT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_NAMEOFTHEORGANIZATIONAPPLICANTWORKING"].ToString()))
                        {
                            model.Name_of_the_Organization_applicant_working = dr["TRADE_NAMEOFTHEORGANIZATIONAPPLICANTWORKING"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_WORKINGORGANIZATIONADDRESS"].ToString()))
                        {
                            model.Working_Organization_Address = dr["TRADE_WORKINGORGANIZATIONADDRESS"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["TRADE_SKILLREQUIREMENT"].ToString()))
                        {
                            model.Skill_requirement = dr["TRADE_SKILLREQUIREMENT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_YEAR1"].ToString()))
                        {
                            model.SHGProfitability1styear = dr["SGH_YEAR1"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_YEAR1NETPROFIT"].ToString()))
                        {
                            model.SHGNetProfit1styear = dr["SGH_YEAR1NETPROFIT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_YEAR2"].ToString()))
                        {
                            model.SHGProfitability2styear = dr["SGH_YEAR2"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_YEAR2NETPROFIT"].ToString()))
                        {
                            model.SHGNetProfit2styear = dr["SGH_YEAR2NETPROFIT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_YEAR3"].ToString()))
                        {
                            model.SHGProfitability3rdyear = dr["SGH_YEAR3"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["SGH_YEAR3NETPROFIT"].ToString()))
                        {
                            model.SHGNetProfit3rdyear = dr["SGH_YEAR3NETPROFIT"].ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(dr["GEN_MAKKALUDANMUDHALVAR"].ToString()))
                        {
                            model.MakkaludanMudhalvar = dr["GEN_MAKKALUDANMUDHALVAR"].ToString() ?? "";
                        }

                        list.Add(model);
                    }
                    modesl.Records = list;
                }
                if (dS != null && dS.Tables.Count > 0 && dS.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in dS.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }

            return modesl;
        }


        public DataTable ApplicationInfoforReport(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportApplicationInfoModel> list = new List<ReportApplicationInfoModel>();
            RegistrationFilterResponseModel<ReportApplicationInfoModel> modesl = new RegistrationFilterResponseModel<ReportApplicationInfoModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            return _mySqlHelper.ExecuteParamerizedSelectCommand("Report_ApplicationInfoReport", CommandType.StoredProcedure, param);

        }


        public List<ReportApplicationDocumentModel> ApplicationDocuments(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportApplicationDocumentModel> list = new List<ReportApplicationDocumentModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationDocuments", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportApplicationDocumentModel model = new ReportApplicationDocumentModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentGroup"].ToString()))
                            {
                                model.DocumentType = dr["DocumentGroup"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentCategory"].ToString()))
                            {
                                model.CategoryName = dr["DocumentCategory"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Document"].ToString()))
                            {
                                model.DocumentName = dr["Document"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                            {
                                model.IsMadatory = dr["IsRequired"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocOrCertNumber"].ToString()))
                            {
                                model.DocumentNumber = dr["DocOrCertNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IssueAuthority"].ToString()))
                            {
                                model.Auhtority = dr["IssueAuthority"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IssueDate"].ToString()))
                            {
                                model.IssueDate = dr["IssueDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                            {
                                model.IsDocumentUploaded = dr["OriginalFileName"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public int Export_Dump_Save(ExportDumpModel model)
        {
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "p_Id", Value = model.Id },
                new MySqlParameter(){ ParameterName = "pSavedFileName", Value =  model.SavedFileName  },
                new MySqlParameter(){ ParameterName = "pOriginalFileName", Value =  model.OriginalFileName  },
                new MySqlParameter(){ ParameterName = "pReportType", Value =  model.ReportType  },
                new MySqlParameter(){ ParameterName = "pStatus", Value = model.Status },
                new MySqlParameter(){ ParameterName = "pCreatedBy", Value =  model.CreatedBy  },
                new MySqlParameter(){ ParameterName = "pCreatedDate", Value = DateTime.Now }
              };

            return Convert.ToInt32(_mySqlHelper.ExecuteScalar("Export_Dump_Save", CommandType.StoredProcedure, param));
        }
        public List<ExportDumpModel> ExportDumpGet()
        {
            List<ExportDumpModel> list = new List<ExportDumpModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Export_Dump_Get", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ExportDumpModel model = new ExportDumpModel();
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"]);
                            }
                            if (!string.IsNullOrEmpty(dr["SavedFileName"].ToString()))
                            {
                                model.SavedFileName = dr["SavedFileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                            {
                                model.OriginalFileName = dr["OriginalFileName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ReportType"].ToString()))
                            {
                                model.ReportType = dr["ReportType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.FirstName = dr["FirstName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.LastName = dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                            {
                                model.Status = dr["Status"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public RegistrationFilterResponseModel<ReportApplicationDocumentModel> ApplicationDocuments1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportApplicationDocumentModel> list = new List<ReportApplicationDocumentModel>();
            RegistrationFilterResponseModel<ReportApplicationDocumentModel> modesl = new RegistrationFilterResponseModel<ReportApplicationDocumentModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationDocuments_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportApplicationDocumentModel model = new ReportApplicationDocumentModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentGroup"].ToString()))
                            {
                                model.DocumentType = dr["DocumentGroup"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocumentCategory"].ToString()))
                            {
                                model.CategoryName = dr["DocumentCategory"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Document"].ToString()))
                            {
                                model.DocumentName = dr["Document"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IsRequired"].ToString()))
                            {
                                model.IsMadatory = dr["IsRequired"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DocOrCertNumber"].ToString()))
                            {
                                model.DocumentNumber = dr["DocOrCertNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IssueAuthority"].ToString()))
                            {
                                model.Auhtority = dr["IssueAuthority"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["IssueDate"].ToString()))
                            {
                                model.IssueDate = dr["IssueDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                            {
                                model.IsDocumentUploaded = dr["OriginalFileName"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }

        public List<ReportApplicationStatusModel> ApplicationStatus(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportApplicationStatusModel> list = new List<ReportApplicationStatusModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationStatus", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportApplicationStatusModel model = new ReportApplicationStatusModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["fromstatus"].ToString()))
                            {
                                model.FromStatus = dr["fromstatus"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["tostatus"].ToString()))
                            {
                                model.ToStatus = dr["tostatus"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApprovalComment"].ToString()))
                            {
                                model.Comments = dr["ApprovalComment"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Reason"].ToString()))
                            {
                                model.Reason = dr["Reason"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                            {
                                model.Status = dr["Status"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.UpdatedDate = dr["CreatedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.UpdatedTime = dr["CreatedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()) || !string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.UpdatedBy = dr["FirstName"].ToString() ?? "" + " " + dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                            {
                                model.UpdatedByJobTitle = dr["JobTitle"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                            {
                                model.IsDocumentsAttached = dr["OriginalFileName"].ToString()?.Length > 0 ? "YES" : "NO";
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public List<SchemeLimitModel> GetSchemeLimits(string schemeIds)
        {
            List<SchemeLimitModel> list = new List<SchemeLimitModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = schemeIds ?? "" },
            };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_SchemeLimits", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        list.Add(new SchemeLimitModel
                        {
                            SchemeId = SummaryToInt(dr["SchemeId"]),
                            SchemeCode = dr["SchemeCode"]?.ToString() ?? "",
                            SchemeName = dr["SchemeName"]?.ToString() ?? "",
                            OverAllLimit = SummaryToNullableDecimal(dr["OverAllLimit"]) ?? 0,
                            YearlyLimit = SummaryToNullableDecimal(dr["YearlyLimit"]) ?? 0,
                            SubsidyLimit = SummaryToNullableDecimal(dr["SubsidyLimit"]) ?? 0,
                            SubsidyPerScheme = SummaryToNullableDecimal(dr["SubsidyPerScheme"]) ?? 0,
                            MinimumNoOfMembers = SummaryToInt(dr["MinimumNoOfMembers"]),
                            MaximumNoOfMembers = SummaryToInt(dr["MaximumNoOfMembers"]),
                        });
                    }
                }

                if (ds != null && ds.Tables.Count > 1 && ds.Tables[1] != null)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        int schemeId = SummaryToInt(dr["SchemeId"]);
                        SchemeLimitModel? scheme = list.FirstOrDefault(x => x.SchemeId == schemeId);
                        if (scheme != null)
                        {
                            scheme.DistrictLimits.Add(new SchemeDistrictLimitModel
                            {
                                DistrictId = SummaryToInt(dr["DistrictID"]),
                                District = dr["District"]?.ToString() ?? "",
                                Limit = SummaryToNullableDecimal(dr["Limit"]) ?? 0,
                            });
                        }
                    }
                }
            }
            return list;
        }

        public RegistrationFilterResponseModel<ReportApplicationStatusModel> ApplicationStatus1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportApplicationStatusModel> list = new List<ReportApplicationStatusModel>();
            RegistrationFilterResponseModel<ReportApplicationStatusModel> modesl = new RegistrationFilterResponseModel<ReportApplicationStatusModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationStatus_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportApplicationStatusModel model = new ReportApplicationStatusModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["fromstatus"].ToString()))
                            {
                                model.FromStatus = dr["fromstatus"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["tostatus"].ToString()))
                            {
                                model.ToStatus = dr["tostatus"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApprovalComment"].ToString()))
                            {
                                model.Comments = dr["ApprovalComment"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Reason"].ToString()))
                            {
                                model.Reason = dr["Reason"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Status"].ToString()))
                            {
                                model.Status = dr["Status"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.UpdatedDate = dr["CreatedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.UpdatedTime = dr["CreatedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()) || !string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.UpdatedBy = dr["FirstName"].ToString() ?? "" + " " + dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["JobTitle"].ToString()))
                            {
                                model.UpdatedByJobTitle = dr["JobTitle"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["OriginalFileName"].ToString()))
                            {
                                model.IsDocumentsAttached = dr["OriginalFileName"].ToString()?.Length > 0 ? "YES" : "NO";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }

        public List<SchemeApplicationSummaryModel> SchemeApplicationSummary(ReportFilterModel filter)
        {
            int fromYear = filter?.financialyearFrom ?? DateTime.Now.Year;
            int toYear = filter?.financialyearTo ?? (DateTime.Now.Year + 1);
            DateTime from = new DateTime(fromYear, 4, 1);
            DateTime to = new DateTime(toYear, 3, 31, 23, 59, 59);

            string DistrictIds = filter?.Districts != null ? string.Join(',', filter.Districts) : "";
            string CommunityIds = filter?.Communities != null ? string.Join(',', filter.Communities) : "";
            string SchemeIds = filter?.Schemes != null ? string.Join(',', filter.Schemes) : "";
            string StatusIds = filter?.Statuses != null ? string.Join(',', filter.Statuses) : "";
            string BankIds = filter?.Banks != null ? string.Join(',', filter.Banks) : "";
            string BranchIds = filter?.Branches != null ? string.Join(',', filter.Branches) : "";

            List<SchemeApplicationSummaryModel> list = new List<SchemeApplicationSummaryModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to },
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds },
                new MySqlParameter(){ ParameterName = "p_CommunityIds", Value = CommunityIds },
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds },
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds },
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds },
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds },
            };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_SchemeApplicationSummary", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        list.Add(new SchemeApplicationSummaryModel
                        {
                            FinancialYear = dr["FinancialYear"]?.ToString() ?? "",
                            PortalDepartment = dr["PortalDepartment"]?.ToString() ?? "",
                            SchemeCategory = dr["SchemeCategory"]?.ToString() ?? "",
                            SchemeName = dr["SchemeName"]?.ToString() ?? "",
                            District = dr["District"]?.ToString() ?? "",
                            ApplicationCount = SummaryToInt(dr["ApplicationCount"]),
                            SCCount = SummaryToInt(dr["SCCount"]),
                            STCount = SummaryToInt(dr["STCount"]),
                            OtherCount = SummaryToInt(dr["OtherCount"]),
                            MaleCount = SummaryToInt(dr["MaleCount"]),
                            FemaleCount = SummaryToInt(dr["FemaleCount"]),
                            TransgenderCount = SummaryToInt(dr["TransgenderCount"]),
                            ApplicationStatus = dr["ApplicationStatus"]?.ToString() ?? "",
                            PlannedAmount = SummaryToText(dr["PlannedAmount"]),
                            DistributionAmount = SummaryToNullableDecimal(dr["DistributionAmount"]) ?? 0,
                            BalanceAmount = SummaryToText(dr["BalanceAmount"]),
                            PlannedCount = SummaryToText(dr["PlannedCount"]),
                        });
                    }
                }
            }
            return list;
        }

        private static int SummaryToInt(object value)
        {
            return (value == null || value == DBNull.Value || string.IsNullOrEmpty(value.ToString())) ? 0 : Convert.ToInt32(value);
        }

        private static string SummaryToText(object value)
        {
            return (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString())) ? "-" : value.ToString()!;
        }

        private static decimal? SummaryToNullableDecimal(object value)
        {
            return (value == null || value == DBNull.Value || string.IsNullOrEmpty(value.ToString())) ? null : Convert.ToDecimal(value);
        }

        public List<ReportSGHMembersModel> ApplicationSGHMembers(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportSGHMembersModel> list = new List<ReportSGHMembersModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationSGHMembers", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportSGHMembersModel model = new ReportSGHMembersModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.FirstName = dr["FirstName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.LastName = dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                            {
                                model.FathersName = dr["FathersName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DOB"].ToString()))
                            {
                                model.DOB = dr["DOB"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public RegistrationFilterResponseModel<ReportSGHMembersModel> ApplicationSGHMembers1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportSGHMembersModel> list = new List<ReportSGHMembersModel>();
            RegistrationFilterResponseModel<ReportSGHMembersModel> modesl = new RegistrationFilterResponseModel<ReportSGHMembersModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ApplicationSGHMembers_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportSGHMembersModel model = new ReportSGHMembersModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FirstName"].ToString()))
                            {
                                model.FirstName = dr["FirstName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LastName"].ToString()))
                            {
                                model.LastName = dr["LastName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["FathersName"].ToString()))
                            {
                                model.FathersName = dr["FathersName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DOB"].ToString()))
                            {
                                model.DOB = dr["DOB"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }

        public List<ReportChartModel> ChartDetails(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportChartModel> list = new List<ReportChartModel>();


            if (StatusIds == "0")
            {
                StatusIds = "";
            }

            if (DistrictIds == "0")
            {
                DistrictIds = "";
            }

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_ChartDetails", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportChartModel model = new ReportChartModel();
                            if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["Id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["YearlyLimit"].ToString()))
                            {
                                model.YearlyLimit = Convert.ToInt32(dr["YearlyLimit"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["masterid"].ToString()))
                            {
                                model.masterid = Convert.ToInt32(dr["masterid"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Finance_Loan"].ToString()))
                            {
                                model.LoanAmount = Convert.ToDecimal(dr["Finance_Loan"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                            {
                                model.SubsidyAmount = Convert.ToDecimal(dr["SubsidyAmount"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyLimit"].ToString()))
                            {
                                model.AmountLimit = Convert.ToDecimal(dr["SubsidyLimit"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Community"].ToString()))
                            {
                                model.Community = dr["Community"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["District"].ToString()))
                            {
                                model.District = dr["District"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DistrictId"].ToString()))
                            {
                                model.Districtid = Convert.ToInt32(dr["DistrictId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["Caste"].ToString()))
                            {
                                model.Communityid = Convert.ToInt32(dr["Caste"].ToString());
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public List<Report_LoanAmountDetailModel> GetReport_EducationFeesandLoan(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<Report_LoanAmountDetailModel> list = new List<Report_LoanAmountDetailModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_EducationFeesandLoan", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            Report_LoanAmountDetailModel model = new Report_LoanAmountDetailModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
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

                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public RegistrationFilterResponseModel<Report_LoanAmountDetailModel> GetReport_EducationFeesandLoan1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<Report_LoanAmountDetailModel> list = new List<Report_LoanAmountDetailModel>();
            RegistrationFilterResponseModel<Report_LoanAmountDetailModel> modesl = new RegistrationFilterResponseModel<Report_LoanAmountDetailModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_EducationFeesandLoan_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            Report_LoanAmountDetailModel model = new Report_LoanAmountDetailModel();
                            if (!string.IsNullOrEmpty(dr["SchemeCode"].ToString()))
                            {
                                model.SchemeCode = dr["SchemeCode"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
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

                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }

        public List<ReportLoanInformationModel> LoanApplications(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportLoanInformationModel> list = new List<ReportLoanInformationModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_LoanApplications", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportLoanInformationModel model = new ReportLoanInformationModel();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Master_Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                            {
                                model.IsParent = Convert.ToInt32(dr["ParentId"] ?? 0);
                            }
                            if (model.IsParent == 0)
                            {

                                if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                                {
                                    model.Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                                }
                            }
                            else if (model.IsParent > 0)
                            {

                                if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                                {
                                    model.Sub_Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                                }
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.Application_Status = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanSanctionedAmount"].ToString()))
                            {
                                model.Request = dr["LoanSanctionedAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                            {
                                model.Subsidy_Rs = dr["SubsidyAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Loan_Rs = dr["LoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.Loan_Recovery_Started = Convert.ToDateTime(dr["EMIStartsFrom"]) > DateTime.Now ? "YES" : "NO";
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public RegistrationFilterResponseModel<ReportLoanInformationModel> LoanApplications1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportLoanInformationModel> list = new List<ReportLoanInformationModel>();
            RegistrationFilterResponseModel<ReportLoanInformationModel> modesl = new RegistrationFilterResponseModel<ReportLoanInformationModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_LoanApplications_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            ReportLoanInformationModel model = new ReportLoanInformationModel();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Master_Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                            {
                                model.IsParent = Convert.ToInt32(dr["ParentId"] ?? 0);
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (model.IsParent == 0)
                            {

                                if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                                {
                                    model.Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                                }
                            }
                            else if (model.IsParent > 0)
                            {

                                if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                                {
                                    model.Sub_Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                                }
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.Application_Status = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanSanctionedAmount"].ToString()))
                            {
                                model.Request = dr["LoanSanctionedAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubsidyAmount"].ToString()))
                            {
                                model.Subsidy_Rs = dr["SubsidyAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Loan_Rs = dr["LoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.Loan_Recovery_Started = Convert.ToDateTime(dr["EMIStartsFrom"]) > DateTime.Now ? "YES" : "NO";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }

        public List<ReportLoanRecoveryModel> GetReportLoanRecoveries(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportLoanRecoveryModel> list = new List<ReportLoanRecoveryModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_Loan_payments", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportLoanRecoveryModel model = new ReportLoanRecoveryModel();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Master_Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.Application_Status = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanNumber"].ToString()))
                            {
                                model.Loan_Id = dr["LoanNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Loan_Amount_Rs = dr["LoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InterestPercentage"].ToString()))
                            {
                                model.Interest_Percentage = dr["InterestPercentage"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.EMI_Starts_From = dr["EMIStartsFrom"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Loan_Payment_Tenure = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanScheduledType"].ToString()))
                            {
                                model.Loan_Intervals = dr["LoanScheduledType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Period = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Principal_Rs = Convert.ToString(Convert.ToDecimal(dr["LoanAmount"] ?? 0) / Convert.ToDecimal(dr["LoanPaymentTenureChosen"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["TotalInterestAmount"].ToString()))
                            {
                                model.Interest_Rs = Convert.ToString(Convert.ToDecimal(dr["TotalInterestAmount"] ?? 0) / Convert.ToDecimal(dr["LoanPaymentTenureChosen"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["Amountpaidtilnow"].ToString()))
                            {
                                model.Total_Payment_Rs = dr["Amountpaidtilnow"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PaymentType"].ToString()))
                            {
                                model.Mode_of_Payment = dr["PaymentType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ToatalPaid"].ToString()))
                            {
                                model.Paid_Amount_Rs = dr["ToatalPaid"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PaymentMadeDate"].ToString()))
                            {
                                model.Paid_date_and_time = dr["PaymentMadeDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BalanceAmount"].ToString()))
                            {
                                model.Balance_Rs = dr["BalanceAmount"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }

        public RegistrationFilterResponseModel<ReportLoanRecoveryModel> GetReportLoanRecoveries1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportLoanRecoveryModel> list = new List<ReportLoanRecoveryModel>();
            RegistrationFilterResponseModel<ReportLoanRecoveryModel> modesl = new RegistrationFilterResponseModel<ReportLoanRecoveryModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_Loan_payments_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportLoanRecoveryModel model = new ReportLoanRecoveryModel();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Master_Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.Application_Status = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanNumber"].ToString()))
                            {
                                model.Loan_Id = dr["LoanNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Loan_Amount_Rs = dr["LoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InterestPercentage"].ToString()))
                            {
                                model.Interest_Percentage = dr["InterestPercentage"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.EMI_Starts_From = dr["EMIStartsFrom"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Loan_Payment_Tenure = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanScheduledType"].ToString()))
                            {
                                model.Loan_Intervals = dr["LoanScheduledType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Period = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Principal_Rs = Convert.ToString(Convert.ToDecimal(dr["LoanAmount"] ?? 0) / Convert.ToDecimal(dr["LoanPaymentTenureChosen"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["TotalInterestAmount"].ToString()))
                            {
                                model.Interest_Rs = Convert.ToString(Convert.ToDecimal(dr["TotalInterestAmount"] ?? 0) / Convert.ToDecimal(dr["LoanPaymentTenureChosen"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["Amountpaidtilnow"].ToString()))
                            {
                                model.Total_Payment_Rs = dr["Amountpaidtilnow"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PaymentType"].ToString()))
                            {
                                model.Mode_of_Payment = dr["PaymentType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ToatalPaid"].ToString()))
                            {
                                model.Paid_Amount_Rs = dr["ToatalPaid"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PaymentMadeDate"].ToString()))
                            {
                                model.Paid_date_and_time = dr["PaymentMadeDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BalanceAmount"].ToString()))
                            {
                                model.Balance_Rs = dr["BalanceAmount"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }

        public List<ReportLoanScheduleModel> GetReport_Loan_schedules(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportLoanScheduleModel> list = new List<ReportLoanScheduleModel>();
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_Loan_schedules", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportLoanScheduleModel model = new ReportLoanScheduleModel();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Master_Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.Application_Status = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanNumber"].ToString()))
                            {
                                model.Loan_Id = dr["LoanNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Loan_Amount_Rs = dr["LoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InterestPercentage"].ToString()))
                            {
                                model.Interest_Percentage = dr["InterestPercentage"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.EMI_Starts_From = dr["EMIStartsFrom"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanScheduledType"].ToString()))
                            {
                                model.Loan_Intervals = dr["LoanScheduledType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Period = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanTenureMax"].ToString()))
                            {
                                model.Loan_Tenure_Max = dr["LoanTenureMax"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Loan_Payment_Tenure = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["principal"].ToString()))
                            {
                                model.Principal_Rs = Convert.ToString(Convert.ToDecimal(dr["principal"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["interest"].ToString()))
                            {
                                model.Interest_Rs = Convert.ToString(Convert.ToDecimal(dr["interest"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["total"].ToString()))
                            {
                                model.Total_Payment_Rs = dr["total"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EmiDate"].ToString()))
                            {
                                model.Paid_date_and_time = dr["EmiDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["balance"].ToString()))
                            {
                                model.Balance_Rs = dr["balance"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }


        public RegistrationFilterResponseModel<ReportLoanScheduleModel> GetReport_Loan_schedules1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportLoanScheduleModel> list = new List<ReportLoanScheduleModel>();
            RegistrationFilterResponseModel<ReportLoanScheduleModel> modesl = new RegistrationFilterResponseModel<ReportLoanScheduleModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_Loan_schedules_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportLoanScheduleModel model = new ReportLoanScheduleModel();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Master_Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.Scheme_Name = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.Application_Id = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.Application_Status = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanNumber"].ToString()))
                            {
                                model.Loan_Id = dr["LoanNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAmount"].ToString()))
                            {
                                model.Loan_Amount_Rs = dr["LoanAmount"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["InterestPercentage"].ToString()))
                            {
                                model.Interest_Percentage = dr["InterestPercentage"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EMIStartsFrom"].ToString()))
                            {
                                model.EMI_Starts_From = dr["EMIStartsFrom"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanScheduledType"].ToString()))
                            {
                                model.Loan_Intervals = dr["LoanScheduledType"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Period = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanTenureMax"].ToString()))
                            {
                                model.Loan_Tenure_Max = dr["LoanTenureMax"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanPaymentTenureChosen"].ToString()))
                            {
                                model.Loan_Payment_Tenure = dr["LoanPaymentTenureChosen"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["principal"].ToString()))
                            {
                                model.Principal_Rs = Convert.ToString(Convert.ToDecimal(dr["principal"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["interest"].ToString()))
                            {
                                model.Interest_Rs = Convert.ToString(Convert.ToDecimal(dr["interest"] ?? 0));
                            }
                            if (!string.IsNullOrEmpty(dr["total"].ToString()))
                            {
                                model.Total_Payment_Rs = dr["total"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["EmiDate"].ToString()))
                            {
                                model.Paid_date_and_time = dr["EmiDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["balance"].ToString()))
                            {
                                model.Balance_Rs = dr["balance"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }

        public List<ReportEduLoanModel> GetReport_EduChartDetails(DateTime from, DateTime to, string DistrictIds = "", string SchemeIds = "", string StatusIds = "", string BankIds = "", string BranchIds = "")
        {
            List<ReportEduLoanModel> list = new List<ReportEduLoanModel>();
            if (StatusIds == "0")
            {
                StatusIds = "";
            }

            if (DistrictIds == "0")
            {
                DistrictIds = "";
            }
            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_EduChartDetails", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportEduLoanModel model = new ReportEduLoanModel();
                            if (!string.IsNullOrEmpty(dr["MasterId"].ToString()))
                            {
                                model.Master_Id = Convert.ToInt32(dr["MasterId"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["CreatedDate"].ToString()))
                            {
                                model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
                            }
                            if (!string.IsNullOrEmpty(dr["particulars"].ToString()))
                            {
                                model.Particulars = dr["particulars"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["actual"].ToString()))
                            {
                                model.Fees = Convert.ToDecimal(dr["actual"] ?? 0);
                            }
                            if (!string.IsNullOrEmpty(dr["loan"].ToString()))
                            {
                                model.Loan = Convert.ToDecimal(dr["loan"] ?? 0);
                            }
                            list.Add(model);
                        }
                    }
                }
            }
            return list;
        }
        public ReportGeneralConfiguration GetReportGeneralConfiguration()
        {
            ReportGeneralConfiguration obj = new();
            MySqlParameter[] param = new MySqlParameter[]
            {
            };
            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_getConfigValues", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        List<SelectListItem> list = new List<SelectListItem>();
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            list.Add(new SelectListItem { Text = dr["Value"].ToString() ?? "", Value = dr["id"].ToString() ?? "" });
                        }
                        obj.dependentConfigValues = list;
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null)
                    {
                        List<SelectListItem> list = new List<SelectListItem>();
                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            list.Add(new SelectListItem { Text = dr["Value"].ToString() ?? "", Value = dr["id"].ToString() ?? "" });
                        }
                        obj.configValues = list;
                    }
                }
            }
            return obj;
        }

        public RegistrationFilterResponseModel<ReportUCModel> GetReportUCUploads1(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportUCModel> list = new List<ReportUCModel>();
            RegistrationFilterResponseModel<ReportUCModel> modesl = new RegistrationFilterResponseModel<ReportUCModel>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_UCDocuments_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportUCModel model = new ReportUCModel();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameAndAddress"].ToString()))
                            {
                                model.NameAndAddress = dr["NameAndAddress"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfTrade"].ToString()))
                            {
                                model.NameOfTrade = dr["NameOfTrade"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NodalNumber"].ToString()))
                            {
                                model.NodalNumber = dr["NodalNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Subsidy"].ToString()))
                            {
                                model.Subsidy = dr["Subsidy"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PromotorContribution"].ToString()))
                            {
                                model.PromotorContribution = dr["PromotorContribution"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BankLoan"].ToString()))
                            {
                                model.BankLoan = dr["BankLoan"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TotalAmountReleased"].ToString()))
                            {
                                model.TotalAmountReleased = dr["TotalAmountReleased"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DateOfLoanSanction"].ToString()))
                            {
                                model.DateOfLoanSanction = dr["DateOfLoanSanction"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DateOfDisbursement"].ToString()))
                            {
                                model.DateOfDisbursement = dr["DateOfDisbursement"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DateOfAssetCreated"].ToString()))
                            {
                                model.DateOfAssetCreated = dr["DateOfAssetCreated"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["DateOfAssetVerified"].ToString()))
                            {
                                model.DateOfAssetVerified = dr["DateOfAssetVerified"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["LoanAccountNumber"].ToString()))
                            {
                                model.LoanAccountNumber = dr["LoanAccountNumber"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }
        public RegistrationFilterResponseModel<ReportForm3Model> GetReportForm31(ReportDbFilterPagination sd)
        {
            DateTime from = new DateTime(sd.reportFilterModel?.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(sd.reportFilterModel?.financialyearTo ?? 0, 3, 31);
            string DistrictIds = sd.reportFilterModel?.Districts != null ? string.Join(',', sd.reportFilterModel?.Districts ?? new List<int>()) : "";

            string StatusIds = "";
            if (sd.reportFilterModel?.Statuses != null && sd.reportFilterModel?.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', sd.reportFilterModel?.Statuses ?? new List<int>());
            }
            string SchemeIds = "0";
            if (sd.reportFilterModel?.Schemes != null && sd.reportFilterModel?.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', sd.reportFilterModel?.Schemes ?? new List<int>());
            }
            string BankIds = sd.reportFilterModel?.Banks != null ? string.Join(',', sd.reportFilterModel?.Banks ?? new List<int>()) : "";
            string BranchIds = sd.reportFilterModel?.Branches != null ? string.Join(',', sd.reportFilterModel?.Branches ?? new List<int>()) : "";


            List<ReportForm3Model> list = new List<ReportForm3Model>();
            RegistrationFilterResponseModel<ReportForm3Model> modesl = new RegistrationFilterResponseModel<ReportForm3Model>();
            MySqlParameter[] param = new MySqlParameter[]
              {
                new MySqlParameter(){ ParameterName = "P_from", Value = from },
                new MySqlParameter(){ ParameterName = "p_to", Value = to},
                new MySqlParameter(){ ParameterName = "p_DistrictIds", Value = DistrictIds},
                new MySqlParameter(){ ParameterName = "p_SchemeIds", Value = SchemeIds},
                new MySqlParameter(){ ParameterName = "p_StatusIds", Value = StatusIds},
                new MySqlParameter(){ ParameterName = "p_BankIds", Value = BankIds},
                new MySqlParameter(){ ParameterName = "p_BranchIds", Value = BranchIds},
                new MySqlParameter(){ ParameterName = "pOffset", Value = sd.Offset},
                new MySqlParameter(){ ParameterName = "pNext", Value = sd.Next},
                new MySqlParameter(){ ParameterName = "pSearchString", Value = sd.SearchString},
                new MySqlParameter(){ ParameterName = "pOrderByColumn", Value = "" },
                new MySqlParameter(){ ParameterName = "pOrderDirection", Value ="" },
              };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand("Report_Form3_Paging", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ReportForm3Model model = new ReportForm3Model();
                            if (!string.IsNullOrEmpty(dr["id"].ToString()))
                            {
                                model.Id = Convert.ToInt32(dr["id"].ToString());
                            }
                            if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                            {
                                model.SchemeName = dr["SchemeName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["ApplicationNumber"].ToString()))
                            {
                                model.ApplicationNumber = dr["ApplicationNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["StatusName"].ToString()))
                            {
                                model.ApplicationStatus = dr["StatusName"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["SubmittedDate"].ToString()))
                            {
                                model.SubmittedDate = dr["SubmittedDate"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameAndAddress"].ToString()))
                            {
                                model.NameAndAddress = dr["NameAndAddress"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["NameOfTrade"].ToString()))
                            {
                                model.NameOfTrade = dr["NameOfTrade"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TAHDCORefNumber"].ToString()))
                            {
                                model.TAHDCORefNumber = dr["TAHDCORefNumber"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["Subsidy"].ToString()))
                            {
                                model.Subsidy = dr["Subsidy"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["PromotorContribution"].ToString()))
                            {
                                model.PromotorContribution = dr["PromotorContribution"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["BankLoan"].ToString()))
                            {
                                model.BankLoan = dr["BankLoan"].ToString() ?? "";
                            }
                            if (!string.IsNullOrEmpty(dr["TotalUtilCost"].ToString()))
                            {
                                model.TotalUtilCost = dr["TotalUtilCost"].ToString() ?? "";
                            }
                            list.Add(model);
                        }
                        modesl.Records = list;
                    }
                }
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["csd"].ToString()))
                        {
                            modesl.TotalRecords = Convert.ToInt32(dr["csd"]?.ToString());
                        }
                    }
                }
            }
            return modesl;
        }
        public List<ExtSchemeSummaryModel> ExtGetSchemeSummary(ExtSchemeSummaryRequest req)
        {
            var list = new List<ExtSchemeSummaryModel>();
            req ??= new ExtSchemeSummaryRequest();

            int yFrom = req.FinancialYearFrom;
            int yTo = req.FinancialYearTo == 0 && yFrom > 0 ? yFrom + 1 : req.FinancialYearTo;

            // nested district wins; fall back to the legacy flat districtId
            string dId = req.District?.Id;
            if (string.IsNullOrWhiteSpace(dId)) dId = req.DistrictId;
            string dCode = req.District?.Code ?? "";
            string dName = req.District?.Name ?? "";

            MySqlParameter[] param = new MySqlParameter[]
            {
        new MySqlParameter(){ ParameterName = "pFinYearFrom",  Value = yFrom },
        new MySqlParameter(){ ParameterName = "pFinYearTo",    Value = yTo },
        new MySqlParameter(){ ParameterName = "pDistrictId",   Value = dId   ?? "" },
        new MySqlParameter(){ ParameterName = "pDistrictCode", Value = dCode ?? "" },
        new MySqlParameter(){ ParameterName = "pDistrictName", Value = dName ?? "" },
            };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand(
                "ExtAPI_SchemeSummary", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        list.Add(new ExtSchemeSummaryModel
                        {
                            DistrictId = dr["DistrictId"]?.ToString() ?? "",
                            DistrictCode = dr["DistrictCode"]?.ToString() ?? "",
                            DistrictName = dr["DistrictName"]?.ToString() ?? "Unknown",
                            DistrictNameTa = dr["DistrictNameTa"]?.ToString() ?? "",
                            SchemeCode = dr["SchemeCode"]?.ToString() ?? "",
                            SchemeName = dr["SchemeName"]?.ToString() ?? "Unknown",
                            TotalApplications = ExtToInt(dr["TotalApplications"]),
                            SavedCount = ExtToInt(dr["SavedCount"]),
                            SubmittedCount = ExtToInt(dr["SubmittedCount"]),
                            InProgressCount = ExtToInt(dr["InProgressCount"]),
                            ForwardedCount = ExtToInt(dr["ForwardedCount"]),
                            SchemePaymentCount = ExtToInt(dr["SchemePaymentCount"]),
                            RejectedCount = ExtToInt(dr["RejectedCount"]),
                            UnmappedCount = ExtToInt(dr["UnmappedCount"])
                        });
                    }
                }
            }
            return list;
        }
        public ExtSchemeSummaryResult ExtGetSchemeSummaryFull(ExtSchemeSummaryRequest req)
        {
            var result = new ExtSchemeSummaryResult();
            req ??= new ExtSchemeSummaryRequest();

            int yFrom = req.FinancialYearFrom;
            int yTo = req.FinancialYearTo == 0 && yFrom > 0 ? yFrom + 1 : req.FinancialYearTo;

            // nested district wins; fall back to the legacy flat districtId
            string dId = req.District?.Id;
            if (string.IsNullOrWhiteSpace(dId)) dId = req.DistrictId;
            string dCode = req.District?.Code ?? "";
            string dName = req.District?.Name ?? "";

            MySqlParameter[] param = new MySqlParameter[]
            {
        new MySqlParameter(){ ParameterName = "pFinYearFrom",         Value = yFrom },
        new MySqlParameter(){ ParameterName = "pFinYearTo",           Value = yTo },
        new MySqlParameter(){ ParameterName = "pDistrictId",          Value = dId   ?? "" },
        new MySqlParameter(){ ParameterName = "pDistrictCode",        Value = dCode ?? "" },
        new MySqlParameter(){ ParameterName = "pDistrictName",        Value = dName ?? "" },
        new MySqlParameter(){ ParameterName = "pIncludeApplications", Value = req.IncludeApplications ? 1 : 0 },
            };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand(
                "ExtAPI_SchemeSummary", CommandType.StoredProcedure, param))
            {
                // ---- result set 1 : counts (unchanged mapping) ----
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result.Summary.Add(new ExtSchemeSummaryModel
                        {
                            DistrictId = dr["DistrictId"]?.ToString() ?? "",
                            DistrictCode = dr["DistrictCode"]?.ToString() ?? "",
                            DistrictName = dr["DistrictName"]?.ToString() ?? "Unknown",
                            DistrictNameTa = dr["DistrictNameTa"]?.ToString() ?? "",
                            SchemeCode = dr["SchemeCode"]?.ToString() ?? "",
                            SchemeName = dr["SchemeName"]?.ToString() ?? "Unknown",
                            TotalApplications = ExtToInt(dr["TotalApplications"]),
                            SavedCount = ExtToInt(dr["SavedCount"]),
                            SubmittedCount = ExtToInt(dr["SubmittedCount"]),
                            InProgressCount = ExtToInt(dr["InProgressCount"]),
                            ForwardedCount = ExtToInt(dr["ForwardedCount"]),
                            SchemePaymentCount = ExtToInt(dr["SchemePaymentCount"]),
                            RejectedCount = ExtToInt(dr["RejectedCount"]),
                            UnmappedCount = ExtToInt(dr["UnmappedCount"])
                        });
                    }
                }

                // ---- result set 2 : the application rows (NEW) ----
                if (ds != null && ds.Tables.Count > 1 && ds.Tables[1] != null)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        result.Applications.Add(new ExtSchemeSummaryApplicationModel
                        {
                            DistrictId = dr["DistrictId"]?.ToString() ?? "",
                            SchemeCode = dr["SchemeCode"]?.ToString() ?? "",
                            BucketCode = dr["BucketCode"]?.ToString() ?? "UNMAPPED",
                            ApplicationId = dr["ApplicationId"]?.ToString() ?? "",
                            ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "",
                            TemporaryNumber = dr["TemporaryNumber"]?.ToString() ?? "",
                            StatusCode = dr["StatusCode"]?.ToString() ?? "",
                            ApplicationStatus = dr["ApplicationStatus"]?.ToString() ?? "",
                            ApplicantName = dr["ApplicantName"]?.ToString() ?? "",
                            FirstName = dr["FirstName"]?.ToString() ?? "",
                            LastName = dr["LastName"]?.ToString() ?? "",
                            FatherName = dr["FatherName"]?.ToString() ?? "",
                            Mobile = dr["Mobile"]?.ToString() ?? "",
                            AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "",
                            EmailId = dr["EmailId"]?.ToString() ?? "",
                            AadhaarNumber = dr["AadhaarNumber"]?.ToString() ?? "",
                            Gender = dr["Gender"]?.ToString() ?? "",
                            Community = dr["Community"]?.ToString() ?? "",
                            Caste = dr["Caste"]?.ToString() ?? "",
                            SchemeAppliedDistrict = dr["SchemeAppliedDistrict"]?.ToString() ?? "",
                            AppliedOn = dr["AppliedOn"]?.ToString() ?? "",
                            SubmittedOn = dr["SubmittedOn"]?.ToString() ?? "",
                            LoanAmount = dr["LoanAmount"]?.ToString() ?? ""
                        });
                    }
                }
            }

            return result;
        }
        private static int ExtToInt(object? val)
            => (val == null || val == DBNull.Value) ? 0 : Convert.ToInt32(val);
        private static string ExtMapStatusToBucket(string? key) => (key ?? "").Trim() switch
        {
            "savedCount" => "SAVED",
            "submittedCount" => "SUBMITTED",
            "dmPendingCount" => "SUBMITTED",      // same population as submitted
            "inProgressCount" => "IN_PROGRESS",
            "forwardedCount" => "FORWARDED",
            "schemePaymentCount" => "PAYMENT_DONE",
            "rejectedCount" => "REJECTED",
            _ => ""                // totalApplications / blank => all
        };
        public RegistrationFilterResponseModel<PublicReportApplicationInfoModel> ExtGetApplicationDetails(
            ExtApplicationDetailsRequest req)
        {
            var response = new RegistrationFilterResponseModel<PublicReportApplicationInfoModel>();
            var list = new List<PublicReportApplicationInfoModel>();
            req ??= new ExtApplicationDetailsRequest();

            int yFrom = req.FinancialYearFrom;
            int yTo = req.FinancialYearTo == 0 && yFrom > 0 ? yFrom + 1 : req.FinancialYearTo;

            MySqlParameter[] param = new MySqlParameter[]
            {
        new MySqlParameter(){ ParameterName = "pDistrictId",   Value = req.DistrictId ?? "" },
        new MySqlParameter(){ ParameterName = "pSchemeCode",   Value = req.SchemeCode ?? "" },
        new MySqlParameter(){ ParameterName = "pStatusFilter", Value = ExtMapStatusToBucket(req.StatusFilter) },
        new MySqlParameter(){ ParameterName = "pFinYearFrom",  Value = yFrom },
        new MySqlParameter(){ ParameterName = "pFinYearTo",    Value = yTo },
        new MySqlParameter(){ ParameterName = "pOffset",       Value = req.start },
        new MySqlParameter(){ ParameterName = "pNext",         Value = req.length },
        new MySqlParameter(){ ParameterName = "pSearchString", Value = req.search?.value ?? "" },
            };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand(
                "ExtAPI_SchemeApplicationDetails", CommandType.StoredProcedure, param))
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    int offset = req.start;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        offset++;
                        list.Add(new PublicReportApplicationInfoModel
                        {
                            SerialNo = offset,
                            SchemeCode = dr["SchemeCode"]?.ToString() ?? "",
                            SchemeName = dr["SchemeName"]?.ToString() ?? "",
                            ApplicationId = dr["ApplicationId"]?.ToString() ?? "",
                            ApplicationStatus = dr["ApplicationStatus"]?.ToString() ?? "",
                            SubmittedDate = dr["SubmittedDate"]?.ToString() ?? "",
                            ApprovedDate = dr["ApprovedDate"]?.ToString() ?? "",
                            FirstName = dr["FirstName"]?.ToString() ?? "",
                            LastName = dr["LastName"]?.ToString() ?? "",
                            FatherName = dr["FatherName"]?.ToString() ?? "",
                            Mobile = dr["Mobile"]?.ToString() ?? "",
                            AlternateMobile = dr["AlternateMobile"]?.ToString() ?? "",
                            MakkaludanMudhalvar = dr["MakkaludanMudhalvar"]?.ToString() ?? "",
                            EmailId = dr["EmailId"]?.ToString() ?? "",
                            Religion = dr["Religion"]?.ToString() ?? "",
                            Community = dr["Community"]?.ToString() ?? "",
                            Caste = dr["Caste"]?.ToString() ?? "",
                            Gender = dr["Gender"]?.ToString() ?? "",
                            SchemeAppliedDistrict = dr["SchemeAppliedDistrict"]?.ToString() ?? "",
                            DateOfBirth = dr["DateOfBirth"]?.ToString() ?? "",
                            Age = dr["Age"]?.ToString() ?? "",
                            EducationQualification = dr["EducationQualification"]?.ToString() ?? "",
                            EducationQualificationMajor = dr["EducationQualificationMajor"]?.ToString() ?? "",
                            IsApplicantMember = dr["IsApplicantMember"]?.ToString() ?? "",
                            OtherDepartmentName = dr["OtherDepartmentName"]?.ToString() ?? "",
                            DifferentlyAbledDetails = dr["DifferentlyAbledDetails"]?.ToString() ?? "",
                            PastAssistanceFromTAHDCO = dr["PastAssistanceFromTAHDCO"]?.ToString() ?? "",
                            PastTAHDCOAssistanceRefNo = dr["PastTAHDCOAssistanceRefNo"]?.ToString() ?? "",
                            AddressStreet1 = dr["AddressStreet1"]?.ToString() ?? "",
                            AddressStreet2 = dr["AddressStreet2"]?.ToString() ?? "",
                            AddressVillageCity = dr["AddressVillageCity"]?.ToString() ?? "",
                            AddressDistrict = dr["AddressDistrict"]?.ToString() ?? "",
                            AddressTaluk = dr["AddressTaluk"]?.ToString() ?? "",
                            AddressPincode = dr["AddressPincode"]?.ToString() ?? "",
                            Location = dr["Location"]?.ToString() ?? "",
                            VillagePanchayatName = dr["VillagePanchayatName"]?.ToString() ?? "",
                            Ward = dr["Ward"]?.ToString() ?? "",
                            AssembleyConstitution = dr["AssembleyConstitution"]?.ToString() ?? "",
                            Corporation = dr["Corporation"]?.ToString() ?? "",
                            AadhaarNumber = dr["AadhaarNumber"]?.ToString() ?? "",
                            FamilycardNumber = dr["FamilycardNumber"]?.ToString() ?? "",
                            VoterId = dr["VoterId"]?.ToString() ?? "",
                            ApplicantOccupation = dr["ApplicantOccupation"]?.ToString() ?? "",
                            FamilyAnnualIncome = dr["FamilyAnnualIncome"]?.ToString() ?? "",
                            LoanAmount = dr["LoanAmount"]?.ToString() ?? ""
                        });
                    }
                    response.Records = list;
                }

                if (ds != null && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                {
                    response.TotalRecords = ExtToInt(ds.Tables[1].Rows[0]["TotalCount"]);
                }
            }

            return response;
        }
        public RegistrationFilterResponseModel<SFDBBeneficiaryModel> ExtGetSFDBBeneficiaries(
            ExtSFDBBeneficiaryRequest req)
        {
            var response = new RegistrationFilterResponseModel<SFDBBeneficiaryModel>();
            var list = new List<SFDBBeneficiaryModel>();

            req ??= new ExtSFDBBeneficiaryRequest();

            int yFrom = req.FinancialYearFrom;
            int yTo = (req.FinancialYearTo == 0 && yFrom > 0)
                ? yFrom + 1
                : req.FinancialYearTo;

            MySqlParameter[] param = new MySqlParameter[]
            {
        new MySqlParameter()
        {
            ParameterName = "pFinYearFrom",
            Value = yFrom
        },

        new MySqlParameter()
        {
            ParameterName = "pFinYearTo",
            Value = yTo
        },

        new MySqlParameter()
        {
            ParameterName = "pDistrictIds",
            Value = req.DistrictIds ?? ""
        },

        new MySqlParameter()
        {
            ParameterName = "pSchemeIds",
            Value = req.SchemeIds ?? ""
        },

        new MySqlParameter()
        {
            ParameterName = "pSFDBSchemeId",
            Value = req.SfdbSchemeId ?? ""
        },

        new MySqlParameter()
        {
            ParameterName = "pSearchString",
            Value = req.SearchString ?? ""
        },

        new MySqlParameter()
        {
            ParameterName = "pOffset",
            Value = req.Offset
        },

        new MySqlParameter()
        {
            ParameterName = "pNext",
            Value = req.Next
        },

        new MySqlParameter()
        {
            ParameterName = "pFromDate",
            Value = req.FromDate ?? ""
        },

        new MySqlParameter()
        {
            ParameterName = "pToDate",
            Value = req.ToDate ?? ""
        }
            };

            using (DataSet ds = _mySqlHelper.ExecuteParamerizedMultipleSelectCommand(
                "ExtAPI_SFDB_BeneficiaryDetails",
                CommandType.StoredProcedure,
                param))
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    int offset = req.Offset;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        offset++;

                        list.Add(new SFDBBeneficiaryModel
                        {
                            SerialNo = offset,

                            SchemeName = dr["scheme_name"]?.ToString() ?? "",
                            SchemeCode = dr["scheme_code"]?.ToString() ?? "",
                            SFDBSchemeId = dr["sfdb_scheme_id"]?.ToString() ?? "",

                            ApplicationNumber = dr["application_number"]?.ToString() ?? "",
                            ApplicationSubmittedDate = dr["application_submitted_date"]?.ToString() ?? "",
                            ApplicationApprovedDate = dr["application_approved_date"]?.ToString() ?? "",

                            FirstName = dr["first_name"]?.ToString() ?? "",
                            LastName = dr["last_name"]?.ToString() ?? "",
                            FathersName = dr["fathers_name"]?.ToString() ?? "",
                            Mobile = dr["mobile"]?.ToString() ?? "",
                            AlternateMobile = dr["alternate_mobile"]?.ToString() ?? "",
                            EmailId = dr["email_id"]?.ToString() ?? "",
                            Religion = dr["religion"]?.ToString() ?? "",
                            Community = dr["community"]?.ToString() ?? "",
                            Caste = dr["caste"]?.ToString() ?? "",
                            Gender = dr["gender"]?.ToString() ?? "",
                            DateOfBirth = dr["date_of_birth"]?.ToString() ?? "",
                            Age = dr["age"]?.ToString() ?? "",
                            EducationalQualification = dr["educational_qualification"]?.ToString() ?? "",
                            EducationalQualificationMajor = dr["educational_qualification_major"]?.ToString() ?? "",
                            IApplicantMember = dr["iapplicant_member"]?.ToString() ?? "",
                            DifferentlyAbled = dr["differently_abled"]?.ToString() ?? "",
                            PastAssistanceFromTahdco = dr["past_assistance_from_tahdco"]?.ToString() ?? "",
                            RefNumber = dr["refnumber"]?.ToString() ?? "",

                            Address1 = dr["address1"]?.ToString() ?? "",
                            Address2 = dr["address2"]?.ToString() ?? "",
                            Village = dr["village"]?.ToString() ?? "",
                            District = dr["district"]?.ToString() ?? "",
                            Taluk = dr["taluk"]?.ToString() ?? "",
                            Pincode = dr["pincode"]?.ToString() ?? "",

                            AadharNumber = dr["aadhar_number"]?.ToString() ?? "",
                            FamilyCardNumber = dr["family_cardnumber"]?.ToString() ?? "",
                            VoterId = dr["voterid"]?.ToString() ?? "",

                            ApplicantOccupation = dr["applicant_occupation"]?.ToString() ?? "",
                            FamilyIncome = dr["family_income"]?.ToString() ?? "",

                            EbRegistrationNumber = dr["eb_registration_number"]?.ToString() ?? "",
                            EbLoadApplied = dr["eb_load_applied"]?.ToString() ?? "",

                            ProjectCost = dr["project_cost"]?.ToString() ?? "",
                            TahdcoSubsidy = dr["tahdco_subsidy"]?.ToString() ?? "",
                            CompanyName = dr["company_name"]?.ToString() ?? "",
                            CompanyGST = dr["company_gst"]?.ToString() ?? "",
                            QuotationTinNo = dr["quotation_tin_no"]?.ToString() ?? "",

                            ApplicationStatus = dr["application_status"]?.ToString() ?? "",
                            StatusSortOrder = ExtToInt(dr["status_sort_order"])
                        });
                    }

                    response.Records = list;
                }

                if (ds != null &&
                    ds.Tables.Count > 1 &&
                    ds.Tables[1].Rows.Count > 0)
                {
                    response.TotalRecords =
                        ExtToInt(ds.Tables[1].Rows[0]["TotalCount"]);
                }
            }

            return response;
        }
    }
}
