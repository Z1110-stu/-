namespace ChangchunMetroGIS.Models
{
    public class SessionContext
    {
        public SessionContext(AppUser user)
        {
            CurrentUser = user;
        }

        public AppUser CurrentUser { get; private set; }
    }
}
