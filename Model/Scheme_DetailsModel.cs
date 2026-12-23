using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class Scheme_MasterDetails
    {
        public int Id { get; set; }
        public string Idstring { get; set; } = string.Empty;
        public int SchemeId { get; set; }
        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeNameTamil { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public string TemporaryPrefix { get; set; } = string.Empty;
        public int TemporaryRunningNumber { get; set; }
        public string TemporaryNumber { get; set; } = string.Empty;
        public string Prefix { get; set; } = string.Empty;
        public string Suffix { get; set; } = string.Empty;
        public int ApplicationRunningNumber { get; set; }
        public string ApplicationNumber { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public bool IsApprovalStatus { get; set; }
        public bool IsView { get; set; }
        public bool IsPrint { get; set; }
        public bool IsSubmitted { get; set; }
        public bool CanShowPrint { get; set; }
        public string ApplicantImage { get; set; } = string.Empty;
        public string ApplicantImageFileType { get; set; } = string.Empty;
        public string ApplicantImageFileString { get; set; } = string.Empty;


        public int DistrictId_temp { get; set; }
        public int ParentId { get; set; }
        public string ParentApplicationNumber { get; set; } = string.Empty;
        public bool IsParentCopy { get; set; }
        public Guid ValidationGuid { get; set; }
        public DateTime SubmittedDate { get; set; }
    }
    public class Scheme_DetailsModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }

        [DisplayName("First Name")]
        [Required(ErrorMessage = "Please Enter First Name")]
        public string FirstName { get; set; } = string.Empty;

        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Please Enter Last Name")]
        public string LastName { get; set; } = string.Empty;

        [DisplayName("Father/Husband/Guardian Name")]
        [Required(ErrorMessage = "Please Enter Value")]
        public string FathersName { get; set; } = string.Empty;

        [DisplayName("Community")]
        [Required(ErrorMessage = "Please choose Community")]
        public int Caste { get; set; }

        [DisplayName("Caste")]
        [Required(ErrorMessage = "Please choose Caste")]
        public int SubCaste { get; set; }

        [DisplayName("Mobile Number")]
        [MaxLength(10)]
        [Required(ErrorMessage = "Please Enter Mobile")]
        public string Mobile { get; set; } = string.Empty;

        [DisplayName("Alternate Mobile Number")]
        //[Required(ErrorMessage = "Please Enter First Name")]
        [MaxLength(10)]
        public string? AlternateMobile { get; set; } = string.Empty;

        [DisplayName("Email Address")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        //[Required(ErrorMessage = "Please Enter Email Address")]
        public string? EmalId { get; set; }

        [DisplayName("Educational Qualification")]
        [Required(ErrorMessage = "Please Enter Educational Qualification")]
        public int EducationalQualification { get; set; }

        [DisplayName("Educational Courses")]
        [Required(ErrorMessage = "Please Enter Educational Courses")]
        public int Educations { get; set; }
        public string EducationIds { get; set; } = string.Empty;

        [DisplayName("Department Name")]
        public string? DepartmentName { get; set; } = string.Empty;

        [DisplayName("Differently Abled")]
        [Required(ErrorMessage = "Please Enter Differently Abled")]
        public int DifferentialAbilities { get; set; }
        public string DifferentialAbilityIds { get; set; } = string.Empty;

        [DisplayName("Are you a member in SHG")]
        [Required(ErrorMessage = "Please Enter Is Member In  SHG")]
        public string IsMemberInSGH { get; set; } = "NO";

        [DisplayName("If you have applied for Ungaludan Stalin, enter your acknowledgment number")]
        //[Required(ErrorMessage = "Please Enter First Name")]
        public string? MakkaludanMudhalvar { get; set; } = string.Empty;

        [DisplayName("If you have applied for TNCWWB, enter your acknowledgment number")]
        public string? Tncwwb { get; set; } = string.Empty;


        [DisplayName("District")]
        [Required(ErrorMessage = "Please Enter District")]
        public int DistrictId { get; set; }
        [DisplayName("Taluk")]
        [Required(ErrorMessage = "Please Enter Taluk")]
        public int TalukId { get; set; }
        [DisplayName("Village or City")]
        [Required(ErrorMessage = "Please Enter Village or City")]
        public string Village { get; set; } = string.Empty;
        [DisplayName("Door No")]
        [Required(ErrorMessage = "Please Enter Door No")]
        public string Street1 { get; set; } = string.Empty;
        [DisplayName("Street Name")]
        [Required(ErrorMessage = "Please Enter Street")]
        public string Street2 { get; set; } = string.Empty;
        [DisplayName("Pincode")]
        [Required(ErrorMessage = "Please Enter Pincode")]
        public int Pincode { get; set; }


        public bool SameAsPermenentAddress { get; set; }



        [DisplayName("District")]
        [Required(ErrorMessage = "Please Enter District")]
        public int Present_DistrictId { get; set; }
        [DisplayName("Taluk")]
        [Required(ErrorMessage = "Please Enter Taluk")]
        public int Present_TalukId { get; set; }
        [DisplayName("Village or City")]
        [Required(ErrorMessage = "Please Enter Village or City")]
        public string Present_Village { get; set; } = string.Empty;
        [DisplayName("Door No")]
        [Required(ErrorMessage = "Please Enter Door No")]
        public string Present_Street1 { get; set; } = string.Empty;
        [DisplayName("Street Name")]
        [Required(ErrorMessage = "Please Enter Street Name")]
        public string Present_Street2 { get; set; } = string.Empty;
        [DisplayName("Pincode")]
        [Required(ErrorMessage = "Please Enter Pincode")]
        public int Present_Pincode { get; set; }





        [DisplayName("Local body")]
        [Required(ErrorMessage = "Please Select Local body")]
        public string LocalBody { get; set; } = string.Empty;

        [DisplayName("Name of the Local body")]
        [Required(ErrorMessage = "Please Select name of the Local body")]
        public string LocationId { get; set; } = string.Empty;

        [DisplayName("Block ")]
        public int BlockId { get; set; }

        [DisplayName("Village Panchayat ")]
        [Required(ErrorMessage = "Please choose Village Panchayat")]
        public int VillagePanchayatId { get; set; }

        [DisplayName("Corporation")]
        [Required(ErrorMessage = "Please choose Corporation")]
        public int CorporationId { get; set; }

        [DisplayName("Municipality ")]
        [Required(ErrorMessage = "Please choose Municipality")]
        public int MunicipalityId { get; set; }

        [DisplayName("Town Panchayat ")]
        [Required(ErrorMessage = "Please choose Town Panchayat")]
        public int TownPanchayatId { get; set; }

        [DisplayName("Ward ")]
        //[Required(ErrorMessage = "Please Enter Ward")]
        public int? WardId { get; set; }

        [DisplayName("Assembly Constituency")]
        [Required(ErrorMessage = "Please Enter Assembly Constituency")]
        public int AssemblyConstitutionId { get; set; }

        [DisplayName("Parliamentary Constituency ")]
        [Required(ErrorMessage = "Please Enter Parliamentary Constituency")]
        public int ParliamentaryConstitutionId { get; set; }

        [DisplayName("Aadhar Number ")]
        [Required(ErrorMessage = "Please Enter Aadhar Number")]
        [MinLength(12, ErrorMessage = "Minimum length should be 12")]
        [MaxLength(12, ErrorMessage = "Maximum length should be 12")]
        public string AadharNumber { get; set; } = string.Empty;

        [DisplayName("Family Card Number ")]
        [Required(ErrorMessage = "Please Enter Family Card Number")]
        [MinLength(10, ErrorMessage = "Minimum length should be 10")]
        [MaxLength(12, ErrorMessage = "Maximum length should be 12")]
        public string FamilyCardNumber { get; set; } = string.Empty;

        [DisplayName("Voter ID Number ")]
        [MinLength(8, ErrorMessage = "Minimum length should be 8")]
        [MaxLength(12, ErrorMessage = "Maximum length should be 12")]
        //[Required(ErrorMessage = "Please Enter Voter Id No")]
        public string? VoterId { get; set; }

        [DisplayName("Electricity Board Number ")]
        //[Required(ErrorMessage = "Please Enter Electricity Board number")]
        public string? EBNo { get; set; }

        [DisplayName("PAN Number ")]
        //[Required(ErrorMessage = "Please Enter PAN Number")]
        [MinLength(8, ErrorMessage = "Minimum length should be 8")]
        [MaxLength(12, ErrorMessage = "Maximum length should be 12")]
        public string? PANNumber { get; set; } = string.Empty;

        [DisplayName("Occupation ")]
        [Required(ErrorMessage = "Please Enter Occupation")]
        public string Occupation { get; set; } = string.Empty;

        [DisplayName("Family Annual Income ")]
        [Required(ErrorMessage = "Please Enter Family Annual Income")]
        [Range(1, 300000,
        ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public decimal AnnualIncome { get; set; }

        public int Gender { get; set; }
        public int Religion { get; set; }
        public bool IsSanitaryworker { get; set; }
        public bool IsAvailedAnyAssistance { get; set; }
        public string RefNo { get; set; } = string.Empty;

        [DisplayName("Age")]
        public int Age { get; set; }
        [DisplayName("Date of Birth ")]
        public DateTime DateofBirth { get; set; }
        public int NoOfMembersinSHG { get; set; }


        public List<SelectListItem>? CommunityList { get; set; }
        public List<SelectListItem>? CasteList { get; set; }
        public List<SelectListItem>? EducationalQualificationList { get; set; }
        public List<SelectListItem>? EducationsList { get; set; }
        public List<SelectListItem>? IsSanitaryWorkerSchemeList { get; set; }
        public List<SelectListItem>? DifferentialAbilityList { get; set; }
        public List<SelectListItem>? DistrictList { get; set; }
        public List<SelectListItem>? TalukList { get; set; }
        public List<SelectListItem>? Present_TalukList { get; set; }
        public List<SelectListItem>? LocationList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem>? LocalBodyList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem>? BlockList { get; set; }
        public List<SelectListItem>? VillagePanchayatList { get; set; }
        public List<SelectListItem>? MunicipalityList { get; set; }
        public List<SelectListItem>? CorporationList { get; set; }
        public List<SelectListItem>? TownPanchayatList { get; set; }
        public List<SelectListItem>? AssemblyConstitutionList { get; set; }
        public List<SelectListItem>? ParliamentaryConstitutionList { get; set; }

    }

    public class Scheme_DocumentDetails
    {
        public int Id { get; set; }
        public int Index { get; set; }
        public int MasterId { get; set; }
        public int DocumentCategoryId { get; set; }


        [DisplayName("Document ")]
        [Required(ErrorMessage = "Please Enter Document")]
        public int? DocumentId { get; set; }


        public bool IsRequired { get; set; }
        public string DocumentType { get; set; } = string.Empty;


        [DisplayName("Doc Or Cert Number ")]
        [Required(ErrorMessage = "Please Enter Doc Or Cert Number")]
        public string DocOrCertNumber { get; set; } = string.Empty;


        [DisplayName("Issue Authority ")]
        [Required(ErrorMessage = "Please Enter Issue Authority")]
        public string IssueAuthority { get; set; } = string.Empty;


        [DisplayName("Issue Date ")]
        [Required(ErrorMessage = "Please Enter Issue Date")]
        public string IssueDate { get; set; } = string.Empty;


        [DisplayName("Upload ")]
        public IFormFile? File { get; set; } = null!;


        [DisplayName("Document")]
        [Required(ErrorMessage = "Please Upload File")]
        public string OriginalFileName { get; set; } = string.Empty;

        public string SavedFileName { get; set; } = string.Empty;


        public string FileType { get; set; } = string.Empty;
        public string DocumentCategoryName { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
        public string DocumentNameFileType_EncString { get; set; } = string.Empty;
        public int MemberId { get; set; }

        public List<SelectListItem> DocumentTypeList { get; set; } = null!;
        public List<SelectListItem> AcceptedList { get; set; } = null!;
        public List<DocumentMapping> DocumentMapping { get; set; } = null!;
        public List<Scheme_DocumentDetails> Scheme_DocumentDetailsList { get; set; } = null!;

    }
    public class Scheme_Loandetails
    {

        public int Id { get; set; }
        public int MasterId { get; set; }
        public int Caste { get; set; }
        public decimal Finance_Loan { get; set; }
    }
    public class Scheme_EDP_CostDetails
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Beneficiary Contribution")]
        [Required(ErrorMessage = "Please Enter Beneficiary Contribution")]
        [Range(0.9, Double.MaxValue, ErrorMessage = "Value must be greater than 1.")]
        public decimal Finance_PromotorsCost { get; set; }
        [DisplayName("Loan Amount")]
        [Required(ErrorMessage = "Please Enter Loan")]
        [Range(0.9, Double.MaxValue, ErrorMessage = "Value must be greater than 1.")]
        public decimal Finance_Loan { get; set; }

        [DisplayName("Subsidy Amount")]
        [Required(ErrorMessage = "Please Enter Subsidy Amount")]
        [Range(0.9, Double.MaxValue, ErrorMessage = "Value must be greater than 1.")]
        public decimal SubsidyCost { get; set; }

        [DisplayName("Total Project Cost")]
        [Required(ErrorMessage = "Please Enter Project Cost")]
        [Range(0.9, Double.MaxValue, ErrorMessage = "Value must be greater than 1.")]
        public decimal Finance_Total { get; set; }
        [DisplayName("Account Number")]
        public string? AccountNumber { get; set; } = string.Empty;
        [DisplayName("Bank")]
        [Required(ErrorMessage = "Please Enter Bank")]
        public int BankId { get; set; }
        [DisplayName("Branch")]
        [Required(ErrorMessage = "Please Enter Branch")]
        public int BranchId { get; set; }
        [DisplayName("IFSC")]
        [Required(ErrorMessage = "Please Enter IFSC")]
        public string IFSC { get; set; } = string.Empty;

        [DisplayName("Branch Address")]
        [Required(ErrorMessage = "Please Enter Branch Address.")]
        public string BranchAddress { get; set; } = string.Empty;

        [DisplayName("Quotation Amount (Rs) ")]
        public decimal? ProjectOrQuotationAmount { get; set; }
        [DisplayName("Date ")]
        public string Date { get; set; } = DateTime.Now.ToString("dd/MM/yyyy");

        [DisplayName("Authority ")]
        public string? Authority { get; set; } = string.Empty;
        [DisplayName("Company Name")]
        public string? CompanyName { get; set; } = string.Empty;
        [DisplayName("Company GST Number")]
        public string? CompanyGST { get; set; } = string.Empty;
        [DisplayName("Amount")]
        public decimal? Amount { get; set; }


        [DisplayName("Margin Money Loan ")]
        public decimal MarginMoneyLoan { get; set; }
        [DisplayName("NSDFC ")]
        [Required(ErrorMessage = "Please Enter NSDFC")]
        [Range(0.9, Double.MaxValue, ErrorMessage = "Value must be greater than 1.")]
        public decimal NSDFC { get; set; }
        [DisplayName("NSTFDC ")]
        [Required(ErrorMessage = "Please Enter NSTFDC")]
        [Range(0.9, Double.MaxValue, ErrorMessage = "Value must be greater than 1.")]
        public decimal NSTFDC { get; set; }

        [DisplayName("NSKFDC ")]
        [Required(ErrorMessage = "Please Enter NSKFDC")]
        [Range(0.9, Double.MaxValue, ErrorMessage = "Value must be greater than 1.")]
        public decimal NSKFDC { get; set; }


        [DisplayName("GST Number ")]
        [Required(ErrorMessage = "Please Enter GST Number")]
        public string? TINNo { get; set; } = string.Empty;
        [DisplayName("Sales Revenue ")]
        public decimal SalesRevenue { get; set; }
        [DisplayName("Expenditure for a normal year of operation ")]
        public decimal ExpenditureForNormalYearOfOpre { get; set; }
        [DisplayName("Skill Requirement ")]
        public string SkillRequirement { get; set; } = string.Empty;
        [DisplayName("Raw Material Requirement ")]
        public string RawMaterialRequirment { get; set; } = string.Empty;
        [DisplayName("Power requirement manufacturing process ")]
        public string PowerRequirment { get; set; } = string.Empty;


        public string QuotationFile_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Quotation")]
        //[Required(ErrorMessage = "Please Upload File")]
        public string? QuotationFile_Original_FileName { get; set; } = string.Empty;
        public string QuotationFile_FileExtention { get; set; } = string.Empty;


        public List<SelectListItem> BankList { get; set; } = null!;
        public List<SelectListItem> BranchList { get; set; } = null!;

    }

    public class Scheme_TermsandConditions
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public int UserId { get; set; }
        [DisplayName("I agree terms and conditions ")]
        public bool IsAgreed { get; set; }
        public DateTime AgreedDateTime { get; set; }
    }
    public class Scheme_ApprovalDetails
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public int SchemeId { get; set; }
        [DisplayName("Approve/ Reject Status ")]
        [Required(ErrorMessage = "Please Select")]
        public string Status { get; set; } = string.Empty;

        [DisplayName("Comments ")]
        public string ApprovalComment { get; set; } = string.Empty;
        public string StatusCodeFrom { get; set; } = string.Empty;
        public string StatusCodeTo { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime ApprovedDateTime { get; set; }
        public List<SelectListItem> StatusList { get; set; } = null!;
        [DisplayName("Reason ")]
        public string Reason { get; set; } = string.Empty;
        public List<SelectListItem> ReasonList { get; set; } = null!;

        [DisplayName("Status ")]
        public string CurrentStatus { get; set; } = string.Empty;
        [DisplayName("JobTitle")]
        public string JobTitle { get; set; } = string.Empty;
        [DisplayName("First And Last Name")]
        public string UserFirstAndLastName { get; set; } = string.Empty;
        [DisplayName("Date")]
        public string CurrentDate { get; set; } = DateTime.Now.ToString();

        [DisplayName("Document")]
        public IFormFile? File { get; set; }

        public string SavedFileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;

        public string FileDownloadLink { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public Guid ValidationCheck { get; set; }
        public bool IsBulkApproval { get; set; }
        public bool HasGeoLocation { get; set; }
        public string? GeoLocationAddress { get; set; }
        public List<Scheme_ApprovalDocument>? ApprovalDocuments { get; set; }
        public List<Scheme_ApprovalDocument>? UploadedDocuments { get; set; }
    }
    public class Scheme_TradeDetails
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Trade ")]
        [Required(ErrorMessage = "Please Enter Trade")]
        public int TradeId { get; set; }
        [DisplayName("Domain")]
        [Required(ErrorMessage = "Please Enter Domain")]
        public int DomainId { get; set; }
        public string? DomainString { get; set; } = string.Empty;
        [DisplayName("Subdomain ")]
        [Required(ErrorMessage = "Please Enter Subdomain")]
        public int SubDomainId { get; set; }
        public string? SubDomainString { get; set; } = string.Empty;
        [DisplayName("Subdomain Others ")]
        public string? SubDomainOthers { get; set; } = string.Empty;
        [DisplayName("Trade")]
        [Required(ErrorMessage = "Please chooose Trade")]
        public int ActivityId { get; set; }

        [DisplayName("Activity Others ")]

        public string? ActivityOthers { get; set; } = string.Empty;
        [DisplayName("Project Cost")]
        [Required(ErrorMessage = "Please Enter Project Cost")]
        public decimal ProjectCost { get; set; }

        [DisplayName("Cost of Fixed Assets")]
        [Required(ErrorMessage = "Please Enter Cost of Fixed Assets")]
        public decimal CostofFixedAssets { get; set; }

        [DisplayName("Cost of Raw materials")]
        [Required(ErrorMessage = "Please Enter Cost of Raw Materials")]
        public decimal CostOfLandBuildingRawMaterial { get; set; }

        [DisplayName("Cost of Machinery/Equipments")]
        [Required(ErrorMessage = "Please Enter Cost of Machinery/Equipments")]
        public decimal CostOfMachinery { get; set; }

        [DisplayName("Miscellaneous Cost")]
        [Required(ErrorMessage = "Please Enter Miscellaneous Cost")]
        public decimal MiscellaneousCost { get; set; }
        [DisplayName("Working Capital")]
        [Required(ErrorMessage = "Please Enter Working Capital")]
        public decimal WorkingCapital { get; set; }
        [DisplayName("Total Project Cost")]
        [Required(ErrorMessage = "Please Enter Project Cost")]
        public decimal Total { get; set; }


        [DisplayName("District ")]
        [Required(ErrorMessage = "Please Enter District")]
        public int TradeLocation_DistrictId { get; set; }
        [DisplayName("Taluk ")]
        [Required(ErrorMessage = "Please Enter Taluk")]
        public int TradeLocation_TalukId { get; set; }
        [DisplayName("Village or City ")]
        [Required(ErrorMessage = "Please Enter Village or City")]
        public string TradeLocation_Village { get; set; } = string.Empty;
        [DisplayName("Door Number ")]
        [Required(ErrorMessage = "Please Enter Door Number")]
        public string TradeLocation_Street1 { get; set; } = string.Empty;
        [DisplayName("Street Name ")]
        [Required(ErrorMessage = "Please Enter Street Name")]
        public string TradeLocation_Street2 { get; set; } = string.Empty;
        [DisplayName("Pincode ")]
        [Required(ErrorMessage = "Please Enter Pincode")]
        public int TradeLocation_Pincode { get; set; }

        [DisplayName("Is training required ")]
        public string SkillRequirement { get; set; } = string.Empty;


        [DisplayName("Trained under NSKFDC Scheme ")]
        public string IsTrainedUnderNSKFDC { get; set; } = string.Empty;

        [DisplayName("Beneficiary Category ")]
        [Required(ErrorMessage = "Please select Beneficiary Category")]
        public string BeneficiaryCategory { get; set; } = string.Empty;

        [DisplayName("MS ID Number ")]
        public string? MSIdNo { get; set; }
        [DisplayName("Relation with National Safai Karamcharis/Manual Scavenger/National Safai Karamcharis/Manual Scavenger ")]
        [Required(ErrorMessage = "Please select")]
        public string RelationWithSafaiKaramachari { get; set; } = string.Empty;
        [DisplayName("Previous NSKFDC Loan details ")]
        [Required(ErrorMessage = "Please enter details")]
        public string PreviousNSKFDCLoanDetails { get; set; } = string.Empty;

        [DisplayName("Previous NSKFDC Loan availed for ")]
        public string PreviousNSKFDCLoanAvailedFor { get; set; } = string.Empty;
        [DisplayName("Previous NSKFDC Loan Trade and Year ")]
        public string PreviousNSKFDCLoanTradeAndYear { get; set; } = string.Empty;
        [DisplayName("Previous NSKFDC Loan Amount ")]
        public string PreviousNSKFDCLoanAmount { get; set; } = string.Empty;
        [DisplayName("Name of the Organization applicant working ")]
        public string NameOfTheOrganizationApplicantWorking { get; set; } = string.Empty;
        [DisplayName("Working Organization Address ")]
        public string WorkingOrganizationAddress { get; set; } = string.Empty;
        [DisplayName("Prior experience in relevant field? ")]
        public string IsPriorExperienceInRelevantField { get; set; } = string.Empty;



        public List<SelectListItem> TradeLocation_TalukList { get; set; } = null!;
        public List<SelectListItem> TradeList { get; set; } = null!;
        public List<SelectListItem> DomainList { get; set; } = null!;
        public List<SelectListItem> SubDomainList { get; set; } = null!;
        public List<SelectListItem> ActivityList { get; set; } = null!;

        public List<SelectListItem> IsTrainedUnderNSKFDC_List { get; set; } = null!; // Yes/No
        public List<SelectListItem> BeneficiaryCategory_List { get; set; } = null!;
        public List<SelectListItem> RelationWithSafaiKaramachari_List { get; set; } = null!;
        public List<SelectListItem> PreviousNSKFDCLoanAvailedFor_List { get; set; } = null!;
        public List<SelectListItem> IsPriorExperienceInRelevantField_List { get; set; } = null!; // Yes/No
        public List<SelectListItem> SkillRequirement_List { get; set; } = null!; // Yes/No
    }

}
