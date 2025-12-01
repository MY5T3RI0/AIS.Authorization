// Copyright (c) Duende Software. All rights reserved.
// See LICENSE in the project root for license information.

using AIS.Authorization.Pages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AIS.Authorization.Pages.Device
{
    [SecurityHeaders]
    [Authorize]
    public class SuccessModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
