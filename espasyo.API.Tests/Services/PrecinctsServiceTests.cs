using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using espasyo.API.Data;
using espasyo.API.Services;
using Microsoft.Extensions.Hosting;
using Moq;
using Xunit;

namespace espasyo.API.Tests.Services;

public class PrecinctsServiceTests
{
    private static ApplicationDbContext _context = TestDbContextFactory.Create();
    private static readonly Mock<IHostEnvironment> _hostEnvMock = new();
    private readonly PrecinctsService _service = new(_context, _hostEnvMock.Object);

    [Fact]
    public async Task GetAllPrecinctStreetsAsync_ReturnsAllPrecincts()
    {
        // Act
        var result = await _service.GetAllPrecinctStreetsAsync();

        // Assert - all 9 known precincts are returned
        Assert.Equal(9, result.Count());
    }

    [Fact]
    public async Task GetAllPrecinctStreetsAsync_StrreetCountMatchesListLength()
    {
        // Act
        var result = await _service.GetAllPrecinctStreetsAsync();

        // Assert - each summary's StreetCount equals its Streets list length
        foreach (var precinct in result)
        {
            Assert.Equal(precinct.Streets.Count, precinct.StreetCount);
        }
    }

    [Fact]
    public async Task GetAllPrecinctStreetsAsync_AlabangHasThreeStreets()
    {
        // Act
        var result = await _service.GetAllPrecinctStreetsAsync();
        var alabang = result.FirstOrDefault(x => x.Code == "ALB");

        // Assert
        Assert.NotNull(alabang);
        Assert.Equal(3, alabang!.StreetCount);
        Assert.Equal("Alabang", alabang.Name);
    }

    [Fact]
    public async Task GetAllPrecinctStreetsAsync_TunasanHasTwoStreets()
    {
        // Act
        var result = await _service.GetAllPrecinctStreetsAsync();
        var tunasan = result.FirstOrDefault(x => x.Code == "TUN");

        // Assert
        Assert.NotNull(tunasan);
        Assert.Equal(2, tunasan!.StreetCount);
    }

    [Fact]
    public async Task GetPrecinctStreetsAsync_ExistingCode_ReturnsResponse()
    {
        // Act
        var result = await _service.GetPrecinctStreetsAsync("ALB");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ALB", result.Code);
        Assert.Equal("Alabang", result.Name);
        Assert.Equal(3, result.StreetCount);
    }

    [Fact]
    public async Task GetPrecinctStreetsAsync_LowerCase_IsNormalizedToUpper()
    {
        // Act
        var result = await _service.GetPrecinctStreetsAsync("suc");

        // Assert - code is uppercased internally
        Assert.Equal("SUC", result.Code);
        Assert.Equal("Sucat", result.Name);
    }

    [Fact]
    public async Task GetPrecinctStreetsAsync_StreetCountMatchesStreets()
    {
        // Act
        var result = await _service.GetPrecinctStreetsAsync("CUP");

        // Assert
        Assert.Equal(1, result.StreetCount);
        Assert.Single(result.Streets);
    }

    [Fact]
    public async Task GetPrecinctStreetsAsync_UnknownCode_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetPrecinctStreetsAsync("ZZZ"));
    }

    [Fact]
    public async Task GetPrecinctStreetsAsync_EmptyCode_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetPrecinctStreetsAsync(""));
    }
}
