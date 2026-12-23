using Model;

namespace TAHDCO.Services
{
    /// <summary>
    /// Maps portal upload field names to Document Intelligence validation profile IDs
    /// and validates uploaded files against the Document Intelligence API.
    /// </summary>
    public interface IDocumentIntelligenceService
    {
        /// <summary>
        /// Resolves the Document Intelligence profile ID for a given upload field name, or null if none is mapped.
        /// </summary>
        string? ResolveProfileId(string? inputFieldName);

        /// <summary>
        /// Validates an uploaded file against the resolved Document Intelligence profile.
        /// </summary>
        Task<DocumentValidationOutcome> ValidateDocumentAsync(
            IFormFile file,
            string inputFieldName,
            CancellationToken cancellationToken = default);
    }

    public class DocumentValidationOutcome
    {
        public bool Attempted { get; set; }
        public string ValidationId { get; set; } = string.Empty;
        public string ProfileId { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string Status { get; set; } = "skipped"; // "valid" | "invalid" | "manual_review" | "unavailable" | "skipped"
        public bool? IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool ShouldBlockUpload { get; set; }
        public List<DocumentValidationCheckModel> Checks { get; set; } = new();
    }
}
