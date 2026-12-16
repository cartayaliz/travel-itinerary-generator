using Turist.Services.DTOs.Itinerario;
using Turist.Domain.Models;
using Turist.Domain.Enums;

namespace Turist.Services.Mappers
{
    /// <summary>
    /// Convierte itinerarios de dominio en los DTO que expone la API.
    /// </summary>
    public static class ItinerarioMapper
    {
        /// <summary>
        /// Convierte un itinerario en su DTO de respuesta, calculando las estadísticas
        /// que falten y resolviendo la última validación.
        /// </summary>
        /// <param name="itinerario">Itinerario de dominio a convertir.</param>
        /// <param name="nombreGuia">Nombre del guía; si es nulo se toma de la entidad.</param>
        /// <returns>DTO con datos, estadísticas y estado de validación del itinerario.</returns>
        public static ItinerarioResponseDto ToResponseDto(Itinerario itinerario, string? nombreGuia = null)
        {
            if (itinerario == null) return null!;

            // Filtramos y extraemos las actividades desde la tabla intermedia de forma segura
            var paradas = itinerario.ItinerarioParadas?.Select(ip => ip.Parada).ToList() ?? new List<Parada>();
            var actividades = paradas.OfType<Actividad>().ToList();

            var nombreResuelto = nombreGuia ?? itinerario.Guia?.Nombre;

            // Buscamos la última validación para obtener el estado y las observaciones reales
            var ultimaValidacion = itinerario.Validaciones?
                .OrderByDescending(v => v.FechaValidacion)
                .FirstOrDefault();

            // Si no hay validación, por defecto es "EnRevision" y sin observaciones
            var estadoResuelto = ultimaValidacion != null ? ultimaValidacion.Estado.ToString() : "EnRevision";
            var observacionesResueltas = ultimaValidacion?.Observaciones ?? "";

            return new ItinerarioResponseDto(
                ItinerarioID: itinerario.ItinerarioID,
                Nombre: itinerario.Nombre,
                Origen: itinerario.Origen,
                FechaCreacion: itinerario.FechaCreacion,
                GuiaID: itinerario.GuiaID,
                NombreGuia: nombreResuelto,
                CantidadActividades: itinerario.CantidadActividades ?? actividades.Count,
                ProporcionVisitas: itinerario.ProporcionVisitas ?? actividades.Count(a => a.Tipo == TipoActividad.Visita),
                ProporcionExcursiones: itinerario.ProporcionExcursiones ?? actividades.Count(a => a.Tipo == TipoActividad.Excursion),
                ProporcionTalleres: itinerario.ProporcionTalleres ?? actividades.Count(a => a.Tipo == TipoActividad.Taller),
                CoberturaCategorias: itinerario.CoberturaCategorias ?? actividades.Select(a => a.CategoriaID).Distinct().Count(),
                Estado: estadoResuelto,
                Observaciones: observacionesResueltas,
                FueEditadoPorGuia: itinerario.FueEditadoPorGuia
            );
        }

        /// <summary>
        /// Convierte un itinerario en la vista que consume un turista, con sus paradas ordenadas.
        /// </summary>
        /// <param name="itinerario">Itinerario de dominio a convertir.</param>
        /// <returns>DTO con las paradas en orden de recorrido.</returns>
        public static MiItinerarioDto ToMiItinerarioDto(Itinerario itinerario)
        {
            var paradas = (itinerario.ItinerarioParadas ?? new List<Itinerario_Parada>())
                .Where(ip => ip.Parada != null)
                .OrderBy(ip => ip.Orden)
                .Select(ip => new ParadaEnItinerarioDto(ip.Orden, ip.Parada.ToDto()))
                .ToList();

            return new MiItinerarioDto(
                itinerario.ItinerarioID,
                itinerario.Nombre,
                itinerario.FechaCreacion,
                itinerario.GuiaID,
                paradas,
                itinerario.Guia?.Nombre
            );
        }

    }
}
