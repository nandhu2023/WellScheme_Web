using TAHDCO.CustomeAttribute;

namespace Model
{
    public class ReportSGHMembersModel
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

        [ExportProperty(propertyDisplayName: "Member No")]
        public string MemberNo { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Fathers Name")]
        public string FathersName { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "General Issue Date")]
        public string GeneralIssueDate { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "DOB")]
        public string DOB { get; set; } = string.Empty;
    }
}
