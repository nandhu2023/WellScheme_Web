using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class BranchConfigurationModel
    {
        public int Id { get; set; }
        public int BankId { get; set; }
        public int BranchId { get; set; }

        [DataType(DataType.Text)]
        [DisplayName("IFSC")]
        [Required(ErrorMessage = "IFSC is required")]
        public string IFSC { get; set; } = null!;

        [DataType(DataType.Text)]
        [DisplayName("Address")]
        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = null!;

        [DataType(DataType.Text)]
        [DisplayName("Address in Tamil")]
        //[Required(ErrorMessage = "Address in Tamil is required")]
        public string? AddressTa { get; set; } = string.Empty;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }

        [DisplayName("District")]
        [Required(ErrorMessage = "District is required")]
        public int DistrictId { get; set; }

        [DataType(DataType.Text)]
        [DisplayName("Email Address")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        public string? Email { get; set; } = string.Empty;
        public List<SelectListItem>? DistrictList { get; set; }
    }
}
