using System.ComponentModel.DataAnnotations;

namespace AIS.Authorization.Pages.Admin.ApiResources.Create
{
    public class InputModel
    {
        [Required]
        public string? Name { get; set; }
        public string? DisplayName { get; set; }
        [Required]
        public string? Scopes { get; set; }
    }
}