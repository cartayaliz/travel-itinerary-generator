using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Domain.Reportes;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core de los reportes de la familia "comparaciones"
/// (paquetes entre sí y modificaciones por grupo de viaje).
/// </summary>
public class ReporteComparacionRepository : IReporteComparacionRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de Entity Framework Core indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ReporteComparacionRepository(TuristDbContext context) => _context = context;

    /// <summary>
    /// REPORTE 5: Compara los paquetes turísticos según la cantidad de itinerarios, paradas
    /// y el promedio de esfuerzo físico de sus actividades.
    /// Se traen las entidades a memoria para hacer el cálculo de agregación con LINQ en C#.
    /// </summary>
    public async Task<IEnumerable<ReporteComparacionInterPaquete>> GetComparacionPaquetesAsync()
    {
        var paquetes = await _context.PaquetesTuristicos
            .Include(p => p.ItinerarioPaquetes)
                .ThenInclude(ip => ip.Itinerario)
                    .ThenInclude(i => i.ItinerarioParadas)
                        .ThenInclude(ipar => ipar.Parada)
                            .ThenInclude(par => par.Categoria) // <-- Incluimos la categoría
            .ToListAsync();

        return paquetes.Select(p =>
        {
            var paradas = p.ItinerarioPaquetes
                .SelectMany(ip => ip.Itinerario.ItinerarioParadas)
                .ToList();

            var actividades = paradas
                .Where(ip => ip.Parada is Actividad)
                .Select(ip => (Actividad)ip.Parada)
                .ToList();

            // Distribución por Categoría
            var distCategorias = paradas
                .GroupBy(ip => ip.Parada.Categoria.Nombre)
                .ToDictionary(g => g.Key, g => g.Count());

            // Distribución por Nivel de Esfuerzo
            var distEsfuerzo = actividades
                .GroupBy(a => a.NivelEsfuerzo.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            return new ReporteComparacionInterPaquete
            {
                Paquete = p.Nombre,
                TotalItinerarios = p.ItinerarioPaquetes.Count,
                TotalParadas = paradas.Count,
                DistribucionCategorias = distCategorias,
                DistribucionEsfuerzo = distEsfuerzo
            };
        });
    }

    /// <summary>
    /// Compara las valoraciones de los turistas que solicitaron una modificación del itinerario
    /// con el promedio de su grupo de viaje para los mismos paquetes turísticos.
    /// </summary>
    public async Task<IEnumerable<ReporteComparacionModificacion>> GetComparacionModificacionesGrupoAsync()
    {
        var paquetes = await _context.PaquetesTuristicos
            .Include(p => p.ItinerarioPaquetes)
                .ThenInclude(ip => ip.Itinerario)
                    .ThenInclude(i => i.Modificaciones)
            .Include(p => p.ItinerarioPaquetes)
                .ThenInclude(ip => ip.Itinerario)
                    .ThenInclude(i => i.Valoraciones)
                        .ThenInclude(v => v.Turista)
                            .ThenInclude(t => t.Grupo)
            .ToListAsync();

        var reportes = new List<ReporteComparacionModificacion>();

        // Procesar las métricas por paquete e itinerario
        foreach (var paquete in paquetes)
        {
            foreach (var ip in paquete.ItinerarioPaquetes)
            {
                var itinerario = ip.Itinerario;

                // Turistas que tienen solicitudes de modificación registradas en este itinerario
                var turistasConModificacionIds = itinerario.Modificaciones
                    .Select(m => m.TuristaID)
                    .Distinct()
                    .ToList();

                if (!turistasConModificacionIds.Any())
                    continue;

                // Obtener todas las valoraciones hechas sobre este itinerario
                var valoracionesItinerario = itinerario.Valoraciones
                    .Where(v => v.ItinerarioID == itinerario.ItinerarioID)
                    .ToList();

                if (!valoracionesItinerario.Any())
                    continue;

                foreach (var turistaId in turistasConModificacionIds)
                {
                    var valoracionTuristaModificado = valoracionesItinerario
                        .FirstOrDefault(v => v.TuristaID == turistaId);

                    if (valoracionTuristaModificado == null)
                        continue;

                    var turista = valoracionTuristaModificado.Turista;

                    // Calcular el promedio general de valoraciones del resto de miembros de su grupo de viaje
                    var valoracionesRestoGrupo = valoracionesItinerario
                        .Where(v => v.Turista.GrupoID == turista.GrupoID && v.TuristaID != turistaId)
                        .Select(v => (double)v.Puntuacion)
                        .ToList();

                    double promedioGrupo = valoracionesRestoGrupo.Any()
                        ? valoracionesRestoGrupo.Average()
                        : (double)valoracionTuristaModificado.Puntuacion; //si el grupo solo tiene un integrante

                    reportes.Add(new ReporteComparacionModificacion
                    {
                        TuristaID = turista.UsuarioID,
                        TuristaNombre = turista.Nombre,
                        PaqueteNombre = paquete.Nombre,
                        PromedioTuristaModificado = valoracionTuristaModificado.Puntuacion,
                        PromedioGrupo = Math.Round(promedioGrupo, 2)
                    });
                }
            }
        }
        return reportes;
    }
}
