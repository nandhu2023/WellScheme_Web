using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;

namespace Model
{
    public class StatusModel
    {
        public int Id { get; set; }
        public string StatusCode { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string StatusNameTa { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public int IsLast { get; set; }
        public int IsFirst { get; set; }

    }

    public class ConfigStatusModel
    {
        public int Id { get; set; }
        //public int SchemeId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string StatusNameTa { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public int OrderNo { get; set; }

        // Audit Columns
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
    }

    public class EditModel
    {
        public int Id { get; set; }
        [DisplayName("Configuration Type")]
        public string Type { get; set; } = string.Empty;
        [DisplayName("Scheme")]
        public int ReferneceId { get; set; }

        [DisplayName("Configuration")]
        public int SchemeId { get; set; }
        [DisplayName("Value (English)")]
        public string ValueEng { get; set; } = string.Empty;
        [DisplayName("Value (Tamil)")]
        public string ValueTa { get; set; } = string.Empty;

        public List<SelectListItem>? TypeList { get; set; }
        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? ReferneceList { get; set; }

    }

    public class SchemeStatusMappingModel
    {
        public int Id { get; set; }
        public int MappingId { get; set; }
        public string StatusCode { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsDisabled { get; set; }

    }

    public class SchemeStatusOrderSaveModel
    {
        public int ShortOrder { get; set; }
        public int MappingId { get; set; }
        public int StatusId { get; set; }
        public int SchemeId { get; set; }
    }

}
