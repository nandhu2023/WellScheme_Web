using DAL;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using Utils;
using Model.Master;
namespace BAL
{
    public class SettingsBAL
    {
        private readonly SettingsDAL _settingsDAL;
        private readonly SchemeDAL _schemeDAL;
        private readonly StatusDAL _statusDAL;
        private readonly int _currentUserId;
        public SettingsBAL(string connectionstring, int currentUserId)
        {
            _settingsDAL = new SettingsDAL(connectionstring, currentUserId);
            _schemeDAL = new SchemeDAL(connectionstring, currentUserId);
            _statusDAL = new StatusDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
        }

        #region Configuration
        public List<ConfigCategoryModel> GetCategoryList(int Id = 0, bool IsVisible = false, bool? IsChild = false)
        {
            return _settingsDAL.GetCategoryList(Id, IsVisible, IsChild);
        }
        public List<ConfigurationModel> GetConfigurationList(int Id = 0, int CategoryId = 0, int SchemeId = 0, bool IsGeneral = false)
        {
            return _settingsDAL.GetConfiguration(Id, CategoryId, SchemeId, IsGeneral);
        }
        public ConfigurationModel SetConfigurationFormData(ConfigurationModel model, int ConfigurationId = 0, bool setDropdownValues = false)
        {
            if (setDropdownValues)
            {
                model.CategoryList = GetCategorySelectList(IsVisible: true, IsChild: false);
                model.SchemeList = GetSchemeSelectList(includeGeneral: true);
            }
            if (ConfigurationId > 0)
            {
                List<ConfigurationModel> configurations = _settingsDAL.GetConfiguration(Id: ConfigurationId);
                if (configurations.Count > 0)
                {
                    model.Id = configurations[0].Id;
                    model.SchemeId = configurations[0].SchemeId;
                    model.CategoryId = configurations[0].CategoryId;
                    model.Value = configurations[0].Value;
                    model.Value_Ta = configurations[0].Value_Ta;
                    model.Code = configurations[0].Code;
                }
            }
            return model;
        }
        public int SaveConfiguration(ConfigurationModel model)
        {
            return _settingsDAL.SaveConfiguration(model);
        }
        public int DeleteConfiguration(int Id)
        {
            return _settingsDAL.DeleteConfiguration(Id);
        }
        public int GetCategoryIdByCode(string Code)
        {
            return _settingsDAL.GetCategoryIdByCode(Code);
        }
        public List<SelectListItem> GetParentGeneralConfigurationListByCode(string Code)
        {
            return _settingsDAL.GetParentGeneralConfigurationListByCode(Code);
        }
        public List<SelectListItem> GetSchemeSelectList(bool includeGeneral = false)
        {
            List<SelectListItem> selectList = new List<SelectListItem>() { new SelectListItem() { Text = "Select Scheme", Value = "" } };

            if (includeGeneral)
            {
                selectList.Add(new SelectListItem() { Text = "General", Value = "-2" });
            }

            List<ConfigSchemeModel> SchemeList = _schemeDAL.GetSchemeList();
            if (SchemeList.Count > 0)
            {
                selectList.AddRange(SchemeList.Select(x => new SelectListItem
                {
                    Text = x.SchemeName,
                    Value = x.Id.ToString()
                }).OrderBy(o => o.Text).ToList());
            }

            return selectList;
        }
        public List<SelectListItem> GetCategorySelectList(bool IsVisible = false, bool IsChild = false, bool IsGeneral = false)
        {
            List<SelectListItem> selectList = new List<SelectListItem>() { new SelectListItem() { Text = "Select Category", Value = "" } };
            List<ConfigCategoryModel> CategoryList = _settingsDAL.GetCategoryList(IsVisible: IsVisible, IsChild: IsChild);
            if (CategoryList.Count > 0)
            {
                selectList.AddRange(CategoryList.Where(c => c.IsGeneralCategory == IsGeneral).Select(x => new SelectListItem
                {
                    Text = x.Category,
                    Value = x.Id.ToString()
                }).OrderBy(o => o.Text).ToList());
            }
            return selectList;
        }
        public List<SelectListItem> GetCategorysParentConfigurationSelectList(int CategoryId, int SchemeId = 0)
        {
            List<SelectListItem> selectList = new List<SelectListItem>();

            List<ConfigCategoryModel> categoryList = _settingsDAL.GetCategoryList(CategoryId, true, true);
            if (categoryList?.Count > 0)
            {
                if (categoryList[0].ParentId > 0 && categoryList[0].IsChild == true && categoryList[0].IsDependent == false)
                {
                    List<ConfigurationModel> configurationList = _settingsDAL.GetConfiguration(CategoryId: categoryList[0].ParentId, SchemeId: SchemeId);

                    var parent = _settingsDAL.GetCategoryList(Id: categoryList[0].ParentId, true, null)?.FirstOrDefault() ?? new ConfigCategoryModel();
                    selectList.Add(new SelectListItem() { Text = "Select " + parent.Category, Value = "" });

                    if (configurationList?.Count > 0)
                    {
                        selectList.AddRange(configurationList.OrderBy(o => o.Value).Select(x => new SelectListItem
                        {
                            Text = x.Value,
                            Value = x.Id.ToString()
                        }).ToList());
                    }
                }
                else if (categoryList[0].ParentId > 0 && categoryList[0].IsChild == true && categoryList[0].IsDependent == true)
                {
                    List<DependentConfigurationModel> dependentConfigurationList = _settingsDAL.GetDependentConfiguration(CategoryId: categoryList[0].ParentId, SchemeId: SchemeId);

                    var parent = _settingsDAL.GetCategoryList(Id: categoryList[0].ParentId, true, null)?.FirstOrDefault() ?? new ConfigCategoryModel();
                    selectList.Add(new SelectListItem() { Text = "Select " + parent.Category, Value = "" });

                    if (dependentConfigurationList?.Count > 0)
                    {
                        selectList.AddRange(dependentConfigurationList.OrderBy(o => o.Value).Select(x => new SelectListItem
                        {
                            Text = x.Value,
                            Value = x.Id.ToString()
                        }).ToList());
                    }
                }
            }
            return selectList;
        }

        public bool CheckConfigurationDuplicatValue(int Id, int CategoryId, string Value, int SchemeId)
        {
            int existCount = _settingsDAL.CheckConfigurationDuplicatValue(Id, CategoryId, Value, SchemeId);
            if (existCount > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public bool CheckConfigurationDuplicatCode(int Id, int CategoryId, string Code, int SchemeId)
        {
            int existCount = _settingsDAL.CheckConfigurationDuplicatCode(Id, CategoryId, Code, SchemeId);
            if (existCount > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion Configuration

        #region Dependent Configuration
        public List<DependentConfigurationModel> GetDependentConfiguration(int Id = 0, int CategoryId = 0, int SchemeId = 0, int ConfigurationId = 0, bool IsGeneral = false)
        {
            return _settingsDAL.GetDependentConfiguration(Id, CategoryId, SchemeId, ConfigurationId, IsGeneral);
        }
        public DependentConfigurationModel SetDependentConfigurationFormData(DependentConfigurationModel model, int ConfigurationId = 0, bool setDropdownValues = false)
        {
            if (setDropdownValues)
            {
                model.CategoryList = GetCategorySelectList(IsVisible: true, IsChild: true);
                model.SchemeList = GetSchemeSelectList(includeGeneral: true);
            }
            if (ConfigurationId > 0)
            {
                List<DependentConfigurationModel> configurations = _settingsDAL.GetDependentConfiguration(Id: ConfigurationId);
                if (configurations.Count > 0)
                {
                    model.Id = configurations[0].Id;
                    model.SchemeId = configurations[0].SchemeId;
                    model.CategoryId = configurations[0].CategoryId;
                    model.ConfigurationId = configurations[0].ConfigurationId;
                    model.Value = configurations[0].Value;
                    model.Value_Ta = configurations[0].Value_Ta;
                    model.Code = configurations[0].Code;
                }
            }
            if (setDropdownValues && model.CategoryId > 0)
            {
                model.ConfigurationList = GetCategorysParentConfigurationSelectList(model.CategoryId);
            }
            else
            {
                model.ConfigurationList = new List<SelectListItem>();
            }
            return model;
        }
        public int SaveDependentConfiguration(DependentConfigurationModel model)
        {
            return _settingsDAL.SaveDependentConfiguration(model);
        }
        public int DeleteDependentConfiguration(int Id)
        {
            return _settingsDAL.DeleteDependentConfiguration(Id);
        }
        public ConfigCategoryModel LoadParentCategory(int CategoryId)
        {
            ConfigCategoryModel model = new ConfigCategoryModel();
            ConfigCategoryModel? category = _settingsDAL.GetCategoryList(Id: CategoryId, true, true)?.FirstOrDefault();

            if (category != null)
            {
                model = _settingsDAL.GetCategoryList(Id: category.ParentId, true, null)?.FirstOrDefault() ?? new ConfigCategoryModel();
            }

            return model;
        }
        public ConfigCategoryModel GetCategoryById(int CategoryId)
        {
            ConfigCategoryModel? category = _settingsDAL.GetCategoryList(Id: CategoryId, true, null)?.FirstOrDefault();
            if (category != null)
            {
                return category;
            }
            else
            {
                return new ConfigCategoryModel();
            }
        }
        public bool CheckDependentConfigurationDuplicatValue(int Id, int CategoryId, string Value, int ConfigurationId, int SchemeId)
        {
            int existCount = _settingsDAL.CheckDependentConfigurationDuplicatValue(Id, CategoryId, Value, ConfigurationId, SchemeId);
            if (existCount > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public bool CheckDependentConfigurationDuplicatCode(int Id, int CategoryId, string Code, int ConfigurationId, int SchemeId)
        {
            int existCount = _settingsDAL.CheckDependentConfigurationDuplicatCode(Id, CategoryId, Code, ConfigurationId, SchemeId);
            if (existCount > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion Dependent Configuration

        #region Document Configuration
        public DocumentConfigurationModel SetDocumentConfigurationFormData(int ConfigurationId = 0)
        {
            var model = _settingsDAL.GetDocumentConfiguration(Id: ConfigurationId);
            model.DocumentGroupList = new List<SelectListItem> {
                new SelectListItem { Text = "Select", Value = "" }, new SelectListItem { Text = "GENERAL", Value = "GENERAL" }
                                                                    , new SelectListItem { Text = "OTHERS", Value = "OTHERS" },
                                                                 new SelectListItem { Text = "SCHEME", Value = "SCHEME" },
                                                                    new SelectListItem { Text = "SHG Member", Value = "SHGMEMBER" }};
            return model;
        }
        public List<DocumentConfigurationModel> GetDocumentConfigurationList(int SchemeID)
        {
            return _settingsDAL.GetDocumentConfigurationList(SchemeID);
        }
        public int DeleteDocumentConfiguration(int Id)
        {
            return _settingsDAL.DeleteDocumentConfiguration(Id);
        }
        public int SaveDocumentConfiguration(DocumentConfigurationModel model)
        {
            return _settingsDAL.SaveDocumentConfiguration(model);
        }
        #endregion

        #region Documents

        public DocumentMapping GetDocumentMappingById(int ConfigurationId = 0)
        {
            var model = _settingsDAL.GetDocumentMappingById(Id: ConfigurationId);
            return model;
        }
        public int SaveDocumentMapping(DocumentMapping model)
        {
            return _settingsDAL.SaveDocumentMapping(model);
        }
        #endregion

        #region Eligibility
        public SchemeConfigurationModel GetSchemeConfigurationById(int id = 0)
        {
            var model = _settingsDAL.GetSchemeConfigurationById(id);

            model.IsAlreadyAvailedlist = new List<SelectListItem> {
                new SelectListItem { Text = "Select", Value = "" },
                new SelectListItem { Text = "YES", Value = "YES" },
                new SelectListItem { Text = "NO", Value = "NO" }
            };

            model.IsSanitaryWorkerSchemeList = new List<SelectListItem> {
                new SelectListItem { Text = "Select", Value = "" },
                new SelectListItem { Text = "YES", Value = "YES" },
                new SelectListItem { Text = "NO", Value = "NO" }
            };

            if (model != null && model.DistrictWiseLimits == null)
            {
                model.SchemeId = id;
                if (model.EligibilityDistrictList != null)
                {
                    model.DistrictWiseLimits = new List<DistrictWiseLimitModel>();
                    foreach (var item in model.EligibilityDistrictList)
                    {
                        model.DistrictWiseLimits.Add(new DistrictWiseLimitModel { DistrictID = Convert.ToInt32(item.Value), DistrictName = item.Text, Id = 0, Limit = 0, SchemeId = model.SchemeId });
                    }

                    model.DistrictWiseLimits = model.DistrictWiseLimits.OrderBy(x => x.DistrictName).ToList();
                }
            }
            return model;
        }
        public int SaveSchemeConfiguration(SchemeConfigurationModel model)
        {
            var res = _settingsDAL.SaveSchemeConfiguration(model);
            if (res > 0)
            {
                if (model != null && model.DistrictWiseLimits != null)
                {
                    foreach (var item in model.DistrictWiseLimits)
                    {
                        var rwes = _settingsDAL.SaveDistrictLimit(item);
                    }
                }
            }
            return res;
        }
        #endregion

        #region Role Privilege
        public RoleFormModel GetRolePrivilegeFormData(int SchemeId)
        {
            List<ConfigStatusModel> statusList = _statusDAL.GetStatusList(SchemeId);
            List<RoleModel> roleList = _settingsDAL.GetRoleList();

            RoleFormModel model = new RoleFormModel();
            model.Privillage = new List<RolePrivileagesModel>();
            model.SchemeId = SchemeId;
            model.StatusList = statusList;

            List<RolePrivileagesModel> savedPrivillages = _settingsDAL.GetSavedPrivilege(SchemeId: SchemeId);

            if (savedPrivillages.Count > 0)
            {
                foreach (var status in statusList)
                {
                    foreach (var role in roleList)
                    {
                        RolePrivileagesModel item = new RolePrivileagesModel();

                        item.SchemeId = SchemeId;
                        item.Status = status.StatusName;
                        item.StatusCode = status.StatusCode;
                        item.StatusId = status.Id;
                        item.RoleId = role.Id;
                        item.Role = role.RoleName;
                        item.Order = status.OrderNo;

                        RolePrivileagesModel? exist = savedPrivillages.Find(x => x.StatusId == status.Id && x.RoleId == role.Id);
                        if (exist != null)
                        {
                            item.Id = exist.Id;

                            item.CanCreate = exist.CanCreate;
                            item.CanUpdate = exist.CanUpdate;
                            item.CanView = exist.CanView;
                            item.CanDelete = exist.CanDelete;
                            item.CanApprove = exist.CanApprove;
                            item.CanGetMail = exist.CanGetMail;
                            item.CanGetSMS = exist.CanGetSMS;
                            item.CanMakePayment = exist.CanMakePayment;
                            item.CanReturn = exist.CanReturn;

                            item.CanEditForm3 = exist.CanEditForm3;
                            item.CanViewForm3 = exist.CanViewForm3;
                            item.CanEditUtilisationCertificate = exist.CanEditUtilisationCertificate;
                            item.CanViewUtilisationCertificate = exist.CanViewUtilisationCertificate;
                        }

                        model.Privillage.Add(item);
                    }
                }
            }
            else
            {
                foreach (var status in statusList)
                {
                    foreach (var role in roleList)
                    {
                        RolePrivileagesModel item = new RolePrivileagesModel();

                        item.SchemeId = SchemeId;
                        item.Status = status.StatusName;
                        item.StatusCode = status.StatusCode;
                        item.StatusId = status.Id;
                        item.RoleId = role.Id;
                        item.Role = role.RoleName;
                        item.Order = status.OrderNo;

                        model.Privillage.Add(item);
                    }
                }
            }

            List<RolePrivileagesModel> otherPrivileges = model.Privillage.Where(y => y.StatusCode == "REJECTED").OrderBy(x => x.Order).ToList();
            model.Privillage = model.Privillage.Where(y => y.StatusCode != "REJECTED").OrderBy(x => x.Order).ToList();
            model.Privillage.AddRange(otherPrivileges);

            return model;
        }
        public int SaveRolePrivileges(List<RolePrivileagesModel> privillages)
        {
            foreach (RolePrivileagesModel privilege in privillages)
            {
                _settingsDAL.SaveRolePrivileges(privilege);
            }
            return 1;
        }
        public List<UserRolePrivileagesModel> GetRolePrivilegeByUserId(int UserId)
        {
            return _settingsDAL.GetRolePrivilegeByUserId(UserId);
        }

        #endregion Role Privilege

        #region Bank/Branch
        public BranchConfigurationModel GetBranchInfo(int BranchId)
        {
            BranchConfigurationModel model = _settingsDAL.GetBranchInfo(BranchId);
            model.DistrictList = _statusDAL.Settings_GetDropdownListbyCode("DISTRICT", 0, 1, -2);
            return model;
        }
        public int SaveBankBranch(BranchConfigurationModel model)
        {
            return _settingsDAL.SaveBankBranch(model);
        }

        #endregion Bank/Branch

        #region Loan
        public List<LoanCalculationConfigurationModel> GetLoanCofigListBySchemeId(int schemeid)
        {
            return _settingsDAL.GetLoanCofigListBySchemeId(schemeid);
        }
        public LoanCalculationConfigurationModel GetLoanCofigurationById(int id, int schemeid)
        {
            List<LoanCalculationConfigurationModel> list = _settingsDAL.GetLoanCofigListBySchemeId(schemeid);
            LoanCalculationConfigurationModel? model = list.Where(x => x.Id == id).FirstOrDefault();
            if (model == null)
            {
                model = new LoanCalculationConfigurationModel();
            }
            model.CommunityList = _statusDAL.Settings_GetDropdownListbyCode("COMMUNITY", 0, 1, -2);
            return model ?? new LoanCalculationConfigurationModel();
        }
        public List<LoanCalculationConfigInRangeModel> GetLoanRangeCofigListByLoanCofigId(int configid)
        {
            return _settingsDAL.GetLoanRangeCofigListByLoanCofigId(configid);
        }
        public LoanCalculationConfigInRangeModel GetLoanRangeCofigbyId(int id, int configid, int schemeId)
        {
            List<LoanCalculationConfigInRangeModel> list = _settingsDAL.GetLoanRangeCofigListByLoanCofigId(configid);
            LoanCalculationConfigInRangeModel? model = list.Where(x => x.Id == id).FirstOrDefault();
            if (model == null)
            {
                model = new LoanCalculationConfigInRangeModel();
                model.LoanCalculationConfigurationId = configid;
            }
            var SchemeList = _schemeDAL.GetSchemeList(schemeId);
            model.SchemeCode = SchemeList?.Where(x => x.Id == schemeId)?.FirstOrDefault()?.SchemeCode ?? "";
            return model ?? new LoanCalculationConfigInRangeModel();
        }

        public int SaveLoanCofiguration(LoanCalculationConfigurationModel model)
        {
            return _settingsDAL.SaveLoanCofiguration(model);
        }
        public int SaveLoanCofigurationInRange(LoanCalculationConfigInRangeModel model)
        {
            return _settingsDAL.SaveLoanCofigurationInRange(model);
        }
        public int GetValidFromToExists(LoanCalculationConfigurationModel model)
        {
            return _settingsDAL.GetValidFromToExists(model);
        }
        public bool DeleteLoanDetails(int id, string type)
        {
            return _settingsDAL.DeleteLoanDetails(id, type);
        }
        public int GetValidRangeChoosen(int id, int configid, decimal from, decimal to, string gender)
        {
            return _settingsDAL.GetValidRangeChoosen(id, configid, from, to, gender);
        }

        public List<LoanOverallPlanTableModel> Get_LoanOverallPlanTable(int SchemeId)
        {
            string SchemeCode = _schemeDAL.GetSchemeCodeById(SchemeId);

            if (!string.IsNullOrEmpty(SchemeCode))
            {
                if (SchemeCode.Contains("NSFDC"))
                {
                    string SchemeCodeListString = "'NSFDC-TL','NSFDC-MCF','NSFDC-MSY','NSFDC-MAY','NSFDC-LVY','NSFDC-GBS','NSFDC-SUY','NSFDC-ELS'";
                    return _settingsDAL.Get_LoanOverallPlanTable(SchemeCodeListString);
                }
                else if (SchemeCode.Contains("NSKFDC"))
                {
                    string SchemeCodeListString = "'NSKFDC-MSY','NSKFDC-MAY','NSKFDC-MCF','NSKFDC-GTL','NSKFDC-EL','NSKFDC-SUY','NSKFDC-SPUC','NSKFDC-SPSRV','NSKFDC-SM','NSKFDC-GB','NSKFDC-SDT'";
                    return _settingsDAL.Get_LoanOverallPlanTable(SchemeCodeListString);
                }
                else if (SchemeCode.Contains("NSTFDC"))
                {
                    string SchemeCodeListString = "'NSTFDC-TL','NSTFDC-AMSY','NSTFDC-ASRY','NSTFDC-TFDES','NSTFDC-MCSFSGH'";
                    return _settingsDAL.Get_LoanOverallPlanTable(SchemeCodeListString);
                }
            }
            return new List<LoanOverallPlanTableModel>();
        }
        #endregion

        #region Scheme Group

        public List<SchemeGroupModel> GetSchemeGroupList(int groupId = 0, string groupCode = "")
        {
            return _settingsDAL.GetSchemeGroupList(groupId, groupCode);
        }
        public int SaveSchemeGroup(SchemeGroupModel model)
        {
            return _settingsDAL.SaveSchemeGroup(model);
        }
        public int DeleteSchemeGroup(string GroupCode)
        {
            return _settingsDAL.DeleteSchemeGroup(GroupCode);
        }
        public int CheckGroupNameExist(string GroupName, int GroupId)
        {
            return _settingsDAL.CheckGroupNameExist(GroupName, GroupId);
        }
        public int CheckGroupCodeExist(string GroupCode, int GroupId)
        {
            return _settingsDAL.CheckGroupCodeExist(GroupCode, GroupId);
        }

        public SchemeDetailFormModel GetSchemeDetailModel()
        {
            SchemeDetailFormModel model = new SchemeDetailFormModel();
            model.SchemeDetails = new List<SchemeDetailModel>();

            List<SchemeGroupModel> groupList = _settingsDAL.GetSchemeGroupList(0);

            if (groupList?.Count > 0)
            {
                model.GroupList = groupList.Select(x => new SelectListItem() { Text = x.GroupName, Value = x.GroupCode }).ToList();
            }

            List<SchemeDetailModel> schemeDetail = _settingsDAL.GetSchemeDetailList(0);
            List<ConfigSchemeModel> schemaList = _schemeDAL.GetSchemeList(0);

            if (schemaList?.Count > 0)
            {
                foreach (ConfigSchemeModel item in schemaList)
                {
                    SchemeDetailModel detail = schemeDetail.Find(x => x.SchemeCode == item.SchemeCode) ?? new SchemeDetailModel();
                    model.SchemeDetails.Add(new SchemeDetailModel()
                    {
                        SchemeDetailId = detail.SchemeDetailId,
                        GroupCode = detail.GroupCode,
                        SchemeCode = item.SchemeCode,
                        KeyFeature = detail.KeyFeature,
                        AmountAvail = detail.AmountAvail,
                        Subsidy = detail.Subsidy,
                        Interest = detail.Interest,
                        PaybackPeriod = detail.PaybackPeriod,
                        SchemeName = item.SchemeName,
                        SchemeName_Ta = item.SchemeName_Ta
                    });
                }
            }

            return model;
        }

        public void SaveSchemeDetailAndGroupMapping(SchemeDetailFormModel model)
        {
            if (model?.SchemeDetails?.Count > 0)
            {
                model?.SchemeDetails.ForEach(x =>
                {
                    _settingsDAL.SaveSchemeDetail(x);
                });
            }
        }

        public DashboardGroupModel GetGroupInfo()
        {
            DashboardGroupModel model = new DashboardGroupModel();

            model.SchemeGroup = _settingsDAL.GetSchemeGroupList(0);
            model.SchemeDetail = _settingsDAL.GetSchemeDetailList(0);

            return model;
        }

        #endregion Scheme Group

        public PaymentPrivillageModel GetPaymentPrivillages(int schemeId, int roleId)
        {
            return _settingsDAL.GetPaymentPrivillages(schemeId, roleId);
        }

        #region
        public InfographicModel GetInfographicsRecordByGroupId(int GroupId)
        {
            return _settingsDAL.GetInfographicsRecordByGroupId(GroupId);
        }
        public List<InfographicModel> GetInfographicsList()
        {
            List<InfographicModel> model = _settingsDAL.GetInfographicsList(0, 0);

            foreach (var item in model)
            {
                item.ChildNodeNames = string.Join(',', model.Where(x => x.ParentId == item.InfographicId).Select(x => x.NodeName).ToList());
                item.ParentNodeName = model.Where(x => x.InfographicId == item.ParentId)?.FirstOrDefault()?.NodeName ?? "";
            }

            return model;
        }
        public List<InfographicModel> GetInfographicsListByParentId(int parentId, bool isLeaf)
        {
            List<InfographicModel> list = null;
            if (isLeaf)
            {
                InfographicModel node = _settingsDAL.GetInfographicsList(parentId, 0)[0];
                List<SchemeDetailModel> schemeDetailList = _settingsDAL.GetSchemeDetailList(0);
                list = new List<InfographicModel>();
                node.SchemeIds?.ForEach(x =>
                {
                    if (!string.IsNullOrEmpty(x))
                    {
                        InfographicModel item = new InfographicModel();
                        item.schemeDetail = schemeDetailList.Find(y => y.SchemeId == Convert.ToInt32(x));
                        item.NodeName = item.schemeDetail?.SchemeCode ?? "";
                        item.ParentId = node.InfographicId;
                        item.ParentNodeName = node.NodeName;
                        item.IsSchemeNode = true;
                        item.SchemeId = item.schemeDetail?.SchemeId ?? 0;

                        list.Add(item);
                    }
                });
            }
            else
            {
                list = _settingsDAL.GetInfographicsList(0, parentId);
            }
            return list;
        }
        public InfographicModel GetInfographicsById(int Id)
        {
            InfographicModel model = _settingsDAL.GetInfographicsList(Id, 0)?.FirstOrDefault() ?? null;
            return model;
        }
        public int DeleteInfographicsById(int Id)
        {
            int model = _settingsDAL.DeleteInfographics(Id);
            return model;
        }
        public int InfographicSave(InfographicModel model)
        {
            return _settingsDAL.SaveInfographics(model);
        }
        public List<InfographicSchemeIdModel> GetAllInfographicRecords()
        {
            return _settingsDAL.GetAllInfographicRecords();
        }
        #endregion

        #region Common
        public DomainSubDomainModel GetDomainSubDomainByTrade(int tradeId)
        {
            return _settingsDAL.GetDomainSubDomainByTrade(tradeId);
        }

        public List<ConfigSchemeModel> GetSchemeList(int Id = 0)
        {
            return _schemeDAL.GetSchemeList(Id);
        }
        #endregion

        #region Subsidy Config
        public List<SchemeSubsidyConfigurationModel> GetSubsidyConfiguration(int schemeId, int communityId)
        {
            List<SchemeSubsidyConfigurationModel> model = _settingsDAL.GetSubsidyConfiguration(schemeId, communityId);
            return model;
        }
        public SchemeSubsidyConfigurationModel? GetSubsidyConfigurationById(int schemeId, int communityId)
        {
            List<SchemeSubsidyConfigurationModel> model = _settingsDAL.GetSubsidyConfiguration(schemeId, communityId);
            return model.Count > 0 ? model[0] : null;
        }
        public int SubsidyConfigurationSave(SchemeSubsidyConfigurationModel model)
        {
            return _settingsDAL.SubsidyConfigurationSave(model);
        }

        #endregion

        #region FTPS Configuration

        public List<FtpsConfigurationModel> GetFtpsList(int Id = 0)
        {
            return _settingsDAL.GetFtpsList(Id);
        }

        public int CreateAndUpdateFtps(FtpsConfigurationModel model)
        {
            return _settingsDAL.CreateAndUpdateFtps(model);
        }

        public bool DeleteFtps(int Id)
        {
            return _settingsDAL.DeleteFtps(Id);
        }


        #endregion

        #region General Configuration 
        public List<GeneralConfigurationModel> GetGeneralConfig()
        {
            return _settingsDAL.GetGeneralConfig();
        }
        public DistrictInfoModel GetDistrictInfo(int districtId)
        {
            return _settingsDAL.GetDistrictInfo(districtId);
        }
        public int SaveGeneralConfig(GeneralConfigurationModel model)
        {
            return _settingsDAL.SaveGeneralConfig(model);
        }
        public int SaveGeneralConfigByKey(string configKey, string configValue)
        {
            return _settingsDAL.SaveGeneralConfigByKey(configKey, configValue);
        }
        #endregion General Configuration 

        #region Help Document Configuration
        public int SaveHelpDocumentConfig(ConfigHelpDocumentModel model)
        {
            return _settingsDAL.SaveHelpDocumentConfig(model);
        }
        public bool DeleteHelpDocumentConfig(int Id)
        {
            return _settingsDAL.DeleteHelpDocumentConfig(Id);
        }
        public ConfigHelpDocumentViewModel GetHelpDocumentConfig(ConfigHelpDocumentModel model)
        {
            return _settingsDAL.GetHelpDocumentConfig(model);
        }
        #endregion Help Document Configuration

        #region Status Mapping
        public List<SchemeStatusMappingModel> GetAllStatusList(int schemeId)
        {
            return _settingsDAL.GetAllStatusList(schemeId);
        }
        public void Config_StatusMapping_Delete(List<SchemeStatusOrderSaveModel> list)
        {
            _settingsDAL.Config_StatusMapping_Delete(list);
        }
        public int Config_StatusMapping_Save(SchemeStatusOrderSaveModel model)
        {
            return _settingsDAL.Config_StatusMapping_Save(model);
        }
        #endregion Status Mapping

        //public List<SelectListItem> GetDistrictList()
        //{
        //    var districts = _settingsDAL.GetAllDistricts();
        //    return districts.Select(d => new SelectListItem
        //    {
        //        Value = d.DistrictId.ToString(),
        //        Text = d.DistrictName
        //    }).ToList();
        //}

        //public List<TalukModel> GetTaluksByDistrictId(int districtId)
        //{
        //    return _settingsDAL.GetTaluksByDistrictId(districtId);
        //}
    }
}
