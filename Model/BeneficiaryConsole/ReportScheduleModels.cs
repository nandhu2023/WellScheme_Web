namespace Model.BeneficiaryConsole
{
    public sealed class ReportSchedulerOptions
    {
        public bool Enabled { get; set; } = true;
        public int PollIntervalSeconds { get; set; } = 60;
        public int MaxPdfRows { get; set; } = 2500;
    }

    public sealed class ReportScheduleFilterConfig
    {
        public List<string>? Districts { get; set; }
        public List<int>? SchemeIds { get; set; }
        public List<string>? ApplicationStatuses { get; set; }
        public string DuplicateFilter { get; set; } = "all";
        public string MissingFilter { get; set; } = "any";
        public string Membership { get; set; } = "active";
    }

    public sealed class ReportScheduleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsEnabled { get; set; } = true;
        public string ReportKind { get; set; } = "member_detail"; // member_detail | scheme_detail | summary
        public string? SummaryReportKey { get; set; }
        public string AttachmentFormat { get; set; } = "Excel"; // Excel | Pdf | Both
        public ReportScheduleFilterConfig Filters { get; set; } = new();
        public string DateWindowMode { get; set; } = "all"; // all | yesterday | last_7_days | last_30_days | current_fy
        public string Frequency { get; set; } = "Daily"; // Daily | Weekly | Monthly | IntervalMinutes
        public string RunTimeIst { get; set; } = "08:00";
        public int? DayOfWeek { get; set; }
        public int? DayOfMonth { get; set; }
        public int? IntervalMinutes { get; set; }
        public string RecipientMode { get; set; } = "ByRole"; // ByRole | SpecificUsers | CustomEmails
        public List<int> RoleIds { get; set; } = new();
        public List<int> UserIds { get; set; } = new();
        public string AdditionalEmailsCsv { get; set; } = string.Empty;
        public bool RespectOfficerScope { get; set; } = true;
        public bool SkipIfEmpty { get; set; }
        public DateTime NextRunUtc { get; set; }
        public DateTime? LastRunUtc { get; set; }
        public string NextRunIstDisplay { get; set; } = "\u2014";
        public string LastRunIstDisplay { get; set; } = "\u2014";
        public string LastStatus { get; set; } = "Pending";
        public string LastMessage { get; set; } = string.Empty;
        public string CadenceDisplay { get; set; } = string.Empty;
        public string ReportDisplay { get; set; } = string.Empty;
        public string RecipientSummary { get; set; } = string.Empty;
    }

    public sealed class ReportScheduleSaveRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsEnabled { get; set; } = true;
        public string ReportKind { get; set; } = "member_detail";
        public string? SummaryReportKey { get; set; }
        public string AttachmentFormat { get; set; } = "Excel";
        public ReportScheduleFilterConfig? Filters { get; set; }
        public string DateWindowMode { get; set; } = "all";
        public string Frequency { get; set; } = "Daily";
        public string RunTimeIst { get; set; } = "08:00";
        public int? DayOfWeek { get; set; }
        public int? DayOfMonth { get; set; }
        public int? IntervalMinutes { get; set; }
        public string RecipientMode { get; set; } = "ByRole";
        public List<int>? RoleIds { get; set; }
        public List<int>? UserIds { get; set; }
        public string? AdditionalEmailsCsv { get; set; }
        public bool RespectOfficerScope { get; set; } = true;
        public bool SkipIfEmpty { get; set; }
    }

    public sealed class ScheduleOfficerDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool IsSuperAdmin { get; set; }
        public string DistrictsCsv { get; set; } = string.Empty;
    }

    public sealed class ScheduleRoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public int ActiveOfficerCount { get; set; }
    }

    public sealed class ReportScheduleLogDto
    {
        public long Id { get; set; }
        public int ScheduleId { get; set; }
        public string RunBatchId { get; set; } = string.Empty;
        public int? OfficerUserId { get; set; }
        public string RecipientEmail { get; set; } = string.Empty;
        public string AttachmentFormat { get; set; } = string.Empty;
        public string AttachmentFileName { get; set; } = string.Empty;
        public int RowCount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string ExecutedIstDisplay { get; set; } = "\u2014";
    }

    public sealed class ReportScheduleLookupsDto
    {
        public List<ScheduleRoleDto> Roles { get; set; } = new();
        public List<ScheduleOfficerDto> Officers { get; set; } = new();
        public List<SummaryReportDefinitionDto> SummaryReports { get; set; } = new();
        public List<LookupOptionDto> Districts { get; set; } = new();
        public List<LookupOptionDto> Schemes { get; set; } = new();
        public List<LookupOptionDto> ApplicationStatuses { get; set; } = new();
    }
}
