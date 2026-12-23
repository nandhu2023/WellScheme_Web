using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class DocumentConfigurationModel
    {
        public int Id { get; set; }

        [DisplayName("Scheme")]
        [Required(ErrorMessage = "Please Select Scheme")]
        public int SchemeId { get; set; }

        [DisplayName("Document Group")]
        [Required(ErrorMessage = "Please Select Document Group")]
        public string DocumentGroup { get; set; } = string.Empty;

        [DisplayName("Document Category")]
        [Required(ErrorMessage = "Please Select Document Category")]
        public int DocumentCategory { get; set; }
        public string DocumentCategoryName { get; set; } = string.Empty;

        [DisplayName("IsRequired")]
        public bool IsRequired { get; set; }

        public List<SelectListItem>? SchemeList { get; set; }
        public List<SelectListItem>? DocumentGroupList { get; set; }
        public List<SelectListItem>? DocumentCategoryList { get; set; }

    }
    public class DocumentMapping
    {
        [DisplayName("Document Category")]
        [Required(ErrorMessage = "Please Select Document Category")]
        public int DocumentCategory { get; set; }

        [DisplayName("Accepted Documents")]
        [Required(ErrorMessage = "Please Select Accepted Documents")]
        public List<int> AcceptedDocuments { get; set; }
        public int AcceptedDocumentInt { get; set; }
        public string AcceptedDocumentsConcatenatedIDs { get; set; } = string.Empty;
        public string DocumentCategoryNameEnglish { get; set; } = string.Empty;
        public string DocumentCategoryNameTamil { get; set; } = string.Empty;
        public string AcceptedDocumentNameEnglish { get; set; } = string.Empty;
        public string AcceptedDocumentNameTamil { get; set; } = string.Empty;

        public List<SelectListItem>? DocumentCategoryList { get; set; }
        public List<SelectListItem>? AcceptedDocumentsList { get; set; }
    }
}