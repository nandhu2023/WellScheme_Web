namespace Model
{
    public class SchemeEDUEducationDocumentModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public string? Examination { get; set; }
        public string? BoardOrInstitutionOrUniversity { get; set; }
        public string? DocCertNo { get; set; }
        public string? YearOfPassing { get; set; }
        public string? PercentageOfMark { get; set; }

        public string? Document_Saved_FileName { get; set; }
        public string? Document_Original_FileName { get; set; }
        public string? Document_FileExtention { get; set; }
    }
}
