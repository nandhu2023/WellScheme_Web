namespace Model
{
    public class ConfigSchemeModel
    {
        public int Id { get; set; }
        public string SchemeName { get; set; } = null!;
        public string SchemeName_Ta { get; set; } = null!;
        public string SchemeCode { get; set; } = null!;
        public int SchemesLimitPerYear { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
