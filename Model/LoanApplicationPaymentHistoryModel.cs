namespace Model
{
    public class LoanApplicationPaymentHistoryModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public int SchemeId { get; set; }
        public int CommunityId { get; set; }
        public int LoanPaymentMasterId { get; set; }
        public int RunningNumber { get; set; }
        public string Prefix { get; set; } = string.Empty;
        public string Suffix { get; set; } = string.Empty;
        public string LoanNumber { get; set; } = string.Empty;
        public decimal LoanSanctionedAmount { get; set; }
        public decimal SubsidyAmount { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal InterestPercentage { get; set; }
        public int LoanTenureMax { get; set; }
        public int LoanPaymentTenureChosen { get; set; }
        public DateTime EMIStartsFrom { get; set; }
        public string LoanScheduledType { get; set; } = string.Empty;
        public decimal EMIAmount { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
