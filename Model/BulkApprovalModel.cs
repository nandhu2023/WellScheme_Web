using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class BulkApprovalModel
    {
        public List<SchemeViewModel> SchemeList { get; set; }
    }

    public class BulkApprovalFormModel
    {
        public string selectedIncidentIds { get; set; } = null!;
        public string AStatus { get; set; } = null!;
        public int SelectedStatus { get; set; }
        public int SelectedSchemeId { get; set; }
        public Guid ValidationCheck { get; set; }
    }

}
