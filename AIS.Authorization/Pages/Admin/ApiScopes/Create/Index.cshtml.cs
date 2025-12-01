using Duende.IdentityModel;
using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AIS.Authorization.Pages.Admin.ApiScopes.Create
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
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Input.Name) ||
                _configurationDbContext.ApiScopes.Any(c => c.Name == Input.Name))
            {
                ModelState.AddModelError("Input.Name", "Invalid or duplicate api scope");
            }

            // Проверка на валидность модели
            if (!ModelState.IsValid)
                return Page();

            // Создание нового клиента
            var newApiScope = new Duende.IdentityServer.Models.ApiScope
            {
                Name = Input.Name ?? string.Empty
            };

            try
            {
                _configurationDbContext.ApiScopes.Add(newApiScope.ToEntity());

                // Сохранение изменений в базе данных
                await _configurationDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Логирование ошибки и добавление сообщения в ModelState
                ModelState.AddModelError(string.Empty, "An error occurred while saving the api scope: " + ex.Message);
                return Page();
            }

            return Redirect("/admin/apiScopes/all");
        }

    }
}
