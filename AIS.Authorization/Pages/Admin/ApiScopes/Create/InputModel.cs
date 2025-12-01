using System.ComponentModel.DataAnnotations;

namespace AIS.Authorization.Pages.Admin.ApiScopes.Create
{
    public class InputModel
    {
        [Required]
        public string? Name { get; set; }
    }
}