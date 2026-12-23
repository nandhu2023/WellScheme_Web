using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DatatableModel
    {
    }
    public class DataTableAjaxPostModel
    {
        // properties are not capital due to json mapping
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public List<Column>? columns { get; set; }
        public Search? search { get; set; }
        public List<Order>? order { get; set; }


        public int UserId { get; set; }
        public int SchemeId { get; set; }
        public int DistrictId { get; set; }
        public int Status { get; set; }
        public bool IsExpired { get; set; }
        public string Year { get; set; } = string.Empty;
        public ReportFilterModel? reportFilterModel { get; set; }
    }

    public class Column
    {
        public string data { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public bool searchable { get; set; }
        public bool orderable { get; set; }
        public Search? search { get; set; }
    }

    public class Search
    {
        public string value { get; set; } = string.Empty;
        public string regex { get; set; } = string.Empty;
    }

    public class Order
    {
        public int column { get; set; }
        public string dir { get; set; } = string.Empty;
    }
    public class RegistrationFilterResponseModel<T>
    {
        public List<T>? Records { get; set; }
        public int TotalRecords { get; set; }
    }
    public class ReportDbFilterPagination
    {
        public ReportFilterModel? reportFilterModel { get; set; }
        public int Offset { get; set; }
        public int Next { get; set; }
        public string SearchString { get; set; } = string.Empty;
        public string OrderByColumn { get; set; } = string.Empty;
        public string OrderDirection { get; set; } = string.Empty;
    }

    public class CallletterDataTableAjaxPostModel
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public List<Column>? columns { get; set; }
        public Search? search { get; set; }
        public List<Order>? order { get; set; }


        public int Id { get; set; }
        public int UserId { get; set; }
        public int SchemeId { get; set; }
        public int DistrictId { get; set; }
        public bool IsForForm { get; set; }

        public int Status { get; set; }
        public bool IsExpired { get; set; }
        public string Year { get; set; } = string.Empty;
        public ReportFilterModel? reportFilterModel { get; set; }
    }

    public class ExtDistrictFilter
    {
        public string Id { get; set; } = "";   // "210"
        public string Code { get; set; } = "";   // "CBE"
        public string Name { get; set; } = "";   // "Coimbatore"
    }
    public class ExtSchemeSummaryModel
    {
        public string DistrictId { get; set; } = "";
        public string DistrictCode { get; set; } = "";
        public string DistrictName { get; set; } = "";
        public string DistrictNameTa { get; set; } = "";
        public string SchemeCode { get; set; } = "";
        public string SchemeName { get; set; } = "";
        public int TotalApplications { get; set; }
        public int SavedCount { get; set; }
        public int SubmittedCount { get; set; }      // = DM pending
        public int InProgressCount { get; set; }
        public int ForwardedCount { get; set; }
        public int SchemePaymentCount { get; set; }
        public int RejectedCount { get; set; }
        public int UnmappedCount { get; set; }       // must always be 0
    }
    public class ExtSchemeSummaryRequest
    {
        public int FinancialYearFrom { get; set; }        // 2025  (0 = all years)
        public int FinancialYearTo { get; set; }          // 2026  (0 => From + 1)
        public ExtDistrictFilter? District { get; set; }
        public string DistrictId { get; set; } = "";      // "207" or "" for all
        public bool IncludeApplications { get; set; }
    }
    public class ExtApplicationDetailsRequest
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; } = 10;
        public ExtDistrictFilter? District { get; set; }
        public string DistrictId { get; set; } = "";
        public string SchemeCode { get; set; } = "";
        public string StatusFilter { get; set; } = "";    // see mapping below
        public int FinancialYearFrom { get; set; }
        public int FinancialYearTo { get; set; }
        public Search? search { get; set; }
    }
    public class PublicReportFilterModel
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public string DistrictId { get; set; }
        public string StatusFilter { get; set; } // Pass "", "SAVED", "SUBMITTED", "DM_REVIEWED_ALL", etc.
        public Search? search { get; set; }
    }

    public class PublicDataTableAjaxPostModel
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public Search search { get; set; }
        public PublicReportFilterModel reportFilterModel { get; set; }
    }

    public class PublicReportApplicationInfoModel
    {
        public int SerialNo { get; set; }
        public string SchemeCode { get; set; }
        public string SchemeName { get; set; }
        public string ApplicationId { get; set; }
        public string ApplicationStatus { get; set; }
        public string SubmittedDate { get; set; }
        public string ApprovedDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string Mobile { get; set; }
        public string AlternateMobile { get; set; }
        public string MakkaludanMudhalvar { get; set; }
        public string EmailId { get; set; }
        public string Religion { get; set; }
        public string Community { get; set; }
        public string Caste { get; set; }
        public string Gender { get; set; }
        public string SchemeAppliedDistrict { get; set; }
        public string DateOfBirth { get; set; }
        public string Age { get; set; }
        public string EducationQualification { get; set; }
        public string EducationQualificationMajor { get; set; }
        public string IsApplicantMember { get; set; }
        public string OtherDepartmentName { get; set; }
        public string DifferentlyAbledDetails { get; set; }
        public string PastAssistanceFromTAHDCO { get; set; }
        public string PastTAHDCOAssistanceRefNo { get; set; }
        public string AddressStreet1 { get; set; }
        public string AddressStreet2 { get; set; }
        public string AddressVillageCity { get; set; }
        public string AddressDistrict { get; set; }
        public string AddressTaluk { get; set; }
        public string AddressPincode { get; set; }
        public string Location { get; set; }
        public string VillagePanchayatName { get; set; }
        public string Ward { get; set; }
        public string AssembleyConstitution { get; set; }
        public string Corporation { get; set; }
        public string AadhaarNumber { get; set; }
        public string FamilycardNumber { get; set; }
        public string VoterId { get; set; }
        public string ApplicantOccupation { get; set; }
        public string FamilyAnnualIncome { get; set; }
        public string LoanAmount { get; set; }
    }

}
