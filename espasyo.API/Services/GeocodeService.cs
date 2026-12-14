namespace espasyo.API.Services;

public interface IGeocodeService
{
    Task<(double? Latitude, double? Longitude, string FormattedAddress)> GetLatLongAsync(string address);
}

public class GeocodeService : IGeocodeService
{
    public Task<(double? Latitude, double? Longitude, string FormattedAddress)> GetLatLongAsync(string address)
    {
        // Simplified mock — returns dummy coordinates for any non-empty address
        var hash = Math.Abs(address.GetHashCode());
        double lat = 14.0 + (hash % 1000) / 10000.0;
        double lng = 121.0 + (hash % 1000) / 10000.0;
        return Task.FromResult(((double?)lat, (double?)lng, address));
    }
}
