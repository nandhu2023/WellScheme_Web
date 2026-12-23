using Microsoft.AspNetCore.Http;

namespace Model
{
    public class EDUFileUploadModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public string InputFieldName { get; set; } = string.Empty;
        public string Saved_FileName { get; set; } = string.Empty;
        public string Original_FileName { get; set; } = string.Empty;
        public string FileExtention { get; set; } = string.Empty;
        public IFormFile? File { get; set; } = null!;
        public string Message { get; set; } = string.Empty;
        public string DownloadLink { get; set; } = string.Empty;

        public string UploadType { get; set; } = string.Empty;

        // AI Document Validation metadata returned to the upload UI
        public bool ValidationAttempted { get; set; }
        public string ValidationId { get; set; } = string.Empty;
        public string ValidationProfileId { get; set; } = string.Empty;
        public string ValidationStatus { get; set; } = string.Empty; // "valid" | "invalid" | "manual_review" | "unavailable" | "skipped"
        public bool? IsDocumentValid { get; set; }
        public string ValidationDocumentType { get; set; } = string.Empty;
        public string ValidationMessage { get; set; } = string.Empty;
        public List<DocumentValidationCheckModel> ValidationChecks { get; set; } = new();
    }

    public class DocumentValidationCheckModel
    {
        public string RequirementId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // "passed" | "failed" | "uncertain"
        public string Evidence { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public bool Required { get; set; }
    }
}
