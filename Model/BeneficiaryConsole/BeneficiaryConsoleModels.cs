namespace Model.BeneficiaryConsole
{
    public sealed class BeneficiaryConsoleOptions
    {
        public int CommandTimeoutSeconds { get; set; } = 60;
        public int CatalogCacheMinutes { get; set; } = 15;
        public int ReportCacheMinutes { get; set; } = 60;
        public int ReportFreshMinutes { get; set; } = 5;
        public int LookupCacheMinutes { get; set; } = 15;
        public int ScopeCacheMinutes { get; set; } = 5;
        public int MaxConcurrentExports { get; set; } = 2;
        public PrivacyOptions Privacy { get; set; } = new();
        public SchemeOverridesOptions SchemeOverrides { get; set; } = new();
    }

    public sealed class PrivacyOptions
    {
        public bool MaskAadhaar { get; set; } = true;
        public bool MaskPhoneInReports { get; set; } = true;
        public bool MaskBankAccount { get; set; } = true;
    }

    public sealed class SchemeOverridesOptions
    {
        public List<string> Include { get; set; } = new();
        public List<string> Exclude { get; set; } = new();
    }

    public sealed class ConsoleOfficerScope
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public bool IsSuperAdmin { get; set; }
        public bool IsUnrestrictedDistricts { get; set; }
        public bool IsUnrestrictedSchemes { get; set; }
        public bool IncludeUnassignedDistrictRecords { get; set; }
        public List<int> DistrictIds { get; set; } = new();
        public List<int> SchemeIds { get; set; } = new();
    }

    public sealed class LookupOptionDto
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string? Hint { get; set; }
        public int? Count { get; set; }
    }

    public sealed class DirectoryFilterOptionsDto
    {
        public List<LookupOptionDto> FinancialYears { get; set; } = new();
        public List<LookupOptionDto> Districts { get; set; } = new();
        public List<LookupOptionDto> ApplicationStatuses { get; set; } = new();
        public List<LookupOptionDto> StatusBuckets { get; set; } = new();
        public List<LookupOptionDto> Schemes { get; set; } = new();
        public List<LookupOptionDto> Genders { get; set; } = new();
        public List<LookupOptionDto> Communities { get; set; } = new();
        public List<LookupOptionDto> Castes { get; set; } = new();
    }

    public sealed class DirectorySearchRequest
    {
        public string? Query { get; set; }
        public string Scope { get; set; } = "member"; // member | shg | scheme
        public string StatusFilter { get; set; } = "all"; // all | active | inactive
        public List<int>? FinancialYears { get; set; }
        public List<string>? Districts { get; set; } // supports "WITHOUT_DISTRICT"
        public List<string>? ApplicationStatuses { get; set; }
        public List<int>? SchemeIds { get; set; }
        public string? SortColumn { get; set; }
        public string? SortDirection { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public sealed class DirectoryMemberRowDto
    {
        public int ApplicantId { get; set; }
        public int LatestMasterId { get; set; }
        public string MemberName { get; set; } = "\u2014";
        public string ApplicationNumber { get; set; } = "\u2014";
        public string TncwwbId { get; set; } = "\u2014";
        public string Mobile { get; set; } = "\u2014";
        public string Aadhaar { get; set; } = "\u2014";
        public int? Age { get; set; }
        public string Gender { get; set; } = "\u2014";
        public string Caste { get; set; } = "\u2014";
        public string District { get; set; } = "\u2014";
        public string LatestSchemeName { get; set; } = "\u2014";
        public string ApplicationStatus { get; set; } = "Not submitted";
        public string StatusBucket { get; set; } = string.Empty;
        public DateTime? RecordCreated { get; set; }
        public string RecordCreatedDisplay { get; set; } = "\u2014";
        public int SchemesCount { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDuplicate { get; set; }
        public string? MatchedBy { get; set; }
    }

    public sealed class DirectoryPagedResponse
    {
        public List<DirectoryMemberRowDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public bool IsBroadMatch { get; set; }
        public string SummaryText { get; set; } = string.Empty;
    }

    public sealed class MultiSearchTermDto
    {
        public string ValueSearched { get; set; } = string.Empty;
        public string ReadAs { get; set; } = string.Empty;
        public string Normalised { get; set; } = string.Empty;
        public int MatchCount { get; set; }
        public string ResultLabel { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? SuggestedRewrite { get; set; }
        public string? SharedIdentifierNote { get; set; }
        public bool NeedsAttention { get; set; }
        public List<DirectoryMemberRowDto> MatchedRecords { get; set; } = new();
    }

    public sealed class MultiSearchResponse
    {
        public int SearchedCount { get; set; }
        public int MatchedTermCount { get; set; }
        public int NotFoundCount { get; set; }
        public int AttentionCount { get; set; }
        public bool TruncatedToMax { get; set; }
        public string? TruncationMessage { get; set; }
        public List<DirectoryMemberRowDto> MemberMatches { get; set; } = new();
        public List<DetailedSchemeReportRowDto> SchemeMatches { get; set; } = new();
        public List<MultiSearchTermDto> Terms { get; set; } = new();
    }

    public sealed class DuplicateMatchDto
    {
        public int ApplicantId { get; set; }
        public int MasterId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string District { get; set; } = "\u2014";
        public string RegisteredDateDisplay { get; set; } = "\u2014";
        public string Status { get; set; } = string.Empty;
        public bool SameMobile { get; set; }
        public bool SameAadhaar { get; set; }
        public bool InOfficerScope { get; set; }
    }

    public sealed class DuplicatePanelResponse
    {
        public int ApplicantId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string MobileDisplay { get; set; } = "Not provided";
        public string AadhaarDisplay { get; set; } = "Not provided";
        public int MobileSharedCount { get; set; }
        public int AadhaarSharedCount { get; set; }
        public int TotalMatches { get; set; }
        public List<DuplicateMatchDto> Matches { get; set; } = new();
    }

    public sealed class ProfileFieldDto
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public sealed class ProfileApprovalMoveDto
    {
        public int Sequence { get; set; }
        public string FromStatus { get; set; } = "\u2014";
        public string ToStatus { get; set; } = "\u2014";
        public string Verdict { get; set; } = string.Empty;
        public string DateDisplay { get; set; } = "\u2014";
        public string ByUser { get; set; } = "\u2014";
        public string Reason { get; set; } = string.Empty;
        public bool IsBulk { get; set; }
    }

    public sealed class ProfileDocumentDto
    {
        public int DocId { get; set; }
        public int MasterId { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string SavedFileName { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public bool CanOpen { get; set; }
    }

    public sealed class ProfileApplicationDto
    {
        public int MasterId { get; set; }
        public int SchemeId { get; set; }
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeNameTa { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public bool IsDraft { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public string StatusBucket { get; set; } = string.Empty;
        public decimal? SchemeCost { get; set; }
        public string SchemeCostDisplay { get; set; } = "Not available";
        public string SubmittedDisplay { get; set; } = "\u2014";
        public List<ProfileDocumentDto> Documents { get; set; } = new();
        public List<ProfileApprovalMoveDto> ApprovalHistory { get; set; } = new();
    }

    public sealed class ProfileSchemeEligibilityDto
    {
        public int SchemeId { get; set; }
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeNameTa { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string AgeRange { get; set; } = "\u2014";
        public bool IsEligible { get; set; }
        public bool HasRule { get; set; }
        public List<string> CriteriaSummary { get; set; } = new();
        public string FailureReason { get; set; } = string.Empty;
    }

    public sealed class BeneficiaryProfileResponse
    {
        public int MasterId { get; set; }
        public int ApplicantId { get; set; }
        public int LatestMasterId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string District { get; set; } = "\u2014";
        public string PrimaryCode { get; set; } = "\u2014";
        public bool IsActive { get; set; } = true;
        public bool HasPhoto { get; set; }
        public List<ProfileFieldDto> MemberDetails { get; set; } = new();
        public List<ProfileFieldDto> ApplicationStatusCard { get; set; } = new();
        public List<ProfileFieldDto> AddressDetails { get; set; } = new();
        public List<ProfileFieldDto> BankDetails { get; set; } = new();
        public List<ProfileFieldDto> RecordsAndIds { get; set; } = new();
        public List<ProfileFieldDto> ApprovedBy { get; set; } = new();
        public List<ProfileDocumentDto> Documents { get; set; } = new();
        public int TotalDocumentCount { get; set; }
        public List<ProfileApplicationDto> Applications { get; set; } = new();
        public List<ProfileSchemeEligibilityDto> EligibleSchemes { get; set; } = new();
        public List<ProfileSchemeEligibilityDto> OtherSchemes { get; set; } = new();
        public List<string> Notes { get; set; } = new();
    }

    public sealed class SchemeCatalogueFilterRequest
    {
        public List<int>? FinancialYears { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public List<int>? GenderIds { get; set; }
        public List<string>? Districts { get; set; }
    }

    public sealed class SchemeCatalogueItemDto
    {
        public int SchemeId { get; set; }
        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeNameTa { get; set; } = string.Empty;
        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = "Other";
        public string GroupNameTa { get; set; } = string.Empty;
        public string AgeRange { get; set; } = "\u2014";
        public string AmountRange { get; set; } = "\u2014";
        public bool HasCommunityCost { get; set; }
        public string RuleStatus { get; set; } = "Active"; // Active | Inactive | No rule recorded
        public int AppliedCount { get; set; }
        public int ApprovedCount { get; set; }
        public decimal FundReleasedAmount { get; set; }
        public int FundReleasedCount { get; set; }
        public int PaymentPendingCount { get; set; }
        public decimal FundToBeReleasedAmount { get; set; }
        public int FundToBeReleasedCount { get; set; }
        public int PendingNoAmountCount { get; set; }
        public int EligibleCount { get; set; }
    }

    public sealed class SchemeGroupDto
    {
        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string GroupNameTa { get; set; } = string.Empty;
        public List<SchemeCatalogueItemDto> Schemes { get; set; } = new();
    }

    public sealed class SchemeCatalogueResponse
    {
        public List<SchemeGroupDto> Groups { get; set; } = new();
        public string PeriodNote { get; set; } = string.Empty;
        public bool Ready { get; set; } = true;
        public string? ProgressText { get; set; }
        public string? JobId { get; set; }
    }

    public sealed class CommunitySubsidyCellDto
    {
        public string CommunityName { get; set; } = string.Empty;
        public decimal? SubsidyCost { get; set; }
        public decimal? SubsidyPercentage { get; set; }
        public string DisplayValue { get; set; } = "\u2014";
        public bool DiffersFromUsual { get; set; }
    }

    public sealed class CommunitySubsidyMatrixDto
    {
        public int SchemeId { get; set; }
        public bool HasData { get; set; }
        public string UsualRateLabel { get; set; } = string.Empty;
        public List<string> Communities { get; set; } = new();
        public List<CommunitySubsidyCellDto> Cells { get; set; } = new();
    }

    public sealed class SchemeDrillDownRequest
    {
        public int SchemeId { get; set; }
        public string Kind { get; set; } = "applied"; // applied | eligible
        public string? Query { get; set; }
        public List<int>? FinancialYears { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public List<string>? Districts { get; set; }
        public List<int>? GenderIds { get; set; }
        public List<int>? CommunityIds { get; set; }
        public List<string>? StageBuckets { get; set; }
        public string? SortColumn { get; set; }
        public string? SortDirection { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public sealed class SchemeDrillDownRowDto
    {
        public int ApplicantId { get; set; }
        public int MasterId { get; set; }
        public string MemberName { get; set; } = "\u2014";
        public string ApplicationNumber { get; set; } = "\u2014";
        public int? Age { get; set; }
        public string District { get; set; } = "\u2014";
        public string Mobile { get; set; } = "\u2014";
        public string Aadhaar { get; set; } = "\u2014";
        public string Gender { get; set; } = "\u2014";
        public string Caste { get; set; } = "\u2014";
        public decimal? Cost { get; set; }
        public string CostDisplay { get; set; } = "\u2014";
        public string SubmittedDisplay { get; set; } = "\u2014";
        public string Status { get; set; } = "\u2014";
        public string StageBucket { get; set; } = "\u2014";
        public int SchemesCount { get; set; }
    }

    public sealed class SchemeDrillDownResponse
    {
        public int SchemeId { get; set; }
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeNameTa { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string RuleStatus { get; set; } = string.Empty;
        public int AppliedTotal { get; set; }
        public int EligibleTotal { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<SchemeDrillDownRowDto> Items { get; set; } = new();
    }

    public sealed class SummaryReportDefinitionDto
    {
        public string Key { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Footnote { get; set; } = string.Empty;
    }

    public sealed class SummaryReportRunRequest
    {
        public string ReportKey { get; set; } = string.Empty;
        public int? FinancialYear { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string Membership { get; set; } = "active"; // all | active | inactive
        public List<string>? Districts { get; set; }
    }

    public sealed class SummaryReportResultResponse
    {
        public string ReportKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string PeriodBasis { get; set; } = string.Empty;
        public string GeneratedAtIst { get; set; } = string.Empty;
        public string Footnote { get; set; } = string.Empty;
        public int PrimaryCount { get; set; }
        public List<string> Columns { get; set; } = new();
        public List<List<string>> Rows { get; set; } = new();
        public bool Ready { get; set; } = true;
        public string? JobId { get; set; }
        public string? StatusMessage { get; set; }
    }

    public sealed class DetailedReportRequest
    {
        public string ReportKind { get; set; } = "members"; // members | schemes
        public string? Query { get; set; }
        public List<string>? Districts { get; set; }
        public string? LocalBodyArea { get; set; } // Urban | Rural
        public string? UrbanBodyType { get; set; } // Corporation | Municipality | Town Panchayat
        public List<int>? BlockIds { get; set; }
        public List<int>? VillagePanchayatIds { get; set; }
        public List<int>? UrbanBodyIds { get; set; }
        public List<int>? SchemeIds { get; set; }
        public List<string>? ApplicationStatuses { get; set; }
        public List<int>? GenderIds { get; set; }
        public List<int>? CasteIds { get; set; }
        public string DuplicateFilter { get; set; } = "all"; // all | duplicates | non_duplicates
        public string MissingFilter { get; set; } = "any"; // any | missing_any | no_mobile | no_aadhaar | no_district | no_gender | no_local_body
        public List<int>? FinancialYears { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? SortColumn { get; set; }
        public string? SortDirection { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public sealed class DetailedMemberReportRowDto
    {
        public int ApplicantId { get; set; }
        public int LatestMasterId { get; set; }
        public string ApplicationNumber { get; set; } = "\u2014";
        public string MemberName { get; set; } = "\u2014";
        public string Mobile { get; set; } = "\u2014";
        public string Aadhaar { get; set; } = "\u2014";
        public string District { get; set; } = "\u2014";
        public int SchemesApplied { get; set; }
        public string ApplicationStatus { get; set; } = "\u2014";
        public string Caste { get; set; } = "\u2014";
        public string LocalBodyArea { get; set; } = "\u2014";
        public string LocalBodyName { get; set; } = "\u2014";
        public string CreatedDateDisplay { get; set; } = "\u2014";
        public DateTime? CreatedDate { get; set; }
        public bool IsDuplicate { get; set; }
    }

    public sealed class DetailedSchemeReportRowDto
    {
        public int ApplicantId { get; set; }
        public int MasterId { get; set; }
        public string ApplicationNumber { get; set; } = "\u2014";
        public string SchemeName { get; set; } = "\u2014";
        public string SchemeStatus { get; set; } = "\u2014";
        public string MemberName { get; set; } = "\u2014";
        public string Mobile { get; set; } = "\u2014";
        public string Aadhaar { get; set; } = "\u2014";
        public string District { get; set; } = "\u2014";
        public string CreatedDateDisplay { get; set; } = "\u2014";
        public DateTime? CreatedDate { get; set; }
        public decimal? SchemeCost { get; set; }
        public string SchemeCostDisplay { get; set; } = "Not available";
        public string? MatchedBy { get; set; }
    }

    public sealed class DetailedReportPagedResponse<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string LocalBodyHeading { get; set; } = "Name of Local Body";
    }

    public sealed class LocalBodyCascadeResponse
    {
        public List<LookupOptionDto> Areas { get; set; } = new();
        public List<LookupOptionDto> UrbanTypes { get; set; } = new();
        public List<LookupOptionDto> Blocks { get; set; } = new();
        public List<LookupOptionDto> VillagePanchayats { get; set; } = new();
        public List<LookupOptionDto> UrbanBodies { get; set; } = new();
    }

    public sealed class ConsoleExportRequest
    {
        public string Title { get; set; } = "Export";
        public string FileName { get; set; } = "export.xlsx";
        public List<string> Notes { get; set; } = new();
        public List<string> Columns { get; set; } = new();
        public List<List<string>> Rows { get; set; } = new();
    }
}
