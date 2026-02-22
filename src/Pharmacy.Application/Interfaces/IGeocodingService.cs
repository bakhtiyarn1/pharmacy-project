namespace Pharmacy.Application.Interfaces;

public record GeocodingResult(double Latitude, double Longitude);

public interface IGeocodingService
{
    Task<GeocodingResult?> GeocodeAsync(string address, CancellationToken cancellationToken = default);
}
