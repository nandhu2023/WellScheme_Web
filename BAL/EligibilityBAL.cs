using DAL;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;

namespace BAL
{
    public class EligibilityBAL
    {
        private readonly EligibilityDAL _eligibilityDAL;
        private readonly int _currentUserId;
        public EligibilityBAL(string connectionstring, int currentUserId)
        {
            _eligibilityDAL = new EligibilityDAL(connectionstring, currentUserId);
            _currentUserId = currentUserId;
        }

        public EligibilityCriteriaModel GetConfigurationDetailsById(EligibilityCriteriaModel model)
        {
            var models = _eligibilityDAL.GetConfigurationDetailsById(model);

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

            return models;
        }
        public List<SchemeConfigurationModel> GetSchemeConfigurationById(int id = 0)
        {
            var model = _eligibilityDAL.GetSchemeConfigurationById(id);
            return model;
        }

        public int IsApplicationCanbeSubmitted(int SchemeId)
        {
            return _eligibilityDAL.IsApplicationCanbeSubmitted(SchemeId);
        }
    }
}
