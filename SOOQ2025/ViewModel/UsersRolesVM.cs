namespace SOOQ2025.ViewModel
{
    public class UsersRolesVM
    {
        public UsersRolesVM()
        {
            Roles = new List<RoleVM>();
        }
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<RoleVM> Roles { get; set; }
    }
}
