using Turist.Domain.Enums; // Importante para usar el Enum

namespace Turist.Services.DTOs.Parada;

/// <summary>
/// Representación de una parada devuelta por la API.
/// </summary>
/// <param name="ParadaID">Identificador único de la parada.</param>
/// <param name="Nombre">Nombre de la parada.</param>
/// <param name="Latitud">Latitud geográfica en grados decimales.</param>
/// <param name="Longitud">Longitud geográfica en grados decimales.</param>
/// <param name="CategoriaID">Identificador de la categoría a la que pertenece.</param>
/// <param name="GuiaID">Identificador del guía responsable.</param>
/// <param name="TipoParada">Determina si la parada es una atracción o una actividad.</param>
/// <param name="HorarioApertura">Hora de apertura; solo aplica a atracciones.</param>
/// <param name="HorarioCierre">Hora de cierre; solo aplica a atracciones.</param>
/// <param name="TipoActividad">Nombre del tipo de actividad; solo aplica a actividades.</param>
/// <param name="NivelEsfuerzo">Nombre del nivel de esfuerzo; solo aplica a actividades.</param>
/// <param name="HoraInicio">Hora de inicio de la actividad; solo aplica a actividades.</param>
/// <param name="DuracionMinutos">Duración de la actividad en minutos; solo aplica a actividades.</param>
public record ParadaResponseDto(
    int ParadaID,
    string Nombre,
    double Latitud,
    double Longitud,
    int CategoriaID,
    int GuiaID,
    TipoParada TipoParada,

    // Opcionales (Atracción)
    TimeOnly? HorarioApertura,
    TimeOnly? HorarioCierre,

    // Opcionales (Actividad)
    string? TipoActividad,
    string? NivelEsfuerzo,
    TimeOnly? HoraInicio,
    int? DuracionMinutos
);
