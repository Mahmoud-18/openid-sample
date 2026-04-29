using Fabritec.AuthServer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Fabritec.AuthServer.Controllers;

public sealed class UserInfoController(UserManager<ApplicationUser> userManager) : ControllerBase
{
    [Authorize(AuthenticationSchemes = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)]
    [HttpGet("~/connect/userinfo")]
    [HttpPost("~/connect/userinfo")]
    public async Task<IActionResult> UserInfo()
    {
        var userId = User.GetClaim(Claims.Subject);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Challenge(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        var claims = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            [Claims.Subject] = user.Id,
            [Claims.Name] = user.FullName.Length > 0 ? user.FullName : user.Email ?? user.UserName ?? user.Id
        };

        if (User.HasScope(Scopes.Email) && !string.IsNullOrWhiteSpace(user.Email))
        {
            claims[Claims.Email] = user.Email;
        }

        if (User.HasScope(Scopes.Profile))
        {
            claims["given_name"] = user.FirstName;
            claims["family_name"] = user.LastName;
        }

        var roles = await userManager.GetRolesAsync(user);
        if (roles.Any())
        {
            claims[Claims.Role] = roles;
        }

        return Ok(claims);
    }
}
