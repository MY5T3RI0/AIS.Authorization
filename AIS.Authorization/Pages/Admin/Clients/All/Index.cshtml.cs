using Duende.IdentityServer.EntityFramework.DbContexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.Clients.All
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
            var clients = await _configurationDbContext.Clients
                .Include(x => x.AllowedGrantTypes)
                .Include(x => x.AllowedScopes)
                .Select(x => new ClientViewModel
                {
                    ClientId = x.ClientId,

                    AllowedScopes = x.AllowedScopes != null
                        ? string.Join(", ", x.AllowedScopes.Select(x => x.Scope))
                        : string.Empty,

                    AllowedGrantTypes = x.AllowedGrantTypes != null
                        ? string.Join(", ", x.AllowedGrantTypes.Select(x => x.GrantType))
                        : string.Empty
                })
                .ToListAsync();

            View = new ViewModel
            {
                Clients = clients
            };
        }

        public IActionResult OnPostEdit(string clientId)
        {
            return RedirectToPage("/admin/clients/Edit/Index", new { clientId });
        }

        public async Task<IActionResult> OnPostDelete(string clientId)
        {
            var client = await _configurationDbContext.Clients.FirstOrDefaultAsync(x => x.ClientId == clientId);
            if (client != null)
            {
                _configurationDbContext.Clients.Remove(client);
                await _configurationDbContext.SaveChangesAsync();
            }
            return RedirectToAction("OnGetAsync");
        }

        public IActionResult OnPostOpen(string clientId)
        {
            return RedirectToPage("/admin/clients/Details/Index", new { clientId });
        }

    }
}
