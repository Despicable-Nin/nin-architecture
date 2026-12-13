using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    [HttpPost]
    public IActionResult Login() => Ok();

    [HttpPost("refresh")]
    public IActionResult RefreshToken() => Ok();
}
