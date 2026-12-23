using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class FTPSModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Survey Number")]
        [Required(ErrorMessage = "Please enter Survey Number")]
        public string SurveyNumber { get; set; } = string.Empty;
        [DisplayName("Land Patta No")]
        [Required(ErrorMessage = "Please enter Land Patta No")]
        public string LandPattaNo { get; set; } = string.Empty;
        [DisplayName("Well Or BoreWell")]
        [Required(ErrorMessage = "Please choose Well Or BoreWell")]
        public string WellOrBoreWell { get; set; } = string.Empty;
        [DisplayName("EB Registration Number")]
        [Required(ErrorMessage = "Please enter EB Registration Number")]
        public string EBRegistrationNumber { get; set; } = string.Empty;
        [DisplayName("Area EB Office Applicant Registered")]
        [Required(ErrorMessage = "Please enter Area EB Office Applicant Registered")]
        public string AreaEBOfficeApplicantRegistered { get; set; } = string.Empty;
        [DisplayName("Waiting List Number")]
        [Required(ErrorMessage = "Please enter Waiting List Number")]
        public string WaitingListNumber { get; set; } = string.Empty;
        [DisplayName("Concerned EB Office")]
        [Required(ErrorMessage = "Please enter Concerned EB Office")]
        public string ConcernEBOffice { get; set; } = string.Empty;
        [DisplayName("EB Load Applied (HP)")]
        [Required(ErrorMessage = "Please choose EB Load Applied")]
        public string EBLoadApplied { get; set; } = string.Empty;
        [DisplayName("Name of the Village EB Connection")]
        [Required(ErrorMessage = "Please enter Name of the Village EB Connection")]
        public string NameOfTheVillageEBConnection { get; set; } = string.Empty;


        public List<SelectListItem> EBLoadAppliedList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> WellOrBoreWellList { get; set; } = new List<SelectListItem>();
    }
}
