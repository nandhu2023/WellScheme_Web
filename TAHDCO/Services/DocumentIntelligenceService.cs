using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Model;

namespace TAHDCO.Services
{
    public class DocumentIntelligenceService : IDocumentIntelligenceService
    {
        private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".png", ".jpg", ".jpeg", ".webp"
        };

        private static readonly Dictionary<string, string> FieldToProfileMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // Aadhaar Profile
            { "ApplicantAadhar", "profile_aadhaar" },
            { "CoApplicantAadhar", "profile_aadhaar" },
            { "SuretyAadhar", "profile_aadhaar" },

            // PAN Card Profile
            { "ApplicantPANCard", "profile_pan_card" },
            { "CoApplicantPANCard", "profile_pan_card" },
            { "SuretyPANCard", "profile_pan_card" },

            // Family / Ration Card Profile
            { "ApplicantFamilyCard", "profile_ration_card" },
            { "CoApplicantFamilyCard", "profile_ration_card" },

            // Voter ID Profile
            { "ApplicantVoterId", "profile_voter_id" },
            { "CoApplicantVoterId", "profile_voter_id" },

            // College & Institutional Profiles
            { "FeesStructure", "profile_fee_structure" },
            { "BonafideCertificate", "profile_bonafide" },
            { "ConfirmationAdmission", "profile_admission_letter" },

            // Academic Marksheets (also matched by prefix for EDUDocumentUpload-{Id})
            { "EDUDocumentUpload", "profile_marksheet" },

            // Surety & Financial Profiles
            { "SuretyPaySlip", "profile_salary_slip" },
            { "FixedDepositDocument", "profile_fixed_deposit" },
            { "CollateralSecurityDocument", "profile_property_deed" },
            { "InsuranceWithStudent", "profile_insurance_policy" },
            { "ParentAggrementExecuted", "profile_legal_agreement" }
        };

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<DocumentIntelligenceService> _logger;

        public DocumentIntelligenceService(
            HttpClient httpClient,
            IConfiguration config,
            ILogger<DocumentIntelligenceService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public string? ResolveProfileId(string? inputFieldName)
        {
            if (string.IsNullOrWhiteSpace(inputFieldName))
                return null;

            string trimmed = inputFieldName.Trim();
            if (FieldToProfileMap.TryGetValue(trimmed, out string? profileId))
                return profileId;

            if (trimmed.StartsWith("EDUDocumentUpload", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("EduDoc", StringComparison.OrdinalIgnoreCase))
            {
                return "profile_marksheet";
            }

            return null;
        }

        public async Task<DocumentValidationOutcome> ValidateDocumentAsync(
            IFormFile file,
            string inputFieldName,
            CancellationToken cancellationToken = default)
        {
            bool enabled = _config.GetValue<bool>("DocumentIntelligence:EnableValidation", true);
            if (!enabled)
            {
                return new DocumentValidationOutcome
                {
                    Attempted = false,
                    Status = "skipped",
                    Message = "AI document validation is disabled."
                };
            }

            string? profileId = ResolveProfileId(inputFieldName);
            if (string.IsNullOrWhiteSpace(profileId))
            {
                return new DocumentValidationOutcome
                {
                    Attempted = false,
                    Status = "skipped",
                    Message = "No AI validation profile assigned to this field."
                };
            }

            string ext = Path.GetExtension(file.FileName ?? string.Empty);
            if (!SupportedExtensions.Contains(ext))
            {
                return new DocumentValidationOutcome
                {
                    Attempted = false,
                    ProfileId = profileId,
                    Status = "manual_review",
                    Message = $"File format '{ext}' is not supported for automated AI inspection and will be reviewed manually."
                };
            }

            string? baseUrl = _config["DocumentIntelligence:BaseUrl"]?.TrimEnd('/');
            string? apiKey = _config["DocumentIntelligence:ApiKey"];
            string? tenantId = _config["DocumentIntelligence:TenantId"];
            string? llmApiKey = _config["DocumentIntelligence:LlmApiKey"];
            string? llmProvider = _config["DocumentIntelligence:LlmProvider"];
            string? llmModel = _config["DocumentIntelligence:LlmModel"];

            if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogWarning("DocumentIntelligence configuration is missing BaseUrl or ApiKey.");
                return new DocumentValidationOutcome
                {
                    Attempted = false,
                    ProfileId = profileId,
                    Status = "unavailable",
                    Message = "AI validation is not configured. Document saved for manual review."
                };
            }

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/documents/validate");
                request.Headers.Add("X-Document-Api-Key", apiKey);
                if (!string.IsNullOrWhiteSpace(tenantId))
                {
                    request.Headers.Add("X-Tenant-Id", tenantId);
                }
                if (!string.IsNullOrWhiteSpace(llmApiKey))
                {
                    request.Headers.Add("X-LLM-ApiKey", llmApiKey);
                }
                if (!string.IsNullOrWhiteSpace(llmProvider))
                {
                    request.Headers.Add("X-LLM-Provider", llmProvider);
                }
                if (!string.IsNullOrWhiteSpace(llmModel))
                {
                    request.Headers.Add("X-LLM-Model", llmModel);
                }

                using var content = new MultipartFormDataContent();
                await using var fileStream = file.OpenReadStream();
                using var streamContent = new StreamContent(fileStream);
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(ResolveContentType(file.ContentType, ext));

                content.Add(streamContent, "File", file.FileName ?? "document");
                content.Add(new StringContent(profileId), "ProfileId");
                request.Content = content;

                int timeoutSeconds = _config.GetValue<int>("DocumentIntelligence:TimeoutSeconds", 45);
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(TimeSpan.FromSeconds(Math.Clamp(timeoutSeconds, 5, 180)));

                using var response = await _httpClient.SendAsync(request, cts.Token);
                string responseBody = await response.Content.ReadAsStringAsync(cts.Token);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "DocumentIntelligence returned HTTP {StatusCode} for field {Field} ({ProfileId}): {Body}",
                        (int)response.StatusCode, inputFieldName, profileId, responseBody);

                    return new DocumentValidationOutcome
                    {
                        Attempted = true,
                        ProfileId = profileId,
                        Status = "unavailable",
                        Message = "AI validation service could not complete verification right now. Document saved for manual review."
                    };
                }

                var apiResult = JsonSerializer.Deserialize<DocIntelligenceApiResponse>(responseBody, JsonOptions);
                if (apiResult == null)
                {
                    return new DocumentValidationOutcome
                    {
                        Attempted = true,
                        ProfileId = profileId,
                        Status = "unavailable",
                        Message = "Unexpected response from AI validation service. Document saved for manual review."
                    };
                }

                bool blockOnInvalid = _config.GetValue<bool>("DocumentIntelligence:BlockOnInvalid", true);
                bool isInvalid = string.Equals(apiResult.Status, "invalid", StringComparison.OrdinalIgnoreCase)
                    || apiResult.IsValid == false;

                return new DocumentValidationOutcome
                {
                    Attempted = true,
                    ValidationId = apiResult.ValidationId ?? string.Empty,
                    ProfileId = profileId,
                    DocumentType = apiResult.DocumentType ?? string.Empty,
                    Status = string.IsNullOrWhiteSpace(apiResult.Status) ? "manual_review" : apiResult.Status,
                    IsValid = apiResult.IsValid,
                    Message = apiResult.Message ?? string.Empty,
                    ShouldBlockUpload = blockOnInvalid && isInvalid,
                    Checks = apiResult.Checks?.Select(c => new DocumentValidationCheckModel
                    {
                        RequirementId = c.RequirementId ?? string.Empty,
                        Status = c.Status ?? "uncertain",
                        Evidence = c.Evidence ?? string.Empty,
                        Confidence = c.Confidence,
                        Required = c.Required
                    }).ToList() ?? new List<DocumentValidationCheckModel>()
                };
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("DocumentIntelligence request timed out for field {Field} ({ProfileId}).", inputFieldName, profileId);
                return new DocumentValidationOutcome
                {
                    Attempted = true,
                    ProfileId = profileId,
                    Status = "unavailable",
                    Message = "AI validation timed out. Document saved for manual review."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling DocumentIntelligence API for field {Field} ({ProfileId}).", inputFieldName, profileId);
                return new DocumentValidationOutcome
                {
                    Attempted = true,
                    ProfileId = profileId,
                    Status = "unavailable",
                    Message = "AI validation service is currently unreachable. Document saved for manual review."
                };
            }
        }

        private static string ResolveContentType(string? requestContentType, string extension)
        {
            if (!string.IsNullOrWhiteSpace(requestContentType) &&
                !requestContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase))
            {
                return requestContentType;
            }

            return extension.ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }

        private sealed class DocIntelligenceApiResponse
        {
            [JsonPropertyName("validationId")]
            public string? ValidationId { get; set; }

            [JsonPropertyName("documentType")]
            public string? DocumentType { get; set; }

            [JsonPropertyName("status")]
            public string? Status { get; set; }

            [JsonPropertyName("isValid")]
            public bool? IsValid { get; set; }

            [JsonPropertyName("message")]
            public string? Message { get; set; }

            [JsonPropertyName("checks")]
            public List<DocIntelligenceCheckDto>? Checks { get; set; }
        }

        private sealed class DocIntelligenceCheckDto
        {
            [JsonPropertyName("requirementId")]
            public string? RequirementId { get; set; }

            [JsonPropertyName("status")]
            public string? Status { get; set; }

            [JsonPropertyName("evidence")]
            public string? Evidence { get; set; }

            [JsonPropertyName("confidence")]
            public double Confidence { get; set; }

            [JsonPropertyName("required")]
            public bool Required { get; set; }
        }
    }
}
