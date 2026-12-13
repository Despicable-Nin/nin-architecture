using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrecinctsController : ControllerBase
{
    [HttpGet("streets")]
    public IActionResult GetAllPrecinctStreets() => Ok();

    [HttpGet("{code}/streets")]
    public IActionResult GetPrecinctStreets(string code) => Ok();
}
