namespace Model
{
    public class LoanApplicationPaymentMasterModelHistoryModel
    {
        public int Id { get; set; }
        public int LoanPaymentMasterId { get; set; }
        public decimal TotalPaymentPayable { get; set; }
        public decimal ToatalPaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
