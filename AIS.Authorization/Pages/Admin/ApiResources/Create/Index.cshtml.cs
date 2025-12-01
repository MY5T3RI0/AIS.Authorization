using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AIS.Authorization.Pages.Admin.ApiResources.Create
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
                _configurationDbContext.ApiResources.Any(c => c.Name == Input.Name))
            {
                ModelState.AddModelError("Input.Name", "Invalid or duplicate api resource");
            }

            // Проверка на валидность модели
            if (!ModelState.IsValid)
                return Page();

            var newApiResource = new Duende.IdentityServer.Models.ApiResource
            {
                Name = Input.Name ?? string.Empty,
                DisplayName = Input.DisplayName ?? string.Empty,
                Scopes = Input.Scopes?.Split(';')?.ToList() ?? [],
            };

            try
            {
                _configurationDbContext.ApiResources.Add(newApiResource.ToEntity());

                // Сохранение изменений в базе данных
                await _configurationDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Логирование ошибки и добавление сообщения в ModelState
                ModelState.AddModelError(string.Empty, "An error occurred while saving the api resource: " + ex.Message);
                return Page();
            }

            return Redirect("/admin/apiResources/all");
        }

    }
}
