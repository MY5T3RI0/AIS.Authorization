namespace AIS.Authorization.Pages.Admin.ApiScopes.All
{
    public class ViewModel
    {
        public List<ApiScopeViewModel> ApiScopes { get; set; }
    }

    public class ApiScopeViewModel
    {
        public string? Name { get; set; }
    }
}