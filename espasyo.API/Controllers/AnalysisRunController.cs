using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnalysisRunController : ControllerBase
{
    [HttpPost]
    public IActionResult Create() => Ok();

    [HttpGet]
    public IActionResult GetAll() => Ok();

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id) => Ok();

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id) => Ok();
}
