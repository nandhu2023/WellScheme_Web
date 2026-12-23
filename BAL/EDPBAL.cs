using DAL;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Model.Master;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using Model.Master;
namespace BAL
{
    public class EDPBAL
    {
        private readonly EDPDAL _edpDAL;
        private readonly string _connectionString;
        private readonly int _currentUserId;
        private readonly SchemeDAL _schemeDAL;
        private readonly StatusDAL _statusDAL;
        private readonly SettingsDAL _settingsDAL;
        private readonly UserDAL _userDAL;
        private readonly LoanDAL loanDAL;
        public EDPBAL(string connectionstring, int currentUserId)
        {
            _connectionString = connectionstring;  // ✅ Save it here
            _currentUserId = currentUserId;

            _edpDAL = new EDPDAL(connectionstring, currentUserId);
            _schemeDAL = new SchemeDAL(connectionstring, currentUserId);
            _statusDAL = new StatusDAL(connectionstring, currentUserId);
            _userDAL = new UserDAL(connectionstring, currentUserId);
            _settingsDAL = new SettingsDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
            loanDAL = new LoanDAL(connectionstring, currentUserId);
        }
        public EDPViewModel GetEDPDetailsById(int id)
        {
            return _edpDAL.GetEDPDetailsById(id);
        }
        public int SaveTnegaRequestLog(esevairefModel model)
        {
            return _edpDAL.SaveTnegaRequestLog(model);
        }
        public EsevaResponseModel ProcessPayment(esevairefModel model)
        {
            return _edpDAL.ProcessPaymentEseva(model);
        }

        public EDPModel GetEDPDetailsById(EDPModel model, string AppNumber)
        {
            var models = _edpDAL.GetEDPDetailsById(model, AppNumber);

            if (model.MasterDetails?.Id != null && model.MasterDetails.SchemeCode == "NSES")
            {
                if (models.EDUModel.Id == 0)
                {
                    models.EDUModel = _edpDAL.CreateEDURecord(model.MasterDetails.Id);
                }

                models.EDUModel.EducationDocumentList = _edpDAL.Scheme_Get_EDU_Documents_Record(model.MasterDetails.Id);

                if (models.EDUModel.EducationDocumentList?.Count == 0)
                {
                    models.EDUModel.EducationDocumentList = _edpDAL.Create_EDU_Documents_Record(model.MasterDetails.Id);
                }

                int TempMasterId = 0;
                if (model.MasterDetails.IsParentCopy)
                {
                    TempMasterId = model.MasterDetails.Id * -1;
                }
                else
                {
                    TempMasterId = model.MasterDetails.Id;
                }

                models.EDUModel.LoanAmountDetail = _edpDAL.Get_EDU_Loan_Amount_Detail(TempMasterId);

                if (model.MasterDetails.IsParentCopy)
                {
                    //models.EDUModel.LoanAmountDetail.Clear();

                    model.EDUModel.FeesStructure_FileExtention = "";
                    model.EDUModel.FeesStructure_Original_FileName = "";
                    model.EDUModel.FeesStructure_Saved_FileName = "";

                    model.EDUModel.LoanRequired_FileExtention = "";
                    model.EDUModel.LoanRequired_Original_FileName = "";
                    model.EDUModel.LoanRequired_Saved_FileName = "";
                }

                if (models.EDUModel.LoanAmountDetail?.Count == 0)
                {
                    List<EDULoanAmountDetailModel> list = new List<EDULoanAmountDetailModel>() { new EDULoanAmountDetailModel() { MasterId = TempMasterId } };

                    bool res = _edpDAL.Save_EDU_Loan_Amount_Detail(list);
                    if (res)
                    {
                        models.EDUModel.LoanAmountDetail = _edpDAL.Get_EDU_Loan_Amount_Detail(TempMasterId);
                    }
                }
            }

            if (models != null && models.Scheme_GeneralDetails != null)
            {
                if (models.Scheme_ApprovalDetails == null)
                {
                    models.Scheme_ApprovalDetails = new Scheme_ApprovalDetails();
                }

                StatusModel CurrentStatus = _statusDAL.GetStatusByCode(models.MasterDetails.StatusCode);
                List<SelectListItem> ReasonSelectList = _settingsDAL.GetParentGeneralConfigurationListByCode("REASON");

                models.Scheme_ApprovalDetails.CurrentStatus = CurrentStatus.StatusName;
                models.Scheme_ApprovalDetails.ReasonList = new List<SelectListItem>() { new SelectListItem() { Text = "Select", Value = "" } };
                models.Scheme_ApprovalDetails.ReasonList.AddRange(ReasonSelectList);

                LoadDropdownData(models);
                var list = model.Scheme_DocumentDetailList.DocumentTypeList;
                var DocumentMapping = model.Scheme_DocumentDetailList.DocumentMapping;
                if (model.Scheme_DocumentDetailList != null && model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList != null && DocumentMapping != null)
                {
                    int idec = 0;
                    foreach (var item in model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList)
                    {
                        item.Index = idec;
                        var de = DocumentMapping.Where(x => x.DocumentCategory == item.DocumentCategoryId).FirstOrDefault();
                        if (de != null)
                        {
                            if (item.DocumentTypeList == null)
                            {
                                List<SelectListItem> selectLists = list.Where(x => de.AcceptedDocuments.Contains(Convert.ToInt32(x.Value == "" ? 0 : x.Value))).ToList();
                                item.DocumentTypeList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                                item.DocumentTypeList.AddRange(selectLists);
                            }
                        }
                        idec = idec + 1;
                    }
                }


            }

            if (models?.Scheme_GeneralDetails?.DifferentialAbilityList != null)
            {
                SelectListItem? na = models?.Scheme_GeneralDetails?.DifferentialAbilityList.Find(x => x.Text.Contains("NA", StringComparison.CurrentCultureIgnoreCase) || x.Text.Contains("Not", StringComparison.CurrentCultureIgnoreCase) || x.Text.Contains("No", StringComparison.CurrentCultureIgnoreCase));
                if (na != null)
                {
                    models?.Scheme_GeneralDetails?.DifferentialAbilityList.Remove(na);
                    models?.Scheme_GeneralDetails?.DifferentialAbilityList.Insert(0, na);
                }
            }

            return models;
        }

        public async Task<Scheme_MasterDetails> GetMasterDetails(int MasterId)
        {
            return await _edpDAL.GetMasterDetails(MasterId);
        }
        public int checkApplicationDuplicate(Guid validationChck)
        {
            return _edpDAL.checkApplicationDuplicate(validationChck);
        }
        public int checkApprovalDuplicate(Guid validationChck)
        {
            return _edpDAL.checkApprovalDuplicate(validationChck);
        }

        public async Task<Scheme_MasterDetails> SaveEDPDetails(EDPModel model, int roleId)
        {
            int masterid = 0;
            List<string> NSFDC_schemes = new List<string> { "NSFDC-TL", "NSFDC-MCF", "NSFDC-MSY", "NSFDC-MAY", "NSFDC-LVY", "NSFDC-GBS", "NSFDC-SUY", "NSFDC-ELS" };
            List<string> NSKFDC_schemes = new List<string> { "NSKFDC-MSY", "NSKFDC-MAY", "NSKFDC-MCF", "NSKFDC-GTL", "NSKFDC-EL", "NSKFDC-SUY", "NSKFDC-SPUC", "NSKFDC-SPSRV", "NSKFDC-SM", "NSKFDC-GB", "NSKFDC-SDT" };
            List<string> NSTFDC_schemes = new List<string> {
                "NSTFDC-TL", "NSTFDC-AMSY", "NSTFDC-ASRY", "NSTFDC-TFDES",
                "NSTFDC-MCSFSGH"
            };

            if (model.MasterDetails != null)
            {
                if (model.Scheme_GeneralDetails != null)
                {
                    model.MasterDetails.DistrictId_temp = model.Scheme_GeneralDetails.DistrictId;
                }

                var masterdetails = model.MasterDetails;
                if (!model.MasterDetails.IsSubmitted && model.MasterDetails.Id == 0)
                {
                    masterdetails.TemporaryPrefix = "ACK";
                    // var stats = _statusDAL.GetNextStatus("", model.MasterDetails.SchemeId);
                    masterdetails.StatusCode = "SAVED";
                    masterid = await _edpDAL.SaveMasterDetails(masterdetails);
                }
                else if (model.MasterDetails.IsSubmitted)
                {
                    // Prefix of new application numbers: Settings > General Configuration (APPLICATION_PREFIX).
                    AppGeneralSettings brand = BrandContext.Current;
                    masterdetails.Prefix = !string.IsNullOrWhiteSpace(brand.ApplicationPrefix) ? brand.ApplicationPrefix
                        : !string.IsNullOrWhiteSpace(brand.ShortName) ? brand.ShortName
                        : "APP";
                    masterdetails.StatusCode = "SUBMITTED";
                    if (masterdetails.ParentId > 0)
                    {
                        string statsCode = _statusDAL.GetNextStatus("SUBMITTED", model.MasterDetails.SchemeId, true).StatusCode;
                        masterdetails.StatusCode = statsCode;
                    }
                    masterid = await _edpDAL.SaveMasterDetails(masterdetails);
                }
                else
                {
                    masterid = model.MasterDetails.Id;
                }
            }
            if (masterid > 0)
            {
                if (model.MasterDetails != null && model.MasterDetails.SchemeCode == "NSES" && model.MasterDetails.Id > 0 && model.MasterDetails.ParentId > 0)
                {
                    if (model?.EDUModel.LoanAmountDetail?.Count > 0)
                    {
                        _edpDAL.Save_EDU_Loan_Amount_Detail(model.EDUModel.LoanAmountDetail);
                    }
                    if (model?.EDUModel != null)
                    {
                        model.EDUModel.MasterId = model.MasterDetails.Id;
                        _edpDAL.SaveEDUSecurityDetails(model.EDUModel);
                    }
                }
                else
                {
                    if (model.Scheme_GeneralDetails != null)
                    {
                        model.Scheme_GeneralDetails.MasterId = masterid;
                        _edpDAL.SaveGeneralDetails(model.Scheme_GeneralDetails);
                    }
                    if (model.Scheme_TradeDetails != null)
                    {
                        model.Scheme_TradeDetails.MasterId = masterid;
                        _edpDAL.SaveTradeDetails(model.Scheme_TradeDetails);
                    }
                    if (model.Scheme_TermsandConditions != null)
                    {
                        model.Scheme_TermsandConditions.MasterId = masterid;
                        _edpDAL.SaveTermsAndConditions(model.Scheme_TermsandConditions);
                    }
                    if (model.Scheme_EDP_CostDetails != null)
                    {
                        model.Scheme_EDP_CostDetails.MasterId = masterid;

                        if (NSFDC_schemes.Contains(model?.MasterDetails?.SchemeCode ?? ""))
                        {
                            model.Scheme_EDP_CostDetails.Finance_Loan = model.Scheme_EDP_CostDetails.NSDFC;
                        }
                        else if (NSKFDC_schemes.Contains(model?.MasterDetails?.SchemeCode ?? ""))
                        {
                            model.Scheme_EDP_CostDetails.Finance_Loan = model.Scheme_EDP_CostDetails.NSKFDC;
                        }
                        else if (NSTFDC_schemes.Contains(model?.MasterDetails?.SchemeCode ?? ""))
                        {
                            model.Scheme_EDP_CostDetails.Finance_Loan = model.Scheme_EDP_CostDetails.NSTFDC;
                        }

                        _edpDAL.SaveCostDetails(model.Scheme_EDP_CostDetails);
                    }
                    if (model.MasterDetails != null && model.MasterDetails.SchemeCode == "NSES")
                    {
                        if (model.EDUModel != null)
                        {
                            model.EDUModel.MasterId = masterid;
                            model.EDUModel.IsCopy = model.MasterDetails.IsParentCopy;

                            int eduId = _edpDAL.SaveEDUDetails(model.EDUModel);
                            if (eduId > 0 && model.MasterDetails.IsParentCopy)
                            {
                                _edpDAL.CopyEDUDetailFromParentToChild(model.MasterDetails.ParentId, masterid);
                            }
                        }
                    }
                    else
                    {
                        if (model.LPModel != null)
                        {
                            model.LPModel.MasterId = masterid;
                            _edpDAL.SaveLPDetails(model.LPModel);
                        }
                        if (model.FTPSModel != null)
                        {
                            model.FTPSModel.MasterId = masterid;
                            _edpDAL.SaveFtpsDetails(model.FTPSModel);
                        }
                        if (model.SHGModel != null)
                        {
                            model.SHGModel.MasterId = masterid;
                            _edpDAL.SaveSGHDetails(model.SHGModel);
                        }
                    }

                    if (model.Scheme_DocumentDetailList != null && model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList != null)
                    {
                        foreach (var item in model.Scheme_DocumentDetailList.Scheme_DocumentDetailsList)
                        {
                            item.MasterId = masterid;
                            _edpDAL.SaveDocumentDetails(item);
                        }
                    }
                }
            }
            _edpDAL.saveChangesToReport(masterid);
            return _edpDAL.Scheme_GetSchemeMasterDetById(masterid);

        }

        public async Task<int> SaveApproveReject(EDPModel model, int roleId)
        {
            var st = model.MasterDetails.StatusCode;
            StatusModel stats = null;

            bool IsChild = false;
            if (model.MasterDetails.ParentId > 0)
            {
                IsChild = true;
            }

            if (st == "REJECTED")
            {
                model.MasterDetails.StatusCode = model.Scheme_ApprovalDetails.Status;
            }
            else
            {
                if (model.Scheme_ApprovalDetails.Status == "REJECTED")
                {
                    List<string> reversStatusCodes = new List<string>() { "XXXXXXXXXXXXXX", "RETURENED" }; // "APPROVEDBYLENDINGBANK" 
                    List<string> saveStatusCodes = new List<string>() { "SUBMITTED", "DMREVIEWED" };

                    if (reversStatusCodes.Contains(st))
                    {
                        string StatueNeedMove = _statusDAL.GetPreviousStatus(st, model.MasterDetails.SchemeId, IsChild).StatusCode;
                        model.MasterDetails.StatusCode = StatueNeedMove;
                    }
                    else if (saveStatusCodes.Contains(st))
                    {
                        model.MasterDetails.StatusCode = "SAVED";
                    }
                    else
                    {
                        model.MasterDetails.StatusCode = "REJECTED";
                    }
                }
                else if (model.Scheme_ApprovalDetails.Status == "RETURENED")
                {
                    string StatueNeedMove = _statusDAL.GetPreviousStatus(st, model.MasterDetails.SchemeId, IsChild).StatusCode;
                    model.MasterDetails.StatusCode = StatueNeedMove;
                }
                else
                {
                    stats = _statusDAL.GetNextStatus(model.MasterDetails.StatusCode, model.MasterDetails.SchemeId, IsChild);
                    if ((stats == null || string.IsNullOrEmpty(stats.StatusCode)) && IsChild)
                    {
                        stats = _statusDAL.GetNextStatus(model.MasterDetails.StatusCode, model.MasterDetails.SchemeId, false);
                    }
                    model.MasterDetails.StatusCode = !string.IsNullOrEmpty(stats?.StatusCode) ? stats.StatusCode : "APPROVED";

                }
            }

            model.Scheme_ApprovalDetails.SchemeId = model.MasterDetails.SchemeId;
            model.Scheme_ApprovalDetails.MasterId = model.MasterDetails.Id;
            model.Scheme_ApprovalDetails.StatusCodeFrom = st;
            model.Scheme_ApprovalDetails.StatusCodeTo = model.MasterDetails.StatusCode;

            //if (stats != null && stats.IsLast == 1)
            //{
            //    model.MasterDetails.StatusCode = "COMPLETED";
            //}
            int d = 0;
            if (!string.IsNullOrEmpty(model.Scheme_ApprovalDetails.StatusCodeFrom) && !string.IsNullOrEmpty(model.Scheme_ApprovalDetails.StatusCodeTo))
            {
                d = _edpDAL.SaveApprovalStatus(model.Scheme_ApprovalDetails);
                _edpDAL.saveChangesToReport(model.Scheme_ApprovalDetails.MasterId);
            }

            if (d > 0 && model.Scheme_ApprovalDetails.Status != "REJECTED")
            {

                var det = _settingsDAL.GetPaymentPrivillages(model.MasterDetails.SchemeId, roleId);
                var loan = _edpDAL.GetLoanDetails(model.MasterDetails.Id);
                if (det != null && det.IsAutoKickOffLoan == true && det.StatusCode == model.MasterDetails.StatusCode && loan.Finance_Loan > 0)
                {
                    LoanapplicationpaymentmasterModel loanmodel = new LoanapplicationpaymentmasterModel();
                    var details = loanDAL.getSubsidyDetails(model.MasterDetails.SchemeId);
                    var filtereddetails = details.Where(x => x.CommunityId == loan.Caste && x.ValidFrom < DateTime.Now && x.ValidTo > DateTime.Now).FirstOrDefault();
                    if (filtereddetails != null)
                    {
                        var range = filtereddetails.RangeList?.Where(x => x.LoanAmountRangeFrom < loan.Finance_Loan && x.LoanAmountRangeTo > loan.Finance_Loan).ToList();
                        if (range != null && range.Any())
                        {
                            var loandetails = range[0];
                            loanmodel.SchemeId = model.MasterDetails.SchemeId;
                            loanmodel.MasterId = loan.MasterId;
                            loanmodel.LoanAmount = loan.Finance_Loan;
                            loanmodel.LoanSanctionedAmount = loan.Finance_Loan;
                            loanmodel.InterestPercentage = loandetails.LoanInterestBeneficiary;
                            loanmodel.LoanTenureMax = loandetails.LoanMaxDuration;
                            loanmodel.LoanPaymentTenureChosen = loandetails.LoanMaxDuration;
                            loanmodel.EMIStartsFrom = DateTime.Today.Date;
                            loanmodel.LoanScheduledType = loandetails.PaymentInterval;
                            loanmodel.TotalInterestAmount = Math.Round((loan.Finance_Loan / 100) * loandetails.LoanInterestBeneficiary, 2);
                            loanmodel.TotalPaymentPayable = Math.Round(loan.Finance_Loan + loanmodel.TotalInterestAmount, 2);
                            loanmodel.EMIAmount = Math.Round(loanmodel.TotalPaymentPayable / loandetails.LoanMaxDuration, 2);
                            loanmodel.PenaltyPercentage = loandetails.PenaltyPercentage;
                            loanmodel.PenaltyAmount = loandetails.PenaltyAmount;
                            loanDAL.SavePaymentApplication(loanmodel);
                        }
                    }
                }

            }
            if (d > 0 && model.Scheme_ApprovalDetails.ApprovalDocuments != null
          && model.Scheme_ApprovalDetails.ApprovalDocuments.Count > 0)
            {
                int approvalCommentId = _edpDAL.GetLastApprovalCommentId(model.Scheme_ApprovalDetails.MasterId);

                if (approvalCommentId > 0)
                {
                    foreach (Scheme_ApprovalDocument doc in model.Scheme_ApprovalDetails.ApprovalDocuments)
                    {
                        if (string.IsNullOrEmpty(doc.SavedFileName)) { continue; }

                        doc.ApprovalCommentId = approvalCommentId;
                        doc.MasterId = model.Scheme_ApprovalDetails.MasterId;
                        doc.CreatedBy = model.Scheme_ApprovalDetails.CreatedBy;

                        _edpDAL.SaveApprovalDocument(doc);
                    }
                }
            }

            return d;
        }

        public int SaveDocumentDetails(Scheme_DocumentDetails model)
        {
            return _edpDAL.SaveDocumentDetails(model);
        }

        public int SaveApplicantImage(SchemeImageUploadModel model)
        {
            return _edpDAL.SaveApplicantImage(model);
        }

        public Scheme_MasterDetails Scheme_GetSchemeMasterDetById(int masterid)
        {
            return _edpDAL.Scheme_GetSchemeMasterDetById(masterid);
        }

        private EDPModel LoadDropdownData(EDPModel models)
        {
            string statusString = "";
            bool isChild = models.MasterDetails.ParentId > 0;
            StatusModel? NextStatus = _statusDAL.GetNextStatus(models.MasterDetails.StatusCode, models.MasterDetails.SchemeId, isChild);
            if ((NextStatus == null || string.IsNullOrEmpty(NextStatus.StatusName)) && isChild)
            {
                NextStatus = _statusDAL.GetNextStatus(models.MasterDetails.StatusCode, models.MasterDetails.SchemeId, false);
            }
            if (NextStatus != null)
            {
                statusString = NextStatus.StatusName;
            }
            models.Scheme_ApprovalDetails.ApprovalDocuments =
    _edpDAL.GetApprovalDocumentConfig(models.MasterDetails.SchemeId, NextStatus?.StatusCode ?? "");
            if (models.Scheme_TradeDetails != null)
            {
                models.Scheme_TradeDetails.SkillRequirement_List = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select", Value="" },
                    new SelectListItem() { Text = "Yes", Value="Yes" },
                    new SelectListItem() { Text = "No", Value="No" }
                };
            }


            models.Scheme_GeneralDetails.IsSanitaryWorkerSchemeList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            if (models.MasterDetails.SchemeCode == "SHG" || models.MasterDetails.SchemeCode == "PM-AJAY-GROUP")
            {
                models.Scheme_GeneralDetails.IsSanitaryWorkerSchemeList.Add(new SelectListItem { Text = "NO", Value = "NO" });
                models.Scheme_GeneralDetails.IsSanitaryWorkerSchemeList.Add(new SelectListItem { Text = "YES", Value = "YES" });
            }
            else
            {
                models.Scheme_GeneralDetails.IsSanitaryWorkerSchemeList.Add(new SelectListItem { Text = "NO", Value = "NO", Selected = true });
                models.Scheme_GeneralDetails.IsSanitaryWorkerSchemeList.Add(new SelectListItem { Text = "YES", Value = "YES" });
            }

            models.Scheme_GeneralDetails.IsSanitaryWorkerSchemeList = new List<SelectListItem> {
                new SelectListItem { Text = "Select", Value = "" },
                                                                 new SelectListItem { Text = "YES", Value = "YES" },
                                                                 new SelectListItem { Text = "NO", Value = "NO" } };

            models.Scheme_GeneralDetails.LocationList = new List<SelectListItem> {new SelectListItem { Text = "Select", Value = "" },
                                                                 new SelectListItem { Text = "Rural", Value = "BLOCK" },
                                                                 new SelectListItem { Text = "Corporation", Value = "CORPORATION" },
                                                                 new SelectListItem { Text = "Municipality", Value = "MUNICIPALITY" },
                                                                 new SelectListItem { Text = "Town Panchayat", Value = "TOWN_PANCHAYAT" },
                                                                 };
            models.Scheme_GeneralDetails.LocalBodyList = new List<SelectListItem> {new SelectListItem { Text = "Select", Value = "" },
                                                                 new SelectListItem { Text = "Rural", Value = "RURAL" },
                                                                 new SelectListItem { Text = "Urban", Value = "URBAN" },
                                                                 };

            if (models.MasterDetails.StatusCode == "REJECTED")
            {
                List<ConfigStatusModel> StatusList = _statusDAL.GetStatusList(models.MasterDetails.SchemeId);
                models.Scheme_ApprovalDetails.StatusList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                StatusList.ForEach(x =>
                {
                    models.Scheme_ApprovalDetails.StatusList.Add(new SelectListItem()
                    {
                        Text = x.StatusName,
                        Value = x.StatusCode
                    });
                });
            }
            else
            {
                models.Scheme_ApprovalDetails.StatusList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.Scheme_ApprovalDetails.StatusList.Add(new SelectListItem
                {
                    Text = !string.IsNullOrEmpty(statusString) ? statusString : "Approve",
                    Value = "APPROVED"
                });
                models.Scheme_ApprovalDetails.StatusList.Add(new SelectListItem { Text = "Rejected", Value = "REJECTED" });
                models.Scheme_ApprovalDetails.StatusList.Add(new SelectListItem { Text = "Returned", Value = "RETURENED" });

            }

            // you have to load the list from new configuration ( add like  text => 5HP, 7HP value = 5, 7)
            var dropdownvalues = _settingsDAL.GetHorsePower();
            List<SelectListItem> dynamicvalues = new List<SelectListItem>();

            dynamicvalues.Add(new SelectListItem { Text = "Select", Value = "" });



            foreach (var value in dropdownvalues)
            {
                dynamicvalues.Add(new SelectListItem
                {
                    Text = value.ToString() + " HP",
                    Value = value.ToString()
                });
            }

            // Assign dynamicvalues to your model's property
            models.FTPSModel.EBLoadAppliedList = dynamicvalues;





            models.FTPSModel.WellOrBoreWellList = new List<SelectListItem> {
                new SelectListItem { Text = "Select", Value = "" },
                                                                 new SelectListItem { Text = "YES", Value = "YES" },
                                                                 new SelectListItem { Text = "NO", Value = "NO" } };

            models.SHGModel.IsGroupReccomendedList = new List<SelectListItem> {
                new SelectListItem { Text = "Select", Value = "" },
                                                                 new SelectListItem { Text = "YES", Value = "YES" },
                                                                 new SelectListItem { Text = "NO", Value = "NO" } };

            models.LPModel.ClassificationLandList = _statusDAL.Settings_GetDropdownListbyCode("CLASLANDS", 0, 0, models.MasterDetails.SchemeId);

            if (models.Scheme_GeneralDetails.Present_DistrictId > 0)
            {
                models.Scheme_GeneralDetails.Present_TalukList = _statusDAL.Settings_GetDropdownListbyCode("TALUK", models.Scheme_GeneralDetails.Present_DistrictId, 1, -2);
            }
            else
            {
                models.Scheme_GeneralDetails.Present_TalukList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }

            if (models.Scheme_GeneralDetails.DistrictId > 0)
            {
                models.Scheme_GeneralDetails.MunicipalityList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.Scheme_GeneralDetails.VillagePanchayatList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.Scheme_GeneralDetails.BlockList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.Scheme_GeneralDetails.TownPanchayatList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };

                models.Scheme_GeneralDetails.BlockList = _statusDAL.Settings_GetDropdownListbyCode("BLOCK", models.Scheme_GeneralDetails.DistrictId, 1, -2);

                models.Scheme_GeneralDetails.TalukList = _statusDAL.Settings_GetDropdownListbyCode("TALUK", models.Scheme_GeneralDetails.DistrictId, 1, -2);
                //models.LPModel.TalukList = models.Scheme_GeneralDetails.TalukList;

                models.Scheme_GeneralDetails.AssemblyConstitutionList = _statusDAL.Settings_GetDropdownListbyCode("ASSCONST", models.Scheme_GeneralDetails.DistrictId, 1, -2);
                models.Scheme_GeneralDetails.ParliamentaryConstitutionList = _statusDAL.Settings_GetDropdownListbyCode("PARCONST", models.Scheme_GeneralDetails.DistrictId, 1, -2);
                models.Scheme_GeneralDetails.CorporationList = _statusDAL.Settings_GetDropdownListbyCode("CORPORATION", models.Scheme_GeneralDetails.DistrictId, 1, -2);

                if (models.Scheme_GeneralDetails.LocationId == "MUNICIPALITY")
                {
                    models.Scheme_GeneralDetails.MunicipalityList = _statusDAL.Settings_GetDropdownListbyCode("MUNICIPALITY", models.Scheme_GeneralDetails.DistrictId, 1, -2);
                    models.Scheme_GeneralDetails.BlockList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                    models.Scheme_GeneralDetails.TownPanchayatList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                }
                else if (models.Scheme_GeneralDetails.LocationId == "TOWN_PANCHAYAT")
                {
                    models.Scheme_GeneralDetails.BlockList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                    models.Scheme_GeneralDetails.MunicipalityList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                    models.Scheme_GeneralDetails.TownPanchayatList = _statusDAL.Settings_GetDropdownListbyCode("TOWN_PANCHAYAT", models.Scheme_GeneralDetails.DistrictId, 1, -2);
                }
                else if (models.Scheme_GeneralDetails.LocationId == "BLOCK")
                {
                    models.Scheme_GeneralDetails.TownPanchayatList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                    models.Scheme_GeneralDetails.MunicipalityList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                }
            }
            else
            {
                models.Scheme_GeneralDetails.BlockList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };

                models.Scheme_GeneralDetails.TalukList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };

                models.LPModel.DistrictList = _statusDAL.Settings_GetDropdownListbyCode("DISTRICT", 0, 0, -2);

                // Load Land Details Taluk based on selected District
                if (models.LPModel.District > 0)
                {
                    models.LPModel.TalukList = _statusDAL.Settings_GetDropdownListbyCode("TALUK", models.LPModel.District, 1, -2);
                }
                else
                {
                    models.LPModel.TalukList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                }


                models.Scheme_GeneralDetails.AssemblyConstitutionList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };

                models.Scheme_GeneralDetails.MunicipalityList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.Scheme_GeneralDetails.VillagePanchayatList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.Scheme_GeneralDetails.BlockList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.Scheme_GeneralDetails.TownPanchayatList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }

            if (models.Scheme_GeneralDetails.BlockId > 0)
            {
                models.Scheme_GeneralDetails.VillagePanchayatList = _statusDAL.Settings_GetDropdownListbyCode("VILLPANCHAYAT", models.Scheme_GeneralDetails.BlockId, 1, -2);
            }
            else
            {
                models.Scheme_GeneralDetails.VillagePanchayatList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }
            if (models.LPModel.OwnerDistrict > 0)
            {
                models.LPModel.OnwerTalukList = _statusDAL.Settings_GetDropdownListbyCode("TALUK", models.LPModel.OwnerDistrict, 1, -2);
            }
            else
            {   
                models.LPModel.OnwerTalukList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }

            if (models.Scheme_TradeDetails.DomainId > 0)
            {
                models.Scheme_TradeDetails.SubDomainList = _statusDAL.Settings_GetDropdownListbyCode("SUBDOMAIN", models.Scheme_TradeDetails.DomainId, 0, models.MasterDetails.SchemeId);
                models.Scheme_TradeDetails.SubDomainList.Add(new SelectListItem { Text = "Others", Value = "-2" });
            }
            else
            {
                models.Scheme_TradeDetails.SubDomainList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }

            //if (models.Scheme_TradeDetails.SubDomainId > 0)
            //{
            //    models.Scheme_TradeDetails.ActivityList = _statusDAL.Settings_GetDropdownListbyCode("ACTIVITY", models.Scheme_TradeDetails.SubDomainId, 0, models.MasterDetails.SchemeId);
            //    models.Scheme_TradeDetails.ActivityList.Add(new SelectListItem { Text = "Others", Value = "-2" });
            //}
            //else
            //{
            //    models.Scheme_TradeDetails.ActivityList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            //    models.Scheme_TradeDetails.ActivityList.AddRange(_statusDAL.Settings_GetDropdownListbyCodeAndSchemeId("ACTIVITY", models.MasterDetails.SchemeId));
            //}

            models.Scheme_TradeDetails.ActivityList = new List<SelectListItem>();
            models.Scheme_TradeDetails.ActivityList.AddRange(_statusDAL.Settings_GetDependentDropdownListbyCodeAndSchemeId("ACTIVITY", models.MasterDetails.SchemeId));
            models.Scheme_TradeDetails.ActivityList = models.Scheme_TradeDetails.ActivityList.OrderBy(x => x.Text).ToList();
            SelectListItem selectOption = new SelectListItem { Text = "Select", Value = "" };
            models.Scheme_TradeDetails.ActivityList.Insert(0, selectOption);

            //var selectItem = models.Scheme_TradeDetails.ActivityList?.FirstOrDefault(i => i.Text.ToLower().Trim() == "flower shop");
            //if (selectItem != null && models.Scheme_TradeDetails.ActivityList != null)
            //{
            //    models.Scheme_TradeDetails.ActivityList.Remove(selectItem);
            //    models.Scheme_TradeDetails.ActivityList.Insert(1, selectItem);
            //}

            models.Scheme_TradeDetails.DomainList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            models.Scheme_TradeDetails.DomainList.AddRange(_statusDAL.Settings_GetConfigurationDropdownListbyCodeAndSchemeId("DOMAIN", models.MasterDetails.SchemeId));

            if (models.Scheme_EDP_CostDetails.BankId > 0)
            {
                models.Scheme_EDP_CostDetails.BranchList = _statusDAL.Settings_GetBankBranchDropdownListbyCode("BRANCH", models.Scheme_EDP_CostDetails.BankId, 1, -2, models.Scheme_GeneralDetails.DistrictId);
            }
            else
            {
                models.Scheme_EDP_CostDetails.BranchList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }
            if (models.Scheme_GeneralDetails.Caste > 0)
            {
                //castelist is subcaste
                //cummunitylist is caste
                models.Scheme_GeneralDetails.CasteList = _statusDAL.Settings_GetDropdownListbyCode("CASTE", models.Scheme_GeneralDetails.Caste, 1, -2);
            }
            else
            {
                models.Scheme_GeneralDetails.CasteList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
            }

            List<string> NSFDC_SchemeList = new List<string>() {
                "NSFDC-TL", "NSFDC-MCF", "NSFDC-MSY", "NSFDC-MAY",
                "NSFDC-LVY", "NSFDC-GBS", "NSFDC-SUY", "NSFDC-ELS"
            };
            List<string> NSKFDC_SchemeList = new List<string>() {
                "NSKFDC-MSY", "NSKFDC-MAY", "NSKFDC-MCF", "NSKFDC-GTL",
                "NSKFDC-EL", "NSKFDC-SUY", "NSKFDC-SPUC", "NSKFDC-SPSRV",
                "NSKFDC-SM", "NSKFDC-GB", "NSKFDC-SDT"
            };
            List<string> NSTFDC_schemes = new List<string> {
                "NSTFDC-TL", "NSTFDC-AMSY", "NSTFDC-ASRY", "NSTFDC-TFDES",
                "NSTFDC-MCSFSGH"
            };

            if (NSFDC_SchemeList.Contains(models.MasterDetails.SchemeCode) || NSKFDC_SchemeList.Contains(models.MasterDetails.SchemeCode) || NSTFDC_schemes.Contains(models.MasterDetails.SchemeCode))
            {
                if (models.Scheme_TradeDetails != null)
                {
                    if (models.Scheme_TradeDetails.TradeLocation_DistrictId > 0)
                    {
                        models.Scheme_TradeDetails.TradeLocation_TalukList = _statusDAL.Settings_GetDropdownListbyCode("TALUK", models.Scheme_TradeDetails.TradeLocation_DistrictId, 1, -2);
                    }
                    else
                    {
                        models.Scheme_TradeDetails.TradeLocation_TalukList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                    }
                }
            }
            if (NSKFDC_SchemeList.Contains(models.MasterDetails.SchemeCode))
            {
                if (models.Scheme_TradeDetails != null)
                {
                    models.Scheme_TradeDetails.IsTrainedUnderNSKFDC_List = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = "Select", Value="" },
                        new SelectListItem() { Text = "Yes", Value="Yes" },
                        new SelectListItem() { Text = "No", Value="No" }
                    };
                    models.Scheme_TradeDetails.BeneficiaryCategory_List = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = "Select Category", Value="" },
                        new SelectListItem() { Text = "Manual Scavengers", Value="Manual Scavengers" },
                        new SelectListItem() { Text = "Dependents & Safai Karamchari", Value="Dependents & Safai Karamchari" },
                        new SelectListItem() { Text = "Dependents & Reg Waste Pickers", Value="Dependents & Reg Waste Pickers" }
                    };
                    models.Scheme_TradeDetails.RelationWithSafaiKaramachari_List = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = "Select Relation", Value="" },
                        new SelectListItem() { Text = "Self", Value="Self" },
                        new SelectListItem() { Text = "Father", Value="Father" },
                        new SelectListItem() { Text = "Mother", Value="Mother" },
                        new SelectListItem() { Text = "Husband", Value="Husband" },
                        new SelectListItem() { Text = "Wife", Value="Wife" },
                        new SelectListItem() { Text = "Other", Value="Other" }
                    };
                    models.Scheme_TradeDetails.PreviousNSKFDCLoanAvailedFor_List = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = "Select Relation", Value="" },
                        new SelectListItem() { Text = "Self", Value="Self" },
                        new SelectListItem() { Text = "Father", Value="Father" },
                        new SelectListItem() { Text = "Mother", Value="Mother" },
                        new SelectListItem() { Text = "Husband", Value="Husband" },
                        new SelectListItem() { Text = "Wife", Value="Wife" },
                        new SelectListItem() { Text = "Other", Value="Other" }
                    };
                    models.Scheme_TradeDetails.IsPriorExperienceInRelevantField_List = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = "Select", Value="" },
                        new SelectListItem() { Text = "Yes", Value="Yes" },
                        new SelectListItem() { Text = "No", Value="No" }
                    };
                }
            }
            if (models.MasterDetails.SchemeCode == "NSES")
            {
                models.EDUModel.StudyList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Study", Value="" },
                    new SelectListItem() { Text = "India", Value="India" },
                    new SelectListItem() { Text = "Abroad", Value="Abroad" }
                };
                models.EDUModel.WhetherUnderList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Whether Under", Value="" },
                    new SelectListItem() { Text = "Merit", Value="Merit" },
                    new SelectListItem() { Text = "Management Quota", Value="Management Quota" }
                };
                models.EDUModel.ApplicationOccupationList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Application Occupation", Value="" },
                    new SelectListItem() { Text = "Self Employed", Value="Self Employed" },
                    new SelectListItem() { Text = "Salaried", Value="Salaried" },
                    new SelectListItem() { Text = "Profession", Value="Profession" },
                    new SelectListItem() { Text = "Others", Value="Others" },
                };
                models.EDUModel.SelfEmployedProffessionList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Self Employed Proffession", Value="" },
                    new SelectListItem() { Text = "Properietorship", Value="Properietorship" },
                    new SelectListItem() { Text = "Partnership", Value="Partnership" },
                    new SelectListItem() { Text = "Pvt.Ltd.Co", Value="Pvt.Ltd.Co" },
                    new SelectListItem() { Text = "Others", Value="Others" },
                };
                models.EDUModel.SalariedList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Salaried", Value="" },
                    new SelectListItem() { Text = "Private Sector", Value="Private Sector" },
                    new SelectListItem() { Text = "Public Sector", Value="Public Sector" },
                    new SelectListItem() { Text = "Others", Value="Others" },
                };
                models.EDUModel.StatusOfCurrentResidenceList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Current Residence", Value="" },
                    new SelectListItem() { Text = "owned", Value="owned" },
                    new SelectListItem() { Text = "rented", Value="rented" },
                    new SelectListItem() { Text = "Lease", Value="Lease" },
                    new SelectListItem() { Text = "Others", Value="Others" },
                };
                models.EDUModel.EmplyeedList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Type", Value="" },
                    new SelectListItem() { Text = "State Government", Value="State Government" },
                    new SelectListItem() { Text = "Central Government", Value="Central Government" }
                };
                models.EDUModel.FixedDepositOrCollateralSecurityList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Security Type", Value="" },
                    new SelectListItem() { Text = "Fixed Deposit", Value="Fixed Deposit" },
                    new SelectListItem() { Text = "Collateral Security", Value="Collateral Security" }
                };

                models.EDUModel.CourseCategoryList = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Select Course Category", Value="" }
                };
                List<SelectListItem> configList = _statusDAL.Settings_GetDropdownListbyCode("EDUQUA", 0, 0, models.MasterDetails.SchemeId);
                if (configList != null && configList.Count > 0)
                {
                    models.EDUModel.CourseCategoryList.AddRange(configList);
                }

                if (models.EDUModel.CourseCategory > 0)
                {
                    models.EDUModel.CourseList = _statusDAL.Settings_GetDropdownListbyCode("EDUCOURSES", models.EDUModel.CourseCategory, 0, models.MasterDetails.SchemeId);
                }
                else
                {
                    models.EDUModel.CourseList = new List<SelectListItem>() { new SelectListItem() { Text = "Select Course", Value = "" } };
                }

                if (models.EDUModel.CoBorrowerssDistrict > 0)
                {
                    models.EDUModel.TalukList = _statusDAL.Settings_GetDropdownListbyCode("TALUK", models.EDUModel.CoBorrowerssDistrict, 1, -2);
                }
                else
                {
                    models.EDUModel.TalukList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                }


                models.EDUModel.GenderList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                models.EDUModel.GenderList.AddRange(_settingsDAL.GetParentGeneralConfigurationListByCode("GENDER"));

                if (models.EDUModel.CoBorrowerssCommunity > 0)
                {
                    models.EDUModel.CoApplicantCastList = _statusDAL.Settings_GetDropdownListbyCode("CASTE", models.EDUModel.CoBorrowerssCommunity, 1, -2);
                }
                else
                {
                    models.EDUModel.CoApplicantCastList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                }
            }

            if (models.Scheme_GeneralDetails.EducationalQualification > 0)
            {
                models.Scheme_GeneralDetails.EducationsList = _statusDAL.Settings_GetDropdownListbyCode("EDUCOURSES", models.Scheme_GeneralDetails.EducationalQualification, 0, models.MasterDetails.SchemeId);
            }


            return models;
        }

        public List<Scheme_ApprovalDetails> GetApprovalHistory(int MasterId)
        {
            return _edpDAL.GetApprovalHistory(MasterId);
        }
        public List<Scheme_ApprovalDocument> GetApprovalDocumentsByMasterId(int MasterId)
        {
            return _edpDAL.GetApprovalDocumentsByMasterId(MasterId);
        }
        public ApplicationMailnfoModel Get_ApplicationMailInfo(int MasterId)
        {
            return _edpDAL.Get_ApplicationMailInfo(MasterId);
        }

        public EDUFileUploadModel SaveEDUUpload(EDUFileUploadModel model)
        {
            return _edpDAL.SaveEDUUpload(model);
        }

        public bool Save_EDU_UC_Details(UCUploadModel model)
        {
            if (model.IsSubmit == "YES")
            {
                model.NextStatus = _statusDAL.GetNextStatus(model.StatusCode, model.SchemeId, model.ParentId > 0).StatusCode;
                if (string.IsNullOrEmpty(model.NextStatus))
                {
                    model.IsSubmit = "";
                }
            }
            bool rees = _edpDAL.Save_EDU_UC_Details(model);
            _edpDAL.saveChangesToReport(model.MasterId);
            return rees;
        }

        public UCUploadModel Get_EDU_UC_Details(int MasterId)
        {
            return _edpDAL.Get_EDU_UC_Details(MasterId);
        }

        public int CheckApplicationExist(int schemeId, int userId, int ApplicationId, string mobileNumber, string aadharNumber, string familyCardNumber)
        {
            return _edpDAL.CheckApplicationExist(schemeId, userId, ApplicationId, mobileNumber, aadharNumber, familyCardNumber);
        }

        #region SGH Member

        public int Save_SGH_Member(SGHMemberDetailsModel model)
        {
            return _edpDAL.Save_SGH_Member(model);
        }

        public bool Delete_SGH_Member(int Id)
        {
            return _edpDAL.Delete_SGH_Member(Id);
        }

        public List<SGHMemberDetailsModel> Get_SGH_Member(int Id, int MemberId)
        {
            return _edpDAL.Get_SGH_Member(Id, MemberId);
        }

        public SGHMemberDetailsModel Get_SGH_Member_ById(int Id, int MasterId)
        {
            SGHMemberDetailsModel model = _edpDAL.Get_SGH_Member_ById(Id, MasterId);

            List<SelectListItem> DocumentType = _settingsDAL.GetParentGeneralConfigurationListByCode("ACCDOCS");
            List<DocumentMapping> DocumentMapping = _settingsDAL.GetMappingList();

            int idec = 0;
            model.SGHDetailsList.ForEach(item =>
            {
                item.Index = idec;
                var de = DocumentMapping.Where(x => x.DocumentCategory == item.DocumentCategoryId).FirstOrDefault();
                if (de != null)
                {
                    if (item.DocumentTypeList == null)
                    {
                        List<SelectListItem> selectLists = DocumentType.Where(x => de.AcceptedDocuments.Contains(Convert.ToInt32(x.Value == "" ? 0 : x.Value))).ToList();
                        item.DocumentTypeList = new List<SelectListItem> { new SelectListItem { Text = "Select", Value = "" } };
                        item.DocumentTypeList.AddRange(selectLists);
                    }
                }
                idec = idec + 1;
            });

            return model;
        }

        #endregion SGH Member

        public PaymentTempValueModel Get_ApplicationPaymentLog(int ApplicationId)
        {
            return _edpDAL.Get_ApplicationPaymentLog(ApplicationId);
        }

        public bool Save_ApplicationPaymentLog(PaymentTempValueModel model)
        {
            return _edpDAL.Save_ApplicationPaymentLog(model);
        }

        public decimal Scheme_GetLoanMaxApprovalPercentage(string SchemeCode, decimal loanAmount)
        {
            return _edpDAL.Scheme_GetLoanMaxApprovalPercentage(SchemeCode, loanAmount);
        }

        public SchemeSubsidyConfigurationModel Scheme_GetSubsidyAmountByCommunity(int Id, int SchemeId)
        {
            return _edpDAL.Scheme_GetSubsidyAmountByCommunity(Id, SchemeId);
        }




        public int SaveScheme_Utilisation_Certificate(SchemeUtilisationCertificateModel model)
        {
            return _edpDAL.SaveScheme_Utilisation_Certificate(model);
        }
        public List<SchemeUtilisationCertificateModel> Get_Utilisation_Certificate(int Id = 0, int ApplicationId = 0)
        {
            return _edpDAL.Get_Utilisation_Certificate(Id, ApplicationId);
        }
        public int Delete_Utilisation_Certificate(int Id)
        {
            return _edpDAL.Delete_Utilisation_Certificate(Id);
        }
        public int SaveScheme_Scheme_Form_3(SchemeForm3Model model)
        {
            return _edpDAL.SaveScheme_Scheme_Form_3(model);
        }
        public List<SchemeForm3Model> Get_Scheme_Form_3(int Id = 0, int ApplicationId = 0)
        {
            return _edpDAL.Get_Scheme_Form_3(Id, ApplicationId);
        }
        public int Delete_Form3(int Id)
        {
            return _edpDAL.Delete_Form3(Id);
        }

        public FtpsConfigurationModel GetSubsidyAmountAndBeneficiaryContribution(int HP)
        {
            return _edpDAL.GetSubsidyAmountAndBeneficiaryContribution(HP);
        }
        public List<DocumentListModel> GetDocumetListbyId(int id)
        {
            return _edpDAL.GetDocumetListbyId(id);
        }



        public List<ApplicantGenderUpdateModel> GetApplicationToUpdateGender()
        {
            return _edpDAL.GetApplicationToUpdateGender();
        }

        public int UpdateApplicantGender(int GenderId, int GeneralTableId)
        {
            return _edpDAL.UpdateApplicantGender(GenderId, GeneralTableId);
        }

        public List<DistrictModel> GetDistrictList()
        {
            var result = new List<DistrictModel>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT DistrictId, DistrictName FROM DistrictMaster ORDER BY DistrictName";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new DistrictModel
                            {
                                DistrictId = Convert.ToInt32(reader["DistrictId"]),
                                DistrictName = reader["DistrictName"].ToString()
                            });
                        }
                    }
                }
            }

            return result;
        }

        public List<TalukModel> GetTalukListByDistrict(int districtId)
        {
            var result = new List<TalukModel>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT TalukId, TalukName FROM TalukMaster WHERE DistrictId = @DistrictId ORDER BY TalukName";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DistrictId", districtId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new TalukModel
                            {
                                TalukId = Convert.ToInt32(reader["TalukId"]),
                                TalukName = reader["TalukName"].ToString()
                            });
                        }
                    }
                }
            }

            return result;
        }

    }
}
