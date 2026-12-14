#pragma warning disable CS8602
#pragma warning disable CS8600
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class GeocodingControllerTests
{
    private readonly GeocodingController _controller;
    private readonly GeocodeService _geocodeService = new();

    public GeocodingControllerTests()
    {
        _controller = new GeocodingController(_geocodeService);
    }

    [Fact]
    public async Task Geocode_MissingAddress_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.Geocode(string.Empty);

        // Assert - address is required; returns 400
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Geocode_ValidAddress_ReturnsOkWithCoordinates()
    {
        // Act
        var result = await _controller.Geocode("Some Address");

        // Assert - Ok carrying latitude, longitude, formattedAddress
        var ok = Assert.IsType<OkObjectResult>(result);
        var latProp = ok.Value.GetType().GetProperty("latitude");
        var lngProp = ok.Value.GetType().GetProperty("longitude");
        var addrProp = ok.Value.GetType().GetProperty("formattedAddress");
        Assert.NotNull(latProp);
        Assert.NotNull(lngProp);
        Assert.NotNull(addrProp);
        var lat = Convert.ToDouble(latProp!.GetValue(ok.Value));
        var lng = Convert.ToDouble(lngProp!.GetValue(ok.Value));
        Assert.Equal("Some Address", addrProp!.GetValue(ok.Value));
        // Real service returns coordinates in the expected range
        Assert.True(lat > 0);
        Assert.True(lng > 0);
    }
}
