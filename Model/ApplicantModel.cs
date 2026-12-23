using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class ApplicantModel
    {
        public int ApplicantId { get; set; }
        public string MobileNumber { get; set; } = null!;
    }

    public class MobileValidationModel
    {
        public string ApplicationEligibilityData { get; set; } = null!;
        public string ApplicationQuery { get; set; } = null!;

        [DisplayName("Enter applicant's mobile number")]
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Mobile number is required")]
        [MinLength(10, ErrorMessage = "Mobile number should have 10 digit.")]
        [MaxLength(10, ErrorMessage = "Mobile number should have 10 digit.")]
        public string MobileNumber { get; set; } = null!;

        [DisplayName("OTP")]
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "OTP is required")]
        [MinLength(6, ErrorMessage = "OTP should have 6 digit.")]
        [MaxLength(6, ErrorMessage = "OTP should have 6 digit.")]
        public string OTP { get; set; } = null!;


        public string LoginError { get; set; } = string.Empty;
        public bool ShowOTPBox { get; set; }
        public int IsSubmitWithOTP { get; set; }
        public string PreferredLang { get; set; } = "en";
    }
}
