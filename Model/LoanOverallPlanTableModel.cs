namespace Model
{
    public class LoanOverallPlanTableModel
    {
        public int Id { get; set; }
        public decimal LoanAmountRangeFrom { get; set; }
        public decimal LoanAmountRangeTo { get; set; }
        public decimal LoanMaxApprovalPercentage { get; set; }
        public decimal LoanMaxAmount { get; set; }
        public decimal LoanInterestBeneficiary { get; set; }
        public decimal LoanInterestSCA { get; set; }
        public int LoanMaxDuration { get; set; }
        public string PaymentInterval { get; set; } = string.Empty;
        public int SchemeId { get; set; }
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeName_Ta { get; set; } = string.Empty;
    }
}
