using System.ComponentModel.DataAnnotations;

namespace AIS.Authorization.Pages.Admin.Clients.Create
{
    public class InputModel
    {
        [Required]
        public string? ClientId { get; set; }

        public int? AccessTokenLifeTime { get; set; }

        [Required]
        public string? ClientSecrets { get; set; }

        public string? AllowedGrantTypes { get; set; }
        public string? AllowedScopes { get; set; }
        public string? RedirectUris { get; set; }
        public string? PostLogoutUris { get; set; }
        public string? AllowedCorsOrigins { get; set; }

        public bool AllowOfflineAccess { get; set; }
        public bool RequireClientSecret { get; set; }
        public bool RequireConsent { get; set; }
        public bool RequirePkce { get; set; }
    }
}