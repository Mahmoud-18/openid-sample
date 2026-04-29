using OpenIddict.Abstractions;

namespace Fabritec.AuthServer.Services;

public sealed class OpenIddictSeeder(
    IOpenIddictApplicationManager applicationManager,
    IOpenIddictScopeManager scopeManager)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedScopesAsync(cancellationToken);
        await SeedMvcClientAsync(cancellationToken);
        await SeedAngularClientAsync(cancellationToken);
        await SeedSwaggerClientAsync(cancellationToken);
    }

    private async Task SeedScopesAsync(CancellationToken cancellationToken)
    {
        if (await scopeManager.FindByNameAsync("fabritec_api", cancellationToken) is null)
        {
            await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
            {
                Name = "fabritec_api",
                DisplayName = "Fabritec trial API",
                Resources = { "fabritec_api" }
            }, cancellationToken);
        }
    }

    private async Task SeedMvcClientAsync(CancellationToken cancellationToken)
    {
        if (await applicationManager.FindByClientIdAsync("fabritec-mvc-client", cancellationToken) is not null)
        {
            return;
        }

        await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = "fabritec-mvc-client",
            ClientSecret = "local-dev-secret",
            ClientType = OpenIddictConstants.ClientTypes.Confidential,
            ConsentType = OpenIddictConstants.ConsentTypes.Implicit,
            DisplayName = "Fabritec MVC Client",
            RedirectUris = { new Uri("https://localhost:7001/signin-oidc") },
            PostLogoutRedirectUris = { new Uri("https://localhost:7001/signout-callback-oidc") },
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.Endpoints.EndSession,
                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                OpenIddictConstants.Permissions.ResponseTypes.Code,
                OpenIddictConstants.Permissions.Scopes.Email,
                OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.OfflineAccess,
                OpenIddictConstants.Permissions.Scopes.Profile,
                OpenIddictConstants.Permissions.Prefixes.Scope + "fabritec_api"
            },
            Requirements =
            {
                OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
            }
        }, cancellationToken);
    }

    private async Task SeedAngularClientAsync(CancellationToken cancellationToken)
    {
        if (await applicationManager.FindByClientIdAsync("fabritec-angular-client", cancellationToken) is not null)
        {
            return;
        }

        await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = "fabritec-angular-client",
            ClientType = OpenIddictConstants.ClientTypes.Public,
            ConsentType = OpenIddictConstants.ConsentTypes.Implicit,
            DisplayName = "Fabritec Angular Client",
            RedirectUris =
            {
                new Uri("http://localhost:4200/auth/callback"),
                new Uri("http://localhost:4200/silent-refresh.html")
            },
            PostLogoutRedirectUris = { new Uri("http://localhost:4200/") },
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.Endpoints.EndSession,
                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                OpenIddictConstants.Permissions.ResponseTypes.Code,
                OpenIddictConstants.Permissions.Scopes.Email,
                OpenIddictConstants.Permissions.Scopes.Profile,
                OpenIddictConstants.Permissions.Prefixes.Scope + "fabritec_api"
            },
            Requirements =
            {
                OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
            }
        }, cancellationToken);
    }

    private async Task SeedSwaggerClientAsync(CancellationToken cancellationToken)
    {
        if (await applicationManager.FindByClientIdAsync("fabritec-swagger", cancellationToken) is not null)
        {
            return;
        }

        await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = "fabritec-swagger",
            ClientType = OpenIddictConstants.ClientTypes.Public,
            ConsentType = OpenIddictConstants.ConsentTypes.Implicit,
            DisplayName = "Fabritec API Swagger",
            RedirectUris = { new Uri("https://localhost:7002/swagger/oauth2-redirect.html") },
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                OpenIddictConstants.Permissions.ResponseTypes.Code,
                OpenIddictConstants.Permissions.Scopes.Email,
                OpenIddictConstants.Permissions.Scopes.Profile,
                OpenIddictConstants.Permissions.Prefixes.Scope + "fabritec_api"
            },
            Requirements =
            {
                OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
            }
        }, cancellationToken);
    }
}
