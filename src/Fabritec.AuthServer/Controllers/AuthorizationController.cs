using System.Security.Claims;
using Fabritec.AuthServer.Models;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Fabritec.AuthServer.Controllers;

public sealed class AuthorizationController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ILogger<AuthorizationController> logger) : Controller
{
    [HttpGet("~/connect/authorize")]
    [HttpPost("~/connect/authorize")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Authorize()
    {
        var request = HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        var result = await HttpContext.AuthenticateAsync(IdentityConstants.ApplicationScheme);
        if (!result.Succeeded || request.HasPromptValue("login"))
        {
            if (request.HasPromptValue("none"))
            {
                return Forbid(
                    authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    properties: new AuthenticationProperties(new Dictionary<string, string?>
                    {
                        [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.LoginRequired,
                        [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                            "The user is not logged in."
                    }));
            }

            var promptless = Request.PathBase + Request.Path + QueryString.Create(
                Request.HasFormContentType
                    ? Request.Form.Where(parameter => parameter.Key != Parameters.Prompt)
                    : Request.Query.Where(parameter => parameter.Key != Parameters.Prompt));

            return Challenge(new AuthenticationProperties
            {
                RedirectUri = promptless
            }, IdentityConstants.ApplicationScheme);
        }

        var user = await userManager.GetUserAsync(result.Principal!)
            ?? throw new InvalidOperationException("The logged-in user cannot be loaded.");

        var principal = await CreatePrincipalAsync(user, request);
        logger.LogInformation("Issued authorization response for {Email} to client {ClientId}.", user.Email, request.ClientId);

        return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [HttpGet("~/connect/logout")]
    [HttpPost("~/connect/logout")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Logout()
    {
        var request = HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        if (User.Identity?.IsAuthenticated == true)
        {
            logger.LogInformation("Federated logout for {Name}.", User.Identity.Name);
        }

        await signInManager.SignOutAsync();

        var clientRedirectUri = request.PostLogoutRedirectUri ?? Url.Action("Index", "Home", values: null, protocol: Request.Scheme)!;
        if (!string.IsNullOrWhiteSpace(request.State) && !string.IsNullOrWhiteSpace(request.PostLogoutRedirectUri))
        {
            clientRedirectUri = QueryHelpers.AddQueryString(clientRedirectUri, Parameters.State, request.State);
        }

        // Single logout needs cooperation from every already-signed-in client.
        // MVC can be cleared in a same-site HTTPS iframe. Angular is HTTP in this
        // trial, so we route the final top-level navigation through Angular's
        // front-channel page to avoid HTTPS -> HTTP mixed-content iframe blocking.
        var finalRedirectUri = QueryHelpers.AddQueryString(
            "http://localhost:4200/front-channel-logout.html",
            "returnUrl",
            clientRedirectUri);

        return View("LoggedOut", new LoggedOutViewModel
        {
            FinalRedirectUri = finalRedirectUri,
            FrontChannelLogoutUris =
            [
                "https://localhost:7001/Auth/FrontChannelLogout"
            ]
        });
    }

    private async Task<ClaimsPrincipal> CreatePrincipalAsync(ApplicationUser user, OpenIddictRequest request)
    {
        var identity = new ClaimsIdentity(
            authenticationType: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
            nameType: Claims.Name,
            roleType: Claims.Role);

        identity.AddClaim(Claims.Subject, user.Id);
        identity.AddClaim(Claims.Name, user.FullName.Length > 0 ? user.FullName : user.Email ?? user.UserName ?? user.Id);

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            identity.AddClaim(Claims.Email, user.Email);
        }

        foreach (var role in await userManager.GetRolesAsync(user))
        {
            identity.AddClaim(Claims.Role, role);
        }

        var principal = new ClaimsPrincipal(identity);
        principal.SetScopes(request.GetScopes());

        if (principal.HasScope("fabritec_api"))
        {
            principal.SetResources("fabritec_api");
        }

        foreach (var claim in principal.Claims)
        {
            claim.SetDestinations(GetDestinations(claim));
        }

        return principal;
    }

    private static IEnumerable<string> GetDestinations(Claim claim)
    {
        // OpenIddict does not blindly copy claims into tokens. Destinations make
        // the trial explicit: ID tokens identify the user, access tokens serve APIs.
        return claim.Type switch
        {
            Claims.Subject => [Destinations.AccessToken, Destinations.IdentityToken],
            Claims.Name => [Destinations.AccessToken, Destinations.IdentityToken],
            Claims.Email => [Destinations.AccessToken, Destinations.IdentityToken],
            Claims.Role => [Destinations.AccessToken, Destinations.IdentityToken],
            _ => [Destinations.AccessToken]
        };
    }
}
