using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class UserModel : DeletableModel
    {
        [Key]
        public int Id { get; set; }

        [DataType(DataType.Text)]
        [DisplayName("First Name")]
        [Required(ErrorMessage = "First Name is required")]
        [MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters.")]
        [RegularExpression(@"^[A-Za-z][A-Za-z\s.]*$", ErrorMessage = "First Name should contain letters, spaces, or periods only.")]
        public string FirstName { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Last Name is required")]
        [MaxLength(50, ErrorMessage = "Last Name cannot exceed 50 characters.")]
        [RegularExpression(@"^[A-Za-z][A-Za-z\s.]*$", ErrorMessage = "Last Name should contain letters, spaces, or periods only.")]
        public string LastName { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        [DisplayName("Job Title")]
        [Required(ErrorMessage = "Job Title is required")]
        public string JobTitle { get; set; } = string.Empty;

        [DisplayName("Email")]
        //[DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        [Remote(action: "VerifyEmail", controller: "User", AdditionalFields = nameof(Email) + "," + nameof(Id))]
        public string Email { get; set; } = string.Empty;

        [DisplayName("Phone Number")]
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number is required")]
        [MinLength(10, ErrorMessage = "Mobile number must be 10 digits.")]
        [MaxLength(10, ErrorMessage = "Mobile number must be 10 digits.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number starting with 6, 7, 8, or 9.")]
        [Remote(action: "VerifyPhoneNumber", controller: "User", AdditionalFields = nameof(PhoneNumber) + "," + nameof(Id))]
        public string PhoneNumber { get; set; } = string.Empty;

        [DisplayName("District")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "District is required")]
        public List<int> Districts { get; set; } = null!;
        public string DistrictsIds { get; set; } = string.Empty;


        [DisplayName("Scheme")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "Scheme is required")]
        public List<int> Schemes { get; set; } = null!;
        public string SchemesIds { get; set; } = string.Empty;


        [DisplayName("Bank")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "Bank is required")]
        public List<int> Banks { get; set; } = null!;
        public string BankIds { get; set; } = string.Empty;


        [DisplayName("Branch")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "Branch is required")]
        public List<int> Branches { get; set; } = null!;
        public string BranchIds { get; set; } = string.Empty;


        [DisplayName("Designation")]
        [Required(ErrorMessage = "Designation is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Designation is required")]
        public int RoleId { get; set; }

        [DisplayName("Password")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "The Password should contain minimum 8 characters.")]
        [MaxLength(25, ErrorMessage = "The Password can contain maximum of 25 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d\s]).{8,25}$", ErrorMessage = "Password must be 8-25 characters and include uppercase, lowercase, a number, and a special character (no spaces).")]
        public string Password { get; set; } = null!;

        public bool IsSuperAdmin { get; set; }

        public List<string>? DistrictsNames { get; set; }
        public List<string>? SchemesNames { get; set; }
        public List<string>? BankNames { get; set; }
        public List<string>? BranchNames { get; set; }
        public string? Role { get; set; }
        public string? UploadSerialNumber { get; set; }


        public List<SelectListItem>? SchemeList { get; set; }
        public List<KeyValuePairs>? Scheme_KeyValuePairs { get; set; }
        public List<SelectListItem>? DistrictList { get; set; }
        public List<KeyValuePairs>? District_KeyValuePairs { get; set; }
        public List<SelectListItem>? BankList { get; set; }
        public List<KeyValuePairs>? Bank_KeyValuePairs { get; set; }
        public List<SelectListItem>? BranchList { get; set; }
        public List<KeyValuePairs>? Branch_KeyValuePairs { get; set; }
        public List<SelectListItem>? RoleList { get; set; }

        public KeyValuePairs? Role_KeyValuePairs { get; set; }

        public List<ConfigStatusModel>? StatusList { get; set; }

    }

    public class UserUploadViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Schemes { get; set; } = string.Empty;
        public string Bank { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;

        public List<string>? ErrorColumns { get; set; }
        public bool IsError { get; set; }
        public List<string>? Error { get; set; }

    }

    public class UserFieldValueModel
    {
        public List<KeyValuePairs>? Role_KeyValuePairs { get; set; }
        public List<KeyValuePairs>? Scheme_KeyValuePairs { get; set; }
        public List<KeyValuePairs>? District_KeyValuePairs { get; set; }
        public List<KeyValuePairs>? Bank_KeyValuePairs { get; set; }
        public List<KeyValuePairs>? Branch_KeyValuePairs { get; set; }
        public List<UserValidationModel>? UserList { get; set; }
    }

    public class UserValidationModel
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
