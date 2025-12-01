using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace AIS.Authorization
{
    public static class IdentityServerConfiguration
    {
        public static IEnumerable<Client> GetClients() =>
        [
            new Client
            {
                ClientId = "client_id",
                ClientSecrets = { new Secret("client_secret".ToSha256()) },

                AllowedGrantTypes = GrantTypes.ClientCredentials,
                AllowedScopes =
                {
                    "OrdersAPI"
                }
            },
            new Client
            {
                ClientId = "client_id_mvc",
                ClientSecrets = { new Secret("client_secret_mvc".ToSha256()) },

                AllowedGrantTypes = GrantTypes.Code,
                AllowedScopes =
                {
                    "OrdersAPI",
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                },

                RedirectUris = { "https://localhost:7004/signin-oidc" },

                PostLogoutRedirectUris = { "https://localhost:7004/signout-callback-oidc" },

                AllowOfflineAccess = true,

                //AccessTokenLifetime = 5,

                //AlwaysIncludeUserClaimsInIdToken = true,
            },
            new Client
            {
                ClientId = "client_id_swagger",
                ClientSecrets = { new Secret("client_secret_swagger".ToSha256()) },

                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                AllowedCorsOrigins = { "https://localhost:7005" },
                AllowedScopes =
                {
                    "SwaggerAPI",
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                },
            }
            ,
            new Client
            {
                ClientId = "client_id_js",
                RequireClientSecret = false,
                RequireConsent = false,
                RequirePkce = true,
                AllowedGrantTypes = GrantTypes.Code,
                AllowedCorsOrigins = { "https://localhost:7006" },
                AllowedScopes =
                {
                    "OrdersAPI",
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                },

                RedirectUris = { "https://localhost:7006/callback.html" , "https://localhost:7006/refresh.html"},
                PostLogoutRedirectUris = { "https://localhost:7006/index.html" },
            }
        ];

        public static IEnumerable<ApiScope> GetApiScopes() =>
        [
            new ApiScope("OrdersAPI"),
            new ApiScope("SwaggerAPI")
        ];

        public static IEnumerable<ApiResource> GetApiResources() =>
        [
            new ApiResource("OrdersAPI", "Orders API")
            {
                Scopes = ["OrdersAPI"]
            },
            new ApiResource("SwaggerAPI", "Swagger API")
            {
                Scopes = ["SwaggerAPI"]
            }
        ];

        public static IEnumerable<IdentityResource> GetIdentityResources() =>
        [
            new IdentityResources.OpenId(),
            new IdentityResources.Profile()
        ];
    }
}
