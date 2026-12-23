using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class LoginModel
    {
        [DisplayName("User Name")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "UserName is required")]
        public string UserName { get; set; } = string.Empty;

        [DisplayName("Password")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "The Password should contain minimum 8 characters.")]
        [MaxLength(25, ErrorMessage = "The Password can contain maximum of 25 characters.")]
        [PasswordPropertyText(true)]
        public string Password { get; set; } = string.Empty;
        public string LoginError { get; set; } = string.Empty;
    }

    public class ForgetPasswordModel
    {
        [DisplayName("Email Address")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "Email Address is required")]
        public string EmailAddress { get; set; } = string.Empty;
        public string OTP { get; set; } = string.Empty;
        public bool OTPSent { get; set; }
        public bool PasswordSent { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;
        public string InformationMessage { get; set; } = string.Empty;
    }

    public class ApplicantLoginModel
    {
        [DisplayName("Mobile Number")]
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
    }
}