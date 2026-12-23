using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class SchemeConfigurationModel
    {
        public int Id { get; set; }

        [DisplayName("Scheme ")]
        [Required(ErrorMessage = "Please Select Scheme")]
        public int SchemeId { get; set; }

        [Display(Name = nameof(BrandLabels.ApplicantAvailedAssistance), ResourceType = typeof(BrandLabels))]
        [Required(ErrorMessageResourceName = nameof(BrandLabels.ApplicantAvailedAssistanceRequired), ErrorMessageResourceType = typeof(BrandLabels))]
        public string IsAlreadyAvailed { get; set; } = string.Empty;

        [DisplayName("Reference No ")]
        public string RefNo { get; set; } = string.Empty;

        [DisplayName("Is this is Sanitary worker Scheme ")]
        [Required(ErrorMessage = "Please select Is this is Sanitary worker Scheme")]
        [DefaultValue("")]
        public string IsSanitaryWorkerScheme { get; set; } = string.Empty;

        [DisplayName("Minimum Age ")]
        [Required(ErrorMessage = "Please select Minimum Age")]
        public int MinimumAge { get; set; } = 0;

        [DisplayName("Maximum Age ")]
        [Required(ErrorMessage = "Please select Maximum Age")]
        public int MaximumAge { get; set; } = 149;

        [DisplayName("Minimum No Of Members ")]
        [Required(ErrorMessage = "Please select Minimum No Of Members")]
        public int MinimumNoOfMembers { get; set; } = 0;

        [DisplayName("Maximum No Of Members ")]
        [Required(ErrorMessage = "Please select Maximum No Of Members")]
        [DefaultValue(999)]
        public int MaximumNoOfMembers { get; set; } = 999;

        [DisplayName("Community ")]
        [Required(ErrorMessage = "Please Choose Caste")]
        [DefaultValue("")]
        public List<int>? EligibilityCastes { get; set; }

        [DisplayName("Religions ")]
        [Required(ErrorMessage = "Please Choose Religion")]
        public List<int>? EligibilityReligions { get; set; }

        [DisplayName("Genders ")]
        [Required(ErrorMessage = "Please Choose Gender")]
        public List<int>? EligibilityGenders { get; set; }

        [DisplayName("Districts ")]
        [Required(ErrorMessage = "Please Choose District")]
        public List<int>? EligibilityDistricts { get; set; }



        [DisplayName("Financial Year From ")]
        [Required(ErrorMessage = "Please select Financial Year From")]
        public string FinancialYearFrom { get; set; } = DateTime.Now.ToString("dd/MM/yyyy");

        [DisplayName("Financial Year To ")]
        [Required(ErrorMessage = "Please select Financial Year To")]
        public string FinancialYearTo { get; set; } = DateTime.Now.ToString("dd/MM/yyyy");

        [DisplayName("Over All Limit ")]
        [Required(ErrorMessage = "Please select Over All Limit")]
        public decimal OverAllLimit { get; set; }

        [DisplayName("Yearly Limit ")]
        [Required(ErrorMessage = "Please select Yearly Limit")]
        public decimal YearlyLimit { get; set; }

        [DisplayName("Subsidy Limit(in Lakhs) ")]
        [Required(ErrorMessage = "Please select Subsidy Limit")]
        public decimal SubsidyLimit { get; set; }

        [DisplayName("Subsidy Per Scheme ")]
        [Required(ErrorMessage = "Please enter Subsidy Per Scheme")]
        public decimal SubsidyPerScheme { get; set; }

        [DisplayName("Is Auto Kick Off Loan")]
        public bool IsAutoKickOffLoan { get; set; }

        [DisplayName("Loan Starts Status ")]
        public int? LoanStartsStatus { get; set; }

        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeName_Ta { get; set; } = string.Empty;

        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;

        public List<DistrictWiseLimitModel>? DistrictWiseLimits { get; set; }

        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? IsAlreadyAvailedlist { get; set; }
        public List<SelectListItem>? IsSanitaryWorkerSchemeList { get; set; }
        public List<SelectListItem>? EligibilityCasteList { get; set; }
        public List<SelectListItem>? EligibilityCommunityList { get; set; }
        public List<SelectListItem>? EligibilityReligionList { get; set; }
        public List<SelectListItem>? EligibilityGenderList { get; set; }
        public List<SelectListItem>? EligibilityDistrictList { get; set; }

    }
    public class DistrictWiseLimitModel
    {
        public int Id { get; set; }
        public int SchemeId { get; set; }

        [DisplayName("Subsidy Limit(in Lakhs)")]
        [Required(ErrorMessage = "Please enter Subsidy Limit")]
        public decimal Limit { get; set; }
        public int DistrictID { get; set; }

        [DisplayName("Districts ")]
        public string? DistrictName { get; set; }
    }
    public enum SelectionType
    {
        CASTE = 0,
        RELIGION = 1,
        GENDER = 2,
        DISTRICT = 3,
    }
}
