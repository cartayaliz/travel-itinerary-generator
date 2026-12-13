using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Domain.Reportes;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core de los reportes de la familia "valoraciones"
/// (satisfacción por esfuerzo y correlación esfuerzo–valoración).
/// </summary>
public class ReporteValoracionRepository : IReporteValoracionRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de Entity Framework Core indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ReporteValoracionRepository(TuristDbContext context) => _context = context;

    /// <summary>
    /// REPORTE 4: Obtiene la satisfacción (promedio de valoraciones) agrupada por nivel de esfuerzo físico.
    /// Hace un JOIN entre Valoraciones -> Visita -> Parada para saber el nivel de esfuerzo de la actividad valorada.
    /// </summary>
    public async Task<IEnumerable<ReporteSatisfaccion>> GetSatisfaccionPorEsfuerzoAsync()
    {
        return await _context.Valoraciones
        .Where(v => v.Visita != null && v.Visita.Parada is Actividad)
        .Select(v => new
        {
            Actividad = (Actividad)v.Visita!.Parada!,
            v.Puntuacion
        })
        // Agrupamos por Id, Nombre y NivelEsfuerzo para obtener métricas por cada actividad
        .GroupBy(x => new
        {
            x.Actividad.ParadaID,
            x.Actividad.Nombre,
            x.Actividad.NivelEsfuerzo
        })
        .Select(g => new ReporteSatisfaccion
        {
            NombreActividad = g.Key.Nombre,
            Esfuerzo = g.Key.NivelEsfuerzo.ToString(),
            Promedio = g.Average(x => (double)x.Puntuacion),
            Total = g.Count()
        })
        .ToListAsync();
    }

    /// <summary>
    /// REPORTE 6: Determina para cada paquete turístico, la correlación entre
    ///  el nivel de esfuerzo físico de las actividades y la valoración promedio de los turistas.
    /// </summary>
    public async Task<IEnumerable<ReporteCorrelacionEsfuerzoValoracion>> GetCorrelacionEsfuerzoValoracionAsync()
    {
        // Partimos de los paquetes turísticos para relacionarlos con sus itinerarios
        return await _context.Itinerario_Paquetes
            .SelectMany(ip => ip.Itinerario.ItinerarioParadas, (ip, parada) => new { ip.Paquete, parada.Parada })
            .Join(
                _context.Set<Actividad>(), // Aseguramos que la parada es una Actividad para obtener el NivelEsfuerzo
                x => x.Parada.ParadaID,
                a => a.ParadaID,
                (x, actividad) => new { x.Paquete, actividad.NivelEsfuerzo, x.Parada.ItinerarioParadas }
            )
            // Vinculamos con las valoraciones de los itinerarios de esas paradas
            .SelectMany(x => x.ItinerarioParadas.Select(ip => ip.Itinerario), (x, itinerario) => new { x.Paquete, x.NivelEsfuerzo, itinerario.Valoraciones })
            .SelectMany(x => x.Valoraciones, (x, valoracion) => new
            {
                NombrePaquete = x.Paquete.Nombre,
                NivelEsfuerzo = x.NivelEsfuerzo.ToString(),
                valoracion.Puntuacion
            })
            .GroupBy(x => new { x.NombrePaquete, x.NivelEsfuerzo })
            .Select(g => new ReporteCorrelacionEsfuerzoValoracion
            {
                NombrePaquete = g.Key.NombrePaquete,
                NivelEsfuerzo = g.Key.NivelEsfuerzo,
                PromedioValoracion = g.Average(v => (double)v.Puntuacion),
                TotalValoraciones = g.Count()
            })
            .ToListAsync();
    }
}
