using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ApplicantGenderUpdateModel
    {
        public int MasterTableId { get; set; }
        public int GeneralTableId { get; set; }
        public int SchemeId { get; set; }
        public string RecordNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Gender { get; set; }
        public string ApplicantImage { get; set; } = string.Empty;
        public string ApplicantImageFileType { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
    }

    public class GenderUpdateModel
    {
        public List<ApplicantGenderUpdateModel> Applications { get; set; }
        public List<SelectListItem> GenderSelectList { get; set; }

    }
}
