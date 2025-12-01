using Duende.IdentityModel;
using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.Clients.Edit
{
    [SecurityHeaders]
    [Authorize]
    public class Index : PageModel
    {
        private readonly ConfigurationDbContext _configurationDbContext;

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public Index(ConfigurationDbContext configurationDbContext)
        {
            _configurationDbContext = configurationDbContext;
        }

        public IActionResult OnGet(string clientId)
        {
            var client = _configurationDbContext.Clients
                .Include(c => c.AllowedScopes)
                .Include(c => c.AllowedGrantTypes)
                .Include(c => c.AllowedCorsOrigins)
                .Include(c => c.RedirectUris)
                .Include(c => c.PostLogoutRedirectUris)
                .Include(c => c.ClientSecrets)
                .FirstOrDefault(x => x.ClientId == clientId);

            if (client == null)
            {
                return NotFound();
            }

            Input = new InputModel
            {
                ClientId = client?.ClientId,
                AccessTokenLifeTime = client?.AccessTokenLifetime,

                AllowedScopes = client?.AllowedScopes != null
                    ? string.Join(';', client.AllowedScopes.Select(x => x.Scope))
                    : string.Empty,

                AllowedGrantTypes = client?.AllowedGrantTypes != null
                    ? string.Join(';', client.AllowedGrantTypes.Select(x => x.GrantType))
                    : string.Empty,

                ClientSecrets = client?.ClientSecrets != null
                    ? string.Join(';', client.ClientSecrets.Select(x => x.Value))
                    : string.Empty,

                AllowedCorsOrigins = client?.AllowedCorsOrigins != null
                    ? string.Join(';', client.AllowedCorsOrigins.Select(x => x.Origin))
                    : string.Empty,

                RedirectUris = client?.RedirectUris != null
                    ? string.Join(';', client.RedirectUris.Select(x => x.RedirectUri))
                    : string.Empty,

                PostLogoutUris = client?.PostLogoutRedirectUris != null
                    ? string.Join(';', client.PostLogoutRedirectUris.Select(x => x.PostLogoutRedirectUri))
                    : string.Empty,

                RequireClientSecret = client?.RequireClientSecret ?? true,
                RequireConsent = client?.RequireConsent ?? false,
                RequirePkce = client?.RequirePkce ?? true,
                AllowOfflineAccess = client?.AllowOfflineAccess ?? false
            };

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            // Проверка на валидность модели
            if (!ModelState.IsValid)
                return Page();

            var client = _configurationDbContext.Clients
                .Include(c => c.AllowedScopes)
                .Include(c => c.AllowedGrantTypes)
                .Include(c => c.AllowedCorsOrigins)
                .Include(c => c.RedirectUris)
                .Include(c => c.PostLogoutRedirectUris)
                .Include(c => c.ClientSecrets)
                .FirstOrDefault(x => x.ClientId == Input.ClientId);

            if (client == null)
            {
                ModelState.AddModelError("Input.ClientId", "Client not found");
                return Page();
            }

            client.ClientSecrets = UpdateValue(Input.ClientSecrets, client.ClientSecrets, x => new ClientSecret { Value = x });
            client.AllowedGrantTypes = UpdateValue(Input.AllowedGrantTypes, client.AllowedGrantTypes, x => new ClientGrantType { GrantType = x.Trim() });
            client.AllowedCorsOrigins = UpdateValue(Input.AllowedCorsOrigins, client.AllowedCorsOrigins, x => new ClientCorsOrigin { Origin = x.Trim() });
            client.AllowedScopes = UpdateValue(Input.AllowedScopes, client.AllowedScopes, x => new ClientScope { Scope = x.Trim() });
            client.RedirectUris = UpdateValue(Input.RedirectUris, client.RedirectUris, x => new ClientRedirectUri { RedirectUri = x.Trim() });
            client.PostLogoutRedirectUris = UpdateValue(Input.PostLogoutUris, client.PostLogoutRedirectUris, x => new ClientPostLogoutRedirectUri { PostLogoutRedirectUri = x.Trim() });

            client.ClientId = Input.ClientId ?? string.Empty;
            client.RequireClientSecret = Input.RequireClientSecret;
            client.RequireConsent = Input.RequireConsent;
            client.RequirePkce = Input.RequirePkce;
            client.AccessTokenLifetime = Input.AccessTokenLifeTime ?? 360;

            try
            {
                // Сохранение изменений в базе данных
                _configurationDbContext.Update(client);
                await _configurationDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Логирование ошибки и добавление сообщения в ModelState
                // Здесь можно использовать логирование, например, Serilog или другой механизм логирования
                ModelState.AddModelError(string.Empty, "An error occurred while saving the client: " + ex.Message);
                return Page();
            }

            return Redirect("/admin/clients/all");
        }

        private List<T> UpdateValue<T>(string? newValue, IEnumerable<T> value, Func<string, T> converter) =>
            newValue?.Split(';')?.Select(x => converter(x))?.ToList() ?? [];
    }
}