using Turist.Domain.Enums;
using Turist.Domain.Models;
using Turist.Services.DTOs.Parada;

namespace Turist.Services.Mappers;

/// <summary>
/// Convierte entre las entidades de parada y sus DTO.
/// </summary>
public static class ParadaMapper
{
    /// <summary>
    /// Convierte una parada de dominio (atracción o actividad) en su DTO de respuesta.
    /// </summary>
    /// <param name="parada">Parada de dominio a convertir.</param>
    /// <returns>DTO con los campos comunes y los específicos del tipo de parada.</returns>
    /// <exception cref="ArgumentException">Si la parada no es una atracción ni una actividad.</exception>
    public static ParadaResponseDto ToDto(this Parada parada)
    {
        return parada switch
        {
            Atraccion atr => new ParadaResponseDto(
                atr.ParadaID, atr.Nombre, atr.Latitud, atr.Longitud, atr.CategoriaID, atr.GuiaID,
                TipoParada.Atraccion,
                atr.HorarioApertura, atr.HorarioCierre,
                null, null, null, null
            ),
            Actividad act => new ParadaResponseDto(
                act.ParadaID, act.Nombre, act.Latitud, act.Longitud, act.CategoriaID, act.GuiaID,
                TipoParada.Actividad,
                null, null,
                act.Tipo.ToString(), act.NivelEsfuerzo.ToString(), act.HoraInicio, act.DuracionMinutos
            ),
            _ => throw new ArgumentException("Tipo de parada no reconocido.")
        };
    }

    /// <summary>
    /// Crea una entidad de parada a partir de su DTO de creación.
    /// </summary>
    /// <param name="dto">Datos de la parada, incluido el tipo a crear.</param>
    /// <returns>Atracción o actividad con los valores del DTO.</returns>
    /// <exception cref="ArgumentException">Si el tipo de parada no está soportado.</exception>
    public static Parada ToEntity(this ParadaCreateDto dto)
    {
        return dto.TipoParada switch
        {
            TipoParada.Atraccion => new Atraccion
            {
                Nombre = dto.Nombre,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                CategoriaID = dto.CategoriaID,
                GuiaID = dto.GuiaID,
                HorarioApertura = dto.HorarioApertura,
                HorarioCierre = dto.HorarioCierre
            },
            TipoParada.Actividad => new Actividad
            {
                Nombre = dto.Nombre,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                CategoriaID = dto.CategoriaID,
                GuiaID = dto.GuiaID,
                Tipo = Enum.Parse<TipoActividad>(dto.TipoActividad ?? "Visita"),
                NivelEsfuerzo = Enum.Parse<NivelEsfuerzo>(dto.NivelEsfuerzo ?? "Bajo"),
                HoraInicio = dto.HoraInicio ?? TimeOnly.MinValue,
                DuracionMinutos = dto.DuracionMinutos ?? 60
            },
            _ => throw new ArgumentException("Tipo de parada no soportado.")
        };
    }

    /// <summary>
    /// Actualiza una entidad de parada existente con los valores del DTO.
    /// </summary>
    /// <param name="dto">Datos nuevos de la parada.</param>
    /// <param name="paradaExistente">Entidad que se actualiza en sitio.</param>
    public static void UpdateEntity(this ParadaCreateDto dto, Parada paradaExistente)
    {
        paradaExistente.Nombre = dto.Nombre;
        paradaExistente.Latitud = dto.Latitud;
        paradaExistente.Longitud = dto.Longitud;
        paradaExistente.CategoriaID = dto.CategoriaID;
        paradaExistente.GuiaID = dto.GuiaID;

        if (paradaExistente is Atraccion atraccion)
        {
            atraccion.HorarioApertura = dto.HorarioApertura;
            atraccion.HorarioCierre = dto.HorarioCierre;
        }
        else if (paradaExistente is Actividad actividad)
        {
            actividad.Tipo = Enum.Parse<TipoActividad>(dto.TipoActividad ?? "Visita");
            actividad.NivelEsfuerzo = Enum.Parse<NivelEsfuerzo>(dto.NivelEsfuerzo ?? "Bajo");
            actividad.HoraInicio = dto.HoraInicio ?? TimeOnly.MinValue;
            actividad.DuracionMinutos = dto.DuracionMinutos ?? 60;
        }
    }
}
