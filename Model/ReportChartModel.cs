namespace Model
{
    public class ReportChartModel
    {
        public int Id { get; set; }
        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public int YearlyLimit { get; set; }
        public int masterid { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal SubsidyAmount { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal AmountLimit { get; set; }
        public int Communityid { get; set; }
        public int Districtid { get; set; }
        public string Community { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
    }
}
