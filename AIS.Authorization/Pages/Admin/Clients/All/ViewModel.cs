namespace AIS.Authorization.Pages.Admin.Clients.All
{
    public class ViewModel
    {
        public List<ClientViewModel> Clients { get; set; }
    }

    public class ClientViewModel
    {
        public string ClientId { get; set; } = string.Empty;
        public string? AllowedGrantTypes { get; set; }
        public string? AllowedScopes { get; set; }
    }
}