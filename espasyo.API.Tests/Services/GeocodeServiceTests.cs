using System;
using System.Threading.Tasks;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class GeocodeServiceTests
{
    private readonly GeocodeService _service = new();

    private async Task<(double? Lat, double? Lng, string Address)> GeocodeAsync(string address)
        => await _service.GetLatLongAsync(address);

    [Fact]
    public async Task GetLatLongAsync_ReturnsNonNullableCoordinates()
    {
        // Act
        var (lat, lng, _) = await GeocodeAsync("123 Main St");

        // Assert
        Assert.NotNull(lat);
        Assert.NotNull(lng);
    }

    [Fact]
    public async Task GetLatLongAsync_LatitudeIsInRange()
    {
        // Act
        var (lat, _, _) = await GeocodeAsync("123 Main St");

        // Assert - lat = 14.0 + (hash % 1000) / 10000.0 -> within [14.0, 14.1)
        Assert.True(lat >= 14.0 && lat < 14.1, $"lat was {lat}");
    }

    [Fact]
    public async Task GetLatLongAsync_LongitudeIsInRange()
    {
        // Act
        var (_, lng, _) = await GeocodeAsync("123 Main St");

        // Assert - lng = 121.0 + (hash % 1000) / 10000.0 -> within [121.0, 121.1)
        Assert.True(lng >= 121.0 && lng < 121.1, $"lng was {lng}");
    }

    [Fact]
    public async Task GetLatLongAsync_LongitudeMinusLatitudeEquals107()
    {
        // Act
        var (lat, lng, _) = await GeocodeAsync("123 Main St");

        // Assert - both derive from the same hash: (121 + x) - (14 + x) == 107 exactly
        Assert.Equal(107.0, lng!.Value - lat!.Value, precision: 9);
    }

    [Fact]
    public async Task GetLatLongAsync_EchoesBackTheAddress()
    {
        // Act
        var (_, _, formatted) = await GeocodeAsync("123 Main St");

        // Assert
        Assert.Equal("123 Main St", formatted);
    }

    [Fact]
    public async Task GetLatLongAsync_SameAddressProducesSameResult()
    {
        // Act
        var a = await GeocodeAsync("123 Main St");
        var b = await GeocodeAsync("123 Main St");

        // Assert - GetHashCode is deterministic within a process
        Assert.Equal(a, b);
    }

    [Fact]
    public async Task GetLatLongAsync_EmptyAddressProducesValidDefaults()
    {
        // Act - empty string hash varies across runtimes, so assert invariants only
        var (lat, lng, formatted) = await GeocodeAsync("");

        // Assert - coordinates are still in the documented valid range
        Assert.NotNull(lat);
        Assert.NotNull(lng);
        Assert.True(lat >= 14.0 && lat < 14.1, $"lat was {lat}");
        Assert.True(lng >= 121.0 && lng < 121.1, $"lng was {lng}");
        Assert.Equal("", formatted);
    }

    [Fact]
    public async Task GetLatLongAsync_NullAddress_ThrowsNullReferenceException()
    {
        // Act & Assert - the mock calls address.GetHashCode() without null guarding
        await Assert.ThrowsAsync<NullReferenceException>(() => _service.GetLatLongAsync(null!));
    }
}
