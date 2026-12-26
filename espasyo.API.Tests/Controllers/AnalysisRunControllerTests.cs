#pragma warning disable CS8602
#pragma warning disable CS8600
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class AnalysisRunControllerTests
{
    private static ApplicationDbContext _context = TestDbContextFactory.Create();
    private static readonly AnalysisRunService SharedService = new(_context);

    private static CreateAnalysisRunRequest NewRequest() => new("{ p: 1 }", "{ clusters: [] }", "{ quality: true }");

    // Provides a real ControllerContext with an authenticated User so that
    // controller.Create()'s User.Identity path does not NRE on a bare controller.
    private static AnalysisRunController NewController()
    {
        var controller = new AnalysisRunController(SharedService);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, "user-123") }, "mock"))
            }
        };
        return controller;
    }

    public AnalysisRunControllerTests()
    {
        SharedService.Clear();
    }

    [Fact]
    public async Task Create_ReturnsCreatedActionResult()
    {
        // Act
        var result = await NewController().Create(NewRequest());

        // Assert - CreatedAtAction (201) on a controller wired with a User
        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, created.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithItems()
    {
        // Arrange
        await NewController().Create(NewRequest());

        // Act
        var result = await NewController().GetAll(1, 10);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var totalProp = ok.Value.GetType().GetProperty("TotalCount");
        Assert.NotNull(totalProp);
        Assert.True(Convert.ToInt32(totalProp!.GetValue(ok.Value)) >= 1);
    }

    [Fact]
    public async Task GetAll_Empty_ReturnsZeroTotal()
    {
        // Act
        var result = await NewController().GetAll(1, 10);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var totalProp = ok.Value.GetType().GetProperty("TotalCount");
        Assert.Equal(0, Convert.ToInt32(totalProp!.GetValue(ok.Value)));
    }

    [Fact]
    public async Task GetById_KnownId_ReturnsOk()
    {
        // Arrange - seed a run directly, then read it back
        var run = await SharedService.CreateAsync(NewRequest(), "user-123");

        // Act
        var result = await NewController().GetById(run.Id);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<AnalysisRunDto>(ok.Value);
        Assert.Equal(run.Id, dto.Id);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await NewController().GetById(Guid.NewGuid());

        // Assert - NotFound(msg) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_KnownId_ReturnsNoContent()
    {
        // Arrange - seed a run, then delete that exact id
        var run = await SharedService.CreateAsync(NewRequest(), "user-123");

        // Act
        var result = await NewController().Delete(run.Id);

        // Assert - deleted successfully -> NoContent(204)
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await NewController().Delete(Guid.NewGuid());

        // Assert - not found -> NotFound(msg) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }
}
