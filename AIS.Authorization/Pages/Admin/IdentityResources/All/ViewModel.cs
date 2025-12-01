namespace AIS.Authorization.Pages.Admin.IdentityResources.All
{
    public class ViewModel
    {
        public List<IdentityResourceViewModel> IdentityResources { get; set; } = new List<IdentityResourceViewModel>();
        public List<Duende.IdentityServer.Models.IdentityResource> StandardIdentityResources { get; set; } = new List<Duende.IdentityServer.Models.IdentityResource>();
    }

    public class IdentityResourceViewModel
    {
        public string? Name { get; set; }
    }
}