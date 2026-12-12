using Turist.Domain.Distances;
using Xunit;

namespace Turist.Tests.Domain;

public class GeodesicCalculatorTests
{
    // Constantes de referencia (mismas que usa la clase bajo prueba)
    private const double EarthRadiusKm = 6371.0;
    private const double HalfCircumferenceKm = Math.PI * EarthRadiusKm; // ≈ 20015.09 km

    // ------------------------------------------------------------------
    // Casos triviales / bordes
    // ------------------------------------------------------------------

    [Fact]
    public void HaversineKm_SamePoint_ReturnsZero()
    {
        // Mismo punto dos veces → distancia 0
        var result = GeodesicCalculator.HaversineKm(40.4168, -3.7038, 40.4168, -3.7038);

        Assert.Equal(0.0, result, precision: 6);
    }

    [Fact]
    public void HaversineKm_NullIslandToNullIsland_ReturnsZero()
    {
        var result = GeodesicCalculator.HaversineKm(0, 0, 0, 0);

        Assert.Equal(0.0, result, precision: 6);
    }

    [Fact]
    public void HaversineKm_NorthPoleToNorthPole_ReturnsZero()
    {
        // (90, 0) y (90, 180) representan el mismo punto geográfico (Polo Norte)
        var result = GeodesicCalculator.HaversineKm(90, 0, 90, 180);

        Assert.Equal(0.0, result, precision: 6);
    }

    // ------------------------------------------------------------------
    // Distancias sobre el círculo máximo (verificables matemáticamente)
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(   0,   0,    0,    1,  111.19)] // 1° de longitud en el ecuador
    [InlineData(   0,   0,    1,    0,  111.19)] // 1° de latitud a lo largo de un meridiano
    [InlineData(   0,   0,    0,   90, 10007.54)] // 1/4 de la circunferencia terrestre
    [InlineData(   0,   0,    0,  180, 20015.09)] // Antipodal: media circunferencia
    [InlineData(  90,   0,  -90,    0, 20015.09)] // Polo Norte a Polo Sur
    public void HaversineKm_WellKnownGreatCircleDistances_ReturnsExpectedValue(
        double lat1, double lon1, double lat2, double lon2, double expectedKm)
    {
        var result = GeodesicCalculator.HaversineKm(lat1, lon1, lat2, lon2);

        Assert.InRange(result, expectedKm - 0.5, expectedKm + 0.5);
    }

    // ------------------------------------------------------------------
    // Distancias reales entre ciudades (validación "de campo")
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(40.4168, -3.7038, 41.3874, 2.1686, 505.4)] // Madrid ↔ Barcelona
    [InlineData(51.5074, -0.1278, 48.8566, 2.3522, 343.6)] // Londres ↔ París
    public void HaversineKm_BetweenKnownCities_ReturnsApproximateDistance(
        double lat1, double lon1, double lat2, double lon2, double expectedKm)
    {
        var result = GeodesicCalculator.HaversineKm(lat1, lon1, lat2, lon2);

        // Tolerancia de 1 km respecto al valor de referencia (R = 6371 km)
        Assert.InRange(result, expectedKm - 1.0, expectedKm + 1.0);
    }

    // ------------------------------------------------------------------
    // Propiedades matemáticas
    // ------------------------------------------------------------------

    [Fact]
    public void HaversineKm_IsSymmetric()
    {
        // d(A, B) == d(B, A)
        var ab = GeodesicCalculator.HaversineKm(40.4168, -3.7038, 41.3874, 2.1686);
        var ba = GeodesicCalculator.HaversineKm(41.3874, 2.1686, 40.4168, -3.7038);

        Assert.Equal(ab, ba, precision: 9);
    }

    [Fact]
    public void HaversineKm_AcrossAntimeridian_ReturnsShortDistance()
    {
        // (0, 179) y (0, -179) distan 2° (222.39 km), no 358°
        var result = GeodesicCalculator.HaversineKm(0, 179, 0, -179);

        Assert.InRange(result, 222.38, 222.40);
    }

    [Fact]
    public void HaversineKm_DoesNotExceedHalfCircumference()
    {
        // La distancia máxima entre dos puntos en una esfera es media circunferencia
        var result = GeodesicCalculator.HaversineKm(0, 0, 0, 180);

        Assert.True(result <= HalfCircumferenceKm + 1e-6,
            $"La distancia {result} supera la media circunferencia ({HalfCircumferenceKm}).");
    }

    [Fact]
    public void HaversineKm_AlwaysReturnsNonNegativeValue()
    {
        var samples = new (double lat, double lon)[]
        {
            ( 40.4168,  -3.7038), // Madrid
            ( 41.3874,   2.1686), // Barcelona
            ( 51.5074,  -0.1278), // Londres
            (-33.8688, 151.2093), // Sídney
            ( -90.0,     0.0   ), // Polo Sur
            (  90.0,     0.0   ), // Polo Norte
            (   0.0,     0.0   ), // Null Island
            (   0.0,   179.0   ), // Cerca del antimeridiano
        };

        for (int i = 0; i < samples.Length; i++)
        for (int j = 0; j < samples.Length; j++)
        {
            var d = GeodesicCalculator.HaversineKm(
                samples[i].lat, samples[i].lon,
                samples[j].lat, samples[j].lon);

            Assert.True(d >= 0, $"Distancia negativa entre muestra {i} y {j}: {d}");
        }
    }
}
