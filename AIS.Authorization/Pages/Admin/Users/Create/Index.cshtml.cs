using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AIS.Authorization.Pages.Admin.Users.Create
{
    [SecurityHeaders]
    [AllowAnonymous]
    public class Index : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public Index(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult OnGet(string? returnUrl)
        {
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (Input.Username == null || await _userManager.FindByNameAsync(Input.Username) != null)
            {
                ModelState.AddModelError("Input.Username", "Invalid username");
            }

            if (ModelState.IsValid)
            {
                var createResult = await _userManager.CreateAsync(new IdentityUser(Input.Username), Input.Password);

                if (!createResult.Succeeded)
                {
                    foreach (var error in createResult.Errors)
                    {
                        ModelState.AddModelError("Input", error.Description);
                    }
                }
            }

            return Redirect("/admin/users/all");
        }
    }
}
