using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class CallLetterModel
    {
        public int Id { get; set; }
        [DisplayName("Scheme")]
        [Required(ErrorMessage = "Please Select")]
        public int SchemeId { get; set; }
        [DisplayName("District")]
        [Required(ErrorMessage = "Please Select")]
        public int DistrictId { get; set; }
        public DateTime MeetingDate { get; set; } = DateTime.Now;
        [DisplayName("Date")]
        [Required(ErrorMessage = "Please Select")]
        public string MeetingDateString { get; set; } = string.Empty;
        public DateTime MeetingTimeFrom { get; set; } = DateTime.Now;
        [DisplayName("Starting")]
        [Required(ErrorMessage = "Please Select")]
        public string MeetingTimeFromString { get; set; } = string.Empty;
        public DateTime MeetingTimeTo { get; set; } = DateTime.Now;
        [DisplayName("Ending")]
        [Required(ErrorMessage = "Please Select")]
        public string MeetingTimeToString { get; set; } = string.Empty;
        [DisplayName("Comment")]
        [Required(ErrorMessage = "Please Enter")]
        public string Comments { get; set; } = string.Empty;
        public string MeetingStatus { get; set; } = string.Empty;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int? Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }

        [DisplayName("Applications")]
        [Required(ErrorMessage = "Please Select")]
        public List<int> ApplicationIds { get; set; } = null!;
        public string SchemeName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public List<CallLetterApplicationModel>? Applications { get; set; }
        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? DistrictList { get; set; }
        public List<SelectListItem>? ApplicationList { get; set; }

        public bool IsMessageSentForAll { get; set; }

        public string ActionString { get; set; } = string.Empty;
        public int SerialNo { get; set; }
    }

    public class CallLetterApplicationModel
    {
        public int Id { get; set; }
        public int CallLetterId { get; set; }
        public int ApplicationId { get; set; }
        public int SchemeId { get; set; }
        public int DistrictId { get; set; }
        public string Comments { get; set; } = string.Empty;
        public bool IsSent { get; set; }
        public bool IsSelected { get; set; }
        public bool IsPresent { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int? Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }

        public DateTime MeetingDate { get; set; } = DateTime.Now;
        public DateTime MeetingTimeFrom { get; set; } = DateTime.Now;
        public DateTime MeetingTimeTo { get; set; } = DateTime.Now;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public string EmalId { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string AlternateMobile { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
    }
}
