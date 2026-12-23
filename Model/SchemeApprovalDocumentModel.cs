using Microsoft.AspNetCore.Http;
using System;

namespace Model
{
    public class Scheme_ApprovalDocument
    {
        public int Id { get; set; }
        public int ApprovalCommentId { get; set; }
        public int MasterId { get; set; }
        public string DocumentCode { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
        public string DocumentNameTa { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public bool NeedGeoLocation { get; set; }
        public string AllowedExtensions { get; set; } = ".pdf,.png,.jpg,.jpeg";
        public string SavedFileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public bool HasGeoLocation { get; set; }
        public string GeoLocationAddress { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public IFormFile? File { get; set; }
        public string FileDownloadLink { get; set; } = string.Empty;
    }
}
