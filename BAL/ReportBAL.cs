using DAL;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using System.Data;

namespace BAL
{
    public class ReportBAL
    {
        private readonly ReportDAL _reportDAL;
        private readonly int _currentUserId;
        private readonly UserDAL _userDAL;
        private readonly StatusDAL _statusDAL;
        private readonly SchemeDAL _schemeDAL;
        public ReportBAL(string connectionstring, int currentUserId)
        {
            _userDAL = new UserDAL(connectionstring, currentUserId);
            _reportDAL = new ReportDAL(connectionstring, currentUserId);
            _statusDAL = new StatusDAL(connectionstring, currentUserId);
            _schemeDAL = new SchemeDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
        }

        public ReportFilterModel GetReportFilters(int userid)
        {
            ReportFilterModel model = new ReportFilterModel();
            UserModel user = _userDAL.GetUser(userid);

            model.SchemeList = new List<SelectListItem>();
            if (user.Scheme_KeyValuePairs != null)
            {
                List<SelectListItem> schemeList = user.Scheme_KeyValuePairs.Select(x => new SelectListItem() { Text = x.String_Key, Value = x.Int_Value.ToString() }).OrderBy(o => o.Text).ToList();
                //model.SchemeList.Add(new SelectListItem() { Text = "Select Scheme", Value = "0" });
                model.SchemeList.AddRange(schemeList);
            }

            model.DistrictList = new List<SelectListItem>();
            if (user.District_KeyValuePairs != null)
            {
                model.DistrictList.AddRange(user.District_KeyValuePairs.Select(x => new SelectListItem() { Text = x.String_Key, Value = x.Int_Value.ToString() }));
                model.DistrictList = model.DistrictList.OrderBy(o => o.Text).ToList();
            }

            model.StatusList = new List<SelectListItem>();
            if (user.StatusList != null)
            {
                model.StatusList.AddRange(user.StatusList.Select(x => new SelectListItem() { Text = x.StatusName, Value = x.Id.ToString() }));
            }

            model.BankList = new List<SelectListItem>();
            if (user.BankList != null)
            {
                model.BankList.AddRange(user.BankList.Select(x => new SelectListItem() { Text = x.Text, Value = x.Value.ToString() }));
                model.BankList = model.BankList.OrderBy(o => o.Text).ToList();
            }

            model.BranchList = new List<SelectListItem>();
            if (user.BranchList != null)
            {
                model.BranchList.AddRange(user.BranchList.Select(x => new SelectListItem() { Text = x.Text, Value = x.Value.ToString() }));
            }

            model.FinancialyearsList = new List<SelectListItem>();

            int startyear = 2022;
            int currentyear = DateTime.Now.Year;
            for (int i = startyear; i <= currentyear; i++)
            {
                model.FinancialyearsList.Add(new SelectListItem() { Text = startyear.ToString() + " - " + (startyear + 1).ToString(), Value = startyear.ToString() });
            }
            model.CommunityList = _statusDAL.Settings_GetDropdownListbyCode("COMMUNITY", 0, 1, -2);
            model.CommunityList = model.CommunityList.Where(x => x.Value != "").ToList();

            model.ReportList = new List<SelectListItem>
            {
                new SelectListItem() { Text = "Application info", Value = "APPLICATION_INFO",Selected=true },
                new SelectListItem() { Text = "Application Documents", Value = "APPLICATION_DOCUMENTS"  },
                new SelectListItem() { Text = "Application Statuses", Value = "APPLICATION_STATUSES"},
                new SelectListItem() { Text = "Application SHG Members", Value = "APPLICATION_SHG_MEMBERS"},
                new SelectListItem() { Text = "Educational Fees and Loan", Value = "EDUCATIONAL_FEES_AND_LOAN"},
                new SelectListItem() { Text = BrandContext.ShortName + " Loan Information", Value = "TAHDCO_LOAN_INFORMATION"},
                new SelectListItem() { Text = "Loan Recovery - Schedules", Value = "LOAN_RECOVERY_SCHEDULES" },
                new SelectListItem() { Text = "Loan Recovery - Payments", Value = "LOAN_RECOVERY_PAYMENTS" },
                new SelectListItem() { Text = "UC Uploads", Value = "UC_UPLOADS" },
                new SelectListItem() { Text = "Form 3 Report", Value = "FORM_3_UPLOADS" },
            };

            model.ReportOutputList = new List<SelectListItem>
            {
                new SelectListItem() { Text = "Table", Value = "TABLE" },
                new SelectListItem() { Text = "Chart", Value = "CHART" },
            };
            model.AmountFilterList = new List<SelectListItem>
            {
                new SelectListItem() { Text = "Loan Amount", Value = "LOAN_AMOUNT" },
                new SelectListItem() { Text = "Subsidy Amount", Value = "SUBSIDY_AMOUNT" },
            };

            model.FinancialyearFromList = new List<SelectListItem>();
            int crtYear = DateTime.Today > new DateTime(DateTime.Now.Year, 3, 31) ? DateTime.Now.Year + 1 : DateTime.Now.Year;
            for (int i = 5; i > 0; i--)
            {
                model.FinancialyearFromList.Add(new SelectListItem() { Text = crtYear.ToString(), Value = crtYear.ToString() });
                crtYear--;
            }
            model.FinancialyearToList = model.FinancialyearFromList.OrderBy(x => x.Value).ToList();
            model.FinancialyearFromList = model.FinancialyearToList;
            return model;
        }

        public SchemeApplicationSummaryResponse SchemeApplicationSummary(ReportFilterModel filter)
        {
            List<SchemeApplicationSummaryModel> rows = _reportDAL.SchemeApplicationSummary(filter);

            SchemeApplicationSummaryModel total = new SchemeApplicationSummaryModel
            {
                FinancialYear = "TOTAL",
                ApplicationCount = rows.Sum(x => x.ApplicationCount),
                SCCount = rows.Sum(x => x.SCCount),
                STCount = rows.Sum(x => x.STCount),
                OtherCount = rows.Sum(x => x.OtherCount),
                MaleCount = rows.Sum(x => x.MaleCount),
                FemaleCount = rows.Sum(x => x.FemaleCount),
                TransgenderCount = rows.Sum(x => x.TransgenderCount),
                PlannedAmount = "-",
                DistributionAmount = rows.Sum(x => x.DistributionAmount),
                BalanceAmount = "-",
                PlannedCount = "-",
            };

            string schemeIds = filter?.Schemes != null ? string.Join(',', filter.Schemes) : "";
            List<SchemeLimitModel> schemeLimits = _reportDAL.GetSchemeLimits(schemeIds);

            return new SchemeApplicationSummaryResponse { Records = rows, Total = total, SchemeLimits = schemeLimits };
        }
        public ReportModel ApplicationInfo(ReportFilterModel modewl)
        {
            DateTime from = new DateTime(modewl.financialyearFrom ?? 0, 4, 1);
            DateTime to = new DateTime(modewl.financialyearTo + 1 ?? 0, 3, 31);
            string DistrictIds = modewl.Districts != null ? string.Join(',', modewl.Districts) : "";

            string StatusIds = "0";
            if (modewl.Statuses != null && modewl.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', modewl.Statuses);
            }
            string SchemeIds = "0";
            if (modewl.Schemes != null && modewl.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', modewl.Schemes);
            }
            string BankIds = modewl.Banks != null ? string.Join(',', modewl.Banks) : "";
            string BranchIds = modewl.Branches != null ? string.Join(',', modewl.Branches) : "";

            ReportModel model = new ReportModel();
            model.ReportFilter = modewl;
            if (model.ReportFilter.ReportOutput == "TABLE")
            {
                if ((model.ReportFilter.ReportSelections?.Contains("APPLICATION_INFO") ?? false))
                {
                    model.ApplicationInfoList = _reportDAL.ApplicationInfo(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
                if ((model.ReportFilter.ReportSelections?.Contains("APPLICATION_DOCUMENTS") ?? false))
                {
                    model.ApplicationDocumentList = _reportDAL.ApplicationDocuments(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
                if ((model.ReportFilter.ReportSelections?.Contains("APPLICATION_SHG_MEMBERS") ?? false))
                {
                    model.ApplicationSGHMembersList = _reportDAL.ApplicationSGHMembers(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
                if ((model.ReportFilter.ReportSelections?.Contains("APPLICATION_STATUSES") ?? false))
                {
                    model.ApplicationStatusList = _reportDAL.ApplicationStatus(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
                if ((model.ReportFilter.ReportSelections?.Contains("EDUCATIONAL_FEES_AND_LOAN") ?? false))
                {
                    model.ReportEducations = _reportDAL.GetReport_EducationFeesandLoan(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
                if ((model.ReportFilter.ReportSelections?.Contains("TAHDCO_LOAN_INFORMATION") ?? false))
                {
                    model.ReportLoanInformations = _reportDAL.LoanApplications(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
                if ((model.ReportFilter.ReportSelections?.Contains("LOAN_RECOVERY_SCHEDULES") ?? false))
                {
                    model.ReportLoanSchedules = _reportDAL.GetReport_Loan_schedules(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
                if ((model.ReportFilter.ReportSelections?.Contains("LOAN_RECOVERY_PAYMENTS") ?? false))
                {
                    model.ReportLoanRecoveries = _reportDAL.GetReportLoanRecoveries(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
                }
            }
            else
            {
                ChartDetails(modewl);
            }

            return model;
        }
        public RegistrationFilterResponseModel<ReportApplicationInfoModel> ApplicationInfo(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";
            var d = _reportDAL.GetReportGeneralConfiguration();
            var applicationlist = _reportDAL.ApplicationInfo2(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                    item.Form3Status = item.FORM3COUNT > 0 ? "YES" : "NO";
                    //if (d is not null && d.configValues is not null && d.dependentConfigValues is not null)
                    //{
                    //    var DifferentlyAbled = item.DifferentlyAbled.Split(",").ToList();
                    //    var EducationalQualificationMajor = item.EducationalQualificationMajor.Split(",").ToList();

                    //    item.Community = d.configValues.Where(x => x.Value == item.sgcasteId).FirstOrDefault()?.Text ?? "";
                    //    item.District = d.configValues.Where(x => x.Value == item.sgDistrictId).FirstOrDefault()?.Text ?? "";
                    //    item.Gender = d.configValues.Where(x => x.Value == item.sggenderId).FirstOrDefault()?.Text ?? "";
                    //    item.EducationalQualification = d.configValues.Where(x => x.Value == item.sgeducationalQualificationID).FirstOrDefault()?.Text ?? "";
                    //    item.NameOftheBank = d.configValues.Where(x => x.Value == item.scBankId).FirstOrDefault()?.Text ?? "";
                    //    item.LandDistrict = d.configValues.Where(x => x.Value == item.slOwnerDistrict).FirstOrDefault()?.Text ?? "";
                    //    item.DomainName = d.configValues.Where(x => x.Value == item.staDomainId).FirstOrDefault()?.Text ?? "";
                    //    item.LandClassification = d.configValues.Where(x => x.Value == item.slClassificationOfLandId).FirstOrDefault()?.Text ?? "";
                    //    item.DifferentlyAbled = string.Join(",", d.configValues.Where(x => DifferentlyAbled.Contains(x.Value)).Select(t => t.Text).ToList());

                    //    item.EducationalQualificationMajor = string.Join(",", d.dependentConfigValues.Where(x => EducationalQualificationMajor.Contains(x.Value)).Select(t => t.Text).ToList());
                    //    item.Taluk = d.dependentConfigValues.Where(x => x.Value == item.sgTalukId).FirstOrDefault()?.Text ?? "";
                    //    item.Caste = d.dependentConfigValues.Where(x => x.Value == item.sgSubCasteId).FirstOrDefault()?.Text ?? "";
                    //    item.Block = d.dependentConfigValues.Where(x => x.Value == item.sgBlockId).FirstOrDefault()?.Text ?? "";
                    //    item.VillagePanchayat = d.dependentConfigValues.Where(x => x.Value == item.sgVillagePanchayatId).FirstOrDefault()?.Text ?? "";
                    //    item.AssemblyConsitution = d.dependentConfigValues.Where(x => x.Value == item.sgAssemblyConstitutionId).FirstOrDefault()?.Text ?? "";
                    //    item.Municipality = d.dependentConfigValues.Where(x => x.Value == item.sgMunicipalityId).FirstOrDefault()?.Text ?? "";
                    //    item.Corporation = d.dependentConfigValues.Where(x => x.Value == item.sgCorporationId).FirstOrDefault()?.Text ?? "";
                    //    item.TownPanchayat = d.dependentConfigValues.Where(x => x.Value == item.sgTownPanchayatId).FirstOrDefault()?.Text ?? "";
                    //    item.NameOftheBranch = d.dependentConfigValues.Where(x => x.Value == item.scBranchId).FirstOrDefault()?.Text ?? "";
                    //    item.SubDomainName = d.dependentConfigValues.Where(x => x.Value == item.staSubDomainId).FirstOrDefault()?.Text ?? "";
                    //    item.Activity = d.dependentConfigValues.Where(x => x.Value == item.staActivityId).FirstOrDefault()?.Text ?? "";
                    //    item.LandTaluk = d.dependentConfigValues.Where(x => x.Value == item.slOwnerTaluk).FirstOrDefault()?.Text ?? "";
                    //}
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<ReportApplicationDocumentModel> ApplicationDocuments(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.ApplicationDocuments1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public DataTable ApplicationInfoforReport(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            return _reportDAL.ApplicationInfoforReport(model);
        }
        public List<ExportDumpModel> ExportDumpGet()
        {
            return _reportDAL.ExportDumpGet();
        }
        public int Export_Dump_Save(ExportDumpModel model)
        {
            return _reportDAL.Export_Dump_Save(model);
        }
        public RegistrationFilterResponseModel<ReportSGHMembersModel> ApplicationSGHMembers(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.ApplicationSGHMembers1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<ReportApplicationStatusModel> ApplicationStatus(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.ApplicationStatus1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<Report_LoanAmountDetailModel> EducationalFeesAndLoan(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.GetReport_EducationFeesandLoan1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<ReportLoanInformationModel> LoanInformation(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.LoanApplications1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<ReportLoanScheduleModel> LoanSchedules(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.GetReport_Loan_schedules1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<ReportLoanRecoveryModel> LoanPayments(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.GetReportLoanRecoveries1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<ReportUCModel> UCUploads(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.GetReportUCUploads1(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public RegistrationFilterResponseModel<ReportForm3Model> Form3regs(DataTableAjaxPostModel sd)
        {
            ReportDbFilterPagination model = new ReportDbFilterPagination();
            model.reportFilterModel = sd.reportFilterModel;
            model.Offset = sd.start;
            model.Next = sd.length;
            model.SearchString = sd.search?.value ?? "";

            var applicationlist = _reportDAL.GetReportForm31(model);
            if (applicationlist?.Records != null)
            {
                int offset = sd.start;
                foreach (var item in applicationlist?.Records)
                {
                    offset++;
                    item.SerialNo = offset;
                }
            }
            return applicationlist;
        }
        public ReportChartsModel ChartDetails(ReportFilterModel? modewl)
        {
            modewl ??= new ReportFilterModel();
            int defaultYear = DateTime.Now.Month >= 4 ? DateTime.Now.Year : DateTime.Now.Year - 1;
            int yearFrom = (modewl.financialyearFrom.HasValue && modewl.financialyearFrom.Value >= 1900 && modewl.financialyearFrom.Value <= 9998)
                ? modewl.financialyearFrom.Value : defaultYear;
            int yearTo = (modewl.financialyearTo.HasValue && modewl.financialyearTo.Value >= yearFrom && modewl.financialyearTo.Value <= 9998)
                ? modewl.financialyearTo.Value : yearFrom;
            modewl.financialyearFrom = yearFrom;
            modewl.financialyearTo = yearTo;

            DateTime from = new DateTime(yearFrom, 4, 1);
            DateTime to = new DateTime(yearTo + 1, 3, 31);
            string DistrictIds = modewl.Districts != null ? string.Join(',', modewl.Districts) : "";

            string StatusIds = "0";
            if (modewl.Statuses != null && modewl.Statuses.Count > 0)
            {
                StatusIds = string.Join(',', modewl.Statuses);
            }
            string SchemeIds = "0";
            if (modewl.Schemes != null && modewl.Schemes.Count > 0)
            {
                SchemeIds = string.Join(',', modewl.Schemes);
            }

            string BankIds = modewl.Banks != null ? string.Join(',', modewl.Banks) : "";
            string BranchIds = modewl.Branches != null ? string.Join(',', modewl.Branches) : "";

            ReportModel model = new ReportModel();
            model.ReportFilter = modewl;

            var details = _reportDAL.ChartDetails(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
            model.ReportLoanSchedules = _reportDAL.GetReport_Loan_schedules(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
            model.ReportLoanRecoveries = _reportDAL.GetReportLoanRecoveries(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);
            model.ReportEduLoans = _reportDAL.GetReport_EduChartDetails(from, to, DistrictIds, SchemeIds, StatusIds, BankIds, BranchIds);

            return getchartdatas(details, modewl, model);
        }
        private ReportChartsModel getchartdatas(List<ReportChartModel>? details, ReportFilterModel modewl, ReportModel reportmodel)
        {
            details ??= new List<ReportChartModel>();
            modewl.CommunityList = _statusDAL.Settings_GetDropdownListbyCode("COMMUNITY", 0, 1, -2);
            modewl.DistrictList = _statusDAL.Settings_GetDropdownListbyCode("DISTRICT", 0, 1, -2);
            modewl.SchemeList = _schemeDAL.GetSchemeSelectList();

            int yearFrom = (modewl.financialyearFrom.HasValue && modewl.financialyearFrom.Value >= 1900 && modewl.financialyearFrom.Value <= 9998)
                ? modewl.financialyearFrom.Value : DateTime.Now.Year;
            int yearTo = (modewl.financialyearTo.HasValue && modewl.financialyearTo.Value >= yearFrom && modewl.financialyearTo.Value <= 9998)
                ? modewl.financialyearTo.Value : yearFrom;

            DateTime from = new DateTime(yearFrom, 4, 1);
            DateTime to = new DateTime(yearTo + 1, 3, 31);

            var f = modewl.CommunityList.Where(x => (modewl.Communities != null && modewl.Communities.Count > 0) ? modewl.Communities.Contains(Convert.ToInt32(x.Value == "" ? 0 : x.Value))
                                                      : x.Value != "").ToList();
            var df = modewl.DistrictList.Where(x => (modewl.Districts != null && modewl.Districts.Count > 0) ? modewl.Districts.Contains(Convert.ToInt32(x.Value == "" ? 0 : x.Value))
                                                      : x.Value != "").ToList();
            var sch = modewl.Schemes != null ? modewl.SchemeList.Where(x => modewl.Schemes.Contains(Convert.ToInt32(x.Value == "" ? 0 : x.Value))).ToList() : new List<SelectListItem>();

            var educategories = new List<string> { "Fees", "Loan Requested" };

            ReportChartsModel model = new ReportChartsModel();

            List<long> countPlannedarrray = new List<long>();
            List<long> countactualarray = new List<long>();

            List<long> amountPlannedarrray = new List<long>();
            List<long> amountactualarray = new List<long>();

            List<long> acheivement = new List<long>();

            List<sample> coummunityCount = new List<sample>();
            List<sample> coummunityAmount = new List<sample>();


            List<long> Pieplannedcountarrray = new List<long>();
            List<long> PieschemeamountyCommunityarrray = new List<long>();


            List<sample> appCountbyDistroct = new List<sample>();
            List<sample> appAmountbyDistroct = new List<sample>();
            List<long> PieAmountbyDistrictarrray = new List<long>();
            List<long> PieschemeCountDistrictarrray = new List<long>();


            List<sample> ApplicationCountBySchemeandFinYeararrray = new List<sample>();
            List<sample> ApplicationAmountBySchemeandFinYeararrray = new List<sample>();

            List<sample> ApplicationCountBySchemebyDistrictandFinYeararrray = new List<sample>();
            List<sample> ApplicationAmountBySchemebyDistrictandFinYeararrray = new List<sample>();

            List<long> amountScheduledarrray = new List<long>();
            List<long> amountRepaidarray = new List<long>();

            List<string> categoires = new List<string>();
            List<int> years = new List<int>();

            for (int i = modewl.financialyearFrom ?? 0; i < modewl.financialyearTo; i++)
            {
                DateTime fromy = new DateTime(i, 4, 1);
                DateTime toy = new DateTime(i + 1, 3, 31);

                List<sample> wwf = new List<sample>();
                var Planneddata = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Id }).Select(cl => new
                {
                    YearlyLimit = cl.First().YearlyLimit,
                    cl.First().Id,
                }).ToList();
                var plannedyearly = Planneddata.Sum(s => s.YearlyLimit);
                countPlannedarrray.Add(Planneddata.Sum(s => s.YearlyLimit));
                var actualdata = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Id }).Select(cl => new
                {
                    actual = cl.Count(c => c.masterid > 0),
                    cl.First().Id,
                }).ToList();
                var actualyearly = actualdata.Sum(s => s.actual);
                countactualarray.Add(actualdata.Sum(s => s.actual));


                var scheduleddata = reportmodel?.ReportLoanSchedules?.Where(x => Convert.ToDateTime(x.Paid_date_and_time) >= fromy && Convert.ToDateTime(x.Paid_date_and_time) <= toy)
                .GroupBy(c => new { c.Master_Id }).Select(cl => new
                {
                    YearlyLimit = cl.Sum(x => Convert.ToDecimal(x.Total_Payment_Rs)),
                    cl.First().Master_Id,
                }).ToList();
                var scheduledyearly = scheduleddata?.Sum(s => s.YearlyLimit) ?? 0;
                amountScheduledarrray.Add((long)scheduledyearly);

                var paiddata = reportmodel?.ReportLoanRecoveries?.Where(x => Convert.ToDateTime(x.Paid_date_and_time) >= fromy && Convert.ToDateTime(x.Paid_date_and_time) <= toy)
                .GroupBy(c => new { c.Master_Id }).Select(cl => new
                {
                    YearlyLimit = cl.Sum(x => Convert.ToDecimal(x.Paid_Amount_Rs)),
                    cl.First().Master_Id,
                }).ToList();
                var paidyearly = paiddata?.Sum(s => s.YearlyLimit) ?? 0;
                amountRepaidarray.Add((long)paidyearly);

                var amountPlanneddata = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Id }).Select(cl => new
                {
                    YearlyLimit = cl.First().AmountLimit,
                    cl.First().Id,
                }).ToList();
                var amountactualdata = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).Sum(x => modewl.AmountFilterType == "LOAN_AMOUNT" ? x.LoanAmount : x.SubsidyAmount);
                long allottedtotal = Convert.ToInt64(amountPlanneddata.Sum(s => s.YearlyLimit));
                amountPlannedarrray.Add(allottedtotal);
                amountactualarray.Add(Convert.ToInt64(amountactualdata));


                if (plannedyearly == 0 || actualyearly == 0)
                {
                    acheivement.Add(0);
                }
                else
                {
                    acheivement.Add(Convert.ToInt64((amountactualdata / allottedtotal) * 100));
                }


                var Communitydata = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Communityid }).Select(cl => new
                {
                    count = cl.Count(c => c.masterid > 0),
                    id = cl.First().Communityid,
                    name = cl.First().Community,
                    year = i,
                }).ToList();
                Communitydata.ForEach(it =>
                {
                    coummunityCount.Add(new sample { count = it.count, id = it.id, name = it.name, year = it.year });
                });

                var Communityamountdata = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Communityid }).Select(cl => new
                {
                    count = cl.Sum(c => modewl.AmountFilterType == "LOAN_AMOUNT" ? c.LoanAmount : c.SubsidyAmount),
                    id = cl.First().Communityid,
                    name = cl.First().Community,
                    year = i,
                }).ToList();
                Communityamountdata.ForEach(it =>
                {
                    coummunityAmount.Add(new sample { count = Convert.ToInt64(it.count), id = it.id, name = it.name, year = it.year });
                });

                var appCountBydistrict = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Districtid }).Select(cl => new
                {
                    count = cl.Count(c => c.masterid > 0),
                    id = cl.First().Districtid,
                    name = cl.First().District,
                    year = i,
                }).ToList();
                appCountBydistrict.ForEach(it =>
                {
                    appCountbyDistroct.Add(new sample { count = Convert.ToInt64(it.count), id = it.id, name = it.name, year = it.year });
                });


                var appAmountBydistrict = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Districtid }).Select(cl => new
                {
                    count = cl.Sum(c => modewl.AmountFilterType == "LOAN_AMOUNT" ? c.LoanAmount : c.SubsidyAmount),
                    id = cl.First().Districtid,
                    name = cl.First().District,
                    year = i,
                }).ToList();
                appAmountBydistrict.ForEach(it =>
                {
                    appAmountbyDistroct.Add(new sample { count = Convert.ToInt64(it.count), id = it.id, name = it.name, year = it.year });
                });

                var appCountByScheme = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Id }).Select(cl => new
                {
                    count = cl.Count(c => c.masterid > 0),
                    id = cl.First().Id,
                    name = cl.First().SchemeName,
                    year = i,
                }).ToList();
                appCountByScheme.ForEach(it =>
                {
                    ApplicationCountBySchemeandFinYeararrray.Add(new sample { count = Convert.ToInt64(it.count), id = it.id, name = it.name, year = it.year });
                });

                var appAmountByScheme = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Id }).Select(cl => new
                {
                    count = cl.Sum(c => modewl.AmountFilterType == "LOAN_AMOUNT" ? c.LoanAmount : c.SubsidyAmount),
                    id = cl.First().Id,
                    name = cl.First().SchemeName,
                    year = i,
                }).ToList();
                appAmountByScheme.ForEach(it =>
                {
                    ApplicationAmountBySchemeandFinYeararrray.Add(new sample { count = Convert.ToInt64(it.count), id = it.id, name = it.name, year = it.year });
                });

                var appCountBySchemebydistrict = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Id, c.Districtid }).Select(cl => new
                {
                    count = cl.Count(c => c.masterid > 0),
                    id = cl.First().Id,
                    name = cl.First().SchemeName,
                    year = cl.First().Districtid,
                }).ToList();
                appCountBySchemebydistrict.ForEach(it =>
                {
                    ApplicationCountBySchemebyDistrictandFinYeararrray.Add(new sample { count = Convert.ToInt64(it.count), id = it.id, name = it.name, year = it.year });
                });

                var appAmountBySchemebydistrict = details.Where(x => x.CreatedDate >= fromy && x.CreatedDate <= toy).GroupBy(c => new { c.Id, c.Districtid }).Select(cl => new
                {
                    count = cl.Sum(c => modewl.AmountFilterType == "LOAN_AMOUNT" ? c.LoanAmount : c.SubsidyAmount),
                    id = cl.First().Id,
                    name = cl.First().SchemeName,
                    year = cl.First().Districtid,
                }).ToList();
                appAmountBySchemebydistrict.ForEach(it =>
                {
                    ApplicationAmountBySchemebyDistrictandFinYeararrray.Add(new sample { count = Convert.ToInt64(it.count), id = it.id, name = it.name, year = it.year });
                });


                years.Add(i);
                categoires.Add(i.ToString() + " - " + (i + 1).ToString());
            }
            #region done

            // SchemeCountPlannedVSActual
            BarChartModel SchemeCountPlannedVSActual = new BarChartModel();
            List<ChartSeriesModel> chartSeries = new List<ChartSeriesModel>
            {
                new ChartSeriesModel { name = "Planned", data = countPlannedarrray },
                new ChartSeriesModel { name = "Actual", data = countactualarray }
            };
            SchemeCountPlannedVSActual.ChartSeriesModel = chartSeries;
            SchemeCountPlannedVSActual.categories = categoires;
            model.SchemeCountPlannedVSActual = SchemeCountPlannedVSActual;


            // SchemeCountPlannedVSActual
            BarChartModel eduCountscheduledVSActual = new BarChartModel();
            List<ChartSeriesModel> charteduSeries = new List<ChartSeriesModel>
            {
                new ChartSeriesModel { name = "Planned", data = amountScheduledarrray },
                new ChartSeriesModel { name = "Actual", data = amountRepaidarray }
            };
            eduCountscheduledVSActual.ChartSeriesModel = charteduSeries;
            eduCountscheduledVSActual.categories = categoires;
            model.EduApplicationScheduleVSRecovery = eduCountscheduledVSActual;


            // SchemeAmountPlannedVSActual
            BarChartModel SchemeAmountPlannedVSActual = new BarChartModel();
            List<ChartSeriesModel> chartSeriesSchemeAmountPlannedVSActual = new List<ChartSeriesModel>
            {
                new ChartSeriesModel { name = "Planned", data = amountPlannedarrray },
                new ChartSeriesModel { name = "Actual", data = amountactualarray }
            };
            SchemeAmountPlannedVSActual.ChartSeriesModel = chartSeriesSchemeAmountPlannedVSActual;
            SchemeAmountPlannedVSActual.categories = categoires;
            model.SchemeAmountPlannedVSActual = SchemeAmountPlannedVSActual;

            //SchemeAchievement
            BarChartModel SchemeAchievement = new BarChartModel();
            List<ChartSeriesModel> chartSeriesSchemeAchievements = new List<ChartSeriesModel>
            {
                new ChartSeriesModel { name = "Achievements", data = acheivement },
            };
            SchemeAchievement.ChartSeriesModel = chartSeriesSchemeAchievements;
            SchemeAchievement.categories = categoires;
            model.SchemeAchievements = SchemeAchievement;
            #endregion

            //Communitycount
            BarChartModel Communitycount = new BarChartModel();
            List<ChartSeriesModel> chartSeriesCommunitycounts = new List<ChartSeriesModel>();
            f.ForEach(item =>
            {
                List<long> communcount = new List<long>();
                years.ForEach(s =>
                {
                    communcount.Add(coummunityCount.Where(c => c.year == s && c.id == Convert.ToInt32(item.Value)).Sum(x => x.count));
                });
                chartSeriesCommunitycounts.Add(new ChartSeriesModel { name = item.Text, data = communcount });
            });
            Communitycount.ChartSeriesModel = chartSeriesCommunitycounts;
            Communitycount.categories = categoires;
            model.SchemeCountByCommunity = Communitycount;

            //Communityamount
            BarChartModel Communityamount = new BarChartModel();
            List<ChartSeriesModel> chartSeriesCommunityamount = new List<ChartSeriesModel>();
            f.ForEach(item =>
            {
                List<long> communcount = new List<long>();
                years.ForEach(s =>
                {
                    communcount.Add(coummunityAmount.Where(c => c.year == s && c.id == Convert.ToInt32(item.Value)).Sum(x => x.count));
                });
                chartSeriesCommunityamount.Add(new ChartSeriesModel { name = item.Text, data = communcount });
            });
            Communityamount.ChartSeriesModel = chartSeriesCommunityamount;
            Communityamount.categories = categoires;
            model.SchemeAmountByCommunity = Communityamount;


            BarChartModel AppCountbyScheme = new BarChartModel();
            List<ChartSeriesModel> chartSeriesAppCountbyScheme = new List<ChartSeriesModel>();
            years.ForEach(item =>
            {
                List<long> communcount = new List<long>();
                sch.ForEach(s =>
                {
                    communcount.Add(Convert.ToInt64(ApplicationCountBySchemeandFinYeararrray.Where(c => c.year == item && c.id == Convert.ToInt32(s.Value)).FirstOrDefault()?.count));
                });
                chartSeriesAppCountbyScheme.Add(new ChartSeriesModel { name = item.ToString() + " - " + (item + 1).ToString(), data = communcount });
            });
            AppCountbyScheme.ChartSeriesModel = chartSeriesAppCountbyScheme;
            AppCountbyScheme.categories = sch.Select(c => c.Text).ToList();
            model.ApplicationCountBySchemeandFinYear = AppCountbyScheme;


            BarChartModel AppAmountbyScheme = new BarChartModel();
            List<ChartSeriesModel> chartSeriesAppAmountbyScheme = new List<ChartSeriesModel>();
            years.ForEach(item =>
            {
                List<long> communcount = new List<long>();
                sch.ForEach(s =>
                {
                    communcount.Add(Convert.ToInt64(ApplicationAmountBySchemeandFinYeararrray.Where(c => c.year == item && c.id == Convert.ToInt32(s.Value)).FirstOrDefault()?.count));
                });
                chartSeriesAppAmountbyScheme.Add(new ChartSeriesModel { name = item.ToString() + " - " + (item + 1).ToString(), data = communcount });
            });
            AppAmountbyScheme.ChartSeriesModel = chartSeriesAppAmountbyScheme;
            AppAmountbyScheme.categories = sch.Select(c => c.Text).ToList();
            model.ApplicationAmountBySchemeandFinYear = AppAmountbyScheme;


            BarChartModel AppCountbySchemebyDistrict = new BarChartModel();
            List<ChartSeriesModel> chartSeriesAppCountbySchemebydistrict = new List<ChartSeriesModel>();

            sch.ForEach(item =>
            {
                List<long> communcount = new List<long>();
                df.ForEach(s =>
                {
                    communcount.Add(Convert.ToInt64(ApplicationCountBySchemebyDistrictandFinYeararrray.Where(c => c.year == Convert.ToInt32(s.Value) && c.id == Convert.ToInt32(item.Value)).FirstOrDefault()?.count));
                });
                chartSeriesAppCountbySchemebydistrict.Add(new ChartSeriesModel { name = item.Text, data = communcount });
            });
            AppCountbySchemebyDistrict.ChartSeriesModel = chartSeriesAppCountbySchemebydistrict;
            AppCountbySchemebyDistrict.categories = df.Select(c => c.Text).ToList();
            model.AllAchemeApplicationByDistrict = AppCountbySchemebyDistrict;

            BarChartModel AppAmountbySchemebyDistrict = new BarChartModel();
            List<ChartSeriesModel> chartSeriesAppAmountbySchemebyDistrict = new List<ChartSeriesModel>();

            sch.ForEach(item =>
            {
                List<long> communcount = new List<long>();
                df.ForEach(s =>
                {
                    communcount.Add(Convert.ToInt64(ApplicationAmountBySchemebyDistrictandFinYeararrray.Where(c => c.year == Convert.ToInt32(s.Value) && c.id == Convert.ToInt32(item.Value)).FirstOrDefault()?.count));
                });
                chartSeriesAppAmountbySchemebyDistrict.Add(new ChartSeriesModel { name = item.Text, data = communcount });
            });
            AppAmountbySchemebyDistrict.ChartSeriesModel = chartSeriesAppAmountbySchemebyDistrict;
            AppAmountbySchemebyDistrict.categories = df.Select(c => c.Text).ToList();
            model.AllAchemeApplicationAmountByDistrict = AppAmountbySchemebyDistrict;


            //PieSchemeCountPlannedVSActual
            PieChartModel PieSchemeCountPlannedVSActual = new PieChartModel();
            PieSchemeCountPlannedVSActual.series = new List<long> { countPlannedarrray.Sum(), countactualarray.Sum() };
            PieSchemeCountPlannedVSActual.labels = new List<string> { "Planned", "Actual" };
            model.PieSchemeCountPlannedVSActual = PieSchemeCountPlannedVSActual;


            //PieSchemeCountPlannedVSActual
            PieChartModel PieSchemecountByCommunity = new PieChartModel();
            PieSchemecountByCommunity.series = new List<long>();
            PieSchemecountByCommunity.labels = new List<string>();
            f.ForEach(item =>
            {
                PieSchemecountByCommunity.series?.Add(coummunityCount.Where(x => x.id == Convert.ToInt32(item.Value)).Sum(x => x.count));
                PieSchemecountByCommunity.labels?.Add(item.Text);
            });
            model.PieSchemeCountByCommunity = PieSchemecountByCommunity;


            //PieSchemeCountPlannedVSActual
            PieChartModel PieSchemecountBydistrict = new PieChartModel();
            PieSchemecountBydistrict.series = new List<long>();
            PieSchemecountBydistrict.labels = new List<string>();
            df.ForEach(item =>
            {
                PieSchemecountBydistrict.series?.Add(appCountbyDistroct.Where(x => x.id == Convert.ToInt32(item.Value)).Sum(x => x.count));
                PieSchemecountBydistrict.labels?.Add(item.Text);
            });
            model.PieSchemeCountByDistrict = PieSchemecountBydistrict;


            //PieSchemeCountPlannedVSActual
            PieChartModel PieSchemeAmountBydistrict = new PieChartModel();
            PieSchemeAmountBydistrict.series = new List<long>();
            PieSchemeAmountBydistrict.labels = new List<string>();
            df.ForEach(item =>
            {
                PieSchemeAmountBydistrict.series?.Add(appAmountbyDistroct.Where(x => x.id == Convert.ToInt32(item.Value)).Sum(x => x.count));
                PieSchemeAmountBydistrict.labels?.Add(item.Text);
            });
            model.PieSchemeAmountByDistrict = PieSchemeAmountBydistrict;


            BarChartModel AppEduCountbyScheme = new BarChartModel();
            List<ChartSeriesModel> chartSeriesAppEduCountbyScheme = new List<ChartSeriesModel>();
            var eduyears = new List<string> { "Year 1", "Year 2", "Year 3", "Year 4", "Year 5", "Year 6" };
            educategories.ForEach(dt =>
            {
                List<long> communcount = new List<long>();
                eduyears.ForEach(item =>
                {
                    if (dt == "Fees")
                    {
                        communcount.Add(Convert.ToInt64(reportmodel?.ReportEduLoans?.Where(c => c.Particulars == item && c.Fees > 0).Count()));
                    }
                    else
                    {
                        communcount.Add(Convert.ToInt64(reportmodel?.ReportEduLoans?.Where(c => c.Particulars == item && c.Loan > 0).Count()));
                    }

                });
                chartSeriesAppEduCountbyScheme.Add(new ChartSeriesModel { name = dt.ToString(), data = communcount });
            });
            AppEduCountbyScheme.ChartSeriesModel = chartSeriesAppEduCountbyScheme;
            AppEduCountbyScheme.categories = eduyears;
            model.EduApplicationFeesVSLoanCounts = AppEduCountbyScheme;


            BarChartModel AppEduAmountbyScheme = new BarChartModel();
            List<ChartSeriesModel> chartSeriesAppEduAmountbyScheme = new List<ChartSeriesModel>();
            educategories.ForEach(dt =>
            {
                List<long> communcount = new List<long>();
                eduyears.ForEach(item =>
                {
                    if (dt == "Fees")
                    {
                        communcount.Add(Convert.ToInt64(reportmodel?.ReportEduLoans?.Where(c => c.Particulars == item && c.Fees > 0)?.Select(y => y.Fees)?.Sum()));
                    }
                    else
                    {
                        communcount.Add(Convert.ToInt64(reportmodel?.ReportEduLoans?.Where(c => c.Particulars == item && c.Loan > 0)?.Select(y => y.Loan)?.Sum()));
                    }

                });
                chartSeriesAppEduAmountbyScheme.Add(new ChartSeriesModel { name = dt.ToString(), data = communcount });
            });
            AppEduAmountbyScheme.ChartSeriesModel = chartSeriesAppEduAmountbyScheme;
            AppEduAmountbyScheme.categories = eduyears;
            model.EduApplicationFeesVSLoanAomunt = AppEduAmountbyScheme;



            return model;
        }

        public List<ExtSchemeSummaryModel> ExtGetSchemeSummary(ExtSchemeSummaryRequest req)
            => _reportDAL.ExtGetSchemeSummary(req);
        public ExtSchemeSummaryResult ExtGetSchemeSummaryFull(ExtSchemeSummaryRequest req)
    => _reportDAL.ExtGetSchemeSummaryFull(req);


        public RegistrationFilterResponseModel<PublicReportApplicationInfoModel> ExtGetApplicationDetails(
            ExtApplicationDetailsRequest req)
            => _reportDAL.ExtGetApplicationDetails(req);

        public RegistrationFilterResponseModel<SFDBBeneficiaryModel> ExtGetSFDBBeneficiaries(
    ExtSFDBBeneficiaryRequest req)
        {
            req ??= new ExtSFDBBeneficiaryRequest();

            return _reportDAL.ExtGetSFDBBeneficiaries(req);
        }
    }
}
