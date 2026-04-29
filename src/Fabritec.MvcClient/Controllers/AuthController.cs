using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fabritec.MvcClient.Controllers;

public sealed class AuthController : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = "/")
    {
        return Challenge(new AuthenticationProperties
        {
            RedirectUri = Url.IsLocalUrl(returnUrl) ? returnUrl : "/"
        }, OpenIdConnectDefaults.AuthenticationScheme);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult LogoutLocal()
    {
        return SignOut(new AuthenticationProperties
        {
            RedirectUri = "/"
        }, CookieAuthenticationDefaults.AuthenticationScheme);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        return SignOut(new AuthenticationProperties
        {
            RedirectUri = "/"
        }, CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> FrontChannelLogout()
    {
        // Called by the Auth Server in an iframe during trial single logout.
        // This only clears the MVC client's local cookie; it does not call the
        // Auth Server again, which avoids logout loops.
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Headers.CacheControl = "no-store";
        return Content("MVC client signed out.");
    }
}
