using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class EDUModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }

        [DisplayName("Study")]
        [Required(ErrorMessage = "Please select")]
        public string Study { get; set; } = string.Empty;

        [DisplayName("Whether Under")]
        [Required(ErrorMessage = "Please select")]
        public string WhetherUnder { get; set; } = string.Empty;

        [DisplayName("Name of the full time Professional / Technical Course for which loan is required")]
        [Required(ErrorMessage = "Please select")]
        public int Course { get; set; }

        [DisplayName("Course Category")]
        [Required(ErrorMessage = "Please select")]
        public int CourseCategory { get; set; }

        [DisplayName("Course Duration (Year)")]
        [Required(ErrorMessage = "Please enter")]
        public string CourseDuration { get; set; } = string.Empty;

        [DisplayName("Admission Confirmation (Year)")]
        [Required(ErrorMessage = "Please select")]
        public string AdmissionOfConfirmationYear { get; set; } = string.Empty;

        [DisplayName("Date of Commencement")]
        [Required(ErrorMessage = "Please select")]
        public DateTime DateOfCommencementOfCourse { get; set; }

        [DisplayName("Date of Completion")]
        [Required(ErrorMessage = "Please select")]
        public DateTime DateOfCompletionOfCourse { get; set; }

        [DisplayName("Name of the College / Institute/ University(Affiliation / Recognition)")]
        [Required(ErrorMessage = "Please select")]
        public string NameOfTheCollege { get; set; } = string.Empty;

        [DisplayName("Approved by")]
        [Required(ErrorMessage = "Please select")]
        public string ApprovedBy { get; set; } = string.Empty;

        [DisplayName("Address of the institution")]
        [Required(ErrorMessage = "Please select")]
        public string AddressOfTheInstitution { get; set; } = string.Empty;



        [DisplayName("Aadhar Number")]
        [Required(ErrorMessage = "Please enter")]
        public string ApplicantAadharNumber { get; set; } = string.Empty;
        public string ApplicantAadhar_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Aadhar")]
        [Required(ErrorMessage = "Please Upload File")]
        public string ApplicantAadhar_Original_FileName { get; set; } = string.Empty;
        public string ApplicantAadhar_FileExtention { get; set; } = string.Empty;



        [DisplayName("Family Card Number")]
        [Required(ErrorMessage = "Please enter")]
        public string ApplicantFamilyCardNumber { get; set; } = string.Empty;
        public string ApplicantFamilyCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Family Card")]
        [Required(ErrorMessage = "Please Upload File")]
        public string ApplicantFamilyCard_Original_FileName { get; set; } = string.Empty;
        public string ApplicantFamilyCard_FileExtention { get; set; } = string.Empty;



        [DisplayName("Voter Id Number")]
        [Required(ErrorMessage = "Please enter")]
        public string ApplicantVoterIdNumber { get; set; } = string.Empty;
        public string ApplicantVoterId_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Voter Id")]
        [Required(ErrorMessage = "Please Upload File")]
        public string ApplicantVoterId_Original_FileName { get; set; } = string.Empty;
        public string ApplicantVoterId_FileExtention { get; set; } = string.Empty;



        [DisplayName("PAN Card Number")]
        [Required(ErrorMessage = "Please enter")]
        public string ApplicantPANCardNumber { get; set; } = string.Empty;
        public string ApplicantPANCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload PAN Card")]
        [Required(ErrorMessage = "Please Upload File")]
        public string ApplicantPANCard_Original_FileName { get; set; } = string.Empty;
        public string ApplicantPANCard_FileExtention { get; set; } = string.Empty;




        [DisplayName("State in brief how the completion of the course is going to help for improving your prospects of earning livelihood.")]
        //[Required(ErrorMessage = "Please select")]
        public string? SOBHTCCOCGHOIYPOE { get; set; } = string.Empty;

        [DisplayName("Expected Income Per Month (Rs)")]
        [Required(ErrorMessage = "Please select")]
        public string ExpectedIncomePerMonth { get; set; } = string.Empty;

        [DisplayName("Anticipated  expenses: Per Month (Rs)")]
        [Required(ErrorMessage = "Please select")]
        public string AnticipatedExpensesPerMonth { get; set; } = string.Empty;

        [DisplayName("Amount available for repayment of loan Per Month (Rs)")]
        [Required(ErrorMessage = "Please select")]
        public string AmountAvailableForRepaymentOfLoanPerMonth { get; set; } = string.Empty;



        [DisplayName("Relationhip to Applicant")]
        [Required(ErrorMessage = "Please select")]
        public string RelationhipToApplicant { get; set; } = string.Empty;

        [DisplayName("First Name")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssFirstName { get; set; } = string.Empty;

        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssLastName { get; set; } = string.Empty;

        [DisplayName("Father Name")]
        [Required(ErrorMessage = "Please select")]
        public string FatherName { get; set; } = string.Empty;

        [DisplayName("Community")]
        [Required(ErrorMessage = "Please select")]
        public int CoBorrowerssCommunity { get; set; }

        [DisplayName("Sub Caste")]
        [Required(ErrorMessage = "Please select")]
        public int CoBorrowerssCast { get; set; }

        [DisplayName("Mobile")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssMobile { get; set; } = string.Empty;

        [DisplayName("Email id")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssEmailId { get; set; } = string.Empty;

        [DisplayName("Date of Birth")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssDOB { get; set; } = string.Empty;

        [DisplayName("Age")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssAge { get; set; } = string.Empty;

        [DisplayName("Gender")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssGender { get; set; } = string.Empty;



        [DisplayName("Street1")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssStreet1 { get; set; } = string.Empty;

        [DisplayName("Street2")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssStreet2 { get; set; } = string.Empty;

        [DisplayName("Village or City")]
        [Required(ErrorMessage = "Please select Village or City")]
        public string CoBorrowerssVillageOrCity { get; set; } = string.Empty;

        [DisplayName("District")]
        [Required(ErrorMessage = "Please select")]
        public int CoBorrowerssDistrict { get; set; }

        [DisplayName("Taluk")]
        [Required(ErrorMessage = "Please select")]
        public int CoBorrowerssTaluk { get; set; }

        [DisplayName("Pincode")]
        [Required(ErrorMessage = "Please select")]
        public string CoBorrowerssPincode { get; set; } = string.Empty;


        [DisplayName("Aadhar Number")]
        [Required(ErrorMessage = "Please enter")]
        public string CoApplicantAadharNumber { get; set; } = string.Empty;
        public string CoApplicantAadhar_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Aadhar")]
        [Required(ErrorMessage = "Please Upload File")]
        public string CoApplicantAadhar_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantAadhar_FileExtention { get; set; } = string.Empty;

        [DisplayName("Family Card Number")]
        [Required(ErrorMessage = "Please enter")]
        public string CoApplicantFamilyCardNumber { get; set; } = string.Empty;
        public string CoApplicantFamilyCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Family Card")]
        [Required(ErrorMessage = "Please Upload File")]
        public string CoApplicantFamilyCard_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantFamilyCard_FileExtention { get; set; } = string.Empty;

        [DisplayName("Voter Id Number")]
        //[Required(ErrorMessage = "Please enter")]
        public string? CoApplicantVoterIdNumber { get; set; } = string.Empty;
        public string CoApplicantVoterId_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Voter Id")]
        //[Required(ErrorMessage = "Please enter")]
        public string? CoApplicantVoterId_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantVoterId_FileExtention { get; set; } = string.Empty;

        [DisplayName("PAN Card Number")]
        [Required(ErrorMessage = "Please enter")]
        public string CoApplicantPANCardNumber { get; set; } = string.Empty;
        public string CoApplicantPANCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload PAN Card")]
        [Required(ErrorMessage = "Please Upload File")]
        public string CoApplicantPANCard_Original_FileName { get; set; } = string.Empty;
        public string CoApplicantPANCard_FileExtention { get; set; } = string.Empty;




        [DisplayName("Applicant Occupation")]
        [Required(ErrorMessage = "Please select")]
        public string ApplicantOccupation { get; set; } = string.Empty;

        [DisplayName("Applicant Occupation Other")]
        [Required(ErrorMessage = "Please select")]
        public string ApplicantOccupationOthers { get; set; } = string.Empty;

        [DisplayName("Self Employed / Profession")]
        [Required(ErrorMessage = "Please select")]
        public string SelfEmployedOrProfession { get; set; } = string.Empty;

        [DisplayName("Self Employed / Profession Other")]
        [Required(ErrorMessage = "Please select")]
        public string SelfEmployedOrProfessionOthers { get; set; } = string.Empty;

        [DisplayName("Salaried")]
        [Required(ErrorMessage = "Please select")]
        public string Salaried { get; set; } = string.Empty;

        [DisplayName("Salaried Other")]
        [Required(ErrorMessage = "Please select")]
        public string SalariedOthers { get; set; } = string.Empty;

        [DisplayName("Annual income from All sources (Rs)")]
        [Required(ErrorMessage = "Please select")]
        public string AnnualIncomeFromAllSources { get; set; } = string.Empty;

        [DisplayName("Details of Income of any other member of the family , if earning")]
        //[Required(ErrorMessage = "Please select")]
        public string? FamilyMembersIncomeOrEarnings { get; set; } = string.Empty;

        [DisplayName("No of Dependent")]
        [Required(ErrorMessage = "Please select")]
        public int NoOfDepends { get; set; }

        [DisplayName("Status of current residence")]
        [Required(ErrorMessage = "Please select")]
        public string StatusOfCurrentResidence { get; set; } = string.Empty;

        [DisplayName("Present Bank")]
        [Required(ErrorMessage = "Please select")]
        public string PresentBank { get; set; } = string.Empty;

        [DisplayName("Present Bank Branch")]
        [Required(ErrorMessage = "Please select")]
        public string PresentBankBranch { get; set; } = string.Empty;

        [DisplayName("Present Bank Ac No")]
        [Required(ErrorMessage = "Please select")]
        public string PresentBankAccountNo { get; set; } = string.Empty;

        [Display(Name = nameof(BrandLabels.EducationLoanAvailedDetails), ResourceType = typeof(BrandLabels))]
        [Required(ErrorMessage = "Please select")]
        public string DetailOdEduLoneIfAnyAvailedAlready { get; set; } = string.Empty;




        [DisplayName("Name of Surety")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_Name { get; set; } = string.Empty;

        [DisplayName("Age")]
        [Required(ErrorMessage = "Please select")]
        public int Surety_Age { get; set; }

        [DisplayName("Date of Birth")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_DoB { get; set; } = string.Empty;

        [DisplayName("Address")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_Address { get; set; } = string.Empty;

        [DisplayName("Mobile")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_Mobile { get; set; } = string.Empty;

        [DisplayName("Email")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_Email { get; set; } = string.Empty;

        [DisplayName("Employed")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_Employed { get; set; } = string.Empty;

        [DisplayName("Designation")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_Designation { get; set; } = string.Empty;

        [DisplayName("Working As")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_WorkingAs { get; set; } = string.Empty;

        [DisplayName("Work Place Address")]
        [Required(ErrorMessage = "Please select")]
        public string Surety_WorkPlaceAddress { get; set; } = string.Empty;


        [DisplayName("Aadhar Number")]
        [Required(ErrorMessage = "Please enter")]
        public string SuretyAadharNumber { get; set; } = string.Empty;
        public string SuretyAadhar_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload Aadhar")]
        [Required(ErrorMessage = "Please Upload File")]
        public string SuretyAadhar_Original_FileName { get; set; } = string.Empty;
        public string SuretyAadhar_FileExtention { get; set; } = string.Empty;

        [DisplayName("PAN Card Number")]
        [Required(ErrorMessage = "Please enter")]
        public string SuretyPANCardNumber { get; set; } = string.Empty;
        public string SuretyPANCard_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Upload PAN Card")]
        [Required(ErrorMessage = "Please Upload File")]
        public string SuretyPANCard_Original_FileName { get; set; } = string.Empty;
        public string SuretyPANCard_FileExtention { get; set; } = string.Empty;

        public string SuretyPaySlip_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Salary Slip")]
        [Required(ErrorMessage = "Please Upload File")]
        public string SuretyPaySlip_Original_FileName { get; set; } = string.Empty;
        public string SuretyPaySlip_FileExtention { get; set; } = string.Empty;


        [DisplayName("Fixed Deposit / Collateral Security")]
        [Required(ErrorMessage = "Please enter")]
        public string FixedDepositOrCollateralSecurity { get; set; } = string.Empty;

        public string FixedDepositDocument_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Fixed Deposit Document")]
        [Required(ErrorMessage = "Please Upload File")]
        public string FixedDepositDocument_Original_FileName { get; set; } = string.Empty;
        public string FixedDepositDocument_FileExtention { get; set; } = string.Empty;

        [DisplayName("Installment")]
        [Required(ErrorMessage = "Please enter")]
        public string Installment { get; set; } = string.Empty;
        [DisplayName("FDR No")]
        [Required(ErrorMessage = "Please enter")]
        public string FDRNo { get; set; } = string.Empty;
        [DisplayName("Name Of Bank")]
        [Required(ErrorMessage = "Please enter")]
        public string NameOfBank { get; set; } = string.Empty;

        public string CollateralSecurityDocument_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Collateral Security Document")]
        [Required(ErrorMessage = "Please Upload File")]
        public string CollateralSecurityDocument_Original_FileName { get; set; } = string.Empty;
        public string CollateralSecurityDocument_FileExtention { get; set; } = string.Empty;


        [DisplayName("Value Of Land")]
        [Required(ErrorMessage = "Please enter")]
        public string ValueOfLand { get; set; } = string.Empty;
        [Display(Name = nameof(BrandLabels.PropertyTitleRegNo), ResourceType = typeof(BrandLabels))]
        [Required(ErrorMessage = "Please enter")]
        public string PropertyTitleToTAHDCORegNo { get; set; } = string.Empty;



        public string InsuranceWithStudent_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Insurance With Student")]
        [Required(ErrorMessage = "Please Upload File")]
        public string InsuranceWithStudent_Original_FileName { get; set; } = string.Empty;
        public string InsuranceWithStudent_FileExtention { get; set; } = string.Empty;

        public string ParentAggrementExecuted_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Parent Aggrement Executed")]
        [Required(ErrorMessage = "Please Upload File")]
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
        [Required(ErrorMessage = "Please Upload File")]
        public string FeesStructure_Original_FileName { get; set; } = string.Empty;
        public string FeesStructure_FileExtention { get; set; } = string.Empty;

        public string LoanRequired_Saved_FileName { get; set; } = string.Empty;
        [DisplayName("Loan Required Document")]
        [Required(ErrorMessage = "Please Upload File")]
        public string LoanRequired_Original_FileName { get; set; } = string.Empty;
        public string LoanRequired_FileExtention { get; set; } = string.Empty;


        public bool IsCopy { get; set; }


        public List<SchemeEDUEducationDocumentModel>? EducationDocumentList { get; set; }
        public List<EDULoanAmountDetailModel>? LoanAmountDetail { get; set; }


        public List<SelectListItem>? StudyList { get; set; }
        public List<SelectListItem>? WhetherUnderList { get; set; }
        public List<SelectListItem>? CourseList { get; set; }
        public List<SelectListItem>? CourseCategoryList { get; set; }
        public List<SelectListItem>? GenderList { get; set; }
        public List<SelectListItem>? ApplicationOccupationList { get; set; }
        public List<SelectListItem>? SelfEmployedProffessionList { get; set; }
        public List<SelectListItem>? SalariedList { get; set; }
        public List<SelectListItem>? StatusOfCurrentResidenceList { get; set; }
        public List<SelectListItem>? TalukList { get; set; }
        public List<SelectListItem>? FixedDepositOrCollateralSecurityList { get; set; }
        public List<SelectListItem>? EmplyeedList { get; set; }
        public List<SelectListItem>? CoApplicantCastList { get; set; }
    }
}
