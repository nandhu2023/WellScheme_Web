using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class LoanCalculationConfigurationModel
    {
        public int Id { get; set; }

        [DisplayName("Scheme")]
        [Required(ErrorMessage = "Please Select")]
        public int SchemeId { get; set; }

        [DisplayName("Community")]
        [Required(ErrorMessage = "Please Select Community")]
        public int CommunityId { get; set; }
        public string CommunityName { get; set; } = string.Empty;

        [DisplayName("Valid From")]
        [Required(ErrorMessage = "Please Select")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [DisplayName("Valid To")]
        [Required(ErrorMessage = "Please Select")]
        public DateTime ValidTo { get; set; } = DateTime.Now;
        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? CommunityList { get; set; }

        public List<LoanCalculationConfigInRangeModel>? RangeList { get; set; }

    }
}
