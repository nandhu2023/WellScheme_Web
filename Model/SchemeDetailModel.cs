using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SchemeDetailModel
    {
        public int SchemeDetailId { get; set; }
        public string GroupCode { get; set; } = string.Empty;
        public string SchemeCode { get; set; } = string.Empty;
        public int SchemeId { get; set; }
        public string? KeyFeature { get; set; } = string.Empty;
        public string? AmountAvail { get; set; } = string.Empty;
        public string? Subsidy { get; set; } = string.Empty;
        public string? Interest { get; set; } = string.Empty;
        public string? PaybackPeriod { get; set; } = string.Empty;
        public string? SchemeName { get; set; } = string.Empty;
        public string? SchemeName_Ta { get; set; } = string.Empty;

    }

    public class SchemeDetailFormModel
    {
        public List<SchemeDetailModel>? SchemeDetails { get; set; }
        public List<SelectListItem>? GroupList { get; set; }
    }
}
