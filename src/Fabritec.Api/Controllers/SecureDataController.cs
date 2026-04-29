using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fabritec.Api.Controllers;

[ApiController]
[Route("api/secure-data")]
[Authorize]
public sealed class SecureDataController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Message = "This protected API data was returned with a Fabritec access token.",
            IssuedAtUtc = DateTimeOffset.UtcNow
        });
    }
}
