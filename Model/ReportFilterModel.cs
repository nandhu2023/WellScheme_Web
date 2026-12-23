using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;

namespace Model
{
    public class ReportFilterModel
    {

        [DisplayName("Financial year from")]
        public int? financialyearFrom { get; set; }

        [DisplayName("Financial year to")]
        public int? financialyearTo { get; set; }

        [DisplayName("District")]
        public List<int>? Districts { get; set; }
        [DisplayName("Community")]
        public List<int>? Communities { get; set; }
        [DisplayName("Scheme")]
        public List<int>? Schemes { get; set; }
        [DisplayName("Status")]
        public List<int>? Statuses { get; set; }
        [DisplayName("Bank")]
        public List<int>? Banks { get; set; }
        [DisplayName("Branch")]
        public List<int>? Branches { get; set; }
        [DisplayName("Report Selection")]
        public List<string>? ReportSelections { get; set; }
        [DisplayName("Report Output")]
        public string? ReportOutput { get; set; }
        [DisplayName("Amount Filter type")]
        public string? AmountFilterType { get; set; }

        public List<SelectListItem> FinancialyearsList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> DistrictList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> CommunityList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> SchemeList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> StatusList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> BankList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> BranchList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ReportList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ReportOutputList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> AmountFilterList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> FinancialyearFromList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> FinancialyearToList { get; set; } = new List<SelectListItem>();

    }


    public class ReportModel
    {
        public ReportFilterModel? ReportFilter { get; set; }
        public List<ReportApplicationInfoModel>? ApplicationInfoList { get; set; }
        public List<ReportApplicationDocumentModel>? ApplicationDocumentList { get; set; }
        public List<ReportSGHMembersModel>? ApplicationSGHMembersList { get; set; }
        public List<ReportApplicationStatusModel>? ApplicationStatusList { get; set; }
        public List<Report_LoanAmountDetailModel>? ReportEducations { get; set; }
        public List<ReportLoanInformationModel>? ReportLoanInformations { get; set; }
        public List<ReportLoanScheduleModel>? ReportLoanSchedules { get; set; }
        public List<ReportLoanRecoveryModel>? ReportLoanRecoveries { get; set; }
        public List<ReportEduLoanModel>? ReportEduLoans { get; set; }


    }

    public class ReportChartsModel
    {
        public BarChartModel? SchemeCountPlannedVSActual { get; set; }
        public BarChartModel? SchemeAmountPlannedVSActual { get; set; }
        public BarChartModel? SchemeAchievements { get; set; }
        public BarChartModel? SchemeCountByCommunity { get; set; }
        public BarChartModel? SchemeAmountByCommunity { get; set; }

        public BarChartModel? ApplicationCountBySchemeandFinYear { get; set; }
        public BarChartModel? ApplicationAmountBySchemeandFinYear { get; set; }

        public BarChartModel? AllAchemeApplicationByDistrict { get; set; }
        public BarChartModel? AllAchemeApplicationAmountByDistrict { get; set; }


        public PieChartModel? PieSchemeCountPlannedVSActual { get; set; }
        public PieChartModel? PieSchemeCountByCommunity { get; set; }
        public PieChartModel? PieSchemeCountByDistrict { get; set; }
        public PieChartModel? PieSchemeAmountByDistrict { get; set; }

        public BarChartModel? EduApplicationFeesVSLoanCounts { get; set; }
        public BarChartModel? EduApplicationFeesVSLoanAomunt { get; set; }
        public BarChartModel? EduApplicationScheduleVSRecovery { get; set; }

    }

    public class BarChartModel
    {
        public List<ChartSeriesModel>? ChartSeriesModel { get; set; }
        public List<string>? categories { get; set; }
    }
    public class PieChartModel
    {
        public List<long>? series { get; set; }
        public List<string>? labels { get; set; }
    }
    public class ChartSeriesModel
    {
        public string name { get; set; } = string.Empty;
        public List<long>? data { get; set; }
    }

    public class sample
    {
        public long count { get; set; }
        public int id { get; set; }
        public int year { get; set; }
        public string name { get; set; }
        public List<sample> samples { get; set; }
    }
}
