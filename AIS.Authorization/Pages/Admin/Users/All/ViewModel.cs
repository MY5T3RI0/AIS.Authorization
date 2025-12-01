namespace AIS.Authorization.Pages.Admin.Users.All
{
    public class ViewModel
    {
        public List<UserViewModel> Users { get; set; }
    }

    public class UserViewModel
    {
        public string? Username { get; set; }
    }
}