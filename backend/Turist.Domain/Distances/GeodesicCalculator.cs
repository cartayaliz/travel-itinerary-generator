namespace Turist.Domain.Distances;

/// <summary>
/// Utilidades para calcular distancias geográficas sobre la superficie terrestre.
/// </summary>
public static class GeodesicCalculator
{
    private const double EarthRadiusKm = 6371.0;

    /// <summary>
    /// Calcula la distancia en kilómetros entre dos puntos mediante la fórmula de Haversine.
    /// </summary>
    /// <param name="lat1">Latitud del primer punto en grados decimales.</param>
    /// <param name="lon1">Longitud del primer punto en grados decimales.</param>
    /// <param name="lat2">Latitud del segundo punto en grados decimales.</param>
    /// <param name="lon2">Longitud del segundo punto en grados decimales.</param>
    /// <returns>Distancia entre ambos puntos en kilómetros.</returns>
    public static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
