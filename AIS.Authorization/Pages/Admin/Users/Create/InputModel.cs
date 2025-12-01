// Copyright (c) Duende Software. All rights reserved.
// See LICENSE in the project root for license information.


// Copyright (c) Duende Software. All rights reserved.
// See LICENSE in the project root for license information.

using System.ComponentModel.DataAnnotations;

namespace AIS.Authorization.Pages.Admin.Users.Create
{
    public class InputModel
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}