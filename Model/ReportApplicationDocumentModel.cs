using TAHDCO.CustomeAttribute;

namespace Model
{
    public class ReportApplicationDocumentModel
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

        [ExportProperty(propertyDisplayName: "Document Type")]
        public string DocumentType { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Category Name")]
        public string CategoryName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Is Madatory")]
        public string IsMadatory { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Document Name")]
        public string DocumentName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Document Number")]
        public string DocumentNumber { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Issue Date")]
        public string IssueDate { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Auhtority")]
        public string Auhtority { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Is Document Uploaded")]
        public string IsDocumentUploaded { get; set; } = string.Empty;
    }
}
