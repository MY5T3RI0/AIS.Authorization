using Duende.IdentityModel;
using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AIS.Authorization.Pages.Admin.Clients.Create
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

        public IActionResult OnGet()
        {
            Input = new InputModel
            {
                RequireConsent = false,
                RequireClientSecret = true,
                RequirePkce = true,
                AllowOfflineAccess = false,
                AccessTokenLifeTime = 3600
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Проверка на наличие ClientId и его уникальность
            if (string.IsNullOrEmpty(Input.ClientId) ||
                _configurationDbContext.Clients.Any(c => c.ClientId == Input.ClientId))
            {
                ModelState.AddModelError("Input.ClientId", "Invalid or duplicate client id");
            }

            // Проверка на валидность модели
            if (!ModelState.IsValid)
                return Page();

            // Создание нового клиента
            var newClient = new Duende.IdentityServer.Models.Client
            {
                ClientId = Input.ClientId ?? string.Empty,
                ClientSecrets = Input.ClientSecrets?.Split(';')?.Select(x => new Duende.IdentityServer.Models.Secret(x.ToSha256())).ToList() ?? [],
                RequireClientSecret = Input.RequireClientSecret,
                RequireConsent = Input.RequireConsent,
                RequirePkce = Input.RequirePkce,
                AllowOfflineAccess = Input.AllowOfflineAccess,
                AllowedGrantTypes = Input.AllowedGrantTypes?.Split(';') ?? [],
                AllowedCorsOrigins = Input.AllowedCorsOrigins?.Split(';') ?? [],
                AllowedScopes = Input.AllowedScopes?.Split(';') ?? [],
                RedirectUris = Input.RedirectUris?.Split(';') ?? [],
                PostLogoutRedirectUris = Input.PostLogoutUris?.Split(';') ?? [],
                AccessTokenLifetime = Input.AccessTokenLifeTime ?? 3600
            };

            try
            {
                // Добавление нового клиента в контекст базы данных
                _configurationDbContext.Clients.Add(newClient.ToEntity());

                // Сохранение изменений в базе данных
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

    }
}
