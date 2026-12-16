using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para las visitas.
/// </summary>
public class VisitaRepository : IVisitaRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public VisitaRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Visita>> GetAllAsync()
    {
        return await _context.Visitas
            .Include(v => v.Turista)
            .Include(v => v.Itinerario)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Visita?> GetByIdAsync(int id)
    {
        return await _context.Visitas
            .Include(v => v.Turista)
            .Include(v => v.Itinerario)
            .FirstOrDefaultAsync(v => v.VisitaID == id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Visita visita)
    {
        await _context.Visitas.AddAsync(visita);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Visita visita)
    {
        _context.Visitas.Update(visita);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Visita visita)
    {
        _context.Visitas.Remove(visita);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> ExisteVisitaAsync(int itinerarioId, int turistaId, int paradaId)
    {
        return await _context.Visitas
            .AnyAsync(v => v.ItinerarioID == itinerarioId
                        && v.TuristaID == turistaId
                        && v.ParadaID == paradaId);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Visita>> GetByTuristaIdAsync(int turistaId)
    {
        return await _context.Visitas
            .AsNoTracking()
            .Include(v => v.Turista)
            .Include(v => v.Itinerario)
            .Where(v => v.TuristaID == turistaId)
            .OrderByDescending(v => v.Fecha)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Visita?> GetByIdAsync(int id)
    {
        return await _context.Visitas
            .Include(v => v.Valoracion)
            .FirstOrDefaultAsync(v => v.VisitaID == id);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Visita>> GetByGuiaIdAsync(int guiaId)
    {
        return await _context.Visitas
            .AsNoTracking()
            .Include(v => v.Turista)
            .Include(v => v.Itinerario)
            .Where(v => v.Itinerario.GuiaID == guiaId)
            .OrderByDescending(v => v.Fecha)
            .ToListAsync();
    }
}
