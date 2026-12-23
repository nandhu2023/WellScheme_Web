namespace Model
{
    public class ApplicationMailnfoModel
    {
        public int Id { get; set; }
        public int SchemeId { get; set; }
        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public string TemporaryNumber { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmalId { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public int DistrictId { get; set; }
    }
}
