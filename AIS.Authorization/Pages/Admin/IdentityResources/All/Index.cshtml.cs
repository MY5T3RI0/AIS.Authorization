using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.IdentityResources.All
{
    [SecurityHeaders]
    [Authorize]
    public class Index : PageModel
    {
        private readonly ConfigurationDbContext _configurationDbContext;

        public ViewModel View { get; set; } = default!;

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        private readonly List<Duende.IdentityServer.Models.IdentityResource> StandardIdentityResources =
        [
            new Duende.IdentityServer.Models.IdentityResources.OpenId(),
            new Duende.IdentityServer.Models.IdentityResources.Profile(),
            new Duende.IdentityServer.Models.IdentityResources.Address(),
            new Duende.IdentityServer.Models.IdentityResources.Email(),
            new Duende.IdentityServer.Models.IdentityResources.Phone(),
        ];

        public Index(ConfigurationDbContext configurationDbContext)
        {
            _configurationDbContext = configurationDbContext;
        }

        public async Task OnGetAsync()
        {
            var identityResources = await _configurationDbContext.IdentityResources
                .Select(x => new IdentityResourceViewModel
                {
                    Name = x.Name
                })
                .ToListAsync();

            View = new ViewModel
            {
                IdentityResources = identityResources,
                StandardIdentityResources = StandardIdentityResources
            };
        }

        public async Task<IActionResult> OnPostCreate()
        {
            var selectedResourceName = Input.IdentityResource;

            // Найдите стандартный ресурс по имени
            var selectedResource = StandardIdentityResources
                .FirstOrDefault(r => r.Name == selectedResourceName);

            if (selectedResource != null)
            {
                _configurationDbContext.IdentityResources.Add(selectedResource.ToEntity());
                await _configurationDbContext.SaveChangesAsync();
            }
            return RedirectToAction("OnGetAsync");
        }

        public async Task<IActionResult> OnPostDelete(string identityResourceName)
        {
            var identityResource = await _configurationDbContext.IdentityResources.FirstOrDefaultAsync(x => x.Name == identityResourceName);

            if (identityResource != null)
            {
                _configurationDbContext.IdentityResources.Remove(identityResource);
                await _configurationDbContext.SaveChangesAsync();
            }

            return RedirectToAction("OnGetAsync");
        }
    }
}
