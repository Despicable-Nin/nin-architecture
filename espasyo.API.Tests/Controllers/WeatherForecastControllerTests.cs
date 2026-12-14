using System.Linq;
using espasyo.API.Controllers;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class WeatherForecastControllerTests
{
    private readonly WeatherForecastController _controller = new();

    [Fact]
    public Task Get_ReturnsOkEnumerable()
    {
        // Act
        var result = _controller.Get();

        // Assert - controller always returns a non-empty sequence
        Assert.True(result.Any());
        return Task.CompletedTask;
    }
}
