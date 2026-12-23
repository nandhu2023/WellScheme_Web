

using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class LoanapplicationpaymentmasterModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Scheme")]
        public int SchemeId { get; set; }
        [DisplayName("Community")]
        public int CommunityId { get; set; }
        [DisplayName("Application Number")]
        public string ApplicationNumber { get; set; } = string.Empty;
        [DisplayName("Applicant Name")]
        public string ApplicantName { get; set; } = string.Empty;
        public int HistoryCount { get; set; }
        public int RunningNumber { get; set; }
        public string Prefix { get; set; } = string.Empty;
        public string Suffix { get; set; } = string.Empty;
        public string LoanNumber { get; set; } = string.Empty;

        [DisplayName("Loan Sanctioned Amount (in Rs)")]
        [Required(ErrorMessage = "Please enter Loan Sanctioned Amount")]
        public decimal LoanSanctionedAmount { get; set; }

        [DisplayName("Subsidy Amount (in Rs)")]
        [Required(ErrorMessage = "Please enter Subsidy Amount")]
        public decimal SubsidyAmount { get; set; }

        [DisplayName("Loan Amount (in Rs) ")]
        [Required(ErrorMessage = "Please enter Loan Amount")]
        public decimal LoanAmount { get; set; }

        [DisplayName("Interest Percentage")]
        [Required(ErrorMessage = "Please enter Interest Percentage")]
        public decimal InterestPercentage { get; set; }

        [DisplayName("Loan Tenure Max (in Months) ")]
        [Required(ErrorMessage = "Please enter Loan Tenure Max")]
        public int LoanTenureMax { get; set; }

        [DisplayName("Loan Payment Tenure (in Months) ")]
        [Required(ErrorMessage = "Please enter Loan Payment Tenure Chosen")]
        public int LoanPaymentTenureChosen { get; set; }

        [DisplayName("EMI Starts From")]
        [Required(ErrorMessage = "Please Select EMI Starts From")]
        public DateTime EMIStartsFrom { get; set; } = DateTime.Now;

        [DisplayName("Payment Interval")]
        [Required(ErrorMessage = "Please Select Payment Interval")]
        public string LoanScheduledType { get; set; } = string.Empty;
        public decimal EMIAmount { get; set; }
        public decimal TotalPaymentPayable { get; set; }
        public decimal ToatalPaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public decimal TotalInterestAmount { get; set; }
        public decimal SubsidyPercentage { get; set; }
        public decimal PenaltyPercentage { get; set; }
        public decimal PenaltyAmount { get; set; }
        public DateTime EMIClosedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }
        public LoanPaymentScheduleModel? loanPaymentSchedule { get; set; }
        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? CommunityList { get; set; }
        public List<SelectListItem>? LoanScheduledTypeList { get; set; }


        public string ApplicationRunningNumber { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string EmalId { get; set; } = string.Empty;

        [DisplayName("Actual Amount (in Rs)")]
        public decimal ActualFees { get; set; }

        [DisplayName("Loan Approved Amount (in Rs)")]
        public decimal LoanApproved { get; set; }
    }
}
