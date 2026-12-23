using System.ComponentModel;
using TAHDCO.CustomeAttribute;

namespace Model
{
    public class ReportApplicationInfoModel
    {
        [ExportProperty(propertyDisplayName: "S No")]
        public int SerialNo { get; set; }
        public int Id { get; set; }

        [ExportProperty(propertyDisplayName: "Scheme Name")]
        public string SchemeName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Scheme Code")]
        public string SchemeCode { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Number")]
        public string ApplicationNumber { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Status")]
        public string ApplicationStatus { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Approved Date")]
        public string ApprovedDate { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Form 3 Status")]
        public string Form3Status { get; set; } = string.Empty;
        public int FORM3COUNT { get; set; }

        [ExportProperty(propertyDisplayName: "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Fathers Name")]
        public string FathersName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Mobile")]
        public string Mobile { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Alternate Mobile")]
        public string AlternateMobile { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Email Id")]
        public string EmailId { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Religion")]
        public string Religion { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "Community")]
        public string Community { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "Caste")]
        public string Caste { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Gender")]
        public string Gender { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Scheme Applied District")]
        public string SchemeAppliedDistrict { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Date Of Birth")]
        public string DateOfBirth { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Age")]
        public string Age { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Educational Qualification")]
        public string EducationalQualification { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Educational Qualification Major")]
        public string EducationalQualificationMajor { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "IApplicant Member")]
        public string IApplicantMember { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Other Department Name")]
        public string OtherDepartmentName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Differently Abled")]
        public string DifferentlyAbled { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Past Assistance From Tahdco")]
        public string PastAssistanceFromTahdco { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Refnumber")]
        public string Refnumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Address1")]
        public string Address1 { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Address2")]
        public string Address2 { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Village")]
        public string Village { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "District")]
        public string District { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Taluk")]
        public string Taluk { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Pincode")]
        public string Pincode { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Location")]
        public string Location { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Block")]
        public string Block { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Location Name")]
        public string LocationName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Village Panchayat")]
        public string VillagePanchayat { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Ward")]
        public string Ward { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Assembly Consitution")]
        public string AssemblyConsitution { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Corporation")]
        public string Corporation { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Aadhar Number")]
        public string AadharNumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Family CardNumber")]
        public string FamilyCardNumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "VoterID")]
        public string VoterID { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EBNumber")]
        public string EBNumber { get; set; } = string.Empty;
        



        [ExportProperty(propertyDisplayName: "Applicant Occupation")]
        public string ApplicantOccupation { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Family Income")]
        public string FamilyIncome { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Municipality")]
        public string Municipality { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Town Panchayat")]
        public string TownPanchayat { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Makkaludan Mudhalvar")]
        public string MakkaludanMudhalvar { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Domain Name")]
        public string DomainName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Sub-Domain Name")]
        public string SubDomainName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Sub-Domain Others")]
        public string SubDomainOthers { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Activity")]
        public string Activity { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Activity Others")]
        public string ActivityOthers { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Trade Address1")]
        public string TradeAddress1 { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Trade Address2")]
        public string TradeAddress2 { get; set; } = string.Empty;
        
         
        [ExportProperty(propertyDisplayName: "Trade Village")]
        public string TradeVillage { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Trade District")]
        public string TradeDistrict { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Trade Taluk")]
        public string TradeTaluk { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Trade Pincode")]
        public string TradePincode { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Details Of Development Activities")]
        public string DetailsOfDevelopmentActivities { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Extend")]
        public string Extend { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "Seller Name")]
        public string OwnerName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land Details")]
        public string LandDetails { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land Classification")]
        public string LandClassification { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land Village")]
        public string LandVillage { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land District")]
        public string LandDistrict { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land Taluk")]
        public string LandTaluk { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land Pincode")]
        public string LandPincode { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land PattaNumber")]
        public string LandPattaNumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Land Survey Number")]
        public string LandSurveyNumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Well Or BoreWell")]
        public string WellOrBoreWell { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Eb Registration Number")]
        public string EbRegistrationNumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Eb Registration Office")]
        public string EbRegistrationOffice { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Eb Registration Waiting ListNumber")]
        public string EbRegistrationWaitingListNumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Area EB Office Applicant Registered")]
        public string AreaEBOfficeApplicantRegistered { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Eb Registration Concerned EB Office")]
        public string EbRegistrationConcernedEBOffice { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EB Load Applied")]
        public string EBLoadApplied { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Name Of the Village EB Connction Req")]
        public string NameOftheVillageEBConnctionReq { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGH Name")]
        public string SGHName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGH No Of Members")]
        public string SGHNoOfMembers { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGH Certification")]
        public string SGHCertification { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGH Certification Date of Issue")]
        public string SGHCertificationDateofIssue { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGH Accoount Number")]
        public string SGHAccoountNumber { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGH Accoount Open Date")]
        public string SGHAccoountOpenDate { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGHIs Reccomended for Finance Assist")]
        public string SGHIsReccomendedforFinanceAssist { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SGH Activity Finance Assist")]
        public string SGHActivityFinanceAssist { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SHG Profitability 1styear")]
        public string SHGProfitability1styear { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SHG NetProfit 1styear")]
        public string SHGNetProfit1styear { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SHG Profitability 2styear")]
        public string SHGProfitability2styear { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SHG NetProfit 2styear")]
        public string SHGNetProfit2styear { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SHG Profitability 3rdyear")]
        public string SHGProfitability3rdyear { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "SHG NetProfit 3rdyear")]
        public string SHGNetProfit3rdyear { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_Relationship")]
        public string EduCoApplicant_Relationship { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_FirstName")]
        public string EduCoApplicant_FirstName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_LastName")]
        public string EduCoApplicant_LastName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_FathersName")]
        public string EduCoApplicant_FathersName { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_Community")]
        public string EduCoApplicant_Community { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_Caste")]
        public string EduCoApplicant_Caste { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_Mobile")]
        public string EduCoApplicant_Mobile { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_Aadhar")]
        public string EduCoApplicant_Aadhar { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "EduCoApplicant_FamilyCardNo")]
        public string EduCoApplicant_FamilyCardNo { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Edu Security")]
        public string EduSecurity { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Edu Govt Servant Security")]
        public string EduGovtServantSecurity { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Project Cost")]
        public string ProjectCost { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Cost Of LAnd Building")]
        public string CostOfLAndBuilding { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Cost Of Machinery")]
        public string CostOfMachinery { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Cost of FixedAssets")]
        public string CostofFixedAssets { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Cost Of Miscilleneous")]
        public string CostOfMiscilleneous { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Working Capital")]
        public string WorkingCapital { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Total")]
        public string Total { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Promoters Contribution")]
        public string PromotersContribution { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Tahdco Subsidy")]
        public string TahdcoSubsidy { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Bank Loan Others")]
        public string BankLoanOthers { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Totalrs")]
        public string Totalrs { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Name Of the Bank")]
        public string NameOftheBank { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Branch IFSC Code")]
        public string BranchIFSCCode { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Name Of the Branch")]
        public string NameOftheBranch { get; set; } = string.Empty;
        
         
        [ExportProperty(propertyDisplayName: "Branch Address")]
        public string BranchAddress { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Bank Account Number")]
        public string BankAccountNumber { get; set; } = string.Empty;



        [ExportProperty(propertyDisplayName: "Quotation Amount")]
        public string QuotationAmount { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Quotation Date")]
        public string QuotationDate { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Quotation Authority")]
        public string QuotationAuthority { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Company GST")]
        public string CompanyGST { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Quotation_TIN_No")]
        public string Quotation_TIN_No { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Margin_Money_loan")]
        public string Margin_Money_loan { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Sale_revenue")]
        public string Sale_revenue { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Expenditure_for_year")]
        public string Expenditure_for_year { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Skill_requirement")]
        public string Skill_requirement { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Raw_Material_requirment")]
        public string Raw_Material_requirment { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Power_requirement")]
        public string Power_requirement { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Trained_under_NSKFDC_Scheme")]
        public string Trained_under_NSKFDC_Scheme { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Beneficiary_Category")]
        public string Beneficiary_Category { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "MS_Id")]
        public string MS_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Relation_with_Safai_KaramachariManual_Scavenger")]
        public string Relation_with_Safai_KaramachariManual_Scavenger { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Previous_NSKFDC_Loan_Details")]
        public string Previous_NSKFDC_Loan_Details { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Previous_NSKFDC_Loan_availed_for_")]
        public string Previous_NSKFDC_Loan_availed_for_ { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Previous_NSKFDC_Loan_Trade_and_year")]
        public string Previous_NSKFDC_Loan_Trade_and_year { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Previous_NSKFDC_Loan_amount")]
        public string Previous_NSKFDC_Loan_amount { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Name_of_the_Organization_applicant_working")]
        public string Name_of_the_Organization_applicant_working { get; set; } = string.Empty;
        

        [ExportProperty(propertyDisplayName: "Working_Organization_Address")]
        public string Working_Organization_Address { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "Prior_experience_in_relevant_field")]
        public string Prior_experience_in_relevant_field { get; set; } = string.Empty;


        //ids

        public string? sgcasteId { get; set; }
        public string? sgSubCasteId { get; set; }
        public string? sgreligionId { get; set; }
        public string? sggenderId { get; set; }
        public string? sgeducationalQualificationID { get; set; }
        public string? sgDistrictId { get; set; }
        public string? sgTalukId { get; set; }
        public string? sgVillage { get; set; }
        public string? sgBlockId { get; set; }
        public string? sgVillagePanchayatId { get; set; }
        public string? sgAssemblyConstitutionId { get; set; }
        public string? sgMunicipalityId { get; set; }
        public string? sgCorporationId { get; set; }
        public string? sgTownPanchayatId { get; set; } 
        public string? staDomainId { get; set; }
        public string? staSubDomainId { get; set; }
        public string? staActivityId { get; set; }
        public string? staTradeLocation_DistrictId { get; set; }
        public string? staTradeLocation_TalukId { get; set; }
        public string? staTradeLocation_Village { get; set; }

        public string? scBankId { get; set; }
        public string? scBranchId { get; set; }

        public string? slClassificationOfLandId { get; set; }
        public string? slTalukId { get; set; }
        public string? slOwnerTaluk { get; set; }
        public string? slOwnerDistrict { get; set; }
        public string? eduqCoBorrowerssCasteId { get; set; }
        public string? eduqCoBorrowerssCommunityId { get; set; }
        public string? eduqCoBorrowerssDistrictId { get; set; }
        public string? eduqCoBorrowerssTalukId { get; set; }
    }
}
