using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Model
{
    public class SchemeGroupModel
    {
        [Key]
        public int GroupId { get; set; }
        [DataType(DataType.Text)]
        [DisplayName("Group Code")]
        [Required(ErrorMessage = "Group Code is required")]
        [Remote(action: "VerifyGroupCode", controller: "Settings", AdditionalFields = nameof(GroupCode) + "," + nameof(GroupId))]
        public string GroupCode { get; set; } = string.Empty;
        [DataType(DataType.Text)]
        [DisplayName("Group Name")]
        [Required(ErrorMessage = "Group Name is required")]
        [Remote(action: "VerifyGroupName", controller: "Settings", AdditionalFields = nameof(GroupName) + "," + nameof(GroupId))]
        public string GroupName { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Group Name (Tamil)")]
        public string? GroupNameTamil { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Icon")]
        [Required(ErrorMessage = "Icon is required")]
        public string IconName { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Group Detail")]
        //[Required(ErrorMessage = "Group Detail is required")]
        public string? Detail { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Group Detail (Tamil)")]
        public string? DetailTamil { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Benefit")]
        public string? Benefit { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Benefit (Tamil)")]
        public string? BenefitTamil { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Eligibility")]
        public string? Eligibility { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Eligibility (Tamil)")]
        public string? EligibilityTamil { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Documents")]
        public string? Documents { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Documents (Tamil)")]
        public string? DocumentsTamil { get; set; } = string.Empty;
        public List<SelectListItem>? IconList { get; set; }
    }

    public class DashboardGroupModel
    {
        public List<SchemeGroupModel>? SchemeGroup { get; set; }
        public List<SchemeDetailModel>? SchemeDetail { get; set; }
    }
}
