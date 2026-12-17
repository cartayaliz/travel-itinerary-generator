using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Services.DTOs.Itinerario;

namespace Turist.Tests.Common;

/// <summary>
/// Builders de entidades y DTO para los tests de los servicios de itinerarios.
/// </summary>
public static class ItinerarioTestData
{
    /// <summary>Crea un guía de prueba.</summary>
    public static GuiaTuristico CrearGuia(int id = 1, string nombre = "Guía 1") =>
        new() { UsuarioID = id, Nombre = nombre, UserName = $"guia{id}" };

    /// <summary>Crea una actividad de prueba con datos válidos por defecto.</summary>
    public static Actividad CrearActividad(
        int id,
        string nombre,
        TipoActividad tipo = TipoActividad.Visita,
        int categoriaId = 1,
        double latitud = 0,
        double longitud = 0) =>
        new()
        {
            ParadaID = id,
            Nombre = nombre,
            Tipo = tipo,
            CategoriaID = categoriaId,
            GuiaID = 1,
            Latitud = latitud,
            Longitud = longitud,
            NivelEsfuerzo = NivelEsfuerzo.Medio
        };

    /// <summary>Crea un itinerario de prueba sin estadísticas ni paradas.</summary>
    public static Itinerario CrearItinerario(
        int id = 1,
        string nombre = "Ruta 1",
        int guiaId = 1) =>
        new()
        {
            ItinerarioID = id,
            Nombre = nombre,
            GuiaID = guiaId,
            FechaCreacion = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc),
            Origen = OrigenItinerario.Manual
        };

    /// <summary>Crea una parada dentro de un itinerario con su orden.</summary>
    public static Itinerario_Parada CrearParadaEnItinerario(
        Itinerario itinerario,
        Parada parada,
        int orden) =>
        new()
        {
            ItinerarioID = itinerario.ItinerarioID,
            Itinerario = itinerario,
            ParadaID = parada.ParadaID,
            Parada = parada,
            Orden = orden
        };

    /// <summary>Crea un DTO de creación/actualización de itinerario.</summary>
    public static ItinerarioCreateDto Dto(string nombre = "Ruta 1", int guiaId = 1) =>
        new(nombre, OrigenItinerario.Automatico, guiaId, 5, 2, 2, 1, 3);

    /// <summary>Crea los parámetros de generación automática.</summary>
    public static ItineraryGenerationParametersDto Parametros(
        int cantidadTotal = 3,
        int guiaId = 1) =>
        new(cantidadTotal, null, [], 1, guiaId, null, null, [1]);
}
