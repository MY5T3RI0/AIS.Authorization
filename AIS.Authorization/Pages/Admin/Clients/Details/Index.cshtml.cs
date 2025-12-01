using Duende.IdentityServer.EntityFramework.DbContexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.Clients.Details
{
    [SecurityHeaders]
    [Authorize]
    public class Index : PageModel
    {
        private readonly ConfigurationDbContext _configurationDbContext;

        public ViewModel View { get; set; } = default!;

        public Index(ConfigurationDbContext configurationDbContext)
        {
            _configurationDbContext = configurationDbContext;
        }

        public async Task OnGetAsync(string clientId)
        {
            var client = await _configurationDbContext.Clients
                .Include(x => x.AllowedGrantTypes)
                .Include(x => x.AllowedScopes)
                .Include(x => x.RedirectUris)
                .Include(x => x.PostLogoutRedirectUris)
                .Include(x => x.AllowedCorsOrigins)
                .Include(x => x.ClientSecrets)
                .FirstOrDefaultAsync(x => x.ClientId == clientId);

            if (client == null)
                return;

            View = new ViewModel
            {
                ClientId = client.ClientId,

                AllowedScopes = client.AllowedScopes != null
                        ? string.Join(", ", client.AllowedScopes.Select(x => x.Scope))
                        : string.Empty,

                AllowedGrantTypes = client.AllowedGrantTypes != null
                        ? string.Join(", ", client.AllowedGrantTypes.Select(x => x.GrantType))
                        : string.Empty,

                ClientSecrets = client.ClientSecrets != null
                        ? string.Join(", ", client.ClientSecrets.Select(x => x.Value))
                        : string.Empty,

                AllowedCorsOrigins = client.AllowedCorsOrigins != null
                        ? string.Join(", ", client.AllowedCorsOrigins.Select(x => x.Origin))
                        : string.Empty,

                RedirectUris = client.RedirectUris != null
                        ? string.Join(", ", client.RedirectUris.Select(x => x.RedirectUri))
                        : string.Empty,

                PostLogoutUris = client.PostLogoutRedirectUris != null
                        ? string.Join(", ", client.PostLogoutRedirectUris.Select(x => x.PostLogoutRedirectUri))
                        : string.Empty,

                RequireClientSecret = client.RequireClientSecret,
                RequireConsent = client.RequireConsent,
                RequirePkce = client.RequirePkce,
                AllowOfflineAccess = client.AllowOfflineAccess,

                AccessTokenLifeTime = client.AccessTokenLifetime
            };
        }
    }
}
