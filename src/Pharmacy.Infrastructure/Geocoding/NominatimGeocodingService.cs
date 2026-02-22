using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Pharmacy.Application.Interfaces;

namespace Pharmacy.Infrastructure.Geocoding;

public class NominatimGeocodingService(
    HttpClient httpClient,
    ILogger<NominatimGeocodingService> logger) : IGeocodingService
{
    public async Task<GeocodingResult?> GeocodeAsync(string address, CancellationToken cancellationToken = default)
    {
        var encoded = Uri.EscapeDataString(address);
        var url = $"https://nominatim.openstreetmap.org/search?q={encoded}&format=json&limit=1";

        try
        {
            var response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.GetArrayLength() == 0)
            {
                logger.LogWarning("Nominatim returned no results for address: {Address}", address);
                return null;
            }

            var first = root[0];
            var lat = double.Parse(first.GetProperty("lat").GetString()!, CultureInfo.InvariantCulture);
            var lon = double.Parse(first.GetProperty("lon").GetString()!, CultureInfo.InvariantCulture);

            return new GeocodingResult(lat, lon);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Geocoding failed for address: {Address}", address);
            return null;
        }
    }
}
