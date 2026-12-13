using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GeocodingController : ControllerBase
{
    [HttpGet]
    public IActionResult Geocode() => Ok();
}
