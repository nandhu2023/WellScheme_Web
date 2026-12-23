using DAL;
using Model;

namespace BAL
{
    public class CallLetterBAL
    {
        private readonly int _currentUserId;

        private readonly EDPDAL _edpDAL;
        private readonly SchemeDAL _schemeDAL;
        private readonly StatusDAL _statusDAL;
        private readonly SettingsDAL _settingsDAL;
        private readonly UserDAL _userDAL;
        private readonly CallLetterDAL _callLetterDAL;
        public CallLetterBAL(string connectionstring, int currentUserId)
        {
            _edpDAL = new EDPDAL(connectionstring, currentUserId);
            _schemeDAL = new SchemeDAL(connectionstring, currentUserId);
            _statusDAL = new StatusDAL(connectionstring, currentUserId);
            _userDAL = new UserDAL(connectionstring, currentUserId);
            _settingsDAL = new SettingsDAL(connectionstring, currentUserId);
            _callLetterDAL = new CallLetterDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
        }


        public RegistrationFilterResponseModel<CallLetterModel> GetCallLetters(CallletterDataTableAjaxPostModel model)
        {
            return _callLetterDAL.GetCallLetters(model);
        }
        public CallLetterModel GetCallLetter(int UserId, int Id = 0, int SchemeId = 0, int DistrictId = 0, bool IsForForm = false)
        {
            return _callLetterDAL.GetCallLetter(UserId, Id, SchemeId, DistrictId, IsForForm);
        }

        public int DeleteCallLetter(int CallLetterId)
        {
            return _callLetterDAL.DeleteCallLetter(CallLetterId);
        }

        public int SaveCallLetter(CallLetterModel model)
        {
            return _callLetterDAL.SaveCallLetter(model);
        }

        public int SaveCallLetter_Applications(List<CallLetterApplicationModel> Applications)
        {
            return _callLetterDAL.SaveCallLetter_Applications(Applications);
        }

        public int DeleteCallLetter_Applications(int CallLetterId)
        {
            return _callLetterDAL.DeleteCallLetter_Applications(CallLetterId);
        }

        public List<CallLetterApplicationModel> GetCallLetter_Applications(int Id = 0, int CallLetterId = 0, int ApplicationId = 0)
        {
            return _callLetterDAL.GetCallLetter_Applications(Id, CallLetterId, ApplicationId);
        }

        public List<CallLetterApplicationModel> GetCallLetter_Applications_Form(int DistrictId, int SchemeId)
        {
            return _callLetterDAL.GetCallLetter_Applications_Form(DistrictId, SchemeId);
        }

        public int Cancel_CallLetter(int CallLetterId)
        {
            return _callLetterDAL.Cancel_CallLetter(CallLetterId);
        }
        public List<string> GetCallLetter_Statuses(int DistrictId, int SchemeId)
        {
            return _callLetterDAL.GetCallLetter_Statuses(DistrictId, SchemeId);
        }

        public bool Application_SendMessage(CallLetterApplicationModel model)
        {
            model.IsSent = true;
            _callLetterDAL.SaveCallLetter_Applications(new List<CallLetterApplicationModel>() { model });

            Scheme_ApprovalDetails approveModel = new Scheme_ApprovalDetails();
            approveModel.MasterId = model.ApplicationId;
            approveModel.SchemeId = model.SchemeId;
            approveModel.Status = "APPROVED";
            approveModel.StatusCodeFrom = model.StatusCode;
            approveModel.StatusCodeTo = "CALLLETTERSENT";
            approveModel.CreatedBy = _currentUserId;

            _edpDAL.SaveApprovalStatus(approveModel);
            _edpDAL.saveChangesToReport(model.ApplicationId);

            return true;
        }

    }
}
