namespace Model
{
    public class Report_LoanApplicationDetailModel : LoanapplicationpaymentmasterModel
    {
        public int Id { get; set; }
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeCode { get; set; } = string.Empty;
        public string ApplicationStatus { get; set; } = string.Empty;
    }
}
