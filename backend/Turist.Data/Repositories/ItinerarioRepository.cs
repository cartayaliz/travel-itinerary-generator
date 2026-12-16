using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para los itinerarios.
/// </summary>
public class ItinerarioRepository
    : IItinerarioRepository,
      IItinerarioAsignacionRepository,
      IItinerarioParadasRepository,
      IItinerarioValidacionRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ItinerarioRepository(TuristDbContext context)
    {
        _context = context;
    }

    //================
    //CRUD
    //================
    /// <inheritdoc/>
    public async Task<IEnumerable<Itinerario>> GetAllAsync()
    {
        return await _context.Itinerarios.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Itinerario?> GetByIdAsync(int id)
    {
        return await _context.Itinerarios.FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Itinerario itinerario)
    {
        await _context.Itinerarios.AddAsync(itinerario);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Itinerario itinerario)
    {
        _context.Itinerarios.Update(itinerario);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Itinerario itinerario)
    {
        _context.Itinerarios.Remove(itinerario);
        await _context.SaveChangesAsync();
    }

    //================
    //Asignar paradas
    //================
    /// <inheritdoc/>
    public async Task LimpiarParadasAsync(int itinerarioId)
    {
        var paradasExistentes = await _context.Itinerario_Paradas
            .Where(ip => ip.ItinerarioID == itinerarioId)
            .ToListAsync();

        if (paradasExistentes.Any())
        {
            _context.Itinerario_Paradas.RemoveRange(paradasExistentes);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task AsignarParadasAsync(List<Itinerario_Parada> paradas)
    {
        await _context.Itinerario_Paradas.AddRangeAsync(paradas);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task ReemplazarParadasAsync(
        int itinerarioId,
        List<Itinerario_Parada> paradas)
    {
        var paradasExistentes = await _context.Itinerario_Paradas
            .Where(ip => ip.ItinerarioID == itinerarioId)
            .ToListAsync();

        _context.Itinerario_Paradas.RemoveRange(paradasExistentes);

        await _context.Itinerario_Paradas.AddRangeAsync(paradas);

        await _context.SaveChangesAsync();
    }

    //================
    //Asignar paquetes
    //================

    /// <inheritdoc/>
    public async Task<List<int>> ObtenerPaqueteIdsPorItinerarioAsync(
        int itinerarioId)
    {
        return await _context.Itinerario_Paquetes
            .Where(ip => ip.ItinerarioID == itinerarioId)
            .Select(ip => ip.PaqueteID)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task LimpiarPaquetesAsync(int itinerarioId)
    {
        var paquetesExistentes = await _context.Itinerario_Paquetes
            .Where(ip => ip.ItinerarioID == itinerarioId)
            .ToListAsync();

        if (paquetesExistentes.Any())
        {
            _context.Itinerario_Paquetes.RemoveRange(paquetesExistentes);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task AsignarPaquetesAsync(List<Itinerario_Paquete> paquetes)
    {
        await _context.Itinerario_Paquetes.AddRangeAsync(paquetes);
        await _context.SaveChangesAsync();
    }

    //================
    //Asignar Turistas
    //================
    /// <inheritdoc/>
    public async Task LimpiarTuristasAsync(int itinerarioId)
    {
        var turistasExistentes = await _context.Itinerario_Turistas
            .Where(it => it.ItinerarioID == itinerarioId)
            .ToListAsync();

        if (turistasExistentes.Any())
        {
            _context.Itinerario_Turistas.RemoveRange(turistasExistentes);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task AsignarTuristasAsync(List<Itinerario_Turista> turistas)
    {
        await _context.Itinerario_Turistas.AddRangeAsync(turistas);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DesasignarTuristasAsync(int itinerarioId, List<int> turistaIds)
    {
        if (!turistaIds.Any()) return;

        var relaciones = await _context.Itinerario_Turistas
            .Where(it => it.ItinerarioID == itinerarioId
                      && turistaIds.Contains(it.TuristaID))
            .ToListAsync();

        if (relaciones.Any())
        {
            _context.Itinerario_Turistas.RemoveRange(relaciones);
            await _context.SaveChangesAsync();
        }
    }

    //==============
    // Obtiene todos los itinerarios, incluyendo sus paradas y la información detallada de cada parada.
    //==============
    /// <inheritdoc/>
    public async Task<IEnumerable<Itinerario>> GetAllWithParadasOrderedAsync()
    {
        var itinerarios = await _context.Itinerarios
            .Include(i => i.ItinerarioParadas)
            .ThenInclude(ip => ip.Parada)
            .ToListAsync();

        foreach (var itinerario in itinerarios)
        {
            itinerario.ItinerarioParadas = [.. itinerario.ItinerarioParadas.OrderBy(ip => ip.Orden)];
        }

        return itinerarios;
    }

    //========
    //Validar si el turista x pertenece al itinerario y
    //=========
    /// <inheritdoc/>
    public async Task<bool> IsTuristaAssignedAsync(int itinerarioId, int turistaId)
    {
        return await _context.Itinerario_Turistas
            .AnyAsync(it => it.ItinerarioID == itinerarioId && it.TuristaID == turistaId);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Turista>> GetTuristasAsignadosAsync(int itinerarioId)
    {
        return await _context.Itinerario_Turistas
            .Where(it => it.ItinerarioID == itinerarioId)
            .Include(it => it.Turista)
            .Select(it => it.Turista!)
            .ToListAsync();
    }
    //========
    //Obtiene el itinerario con sus validaciones
    //=========
    /// <inheritdoc/>
    public async Task<Itinerario?> GetByIdWithValidacionesAsync(int id)
    {
        return await _context.Itinerarios
            .Include(i => i.Validaciones)
            .FirstOrDefaultAsync(i => i.ItinerarioID == id);
    }

    // Obtiene los itinerarios asignados a un turista incluyendo sus paradas ordenadas.
    /// <inheritdoc/>
    public async Task<IEnumerable<Itinerario>> GetByTuristaIdWithParadasOrderedAsync(int turistaId)
    {
        var itinerarios = await _context.Itinerarios
            .Where(i => i.ItinerarioTuristas
                .Any(it => it.TuristaID == turistaId))
            .Include(i => i.Guia)
            .Include(i => i.ItinerarioParadas)
                .ThenInclude(ip => ip.Parada)
            .ToListAsync();

        foreach (var itinerario in itinerarios)
        {
            itinerario.ItinerarioParadas = itinerario.ItinerarioParadas
                .OrderBy(ip => ip.Orden)
                .ToList();
        }

        return itinerarios;
    }

    //========
    //Obtiene el itinerario con sus paradas
    //=========
    /// <inheritdoc/>
    public async Task<Itinerario?> GetByIdWithParadasAsync(int id)
    {
        var itinerario = await _context.Itinerarios
            .Include(i => i.ItinerarioParadas)
                .ThenInclude(ip => ip.Parada)
            .FirstOrDefaultAsync(i => i.ItinerarioID == id);

        if (itinerario != null)
        {
            itinerario.ItinerarioParadas = [.. itinerario.ItinerarioParadas.OrderBy(ip => ip.Orden)];
        }

        return itinerario;
    }

    /// <inheritdoc/>
    public async Task ReemplazarParadaAsync(
        Itinerario itinerario,
        Itinerario_Parada itemAnterior,
        Itinerario_Parada itemNuevo)
    {
        itinerario.ItinerarioParadas.Remove(itemAnterior);
        _context.Itinerario_Paradas.Remove(itemAnterior);

        itinerario.ItinerarioParadas.Add(itemNuevo);

        _context.Itinerarios.Update(itinerario);
        await _context.SaveChangesAsync();
    }

    //======
    // Obtiene exclusivamente los itinerarios pertenecientes a un guía.
    //=========
    /// <inheritdoc/>
    public async Task<IEnumerable<Itinerario>> GetByGuiaIdAsync(int guiaId)
    {
        return await _context.Itinerarios
            .Where(itinerario => itinerario.GuiaID == guiaId)
            .Include(i => i.Validaciones)
            .ToListAsync();
    }

    /**
     * Obtiene los itinerarios junto con su guía y su última validación.
     * La consulta evita cargar el historial completo de validaciones.
     */
    /// <inheritdoc/>
    public async Task<IEnumerable<Itinerario>> GetAllWithUltimaValidacionAsync()
    {
        return await _context.Itinerarios
            .AsNoTracking()
            .Include(i => i.Guia)
            .Include(i => i.Validaciones
                .OrderByDescending(v => v.FechaValidacion)
                .ThenByDescending(v => v.ValidacionID)
                .Take(1))
            .ToListAsync();
    }
}
