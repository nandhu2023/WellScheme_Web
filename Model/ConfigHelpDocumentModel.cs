using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ConfigHelpDocumentModel
    {
        public int Id { get; set; }
        public string DocType { get; set; } = string.Empty;
        public int DocTypeId { get; set; }
        public string DocMainType { get; set; } = string.Empty;
        public string DocName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string SavedFileName { get; set; } = string.Empty;
        public string SavedLocation { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public int CreatedDate { get; set; }

        public IFormFile? filedata { get; set; }
    }

    public class ConfigHelpDocumentViewModel
    {
        public List<ConfigHelpDocumentModel>? ConfigurationList { get; set; }
        public ConfigHelpDocumentModel? ConfigurationDetail { get; set; }
        public List<KeyValuePairs>? SchemeList { get; set; }
        public List<KeyValuePairs>? GeneralList { get; set; }
        public List<KeyValuePairs>? RoleList { get; set; }
        

        public List<SelectListItem>? SchemeSelectList { get; set; }
        public List<SelectListItem>? RoleSelectList { get; set; }
        public List<SelectListItem>? GeneralTypeList { get; set; }
        public List<SelectListItem>? FileTypeSelectList { get; set; }
        public List<SelectListItem>? DocTypeSelectList { get; set; }

        public string BaseUrl { get; set; } = string.Empty;
    }
}
