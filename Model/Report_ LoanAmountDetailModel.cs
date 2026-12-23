using TAHDCO.CustomeAttribute;

namespace Model
{
    public class Report_LoanAmountDetailModel : EDULoanAmountDetailModel
    {


        [ExportProperty(propertyDisplayName: "Serial No")]
        public int SerialNo { get; set; }
        public int Id { get; set; }

        [ExportProperty(propertyDisplayName: "Scheme Name")]
        public string SchemeName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Scheme Code")]
        public string SchemeCode { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Number")]
        public string ApplicationNumber { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Status")]
        public string ApplicationStatus { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;
    }
}
