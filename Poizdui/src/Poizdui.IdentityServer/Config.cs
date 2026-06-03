using Duende.IdentityServer.Models;

namespace Poizdui.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
        new IdentityResources.Email(),
        new IdentityResource("roles", "User Roles", ["role"])
    ];

    public static IEnumerable<ApiScope> ApiScopes =>
    [
        new ApiScope("poizdui.api", "Poizdui API", ["email", "given_name", "family_name", "role"])
    ];

    public static IEnumerable<Client> Clients(IConfiguration config)
    {
        return
        [
            new Client
            {
                ClientId = "poizdui.web",
                ClientName = "Poizdui Web App",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RedirectUris = config.GetSection("IdentityServer:WebRedirectUris").Get<string[]>() ?? [],
                PostLogoutRedirectUris = config.GetSection("IdentityServer:WebPostLogoutUris").Get<string[]>() ?? [],
                AllowedCorsOrigins = config.GetSection("IdentityServer:WebCorsOrigins").Get<string[]>() ?? [],
                AllowedScopes = ["openid", "profile", "email", "poizdui.api", "roles"],
                AllowOfflineAccess = true,
                AlwaysIncludeUserClaimsInIdToken = true
            },
            new Client
            {
                ClientId = "poizdui.mobile",
                ClientName = "Poizdui Mobile App",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RedirectUris = config.GetSection("IdentityServer:MobileRedirectUris").Get<string[]>() ?? [],
                PostLogoutRedirectUris = config.GetSection("IdentityServer:MobilePostLogoutUris").Get<string[]>() ?? [],
                AllowedScopes = ["openid", "profile", "email", "poizdui.api"],
                AllowOfflineAccess = true,
                AlwaysIncludeUserClaimsInIdToken = true
            }
        ];
    }
}