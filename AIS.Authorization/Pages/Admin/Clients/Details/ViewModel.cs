namespace AIS.Authorization.Pages.Admin.Clients.Details
{
    public class ViewModel
    {
        public string ClientId { get; set; } = string.Empty;
        public string? AllowedGrantTypes { get; set; }
        public string? AllowedScopes { get; set; }
        public int? AccessTokenLifeTime { get; set; }
        public string? ClientSecrets { get; set; }
        public string? RedirectUris { get; set; }
        public string? PostLogoutUris { get; set; }
        public string? AllowedCorsOrigins { get; set; }

        public bool AllowOfflineAccess { get; set; }
        public bool RequireClientSecret { get; set; }
        public bool RequireConsent { get; set; }
        public bool RequirePkce { get; set; }
    }
}