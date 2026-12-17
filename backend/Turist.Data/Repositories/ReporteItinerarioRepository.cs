using Microsoft.EntityFrameworkCore;
using Turist.Domain.Enums;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Reportes;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core de los reportes de la familia "itinerarios"
/// (generación automática y revisión por el jefe).
/// </summary>
public class ReporteItinerarioRepository : IReporteItinerarioRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de Entity Framework Core indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ReporteItinerarioRepository(TuristDbContext context) => _context = context;

    /// <summary>
    /// REPORTE 1: Obtiene los itinerarios automáticos de un paquete,
    /// incluyendo el creador, la fecha y los parámetros originales.
    /// </summary>
    public async Task<IEnumerable<ReporteItinerario>> GetAutomaticosByPaqueteIdAsync(int paqueteId)
    {
        return await _context.Itinerarios
            .Where(i => i.Origen == OrigenItinerario.Automatico &&
                        i.ItinerarioPaquetes.Any(ip => ip.PaqueteID == paqueteId))
            .Join(_context.GuiasTuristicos,
                  itinerario => itinerario.GuiaID,
                  guia => guia.UsuarioID,
                  (itinerario, guia) => new { itinerario, guia })
            .Select(x => new ReporteItinerario
            {
                ItinerarioID = x.itinerario.ItinerarioID,
                Nombre = x.itinerario.Nombre,
                FechaCreacion = x.itinerario.FechaCreacion,
                NombreCreador = x.guia.Nombre,

                // Estadísticas del itinerario.
                CantidadActividades = x.itinerario.CantidadActividades,
                ProporcionVisitas = x.itinerario.ProporcionVisitas,
                ProporcionExcursiones = x.itinerario.ProporcionExcursiones,
                ProporcionTalleres = x.itinerario.ProporcionTalleres,
                CoberturaCategorias = x.itinerario.CoberturaCategorias,

                // Parámetros originales de generación automática.
                CantidadSolicitada = x.itinerario.CantidadSolicitada,
                NivelEsfuerzoMaximo = x.itinerario.NivelEsfuerzoMaximo,
                TiposActividadPermitidos = x.itinerario.TiposActividadPermitidos,
                CoberturaCategoriasMinima = x.itinerario.CoberturaCategoriasMinima,
                HoraInicio = x.itinerario.HoraInicio,
                HorarioCierre = x.itinerario.HorarioCierre
            })
            .ToListAsync();
    }

    /// <summary>
    /// REPORTE 3: Lista los itinerarios que fueron validados por un revisor determinado.
    /// </summary>
    public async Task<IEnumerable<ReporteItinerarioRevisor>> GetItinerariosValidadosByJefeIdAsync(int jefeId)
    {
        return await _context.Validaciones
            .Where(v => v.JefeID == jefeId)
            .Select(v => new ReporteItinerarioRevisor
            {
                ItinerarioID = v.Itinerario.ItinerarioID,
                NombreItinerario = v.Itinerario.Nombre,
                FechaCreacion = v.Itinerario.FechaCreacion,
                FechaValidacion = v.FechaValidacion,
                Observaciones = v.Observaciones,
                EstadoValidacion = v.Estado.ToString()
            })
            .ToListAsync();
    }

    /// <summary>
    /// REPORTE 3: Obtiene los itinerarios validados por el nombre de usuario
    /// de un jefe de operaciones.
    /// </summary>
    public async Task<IEnumerable<ReporteItinerarioRevisor>>
        GetItinerariosValidadosByJefeUserNameAsync(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException(
                "El nombre de usuario del jefe es obligatorio.",
                nameof(userName));

        var nombreUsuario = userName.Trim();

        return await _context.Validaciones
            .Where(v => v.Jefe.UserName == nombreUsuario)
            .Select(v => new ReporteItinerarioRevisor
            {
                ItinerarioID = v.Itinerario.ItinerarioID,
                NombreItinerario = v.Itinerario.Nombre,
                FechaCreacion = v.Itinerario.FechaCreacion,
                FechaValidacion = v.FechaValidacion,
                Observaciones = v.Observaciones,
                EstadoValidacion = v.Estado.ToString()
            })
            .ToListAsync();
    }
}
