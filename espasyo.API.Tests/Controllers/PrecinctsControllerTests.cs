#pragma warning disable CS8602
#pragma warning disable CS8600
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.Extensions.Hosting;
using Moq;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class PrecinctsControllerTests
{
    private static ApplicationDbContext _context = TestDbContextFactory.Create();
    private static readonly Mock<IHostEnvironment> _hostEnvMock = new();
    private readonly PrecinctsService _service;
    private readonly PrecinctsController _controller;

    public PrecinctsControllerTests()
    {
        // Clear any tracked precincts and seed fresh data
        _context.Precincts.RemoveRange(_context.Precincts);
        _context.SaveChanges();

        var precincts = new[]
        {
            ("ALB", "Alabang"), ("AAL", "Ayala Alabang"), ("SUC", "Sucat"),
            ("POB", "Poblacion"), ("PUT", "Putatan"), ("TUN", "Tunasan"),
            ("CUP", "Cupang"), ("BAY", "Bayanan"), ("BUL", "Buli")
        };
        foreach (var (code, name) in precincts)
        {
            _context.Precincts.Add(new espasyo.API.Entities.Precinct(code, name));
        }

        var streets = new[]
        {
            ("ALB", "Street A1"), ("ALB", "Street A2"), ("ALB", "Street A3"),
            ("TUN", "Street T1"), ("TUN", "Street T2"),
            ("AAL", "Street Y1"), ("AAL", "Street Y2"), ("AAL", "Street Y3"),
            ("SUC", "Street S1"), ("SUC", "Street S2"), ("SUC", "Street S3"),
            ("POB", "Street P1"), ("POB", "Street P2"),
            ("PUT", "Street U1"), ("PUT", "Street U2"),
            ("CUP", "Street C1"),
            ("BAY", "Street B1"), ("BAY", "Street B2"),
            ("BUL", "Street L1"), ("BUL", "Street L2")
        };
        foreach (var (code, street) in streets)
        {
            _context.Streets.Add(new espasyo.API.Entities.Street(code, street));
        }

        _context.SaveChanges();

        _service = new(_context, _hostEnvMock.Object);
        _controller = new(_service);
    }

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
