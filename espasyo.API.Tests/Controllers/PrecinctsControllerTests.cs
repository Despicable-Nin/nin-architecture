#pragma warning disable CS8602
#pragma warning disable CS8600
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class PrecinctsControllerTests
{
    private readonly PrecinctsController _controller = new(new PrecinctsService());

    [Fact]
    public async Task GetAllPrecinctStreets_ReturnsOk()
    {
        // Act - controller returns Ok(list) directly (no wrapping response object)
        var result = await _controller.GetAllPrecinctStreets();

        // Assert - Ok carrying a non-empty list of summaries
        var ok = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<System.Collections.IEnumerable>(ok.Value);
        Assert.NotEmpty(list.Cast<object>().ToArray());
    }

    [Fact]
    public async Task GetPrecinctStreets_ExistingCode_ReturnsOk()
    {
        // Act
        var result = await _controller.GetPrecinctStreets("ALB");

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var codeProp = ok.Value.GetType().GetProperty("Code");
        Assert.NotNull(codeProp);
        Assert.Equal("ALB", codeProp!.GetValue(ok.Value));
    }

    [Fact]
    public async Task GetPrecinctStreets_LowerCode_IsNormalizedToUpper()
    {
        // Act
        var result = await _controller.GetPrecinctStreets("suc");

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var codeProp = ok.Value.GetType().GetProperty("Code");
        Assert.Equal("SUC", codeProp!.GetValue(ok.Value));
    }

    [Fact]
    public async Task GetPrecinctStreets_UnknownCode_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetPrecinctStreets("ZZZ");

        // Assert - controller does NotFound(message) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }
}
