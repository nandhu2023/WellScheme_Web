using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class LoanCalculationConfigInRangeModel
    {
        public int Id { get; set; }
        public string SchemeCode { get; set; } = string.Empty;
        public int LoanCalculationConfigurationId { get; set; }

        [DisplayName("Loan Amount Range From (in Rs)")]
        [Required(ErrorMessage = "Please Select Loan Amount Range From")]
        public decimal LoanAmountRangeFrom { get; set; }

        [DisplayName("Loan Amount Range To (in Rs)")]
        [Required(ErrorMessage = "Please Select Loan Amount Range To")]
        public decimal LoanAmountRangeTo { get; set; }

        [DisplayName("Subsidy Percentage (in %)")]
        [Required(ErrorMessage = "Please enter Subsidy Percentage")]
        public decimal SubsidyPercentage { get; set; }

        [DisplayName("Subsidy Amount (in Rs)")]
        [Required(ErrorMessage = "Please enter Subsidy Amount")]
        public decimal SubsidyAmount { get; set; }

        public decimal SubsidyFinalAmount { get; set; }

        [DisplayName("Loan Interest SCA (in %)")]
        [Required(ErrorMessage = "Please enter Loan Interest SCA")]
        public decimal LoanInterestSCA { get; set; }

        [DisplayName("Loan Interest Beneficiary (in %)")]
        [Required(ErrorMessage = "Please enter Loan Interest Beneficiary")]
        public decimal LoanInterestBeneficiary { get; set; }

        [DisplayName("Loan Max Duration (in Months)")]
        [Required(ErrorMessage = "Please enter Loan Max Duration")]
        public int LoanMaxDuration { get; set; }

        [DisplayName("Payment Interval")]
        [Required(ErrorMessage = "Please enter Payment Interval")]
        public string PaymentInterval { get; set; } = string.Empty;

        [DisplayName("Penalty Percentage (in %)")]
        [Required(ErrorMessage = "Please enter Penalty Percentage")]
        public decimal PenaltyPercentage { get; set; }

        [DisplayName("Penalty Amount (in Rs)")]
        [Required(ErrorMessage = "Please enter Penalty Amount")]
        public decimal PenaltyAmount { get; set; }

        public decimal PenaltyFinalAmount { get; set; }
        public List<SelectListItem>? PaymentIntervalList { get; set; }


        [DisplayName("Gender")]
        [Required(ErrorMessage = "Please choose gender")]
        public string Gender { get; set; } = string.Empty;

        [DisplayName("Loan Max Approval (in %)")]
        [Required(ErrorMessage = "Please enter Loan Max Approval (in %)")]
        public decimal LoanMaxApprovalPercentage { get; set; }
        public List<SelectListItem>? GenderList { get; set; }

    }
}
