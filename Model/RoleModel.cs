namespace Model
{
    public class RolePrivileagesModel : DeletableModel
    {
        public int Id { get; set; }
        public int SchemeId { get; set; }
        public int StatusId { get; set; }
        public int RoleId { get; set; }

        public bool CanCreate { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanView { get; set; }
        public bool CanDelete { get; set; }
        public bool CanApprove { get; set; }
        public bool CanGetMail { get; set; }
        public bool CanGetSMS { get; set; }
        public bool CanMakePayment { get; set; }
        public bool CanReturn { get; set; }

        public bool CanViewForm3 { get; set; }
        public bool CanEditForm3 { get; set; }
        public bool CanViewUtilisationCertificate { get; set; }
        public bool CanEditUtilisationCertificate { get; set; }

        public string? Status { get; set; }
        public string? StatusCode { get; set; }
        public string? Scheme { get; set; }
        public string? Role { get; set; }
        public int Order { get; set; }
    }

    public class UserRolePrivileagesModel
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public bool CanCreate { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanView { get; set; }
        public bool CanDelete { get; set; }
        public bool CanApprove { get; set; }
        public bool CanGetMail { get; set; }
        public bool CanGetSMS { get; set; }
        public bool CanMakePayment { get; set; }
        public bool CanReturn { get; set; }

        public bool CanViewForm3 { get; set; }
        public bool CanEditForm3 { get; set; }
        public bool CanViewUtilisationCertificate { get; set; }
        public bool CanEditUtilisationCertificate { get; set; }

        public int StatusId { get; set; }
        public int SortOrder { get; set; }
        public string? StatusName { get; set; }
        public string? StatusNameTa { get; set; }
        public string? StatusCode { get; set; }

        public string? RoleName { get; set; }
        public string? RoleNameTa { get; set; }
        public string? RoleCode { get; set; }

        public int SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string? SchemeName_Ta { get; set; }
        public string? SchemeCode { get; set; }
    }

    public class RoleFormModel
    {
        public int SchemeId { get; set; }
        public string? SchemeIdString { get; set; }
        public List<RolePrivileagesModel>? Privillage { get; set; }
        public List<ConfigStatusModel>? StatusList { get; set; }
    }

    public class RoleModel
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleNameTa { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;

        // Audit Columns
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
