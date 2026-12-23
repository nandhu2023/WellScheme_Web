using DAL;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using System.Reflection;

namespace BAL
{
    public class SchemeBAL
    {
        private readonly SettingsDAL _settingsDAL;
        private readonly SchemeDAL _schemeDAL;
        private readonly StatusDAL _statusDAL;
        private readonly int _currentUserId;
        public SchemeBAL(string connectionstring, int currentUserId)
        {
            _settingsDAL = new SettingsDAL(connectionstring, currentUserId);
            _schemeDAL = new SchemeDAL(connectionstring, currentUserId);
            _statusDAL = new StatusDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
        }

        public SchemeRecordCountModel GetSchemeCount(int SchemeId, int UserId, int DistrictId, string Year, List<int> SchemeIds)
        {
            if (SchemeId == 0)
            {
                SchemeRecordCountModel model = new SchemeRecordCountModel();
                model.RecordCount = new List<RecordCount>();

                List<RecordCount> TempRecordCount = new List<RecordCount>();

                //model.RecordCount = _schemeDAL.GetSchemeCount(SchemeId == 0 ? SchemeIds : new List<int> { SchemeId }, UserId, DistrictId, Year)?.RecordCount?
                //    .GroupBy(l => l.StatusId)?
                //    .Select(cl => new RecordCount()
                //    {
                //        StatusId = cl.Key,
                //        Count = cl.Sum(c => c.Count),
                //        StatusCode = cl.First().StatusCode,
                //        Status = cl.First().Status,
                //        StatusTa = cl.First().StatusTa,
                //        Order = cl.First().Order,
                //    }).ToList();

                //model?.RecordCount?.OrderBy(x => x.Order);

                {
                    SchemeRecordCountModel tempCount = _schemeDAL.GetSchemeCount(SchemeId == 0 ? SchemeIds : new List<int> { SchemeId }, UserId, DistrictId, Year);
                    if (tempCount.RecordCount != null && tempCount.RecordCount.Count > 0)
                    {
                        TempRecordCount.AddRange(tempCount.RecordCount);
                    }
                }

                model.RecordCount = TempRecordCount
                    .GroupBy(l => l.StatusId)
                    .Select(cl => new RecordCount()
                    {
                        StatusId = cl.Key,
                        Count = cl.Sum(c => c.Count),
                        StatusCode = cl.First().StatusCode,
                        Status = cl.First().Status,
                        StatusTa = cl.First().StatusTa,
                        Order = cl.First().Order,
                    }).ToList();

                model.RecordCount.OrderBy(x => x.Order);

                return model;
            }
            else
            {
                return _schemeDAL.GetSchemeCount(SchemeId == 0 ? SchemeIds : new List<int> { SchemeId }, UserId, DistrictId, Year);
            }
        }

        public SchemeRecordCountModel GetSchemeCountNew(int SchemeId, int DistrictId, string Year, UserPrivillageInfoModel privillage)
        {
            List<int> schemeIds = new List<int>();
            List<int> districtIds = new List<int>();
            List<string> statusCodes = new List<string>();
            if (SchemeId > 0)
            {
                statusCodes = privillage.Privillage.Where(y => y.StatusCode != null && y.CanView == true && y.SchemeId == SchemeId)?.OrderBy(o => o.SortOrder)?.Select(x => x.StatusCode ?? "")?.Distinct()?.ToList() ?? new List<string>();
            }
            else
            {
                statusCodes = privillage.Privillage.Where(y => y.StatusCode != null && y.CanView == true)?.OrderBy(o => o.SortOrder)?.Select(x => x.StatusCode ?? "")?.Distinct()?.ToList() ?? new List<string>();
            }

            if (statusCodes.Contains("REJECTED"))
            {
                statusCodes = statusCodes.Where(x => x != "REJECTED").ToList();
                statusCodes.Add("REJECTED");
            }

            if (SchemeId > 0)
            {
                schemeIds.Add(SchemeId);
            }
            else
            {
                schemeIds = privillage.SchemesIds ?? new List<int>();
            }

            if (DistrictId > 0)
            {
                districtIds.Add(DistrictId);
            }
            else
            {
                districtIds = privillage.DistrictsIds ?? new List<int>();
            }
            List<RecordCountNew> GetSchemeCountNew = _schemeDAL.GetSchemeCountNew(schemeIds, districtIds, statusCodes, Year, privillage.RoleId, privillage.UserId);

            SchemeRecordCountModel model = new SchemeRecordCountModel();
            model.RecordCount = new List<RecordCount>();

            foreach (string statusCode in statusCodes)
            {
                int count = GetSchemeCountNew.Where(x => x.StatusCode == statusCode)?.Sum(y => y.Count) ?? 0;
                var status = privillage.Privillage.Find(x => x.StatusCode == statusCode);
                if (status != null)
                {

                    model.RecordCount.Add(new RecordCount()
                    {
                        Count = count,
                        StatusCode = statusCode,
                        Status = status.StatusName ?? "",
                        StatusId = status.StatusId,
                    });
                }
            }

            return model;
        }

        public List<SchemeViewModel> GetSchemeRecordList(int SchemeId, int UserId, int DistrictId, string Year, int StatusId, List<int> SchemeIds, string ApplicationNumber, bool IsExpired = false)
        {
            List<SchemeViewModel> list = new List<SchemeViewModel>();
            List<SelectListItem> districtList = _settingsDAL.GetParentGeneralConfigurationListByCode("DISTRICT");

            //if (SchemeId == 0)
            //{
            //    foreach (int _schemeId in SchemeIds)
            //    {
            //        List<SchemeViewModel> tempList = _schemeDAL.GetSchemeRecordList(_schemeId, UserId, DistrictId, Year, StatusId, ApplicationNumber, IsExpired);
            //        if (tempList.Count > 0)
            //        {
            //            Console.WriteLine(_schemeId + " - " + tempList.Count);
            //            list.AddRange(tempList);
            //        }
            //    }
            //}
            //else
            //{
            //    list.AddRange(_schemeDAL.GetSchemeRecordList(SchemeId, UserId, DistrictId, Year, StatusId, ApplicationNumber, IsExpired));
            //}

            list.AddRange(_schemeDAL.GetSchemeRecordList(SchemeId == 0 ? SchemeIds : new List<int> { SchemeId }, UserId, DistrictId, Year, StatusId, ApplicationNumber, IsExpired));
            list.ForEach(x =>
            {
                x.DistrictName = districtList.Find(k => k.Value == x.DistrictId.ToString())?.Text ?? "";
            });

            return list;
        }

        public RegistrationFilterResponseModel<SchemeViewModel> GetSchemeRecordList1(DataTableAjaxPostModel sd, UserPrivillageInfoModel privillage)
        {
            return _schemeDAL.GetSchemeRecordList1(sd, privillage);
        }

        public List<ApplicationSubsidyDetailModel> GetSchemeModifiedList(int SchemeId, int DistrictId, DateTime from, DateTime to, int StatusId)
        {
            return _schemeDAL.GetSchemeModifiedList(SchemeId, DistrictId, from, to, StatusId);
        }

        public List<ApplicationInterestSubsidyModel> GetInterestSubsidyList(int SchemeId, int DistrictId, DateTime from, DateTime to, int StatusId)
        {
            return _schemeDAL.GetInterestSubsidyList(SchemeId, DistrictId, from, to, StatusId);
        }

        public ApplicationInterestSubsidyModel GetInterestSubsidyById(int MasterId)
        {
            ApplicationInterestSubsidyModel model = _schemeDAL.GetInterestSubsidyById(MasterId);

            model.BranchSelectList = new List<SelectListItem>();
            if (!string.IsNullOrWhiteSpace(model.SI_Bank) && Convert.ToInt32(model.SI_Bank) > 0)
            {
                model.BranchSelectList = _statusDAL.Settings_GetBankBranchDropdownListbyCode("BRANCH", Convert.ToInt32(model.SI_Bank), 1, -2, 0);
            }
            else
            {
                model.BranchSelectList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }
            return model;
        }

        public int SaveInterestSubsidyDetails(ApplicationInterestSubsidyModel model)
        {
            return _schemeDAL.SaveInterestSubsidyDetails(model);
        }

        public List<SchemeViewModel> GetSchemeRecordByNumber(string ApplicationNumber = "", string MobileNumber = "")
        {
            return _schemeDAL.GetSchemeRecordByNumber(ApplicationNumber, MobileNumber);
        }

        public List<SelectListItem> GetSchemeSelectList()
        {
            return _schemeDAL.GetSchemeSelectList();
        }

        public void SavePaymentLog(string ResponseString, string PaymentStatus, int ApplicantId)
        {
            _schemeDAL.SavePaymentLog(ResponseString, PaymentStatus, ApplicantId);
        }

        public List<ApplicationListModel> GetApplications(string number, string name, string status)
        {
            return _schemeDAL.GetApplications(number, name, status);
        }

    }
}
