using Microsoft.AspNetCore.Mvc.Rendering;

namespace Model
{
    public class SchemeCountFilterModel
    {
        public List<SelectListItem>? YearList { get; set; }
        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? DistrictList { get; set; }
        public List<SelectListItem>? StatusList { get; set; }
    }

    public class SchemeRecordCountModel
    {
        public int SchemeId { get; set; }
        public int DistrictId { get; set; }
        public string Year { get; set; } = null!;
        public List<RecordCount>? RecordCount { get; set; }
    }

    public class RecordCount
    {
        public int StatusId { get; set; }
        public string StatusCode { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string StatusTa { get; set; } = null!;
        public int Count { get; set; }
        public int Order { get; set; }
    }

    public class RecordCountNew
    {
        public int SchemeId { get; set; }
        public string SchemeCode { get; set; } = null!;
        public string StatusCode { get; set; } = null!;
        public int Count { get; set; }
    }
}
