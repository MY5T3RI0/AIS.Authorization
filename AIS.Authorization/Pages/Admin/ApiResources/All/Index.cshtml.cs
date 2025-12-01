using Duende.IdentityServer.EntityFramework.DbContexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.ApiResources.All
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

        public async Task OnGetAsync()
        {
            var apiResources = await _configurationDbContext.ApiResources
                .Include(x => x.Scopes)
                .Select(x => new ApiResourceViewModel
                {
                    Name = x.Name,
                    DisplayName = x.DisplayName,

                    Scopes = x.Scopes != null
                        ? string.Join(", ", x.Scopes.Select(x => x.Scope))
                        : string.Empty,
                })
                .ToListAsync();

            View = new ViewModel
            {
                ApiResources = apiResources
            };
        }

        public IActionResult OnPostEdit(string apiResourceName)
        {
            return RedirectToPage("/admin/apiResources/Edit/Index", new { apiResourceName });
        }

        public async Task<IActionResult> OnPostDelete(string apiResourceName)
        {
            var apiResource = await _configurationDbContext.ApiResources.FirstOrDefaultAsync(x => x.Name == apiResourceName);
            if (apiResource != null)
            {
                _configurationDbContext.ApiResources.Remove(apiResource);
                await _configurationDbContext.SaveChangesAsync();
            }
            return RedirectToAction("OnGetAsync");
        }
    }
}
