namespace Model
{
    public class UserPrivillageInfoModel
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string JobTitle { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Designation { get; set; } = null!;
        public bool IsSuperAdmin { get; set; }
        public List<int>? DistrictsIds { get; set; }
        public List<int>? SchemesIds { get; set; }
        public List<int>? BankIds { get; set; }
        public List<int>? BranchIds { get; set; }

        public List<UserRolePrivileagesModel> Privillage { get; set; } = null!;
    }
}
