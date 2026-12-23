using TAHDCO.CustomeAttribute;

namespace Model
{
    public class ReportApplicationStatusModel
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

        [ExportProperty(propertyDisplayName: "Updated By")]
        public string UpdatedBy { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Updated Date")]
        public string UpdatedDate { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Status")]
        public string Status { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Updated Time")]
        public string UpdatedTime { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Updated By Job Title")]
        public string UpdatedByJobTitle { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Reason")]
        public string Reason { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Comments")]
        public string Comments { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "To Status")]
        public string ToStatus { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "From Status")]
        public string FromStatus { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Is Documents Attached")]
        public string IsDocumentsAttached { get; set; } = string.Empty;
    }
}
