using Model;
using System.Collections.Generic;

namespace TAHDCO.Models
{
    /// <summary>View model of Settings > General Configuration.</summary>
    public class GeneralConfigurationPageModel
    {
        /// <summary>The original rows (interest subsidy %, rural / urban districts).</summary>
        public List<GeneralConfigurationModel> SchemeRules { get; set; } = new List<GeneralConfigurationModel>();

        /// <summary>Current branding values.</summary>
        public AppGeneralSettings Branding { get; set; } = new AppGeneralSettings();

        /// <summary>Branding sections are editable by Super Admin only.</summary>
        public bool CanEditBranding { get; set; }
    }
}
