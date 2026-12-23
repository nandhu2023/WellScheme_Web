using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class UCUploadModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public string? Document_Saved_FileName { get; set; }

        [DisplayName("UC Document")]
        [Required(ErrorMessage = "Please choose file")]
        public string Document_Original_FileName { get; set; } = string.Empty;
        public string? Document_FileExtention { get; set; }

        [DisplayName("Comment")]
        [Required(ErrorMessage = "Please enter your comment")]
        public string? UploadComment { get; set; }
        public string? IsSubmit { get; set; }
        public string? NextStatus { get; set; }
        public int ParentId { get; set; }


        public string TemporaryNumber { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string SchemeCode { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public int SchemeId { get; set; }
        public string SchemeName { get; set; } = string.Empty;
    }
}
