namespace Model
{
    public class ConfigCategoryModel
    {
        public int Id { get; set; }
        public string Category { get; set; } = null!;
        public string Category_Ta { get; set; } = null!;
        public bool IsVisible { get; set; }
        public bool IsChild { get; set; }
        public int ParentId { get; set; }
        public bool IsDependent { get; set; }
        public bool IsGeneralCategory { get; set; }
        public bool HasCode { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int? Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
