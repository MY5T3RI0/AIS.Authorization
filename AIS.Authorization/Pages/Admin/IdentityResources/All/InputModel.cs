using System.ComponentModel.DataAnnotations;

namespace AIS.Authorization.Pages.Admin.IdentityResources.All
{
    public class InputModel
    {
        [Required]
        public string? IdentityResource { get; set; }
    }
}