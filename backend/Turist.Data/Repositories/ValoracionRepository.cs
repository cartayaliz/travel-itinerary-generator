using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para las valoraciones.
/// </summary>
public class ValoracionRepository : IValoracionRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ValoracionRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Valoracion>> GetAllAsync()
    {
        return await _context.Valoraciones.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Valoracion?> GetByIdAsync(int id)
    {
        return await _context.Valoraciones.FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Valoracion valoracion)
    {
        await _context.Valoraciones.AddAsync(valoracion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Valoracion valoracion)
    {
        _context.Valoraciones.Update(valoracion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Valoracion valoracion)
    {
        _context.Valoraciones.Remove(valoracion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> ExisteValoracionDeVisitaAsync(int turistaId, int visitaId)
    {
        return await _context.Valoraciones
            .AnyAsync(v => v.TuristaID == turistaId && v.VisitaID == visitaId);
    }

    /// <inheritdoc/>
    public async Task<bool> ExisteValoracionDeItinerarioAsync(int turistaId, int itinerarioId)
    {
        return await _context.Valoraciones
            .AnyAsync(v => v.TuristaID == turistaId && v.ItinerarioID == itinerarioId);
    }

    /// <inheritdoc/>
    public async Task<Valoracion?> GetByVisitaAndTuristaAsync(int turistaId, int visitaId)
    {
        return await _context.Valoraciones
            .FirstOrDefaultAsync(v => v.TuristaID == turistaId && v.VisitaID == visitaId);
    }

    /// <inheritdoc/>
    public async Task<Valoracion?> GetByItinerarioAndTuristaAsync(int turistaId, int itinerarioId)
    {
        return await _context.Valoraciones
            .FirstOrDefaultAsync(v => v.TuristaID == turistaId && v.ItinerarioID == itinerarioId);
    }
     /// <inheritdoc/>
     public async Task<IEnumerable<Valoracion>> GetByTuristaIdAsync(int turistaId)
    {
        return await _context.Valoraciones
            .AsNoTracking()
            .Where(v => v.TuristaID == turistaId)
            .OrderByDescending(v => v.Fecha)
            .ToListAsync();
    }
}