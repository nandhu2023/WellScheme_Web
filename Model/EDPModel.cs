namespace Model
{
    public class EDPModel
    {
        public Scheme_MasterDetails MasterDetails { get; set; } = null!;
        public Scheme_DetailsModel Scheme_GeneralDetails { get; set; } = null!;
        public Scheme_TradeDetails Scheme_TradeDetails { get; set; } = null!;
        public Scheme_DocumentDetails Scheme_DocumentDetailList { get; set; } = null!;
        public Scheme_TermsandConditions Scheme_TermsandConditions { get; set; } = null!;
        public Scheme_ApprovalDetails Scheme_ApprovalDetails { get; set; } = null!;

        public esevairefModel esevairefModel { get; set; } =  new esevairefModel();
        public Scheme_EDP_CostDetails Scheme_EDP_CostDetails { get; set; } = null!;
        public LPModel LPModel { get; set; } = null!;
        public FTPSModel FTPSModel { get; set; } = null!;
        public SHGModel SHGModel { get; set; } = null!;
        public EDUModel EDUModel { get; set; } = null!;

        public bool IsValuesFromEligibilityForm { get; set; }
        public bool IsApplicantAccess { get; set; }

        public string? ModelEncryptText { get; set; }

        public List<Scheme_ApprovalDetails>? ApprovalHistory { get; set; }
        public List<UserRolePrivileagesModel>? SchemePrivillageStatus { get; set; }

        public List<SchemeUtilisationCertificateModel>? UtilisationCertificate { get; set; }
        public List<SchemeForm3Model>? Form3 { get; set; }

        public bool CanEdit_UtilisationCertificate { get; set; }
        public bool CanView_UtilisationCertificate { get; set; }
        public bool CanEdit_Form3 { get; set; }
        public bool CanView_Form3 { get; set; }
        public List<GeneralConfigurationModel>? generalConfigurations { get; set; }

    }
}
