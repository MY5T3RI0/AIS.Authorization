using Duende.IdentityServer.EntityFramework.DbContexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.ApiScopes.All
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
            var apiScopes = await _configurationDbContext.ApiScopes
                .Select(x => new ApiScopeViewModel
                {
                    Name = x.Name
                })
                .ToListAsync();

            View = new ViewModel
            {
                ApiScopes = apiScopes
            };
        }

        public async Task<IActionResult> OnPostDelete(string apiScopeName)
        {
            var apiScope = await _configurationDbContext.ApiScopes.FirstOrDefaultAsync(x => x.Name == apiScopeName);
            if (apiScope != null)
            {
                _configurationDbContext.ApiScopes.Remove(apiScope);
                await _configurationDbContext.SaveChangesAsync();
            }
            return RedirectToAction("OnGetAsync");
        }

    }
}
