using Microsoft.AspNetCore.Http;

namespace Model
{
    public class SchemeImageUploadModel
    {
        public int MasterId { get; set; }
        public string ApplicantImageExist { get; set; } = string.Empty;
        public IFormFile? ImageFile { get; set; }
        public string SavedName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
    }
}
