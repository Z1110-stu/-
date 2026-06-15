namespace ChangchunMetroGIS.Models
{
    public class AppUser
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleDisplayName { get; set; }
        public bool CanManageUsers { get; set; }
        public bool CanEditMetroData { get; set; }
        public bool IsActive { get; set; }
        public bool MustChangePassword { get; set; }
    }
}
