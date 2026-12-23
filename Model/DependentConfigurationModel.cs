using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class DependentConfigurationModel
    {
        public int Id { get; set; }

        [DisplayName("Category")]
        [Required(ErrorMessage = "Please Select Category")]
        public int CategoryId { get; set; }

        [DisplayName("Configuration")]
        [Required(ErrorMessage = "Please Select Category")]
        public int ConfigurationId { get; set; }
        public bool IsGeneral { get; set; }

        [DisplayName("Scheme")]
        [Required(ErrorMessage = "Please Select Scheme")]
        public int SchemeId { get; set; }

        [DisplayName("Value (In English)")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "Please Enter Value")]
        [Remote(action: "VerifyDependentConfigurationValue", controller: "Settings", AdditionalFields = nameof(Id) + "," + nameof(CategoryId) + "," + nameof(Value) + "," + nameof(ConfigurationId) + "," + nameof(SchemeId))]
        public string Value { get; set; } = null!;

        [DisplayName("Value (தமிழில்)")]
        [DataType(DataType.Text)]
        //[Required(ErrorMessage = "Please Enter Value")]
        public string? Value_Ta { get; set; } = string.Empty;

        [DisplayName("Code")]
        [Remote(action: "VerifyDependentConfigurationCode", controller: "Settings", AdditionalFields = nameof(Id) + "," + nameof(CategoryId) + "," + nameof(Code) + "," + nameof(ConfigurationId) + "," + nameof(SchemeId))]
        public string? Code { get; set; }

        // Audit Columns
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int? Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }


        // Additional properties
        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? CategoryList { get; set; }
        public List<SelectListItem>? ConfigurationList { get; set; }
    }
}
