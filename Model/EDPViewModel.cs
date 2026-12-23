using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{

    public class EDPViewModel
    {
        public Scheme_MasterDetails MasterDetails { get; set; } = null!;
        public Scheme_DetailsViewModel Scheme_GeneralDetails { get; set; } = null!;
        public Scheme_TradeViewDetails Scheme_TradeDetails { get; set; } = null!;
        public Scheme_DocumentViewDetails Scheme_DocumentDetailList { get; set; } = null!;
        public Scheme_EDP_CostViewDetails Scheme_EDP_CostDetails { get; set; } = null!;
        public LPViewModel LPModel { get; set; } = null!;
        public FTPSViewModel FTPSModel { get; set; } = null!;
        public SHGViewModel SHGModel { get; set; } = null!;
        public EDUViewModel EDUModel { get; set; } = null!;
        public List<SchemeUtilisationCertificateModel>? UtilisationCertificate { get; set; }
        public List<SchemeForm3Model>? Form3 { get; set; }
        public List<GeneralConfigurationModel>? generalConfigurations { get; set; }

    }
    public class Scheme_DetailsViewModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; } = string.Empty;

        [DisplayName("Last Name")]
        public string LastName { get; set; } = string.Empty;

        [DisplayName("Father/Husband/Guardian Name")]
        public string FathersName { get; set; } = string.Empty;

        [DisplayName("Community")]
        public string Caste { get; set; } = string.Empty;

        [DisplayName("Caste")]
        public string SubCaste { get; set; } = string.Empty;

        [DisplayName("Mobile Number")]
        public string Mobile { get; set; } = string.Empty;

        [DisplayName("Alternate Mobile Number")]
        [MaxLength(10)]
        public string? AlternateMobile { get; set; } = string.Empty;

        [DisplayName("Email Address")]
        public string? EmalId { get; set; }

        [DisplayName("Educational Qualification")]
        public string EducationalQualification { get; set; } = string.Empty;

        [DisplayName("Educational Courses")]
        public string Educations { get; set; } = string.Empty;

        [DisplayName("Department Name")]
        public string? DepartmentName { get; set; } = string.Empty;

        [DisplayName("Differently Abled")]
        public string DifferentialAbilities { get; set; } = string.Empty;

        [DisplayName("Are you a member in SHG")]
        public string IsMemberInSGH { get; set; } = "NO";

        [DisplayName("If you applied for Makkaludan Muthalvar, enter your acknowledgment number")]
        public string? MakkaludanMudhalvar { get; set; } = string.Empty;

        [DisplayName("If you applied for TNCWWB, enter your acknowledgment number")]
        public string? Tncwwb { get; set; } = string.Empty;





        [DisplayName("District")]
        public string District { get; set; } = string.Empty;
        [DisplayName("Taluk")]
        public string Taluk { get; set; } = string.Empty;
        [DisplayName("Village or City")]
        public string Village { get; set; } = string.Empty;
        [DisplayName("Door No")]
        public string Street1 { get; set; } = string.Empty;
        [DisplayName("Street Name")]
        public string Street2 { get; set; } = string.Empty;
        [DisplayName("Pincode")]
        public string Pincode { get; set; } = string.Empty;


        public bool SameAsPermenentAddress { get; set; }



        [DisplayName("District")]
        public string Present_District { get; set; } = string.Empty;
        [DisplayName("Taluk")]
        public string Present_Taluk { get; set; } = string.Empty;
        [DisplayName("Village or City")]
        public string Present_Village { get; set; } = string.Empty;
        [DisplayName("Door No")]
        public string Present_Street1 { get; set; } = string.Empty;
        [DisplayName("Street Name")]
        public string Present_Street2 { get; set; } = string.Empty;
        [DisplayName("Pincode")]
        public string Present_Pincode { get; set; } = string.Empty;





        [DisplayName("Local body")]
        public string LocalBody { get; set; } = string.Empty;

        [DisplayName("Name of the Local body")]
        public string Location { get; set; } = string.Empty;

        [DisplayName("Block ")]
        public string Block { get; set; } = string.Empty;

        [DisplayName("Village Panchayat ")]
        public string VillagePanchayat { get; set; } = string.Empty;

        [DisplayName("Corporation")]
        public string Corporation { get; set; } = string.Empty;

        [DisplayName("Municipality ")]
        public string Municipality { get; set; } = string.Empty;

        [DisplayName("Town Panchayat ")]
        public string TownPanchayat { get; set; } = string.Empty;

        [DisplayName("Ward ")]
        public string? Ward { get; set; }

        [DisplayName("Assembly Constituency")]
        public string AssemblyConstitution { get; set; } = string.Empty;

        [DisplayName("Parliamentary Constituency ")]
        public string ParliamentaryConstitution { get; set; } = string.Empty;

        [DisplayName("Aadhar Number ")]
        public string AadharNumber { get; set; } = string.Empty;

        [DisplayName("Family Card Number ")]
        public string FamilyCardNumber { get; set; } = string.Empty;

        [DisplayName("Voter ID Number ")]
        public string? VoterId { get; set; }

        [DisplayName("Electricity Board Number ")]
        public string? EBNo { get; set; }

        [DisplayName("PAN Number ")]
        public string? PANNumber { get; set; } = string.Empty;

        [DisplayName("Occupation ")]
        public string Occupation { get; set; } = string.Empty;

        [DisplayName("Family Annual Income ")]
        public decimal AnnualIncome { get; set; }

        public string Gender { get; set; } = string.Empty;
        public string Religion { get; set; } = string.Empty;
        public bool IsSanitaryworker { get; set; }
        public bool IsAvailedAnyAssistance { get; set; }
        public string RefNo { get; set; } = string.Empty;

        [DisplayName("Age")]
        public int Age { get; set; }
        [DisplayName("Date of Birth ")]
        public DateTime DateofBirth { get; set; }
        public int NoOfMembersinSHG { get; set; }
    }
    public class Scheme_DocumentViewDetails
    {
        public int Id { get; set; }
        public int Index { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Document Category ")]
        public string DocumentCategory { get; set; } = string.Empty;
        [DisplayName("Document ")]
        public string? DocumentId { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        [DisplayName("Document Type")]
        public string DocumentType { get; set; } = string.Empty;
        [DisplayName("Doc Or Cert Number ")]
        public string DocOrCertNumber { get; set; } = string.Empty;
        [DisplayName("Issue Authority ")]
        public string IssueAuthority { get; set; } = string.Empty;
        [DisplayName("Issue Date ")]
        public string IssueDate { get; set; } = string.Empty;
        [DisplayName("Upload ")]
        public IFormFile? File { get; set; } = null!;
        [DisplayName("Document")]
        public string OriginalFileName { get; set; } = string.Empty;
        public string SavedFileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string DocumentCategoryName { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
        public string DocumentNameFileType_EncString { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public List<Scheme_DocumentViewDetails> Scheme_DocumentDetailsList { get; set; } = null!;
        public List<DocumentMapping> DocumentMapping { get; set; } = null!;

    }
    public class Scheme_TradeViewDetails
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public string Trade { get; set; } = string.Empty;

        [DisplayName("Domain")]
        public string Domain { get; set; } = string.Empty;

        [DisplayName("Sub Domain")]
        public string SubDomain { get; set; }

        [DisplayName("Sub Domain Others")]
        public string? SubDomainOthers { get; set; } = string.Empty;

        [DisplayName("Activity")]
        public string Activity { get; set; } = string.Empty;

        [DisplayName("Activity Others ")]
        public string? ActivityOthers { get; set; } = string.Empty;
        [DisplayName("Project Cost")]
        public decimal ProjectCost { get; set; }

        [DisplayName("Cost of Fixed Assets")]
        public decimal CostofFixedAssets { get; set; }

        [DisplayName("Cost of Raw materials")]
        public decimal CostOfLandBuildingRawMaterial { get; set; }

        [DisplayName("Cost of Machinery/Equipments")]
        public decimal CostOfMachinery { get; set; }

        [DisplayName("Miscellaneous Cost")]
        public decimal MiscellaneousCost { get; set; }
        [DisplayName("Working Capital")]
        public decimal WorkingCapital { get; set; }
        [DisplayName("Total Project Cost")]
        public decimal Total { get; set; }
        [DisplayName("District ")]
        public string TradeLocation_District { get; set; } = string.Empty;
        [DisplayName("Taluk ")]
        public string TradeLocation_Taluk { get; set; } = string.Empty;
        [DisplayName("Village or City ")]
        public string TradeLocation_Village { get; set; } = string.Empty;
        [DisplayName("Door Number ")]
        public string TradeLocation_Street1 { get; set; } = string.Empty;
        [DisplayName("Street Name ")]
        public string TradeLocation_Street2 { get; set; } = string.Empty;
        [DisplayName("Pincode ")]
        public string TradeLocation_Pincode { get; set; } = string.Empty;
        [DisplayName("Is training required ")]
        public string SkillRequirement { get; set; } = string.Empty;
        [DisplayName("Trained under NSKFDC Scheme ")]
        public string IsTrainedUnderNSKFDC { get; set; } = string.Empty;
        [DisplayName("Beneficiary Category ")]
        public string BeneficiaryCategory { get; set; } = string.Empty;
        [DisplayName("MS ID Number ")]
        public string? MSIdNo { get; set; }
        [DisplayName("Relation with National Safai Karamcharis/Manual Scavenger/National Safai Karamcharis/Manual Scavenger ")]
        public string RelationWithSafaiKaramachari { get; set; } = string.Empty;
        [DisplayName("Previous NSKFDC Loan details ")]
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
    }
    public class LPViewModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Details Of Land Owner")]
        public string DetailsOfLandOwner { get; set; } = string.Empty;
        [DisplayName("Classification of the Land")]
        public string ClassificationOfLand { get; set; } = string.Empty;

        [DisplayName("District")]
        public string District { get; set; } = string.Empty;

        [DisplayName("Taluk")]
        public string Taluk { get; set; } = string.Empty;
        [DisplayName("Village or City")]
        public string Village { get; set; } = string.Empty;
        [DisplayName("Survey Number")]
        public string SurveyNumber { get; set; } = string.Empty;
        [DisplayName("Area in Cents")]
        public string Extend { get; set; } = string.Empty;
        [DisplayName("Details Of Development Activities")]
        public string DetailsOfDevelopmentActivities { get; set; } = string.Empty;
        [DisplayName("Seller Name")]
        public string OwnerName { get; set; } = string.Empty;
        [DisplayName("Street1")]
        public string Street1 { get; set; } = string.Empty;
        [DisplayName("Street2")]
        public string Street2 { get; set; } = string.Empty;
        [DisplayName("Village or City")]
        public string VillageOrCity { get; set; } = string.Empty;
        [DisplayName("Village or City")]
        public string OwnerVillage { get; set; } = string.Empty;
        [DisplayName("Survey Number")]
        public string OwnerSurveyNumber { get; set; } = string.Empty;
        [DisplayName("District")]
        public string OwnerDistrict { get; set; } = string.Empty;
        [DisplayName("Taluk")]
        public string OwnerTaluk { get; set; } = string.Empty;
        [DisplayName("Pincode")]
        public string Pincode { get; set; } = string.Empty;
        [DisplayName("Project Cost (Rs)")]
        public decimal ProjectCost { get; set; }
        [DisplayName("Guidelines Value Per Acre (Rs)")]
        public decimal? GuidelineValue { get; set; }

        [DisplayName("Market Value (Rs)")]
        public decimal? MarketValue { get; set; }

        [DisplayName("Fair Value (Rs)")]
        public decimal? FairValue { get; set; }

        [DisplayName("Forced Value (Rs)")]
        public decimal? ForcedValue { get; set; }
    }
    public class Scheme_EDP_CostViewDetails
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Beneficiary Contribution")]
        public decimal Finance_PromotorsCost { get; set; }
        [DisplayName("Loan Amount")]
        public decimal Finance_Loan { get; set; }

        [DisplayName("Subsidy Amount")]
        public decimal SubsidyCost { get; set; }

        [DisplayName("Total Project Cost")]
        public decimal Finance_Total { get; set; }
        [DisplayName("Account Number")]
        public string? AccountNumber { get; set; } = string.Empty;
        [DisplayName("Bank")]
        public string Bank { get; set; } = string.Empty;
        [DisplayName("Branch")]
        public string Branch { get; set; } = string.Empty;
        [DisplayName("IFSC")]
        public string IFSC { get; set; } = string.Empty;
        [DisplayName("Branch Address")]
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
        public decimal NSDFC { get; set; }
        [DisplayName("NSTFDC ")]
        public decimal NSTFDC { get; set; }
        [DisplayName("NSKFDC ")]
        public decimal NSKFDC { get; set; }
        [DisplayName("GST Number ")]
        public string? TINNo { get; set; } = string.Empty;
        [DisplayName("Sales Revenue ")]
        public decimal SalesRevenue { get; set; }
        public decimal ExpenditureForNormalYearOfOpre { get; set; }
        [DisplayName("Skill Requirement ")]
        public string SkillRequirement { get; set; } = string.Empty;
        [DisplayName("Raw Material Requirement ")]
        public string RawMaterialRequirment { get; set; } = string.Empty;
        [DisplayName("Power requirement manufacturing process ")]
        public string PowerRequirment { get; set; } = string.Empty;
        public string QuotationFile_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Quotation")]
        public string? QuotationFile_Original_FileName { get; set; } = string.Empty;
        public string QuotationFile_FileExtention { get; set; } = string.Empty;

    }
    public class FTPSViewModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Survey Number")]
        public string SurveyNumber { get; set; } = string.Empty;
        [DisplayName("Land Patta No")]
        public string LandPattaNo { get; set; } = string.Empty;
        [DisplayName("Well Or BoreWell")]
        public string WellOrBoreWell { get; set; } = string.Empty;
        [DisplayName("EB Registration Number")]
        public string EBRegistrationNumber { get; set; } = string.Empty;
        [DisplayName("Area EB Office Applicant Registered")]
        public string AreaEBOfficeApplicantRegistered { get; set; } = string.Empty;
        [DisplayName("Waiting List Number")]
        public string WaitingListNumber { get; set; } = string.Empty;
        [DisplayName("Concerned EB Office")]
        public string ConcernEBOffice { get; set; } = string.Empty;
        [DisplayName("EB Load Applied (HP)")]
        public string EBLoadApplied { get; set; } = string.Empty;
        [DisplayName("Name of the Village EB Connection")]
        public string NameOfTheVillageEBConnection { get; set; } = string.Empty;
    }
    public class EDUViewModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }

        [DisplayName("Study")]
        public string Study { get; set; } = string.Empty;

        [DisplayName("Whether Under")]
        public string WhetherUnder { get; set; } = string.Empty;

        [DisplayName("Name of the full time Professional / Technical Course for which loan is required")]
        public string Course { get; set; }

        [DisplayName("Course Category")]
        public string CourseCategory { get; set; }

        [DisplayName("Course Duration (Year)")]
        public string CourseDuration { get; set; } = string.Empty;

        [DisplayName("Admission Confirmation (Year)")]
        public string AdmissionOfConfirmationYear { get; set; } = string.Empty;

        [DisplayName("Date of Commencement")]
        public DateTime DateOfCommencementOfCourse { get; set; }

        [DisplayName("Date of Completion")]
        public DateTime DateOfCompletionOfCourse { get; set; }

        [DisplayName("Name of the College / Institute/ University(Affiliation / Recognition)")]
        public string NameOfTheCollege { get; set; } = string.Empty;

        [DisplayName("Approved by")]
        public string ApprovedBy { get; set; } = string.Empty;

        [DisplayName("Address of the institution")]
        public string AddressOfTheInstitution { get; set; } = string.Empty;



        [DisplayName("Aadhar Number")]
        public string ApplicantAadharNumber { get; set; } = string.Empty;
        public string ApplicantAadhar_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Aadhar")]
        public string ApplicantAadhar_Original_FileName { get; set; } = string.Empty;
        public string ApplicantAadhar_FileExtention { get; set; } = string.Empty;



        [DisplayName("Family Card Number")]
        public string ApplicantFamilyCardNumber { get; set; } = string.Empty;
        public string ApplicantFamilyCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Family Card")]
        public string ApplicantFamilyCard_Original_FileName { get; set; } = string.Empty;
        public string ApplicantFamilyCard_FileExtention { get; set; } = string.Empty;



        [DisplayName("Voter Id Number")]
        public string ApplicantVoterIdNumber { get; set; } = string.Empty;
        public string ApplicantVoterId_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Voter Id")]
        public string ApplicantVoterId_Original_FileName { get; set; } = string.Empty;
        public string ApplicantVoterId_FileExtention { get; set; } = string.Empty;



        [DisplayName("PAN Card Number")]
        public string ApplicantPANCardNumber { get; set; } = string.Empty;
        public string ApplicantPANCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload PAN Card")]
        public string ApplicantPANCard_Original_FileName { get; set; } = string.Empty;
        public string ApplicantPANCard_FileExtention { get; set; } = string.Empty;




        [DisplayName("State in brief how the completion of the course is going to help for improving your prospects of earning livelihood.")]
        public string? SOBHTCCOCGHOIYPOE { get; set; } = string.Empty;

        [DisplayName("Expected Income Per Month (Rs)")]
        public string ExpectedIncomePerMonth { get; set; } = string.Empty;

        [DisplayName("Anticipated  expenses: Per Month (Rs)")]
        public string AnticipatedExpensesPerMonth { get; set; } = string.Empty;

        [DisplayName("Amount available for repayment of loan Per Month (Rs)")]
        public string AmountAvailableForRepaymentOfLoanPerMonth { get; set; } = string.Empty;



        [DisplayName("Relationhip to Applicant")]
        public string RelationhipToApplicant { get; set; } = string.Empty;

        [DisplayName("First Name")]
        public string CoBorrowerssFirstName { get; set; } = string.Empty;

        [DisplayName("Last Name")]
        public string CoBorrowerssLastName { get; set; } = string.Empty;

        [DisplayName("Father Name")]
        public string FatherName { get; set; } = string.Empty;

        [DisplayName("Community")]
        public string CoBorrowerssCommunity { get; set; }

        [DisplayName("Sub Caste")]
        public string CoBorrowerssCast { get; set; }

        [DisplayName("Mobile")]
        public string CoBorrowerssMobile { get; set; } = string.Empty;

        [DisplayName("Email id")]
        public string CoBorrowerssEmailId { get; set; } = string.Empty;

        [DisplayName("Date of Birth")]
        public string CoBorrowerssDOB { get; set; } = string.Empty;

        [DisplayName("Age")]
        public string CoBorrowerssAge { get; set; } = string.Empty;

        [DisplayName("Gender")]
        public string CoBorrowerssGender { get; set; } = string.Empty;



        [DisplayName("Street1")]
        public string CoBorrowerssStreet1 { get; set; } = string.Empty;

        [DisplayName("Street2")]
        public string CoBorrowerssStreet2 { get; set; } = string.Empty;

        [DisplayName("Village or City")]
        public string CoBorrowerssVillageOrCity { get; set; } = string.Empty;

        [DisplayName("District")]
        public string CoBorrowerssDistrict { get; set; }

        [DisplayName("Taluk")]
        public string CoBorrowerssTaluk { get; set; }

        [DisplayName("Pincode")]
        public string CoBorrowerssPincode { get; set; } = string.Empty;


        [DisplayName("Aadhar Number")]
        public string CoApplicantAadharNumber { get; set; } = string.Empty;
        public string CoApplicantAadhar_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Aadhar")]
        public string CoApplicantAadhar_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantAadhar_FileExtention { get; set; } = string.Empty;

        [DisplayName("Family Card Number")]
        public string CoApplicantFamilyCardNumber { get; set; } = string.Empty;
        public string CoApplicantFamilyCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Family Card")]
        public string CoApplicantFamilyCard_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantFamilyCard_FileExtention { get; set; } = string.Empty;

        [DisplayName("Voter Id Number")]
        public string? CoApplicantVoterIdNumber { get; set; } = string.Empty;
        public string CoApplicantVoterId_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Voter Id")]
        public string? CoApplicantVoterId_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantVoterId_FileExtention { get; set; } = string.Empty;

        [DisplayName("PAN Card Number")]
        public string CoApplicantPANCardNumber { get; set; } = string.Empty;
        public string CoApplicantPANCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload PAN Card")]
        public string CoApplicantPANCard_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantPANCard_FileExtention { get; set; } = string.Empty;

        [DisplayName("Applicant Occupation")]
        public string ApplicantOccupation { get; set; } = string.Empty;

        [DisplayName("Applicant Occupation Other")]
        public string ApplicantOccupationOthers { get; set; } = string.Empty;

        [DisplayName("Self Employed / Profession")]
        public string SelfEmployedOrProfession { get; set; } = string.Empty;

        [DisplayName("Self Employed / Profession Other")]
        public string SelfEmployedOrProfessionOthers { get; set; } = string.Empty;

        [DisplayName("Salaried")]
        public string Salaried { get; set; } = string.Empty;

        [DisplayName("Salaried Other")]
        public string SalariedOthers { get; set; } = string.Empty;

        [DisplayName("Annual income from All sources (Rs)")]
        public string AnnualIncomeFromAllSources { get; set; } = string.Empty;

        [DisplayName("Details of Income of any other member of the family , if earning")]
        public string? FamilyMembersIncomeOrEarnings { get; set; } = string.Empty;

        [DisplayName("No of Dependent")]
        public int NoOfDepends { get; set; }

        [DisplayName("Status of current residence")]
        public string StatusOfCurrentResidence { get; set; } = string.Empty;

        [DisplayName("Present Bank")]
        public string PresentBank { get; set; } = string.Empty;

        [DisplayName("Present Bank Branch")]
        public string PresentBankBranch { get; set; } = string.Empty;

        [DisplayName("Present Bank Ac No")]
        public string PresentBankAccountNo { get; set; } = string.Empty;

        [Display(Name = nameof(BrandLabels.EducationLoanAvailedDetails), ResourceType = typeof(BrandLabels))]
        public string DetailOdEduLoneIfAnyAvailedAlready { get; set; } = string.Empty;

        [DisplayName("Name of Surety")]
        public string Surety_Name { get; set; } = string.Empty;

        [DisplayName("Age")]
        public int Surety_Age { get; set; }

        [DisplayName("Date of Birth")]
        public string Surety_DoB { get; set; } = string.Empty;

        [DisplayName("Address")]
        public string Surety_Address { get; set; } = string.Empty;

        [DisplayName("Mobile")]
        public string Surety_Mobile { get; set; } = string.Empty;

        [DisplayName("Email")]
        public string Surety_Email { get; set; } = string.Empty;

        [DisplayName("Employed")]
        public string Surety_Employed { get; set; } = string.Empty;

        [DisplayName("Designation")]
        public string Surety_Designation { get; set; } = string.Empty;

        [DisplayName("Working As")]
        public string Surety_WorkingAs { get; set; } = string.Empty;

        [DisplayName("Work Place Address")]
        public string Surety_WorkPlaceAddress { get; set; } = string.Empty;


        [DisplayName("Aadhar Number")]
        public string SuretyAadharNumber { get; set; } = string.Empty;
        public string SuretyAadhar_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Aadhar")]
        public string SuretyAadhar_Original_FileName { get; set; } = string.Empty;
        public string SuretyAadhar_FileExtention { get; set; } = string.Empty;

        [DisplayName("PAN Card Number")]
        public string SuretyPANCardNumber { get; set; } = string.Empty;
        public string SuretyPANCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload PAN Card")]
        public string SuretyPANCard_Original_FileName { get; set; } = string.Empty;
        public string SuretyPANCard_FileExtention { get; set; } = string.Empty;

        public string SuretyPaySlip_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Salary Slip")]
        public string SuretyPaySlip_Original_FileName { get; set; } = string.Empty;
        public string SuretyPaySlip_FileExtention { get; set; } = string.Empty;


        [DisplayName("Fixed Deposit / Collateral Security")]
        public string FixedDepositOrCollateralSecurity { get; set; } = string.Empty;

        public string FixedDepositDocument_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Fixed Deposit Document")]
        public string FixedDepositDocument_Original_FileName { get; set; } = string.Empty;
        public string FixedDepositDocument_FileExtention { get; set; } = string.Empty;

        [DisplayName("Installment")]
        public string Installment { get; set; } = string.Empty;
        [DisplayName("FDR No")]
        public string FDRNo { get; set; } = string.Empty;
        [DisplayName("Name Of Bank")]
        public string NameOfBank { get; set; } = string.Empty;

        public string CollateralSecurityDocument_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Collateral Security Document")]
        public string CollateralSecurityDocument_Original_FileName { get; set; } = string.Empty;
        public string CollateralSecurityDocument_FileExtention { get; set; } = string.Empty;


        [DisplayName("Value Of Land")]
        public string ValueOfLand { get; set; } = string.Empty;
        [Display(Name = nameof(BrandLabels.PropertyTitleRegNo), ResourceType = typeof(BrandLabels))]
        public string PropertyTitleToTAHDCORegNo { get; set; } = string.Empty;



        public string InsuranceWithStudent_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Insurance With Student")]
        public string InsuranceWithStudent_Original_FileName { get; set; } = string.Empty;
        public string InsuranceWithStudent_FileExtention { get; set; } = string.Empty;

        public string ParentAggrementExecuted_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Parent Aggrement Executed")]
        public string ParentAggrementExecuted_Original_FileName { get; set; } = string.Empty;
        public string ParentAggrementExecuted_FileExtention { get; set; } = string.Empty;


        public string AccreditationStatusOfUniversity_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("The accreditation status of University")]
        public string AccreditationStatusOfUniversity_Original_FileName { get; set; } = string.Empty;
        public string AccreditationStatusOfUniversity_FileExtention { get; set; } = string.Empty;

        public string ConfirmationAdmission_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Confirmation admissionof student  for Coursd  in University")]
        public string ConfirmationAdmission_Original_FileName { get; set; } = string.Empty;
        public string ConfirmationAdmission_FileExtention { get; set; } = string.Empty;

        public string AccreditationStatusOfTheCourse_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Accreditation Status of the Course for which loan is to be availed")]
        public string AccreditationStatusOfTheCourse_Original_FileName { get; set; } = string.Empty;
        public string AccreditationStatusOfTheCourse_FileExtention { get; set; } = string.Empty;

        public string BonafideCertificate_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Scanned- Bonafide Certificate")]
        public string BonafideCertificate_Original_FileName { get; set; } = string.Empty;
        public string BonafideCertificate_FileExtention { get; set; } = string.Empty;


        public string FeesStructure_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Fees Structure Document")]
        public string FeesStructure_Original_FileName { get; set; } = string.Empty;
        public string FeesStructure_FileExtention { get; set; } = string.Empty;

        public string LoanRequired_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Loan Required Document")]
        public string LoanRequired_Original_FileName { get; set; } = string.Empty;
        public string LoanRequired_FileExtention { get; set; } = string.Empty;

        public List<SchemeEDUEducationDocumentModel>? EducationDocumentList { get; set; }
        public List<EDULoanAmountDetailModel>? LoanAmountDetail { get; set; }
    }
    public class SHGViewModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Name of the SHG")]
        public string NameOftheSGH { get; set; } = string.Empty;
        [DisplayName("No of Members")]
        public int NoOfMembers { get; set; }
        [DisplayName("Grade Certificate")]
        public string CertificationGrade { get; set; } = string.Empty;
        [DisplayName("Date of Issue")]
        public string DatetofIssue { get; set; } = string.Empty;
        [DisplayName("Bank Account Number")]
        public string BankAccountNumber { get; set; } = string.Empty;
        [DisplayName("Date of Opening of Bank Account")]
        public string DateOFOpeningOfBankAccount { get; set; } = string.Empty;
        [DisplayName("Is Group Recommended?")]
        public string IsGroupReccomended { get; set; } = string.Empty;
        [DisplayName("Activity  for Which Financial")]
        public string AcitivityforWhichFinancial { get; set; } = string.Empty;


        [DisplayName("Skills Required to perform this Activity")]
        public string SkillRequirement { get; set; } = string.Empty;

        [DisplayName("1st Year")]
        public decimal Year1 { get; set; }

        [DisplayName("1st Year Net Profit")]
        public decimal Year1NetProfit { get; set; }

        [DisplayName("2nd Year")]
        public decimal Year2 { get; set; }

        [DisplayName("2nd Year Net Profit")]
        public decimal Year2NetProfit { get; set; }

        [DisplayName("3rd Year")]
        public decimal Year3 { get; set; }

        [DisplayName("13rd Year Net Profit")]
        public decimal Year3NetProfit { get; set; }

        [DisplayName("Project Cost")]
        public decimal ProjectCost { get; set; }
        public List<SGHMemberDetailsViewModel> SGHMemberDetailsList { get; set; } = null!;
    }
    public class SGHMemberDetailsViewModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public int SGHId { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; } = string.Empty;
        [DisplayName("Last Name")]
        public string LastName { get; set; } = string.Empty;
        [DisplayName("Father Name")]
        public string FathersName { get; set; } = string.Empty;
        [DisplayName("Date of Birth")]
        public string DOB { get; set; } = string.Empty;
        public List<Scheme_DocumentViewDetails> SGHDetailsList { get; set; } = null!;
    }
}
