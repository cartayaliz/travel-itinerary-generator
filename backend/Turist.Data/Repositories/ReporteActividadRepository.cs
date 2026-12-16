using Microsoft.EntityFrameworkCore;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Domain.Reportes;
namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core de los reportes de la familia "actividades"
/// (más usadas y tasa de abandono).
/// </summary>
public class ReporteActividadRepository : IReporteActividadRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de Entity Framework Core indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ReporteActividadRepository(TuristDbContext context) => _context = context;

    /// <summary>
    /// REPORTE 2: Obtiene las actividades más utilizadas en los itinerarios aprobados.
    /// Agrupa las paradas que son de tipo 'Actividad' por su Nombre, Categoría y Nivel de Esfuerzo.
    /// Devuelve el conteo de cuántas veces aparece cada actividad en los itinerarios.
    /// </summary>
    public async Task<IEnumerable<ReporteActividad>> GetActividadesMasUsadasAsync()
    {
        return await _context.Itinerarios
            // Solo consideramos itinerarios cuya última validación sea Aprobado.
            .Where(i => i.Validaciones.Any(v =>
                v.Estado == EstadoValidacion.Aprobado &&
                !i.Validaciones.Any(otra =>
                    otra.FechaValidacion > v.FechaValidacion ||
                    (otra.FechaValidacion == v.FechaValidacion &&
                     otra.ValidacionID > v.ValidacionID))))
            // Obtenemos las paradas de esos itinerarios.
            .SelectMany(i => i.ItinerarioParadas)
            // Filtramos exclusivamente las paradas de tipo Actividad.
            .Where(ip => ip.Parada is Actividad)
            // Agrupamos por nombre, categoría y nivel de esfuerzo.
            .GroupBy(ip => new
            {
                Nombre = ip.Parada.Nombre,
                Categoria = ip.Parada.Categoria.Nombre,
                Esfuerzo = ((Actividad)ip.Parada).NivelEsfuerzo
            })
            // Construimos los resultados del reporte.
            .Select(g => new ReporteActividad
            {
                Nombre = g.Key.Nombre,
                Categoria = g.Key.Categoria,
                Esfuerzo = g.Key.Esfuerzo.ToString(),
                Cantidad = g.Count()
            })
            .OrderByDescending(r => r.Cantidad)
            .ToListAsync();
    }

    /// <summary>
    /// REPORTE 6: Identifica las 10 actividades con la tasa de abandono más alta,
    /// el guía que las creó y el paquete turístico al que pertenecen.
    /// </summary>
    public async Task<IEnumerable<ReporteActividadAbandono>> GetTop10ActividadesAbandonoAsync()
    {
        return await _context.Visitas
            .GroupBy(v => v.ParadaID)
            .Select(g => new
            {
                ParadaID = g.Key,
                TotalVisitas = g.Count(),
                VisitasAbandonadas = g.Count(v => v.Estado == EstadoVisita.Abandonada),
                TasaAbandono = g.Count() > 0 ? (double)g.Count(v => v.Estado == EstadoVisita.Abandonada) / g.Count() * 100 : 0
            })
            .Join(_context.Set<Actividad>(), x => x.ParadaID, a => a.ParadaID, (x, actividad) => new { x, actividad })
            .Join(_context.GuiasTuristicos, x => x.actividad.GuiaID, g => g.UsuarioID, (x, guia) => new { x.x, x.actividad, guia })
            .Join(_context.Itinerario_Paradas, x => x.actividad.ParadaID, ip => ip.ParadaID, (x, ip) => new { x.x, x.actividad, x.guia, ip.ItinerarioID })
            .Join(_context.Itinerario_Paquetes, x => x.ItinerarioID, ip => ip.ItinerarioID, (x, ip) => new { x.x, x.actividad, x.guia, ip.PaqueteID })
            .Join(_context.PaquetesTuristicos, x => x.PaqueteID, p => p.PaqueteID, (x, paquete) => new ReporteActividadAbandono
            {
                NombreActividad = x.actividad.Nombre,
                NombreGuia = x.guia.Nombre,
                NombrePaquete = paquete.Nombre,
                TasaAbandono = x.x.TasaAbandono,
                TotalVisitas = x.x.TotalVisitas,
                VisitasAbandonadas = x.x.VisitasAbandonadas
            })
            .Distinct()
            .OrderByDescending(r => r.TasaAbandono)
            .Take(10)
            .ToListAsync();
    }
}
