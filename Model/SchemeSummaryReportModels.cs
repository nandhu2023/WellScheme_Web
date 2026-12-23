using System;
using System.Collections.Generic;

namespace Model
{
    public class SchemeDistrictLimitModel
    {
        public int DistrictId { get; set; }
        public string District { get; set; } = string.Empty;
        public decimal Limit { get; set; }
    }

    public class SchemeLimitModel
    {
        public int SchemeId { get; set; }
        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public decimal OverAllLimit { get; set; }
        public decimal YearlyLimit { get; set; }
        public decimal SubsidyLimit { get; set; }
        public decimal SubsidyPerScheme { get; set; }
        public int MinimumNoOfMembers { get; set; }
        public int MaximumNoOfMembers { get; set; }
        public List<SchemeDistrictLimitModel> DistrictLimits { get; set; } = new List<SchemeDistrictLimitModel>();
    }

    public class SchemeApplicationSummaryModel
    {
        public string FinancialYear { get; set; } = string.Empty;
        public string PortalDepartment { get; set; } = string.Empty;
        public string SchemeCategory { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public int ApplicationCount { get; set; }
        public int SCCount { get; set; }
        public int STCount { get; set; }
        public int OtherCount { get; set; }
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public int TransgenderCount { get; set; }
        public string ApplicationStatus { get; set; } = string.Empty;
        public string PlannedAmount { get; set; } = string.Empty;
        public decimal DistributionAmount { get; set; }
        public string BalanceAmount { get; set; } = string.Empty;
        public string PlannedCount { get; set; } = string.Empty;
    }

    public class SchemeApplicationSummaryResponse
    {
        public List<SchemeApplicationSummaryModel> Records { get; set; } = new List<SchemeApplicationSummaryModel>();
        public SchemeApplicationSummaryModel Total { get; set; } = new SchemeApplicationSummaryModel();
        public List<SchemeLimitModel> SchemeLimits { get; set; } = new List<SchemeLimitModel>();
    }

    public class ExtSchemeSummaryApplicationModel
    {
        public string DistrictId { get; set; } = string.Empty;
        public string SchemeCode { get; set; } = string.Empty;
        public string BucketCode { get; set; } = "UNMAPPED";
        public string ApplicationId { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string TemporaryNumber { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public string ApplicationStatus { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string AlternateMobile { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public string AadhaarNumber { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Community { get; set; } = string.Empty;
        public string Caste { get; set; } = string.Empty;
        public string SchemeAppliedDistrict { get; set; } = string.Empty;
        public string AppliedOn { get; set; } = string.Empty;
        public string SubmittedOn { get; set; } = string.Empty;
        public string LoanAmount { get; set; } = string.Empty;
    }

    public class ExtSchemeSummaryResult
    {
        public List<ExtSchemeSummaryModel> Summary { get; set; } = new List<ExtSchemeSummaryModel>();
        public List<ExtSchemeSummaryApplicationModel> Applications { get; set; } = new List<ExtSchemeSummaryApplicationModel>();
    }
}
