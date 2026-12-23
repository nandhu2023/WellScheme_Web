using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class LPModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Details of land to be owned by the applicant")]
        [Required(ErrorMessage = "Please Enter Details of land to be owned by the applicant")]
        public string DetailsOfLandOwner { get; set; } = string.Empty;
        [DisplayName("Classification of the Land")]
        [Required(ErrorMessage = "Please choose Classification of the Land")]
        public int ClassificationOfLand { get; set; }

        [DisplayName("District")]
        [Required(ErrorMessage = "Please choose District")]
        public int District { get; set; }

        [DisplayName("Taluk")]
        [Required(ErrorMessage = "Please choose Taluk")]
        public int Taluk { get; set; }
        [DisplayName("Village or City")]
        [Required(ErrorMessage = "Please Enter Village or City")]
        public string Village { get; set; } = string.Empty;
        [DisplayName("Survey Number")]
        [Required(ErrorMessage = "Please Enter Survey Number")]
        public string SurveyNumber { get; set; } = string.Empty;
        [DisplayName("Area in Cents")]
        [Required(ErrorMessage = "Please Enter Extend")]
        public string Extend { get; set; } = string.Empty;

        [DisplayName("Details Of Development Activities")]
        [Required(ErrorMessage = "Please Enter Details Of Development Activities")]
        public string DetailsOfDevelopmentActivities { get; set; } = string.Empty;
        [DisplayName("Seller Name")]
        [Required(ErrorMessage = "Please Seller Name")]
        public string OwnerName { get; set; } = string.Empty;
        [DisplayName("Street1")]
        [Required(ErrorMessage = "Please Enter Street1")]
        public string Street1 { get; set; } = string.Empty;
        [DisplayName("Street2")]
        [Required(ErrorMessage = "Please Enter Street2")]
        public string Street2 { get; set; } = string.Empty;
        [DisplayName("Village or City")]
        [Required(ErrorMessage = "Please Enter Village or City")]
        public string VillageOrCity { get; set; } = string.Empty;
        [DisplayName("Village or City")]
        [Required(ErrorMessage = "Please Enter Village or City")]
        public string OwnerVillage { get; set; } = string.Empty;
        [DisplayName("Survey Number")]
        [Required(ErrorMessage = "Please Enter Survey Number")]
        public string OwnerSurveyNumber { get; set; } = string.Empty;
        [DisplayName("District")]
        [Required(ErrorMessage = "Please choose District")]
        public int OwnerDistrict { get; set; }
        [DisplayName("Taluk")]
        [Required(ErrorMessage = "Please choose Taluk")]
        public int OwnerTaluk { get; set; }
        [DisplayName("Pincode")]
        [Required(ErrorMessage = "Please Enter Pincode")]
        public int Pincode { get; set; }
        [DisplayName("Land Cost (Rs)")]
        [Required(ErrorMessage = "Please Enter Land Cost Details (Rs)")]
        public decimal ProjectCost { get; set; }

        [DisplayName("Guidelines Value Per Acre (Rs)")]
        [Required(ErrorMessage = "Please Enter Guidelines Value Per Acre (Rs)")]
        public decimal? GuidelineValue { get; set; }

        [DisplayName("Market Value (Rs)")]
        [Required(ErrorMessage = "Please Enter Market Value (Rs)")]
        public decimal? MarketValue { get; set; }

        [DisplayName("Fair Value (Rs)")]
        //[Required(ErrorMessage = "Please Enter Fair Value (Rs)")]
        public decimal? FairValue { get; set; }

        [DisplayName("Forced Value (Rs)")]
        //[Required(ErrorMessage = "Please Enter Forced Value (Rs)")]
        public decimal? ForcedValue { get; set; }


        public List<SelectListItem> ClassificationLandList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> TalukList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> OnwerTalukList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> DistrictList { get; set; } = new List<SelectListItem>();

        public List<SelectListItem> LandDistrictList { get; set; } = new List<SelectListItem>();
    }
}
