using Microsoft.AspNetCore.Http;
using System.ComponentModel;

namespace Model
{
    public class LoanPaymentModel
    {
        public int Id { get; set; }
        public int SchemeId { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Applicantion Number")]
        public string ApplicantionNumber { get; set; } = string.Empty;
        [DisplayName("Applicant Name")]
        public string ApplicantName { get; set; } = string.Empty;
        [DisplayName("Mobile")]
        public string Mobile { get; set; } = string.Empty;
        [DisplayName("Loan Number")]
        public string LoanNumber { get; set; } = string.Empty;
        [DisplayName("Loan Scheduled type")]
        public string LoanScheduletype { get; set; } = string.Empty;
        public string EncryptedPaymentstring { get; set; } = string.Empty;
        public string Encryptedupcomingstring { get; set; } = string.Empty;
        public string EncryptedPaymentModel { get; set; } = string.Empty;
        [DisplayName("Loan Amount")]
        public decimal LoanAmount { get; set; }
        [DisplayName("Principle")]
        public decimal Principle { get; set; }
        [DisplayName("Total Payment")]
        public decimal TotalPayment { get; set; }
        [DisplayName("Interest Rate")]
        public decimal InterestRate { get; set; }
        [DisplayName("Total Interest Amount")]
        public decimal TotalInterestAmount { get; set; }
        [DisplayName("Loan Tenure")]
        public decimal LoanTenure { get; set; }
        [DisplayName("Balance")]
        public decimal Balance { get; set; }
        [DisplayName("EMI")]
        public decimal EMI { get; set; }
        [DisplayName("Loan payment started date")]
        public DateTime LoanPaymentstarted { get; set; }
        [DisplayName("Loan payment ended date")]
        public DateTime? LoanPaymentEnd { get; set; } = null;
        public CurrentDueModel? currentDue { get; set; }
        public List<LoanPaymentScheduleModel>? loanPayments { get; set; }
        public decimal SubsidyPercentage { get; set; }
        public decimal PenaltyPercentage { get; set; }
        public decimal PenaltyAmount { get; set; }
        [DisplayName("Actual Fees")]
        public decimal ActualFees { get; set; }
        [DisplayName("Loan Approved")]
        public decimal LoanApproved { get; set; }
        public string AdvancePaymentstring { get; set; } = string.Empty;
        public string AdjustmentPaymentstring { get; set; } = string.Empty;
        public string BulkPaymentstring { get; set; } = string.Empty;
        public string RegularDDPaymentstring { get; set; } = string.Empty;
        public bool CanMakePayment { get; set; }
        public string PaymentStatusCode { get; set; } = string.Empty;
    }

    public class MakingPaymentModel
    {
        public string? EncryptedPaymentstring { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal ToatalPaid { get; set; }
        public int Id { get; set; }
        public decimal LoanEMI { get; set; }
        public decimal BalanceAmount { get; set; }
        public decimal PreviousDue { get; set; }
        public decimal PreviousEmiDues { get; set; }
        public decimal Penalty { get; set; }
        public DateTime? EMIDueDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public string DDNumber { get; set; } = string.Empty;
        public string DDSavedFileName { get; set; } = string.Empty;
        public string DDOriginalFileName { get; set; } = string.Empty;
        public string DDFileType { get; set; } = string.Empty;
        public IFormFile? File { get; set; } = null!;
        public string PaymentType { get; set; } = string.Empty;
        public string isAdvanceOrAdjustPayment { get; set; } = string.Empty;
        public int NoofDues { get; set; }
        public CurrentUpcomingModel? currentUpcomingModel { get; set; }
    }

    public class CurrentDueModel
    {
        public DateTime EMIDueDate { get; set; }
        public decimal LoanEMI { get; set; }
        public decimal PreviousDue { get; set; }
        public decimal PreviousEmiDues { get; set; }
        public decimal Penalty { get; set; }
        public decimal TotalDue { get; set; }

    }

    public class CurrentUpcomingModel
    {
        public decimal TotalDue { get; set; }
        public decimal Penalty { get; set; }
        public decimal PreviousDue { get; set; }
        public decimal PreviousEmiDues { get; set; }
        public decimal CurrentEMI { get; set; }
        public DateTime? TotalDate { get; set; }
        public string IsAdvanceAdjustmentPaymentstring { get; set; } = string.Empty;
        public List<LoanPaymentScheduleModel>? loanPayments { get; set; }

    }


    public class AdvancePaymentModel
    {
        public string paymentstring { get; set; } = string.Empty;
        public string NoOfDues { get; set; } = string.Empty;

    }
    public class LoanRequestedDetailsModel
    {
        public decimal ActualFees { get; set; }
        public decimal LoanApproved { get; set; }

    }

    public class LoanPaymentGatewayModel
    {
        public int Id { get; set; }
        public string LoanNumber { get; set; } = string.Empty;
        public DateTime? EMIDueDate { get; set; }
        public decimal LoanEMI { get; set; }
        public decimal PreviousDue { get; set; }
        public decimal PreviousEmiDues { get; set; }
        public decimal Penalty { get; set; }
        public decimal TotalDue { get; set; }
    }

}
