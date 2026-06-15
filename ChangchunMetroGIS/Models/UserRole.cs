namespace ChangchunMetroGIS.Models
{
    public class UserRole
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string DisplayName { get; set; }
        public bool CanManageUsers { get; set; }
        public bool CanEditMetroData { get; set; }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}
