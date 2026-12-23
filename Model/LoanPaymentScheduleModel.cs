using System.ComponentModel;

namespace Model
{
    public class LoanPaymentScheduleModel
    {
        public int Id { get; set; }
        public LoanPaymentSummaryModel? loanPaymentSummary { get; set; }
        public string year { get; set; } = string.Empty;
        public decimal Principle { get; set; }
        public decimal Interest { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal Balance { get; set; }
        public List<LoanPaymentScheduleModel>? LoanPaymentScheduleList { get; set; }


        public decimal Penalty { get; set; }
        public decimal PreviousDue { get; set; }
        public decimal EMI { get; set; }
        public DateTime PaymentMadeDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpcomingPaymentDate { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public bool IsUpcoming { get; set; }
        public bool IsPrepayment { get; set; }
        public int HistoryCount { get; set; }

    }
    public class LoanPaymentSummaryModel
    {
        [DisplayName("EMI")]
        public decimal EMI { get; set; }
        [DisplayName("Total Interest Payable")]
        public decimal TotalInterestPayable { get; set; }
        [DisplayName("Total Payment")]
        public decimal TotalPayment { get; set; }
    }
}
