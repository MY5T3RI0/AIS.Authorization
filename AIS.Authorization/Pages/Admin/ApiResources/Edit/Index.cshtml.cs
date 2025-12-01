using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.ApiResources.Edit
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

        public IActionResult OnGet(string apiResourceName)
        {
            var apiResource = _configurationDbContext.ApiResources
                .Include(c => c.Scopes)
                .FirstOrDefault(x => x.Name == apiResourceName);

            if (apiResource == null)
            {
                ModelState.AddModelError("Input.Name", "Api resource not found");
                return Page();
            }

            Input = new InputModel
            {
                Name = apiResource?.Name,
                DisplayName = apiResource?.DisplayName,

                Scopes = apiResource?.Scopes != null
                    ? string.Join(';', apiResource.Scopes.Select(x => x.Scope))
                    : string.Empty,
            };

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            // Проверка на валидность модели
            if (!ModelState.IsValid)
                return Page();

            var apiResource = _configurationDbContext.ApiResources
                .Include(c => c.Scopes)
                .FirstOrDefault(x => x.Name == Input.Name);

            if (apiResource == null)
            {
                ModelState.AddModelError("Input.Name", "Api resource not found");
                return Page();
            }

            apiResource.Scopes = UpdateValue(Input.Scopes, apiResource.Scopes, x => new ApiResourceScope { Scope = x });

            apiResource.Name = Input.Name ?? string.Empty;
            apiResource.DisplayName = Input.DisplayName ?? string.Empty;

            try
            {
                // Сохранение изменений в базе данных
                _configurationDbContext.Update(apiResource);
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

        private List<T> UpdateValue<T>(string? newValue, IEnumerable<T> value, Func<string, T> converter) =>
            newValue?.Split(';')?.Select(x => converter(x))?.ToList() ?? [];
    }
}