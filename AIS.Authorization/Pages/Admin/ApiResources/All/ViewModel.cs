namespace AIS.Authorization.Pages.Admin.ApiResources.All
{
    public class ViewModel
    {
        public List<ApiResourceViewModel> ApiResources { get; set; }
    }

    public class ApiResourceViewModel
    {
        public string? Name { get; set; }
        public string? DisplayName { get; set; }
        public string? Scopes { get; set; }
    }
}