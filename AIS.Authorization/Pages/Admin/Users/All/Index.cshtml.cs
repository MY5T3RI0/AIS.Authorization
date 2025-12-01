using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AIS.Authorization.Pages.Admin.Users.All
{
    [SecurityHeaders]
    [Authorize]
    public class Index : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ViewModel View { get; set; } = default!;

        public Index(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task OnGetAsync()
        {
            var users = await _userManager.Users
                .Select(x => new UserViewModel
                {
                    Username = x.UserName,
                })
                .ToListAsync();

            View = new ViewModel
            {
                Users = users
            };
        }

        public IActionResult OnPostEdit(string userName)
        {
            return RedirectToPage("/admin/users/Edit/Index", new { userName });
        }

        public async Task<IActionResult> OnPostDelete(string userName)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == userName);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction("OnGetAsync");
        }

        public IActionResult OnPostOpen(string userName)
        {
            return RedirectToPage("/admin/users/Details/Index", new { userName });
        }

    }
}
