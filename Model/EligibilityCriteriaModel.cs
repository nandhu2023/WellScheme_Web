using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class EligibilityCriteriaModel
    {
        public int id { get; set; }

        [DisplayName("Date and Time")]
        [Required(ErrorMessage = "Please select DateAndTime")]
        public DateTime DateAndTime { get; set; } = DateTime.Now;

        [Display(Name = nameof(BrandLabels.AvailedAssistance), ResourceType = typeof(BrandLabels))]
        [Required(ErrorMessageResourceName = nameof(BrandLabels.ApplicantAvailedAssistanceRequired), ErrorMessageResourceType = typeof(BrandLabels))]
        public string IsAlreadyAvailed { get; set; } = string.Empty;

        [DisplayName("Reference No")]
        [Required(ErrorMessage = "Please enter Reference Number")]
        public string RefNo { get; set; } = string.Empty;

        [DisplayName("Community")]
        [Required(ErrorMessage = "Please select Caste")]
        public int Caste { get; set; }

        [DisplayName("Religion")]
        [Required(ErrorMessage = "Please select Religion")]
        public int Religion { get; set; }

        [DisplayName("Gender")]
        [Required(ErrorMessage = "Please select Gender")]
        public int Gender { get; set; }

        [DisplayName("Are you Sanitary worker")]
        [Required(ErrorMessage = "Please select Is this is Sanitary worker")]
        public string IsSanitaryWorkerScheme { get; set; } = string.Empty;

        [DisplayName("District")]
        [Required(ErrorMessage = "Please select District")]
        public int District { get; set; }

        [DisplayName("Scheme")]
        [Required(ErrorMessage = "Please select Scheme")]
        public int SchemeId { get; set; }

        [DisplayName("Age")]
        [Required(ErrorMessage = "Please enter Age")]
        public int Age { get; set; }

        [DisplayName("Date of Birth")]
        public string DateofBirth { get; set; } = string.Empty;

        [DisplayName("Maximum No Of Members in SHG")]
        public int NoOfMembersinSHG { get; set; }
        public string SchemeCode { get; set; } = string.Empty;

        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string GroupNameTamil { get; set; } = string.Empty;
        public int GroupId { get; set; }
        public int InfoGraphicId { get; set; }
        public bool IsLeafe { get; set; }
        public int MinAgeLimit { get; set; }
        public int MaxAgeLimit { get; set; }
        public Guid ValidationGuid { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string OprCode { get; set; } = string.Empty;
        public string UniqueId { get; set; } = string.Empty;
        public string REQID { get; set; } = string.Empty;
        public string ServiceID { get; set; } = string.Empty;
        public string DepartmentID { get; set; } = string.Empty;
        public string CentreCode { get; set; } = string.Empty;
        public string CentreType { get; set; } = string.Empty;
        public string Checksum { get; set; } = string.Empty;

        public List<SchemeConfigurationModel>? schemeConfigurationList { get; set; }

        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? IsAlreadyAvailedlist { get; set; }
        public List<SelectListItem>? IsSanitaryWorkerSchemeList { get; set; }
        public List<SelectListItem>? EligibilityCasteList { get; set; }
        public List<SelectListItem>? EligibilityReligionList { get; set; }
        public List<SelectListItem>? EligibilityGenderList { get; set; }
        public List<SelectListItem>? EligibilityDistrictList { get; set; }
        public List<DocumentConfigurationModel>? DocumentList { get; set; }
    }

}
