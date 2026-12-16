using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para las solicitudes de modificación.
/// </summary>
public class ModificacionRepository : IModificacionRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ModificacionRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Modificacion>> GetAllAsync()
    {
        return await _context.Modificaciones.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Modificacion?> GetByIdAsync(int id)
    {
        return await _context.Modificaciones
            .Include(m => m.Itinerario)
            .Include(m => m.Turista)
            .FirstOrDefaultAsync(m => m.ModificacionID == id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Modificacion modificacion)
    {
        await _context.Modificaciones.AddAsync(modificacion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Modificacion modificacion)
    {
        _context.Modificaciones.Update(modificacion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Modificacion modificacion)
    {
        _context.Modificaciones.Remove(modificacion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Modificacion>> GetByTuristaIdAsync(int turistaId)
    {
        return await _context.Modificaciones
            .AsNoTracking()
            .Include(m => m.Itinerario)
            .Include(m => m.Turista)
            .Where(m => m.TuristaID == turistaId)
            .OrderByDescending(m => m.FechaSolicitud)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Modificacion>> GetByGuiaIdAsync(int guiaId)
    {
        return await _context.Modificaciones
            .AsNoTracking()
            .Include(m => m.Itinerario)
            .Include(m => m.Turista)
            .Where(m => m.Itinerario.GuiaID == guiaId)
            .OrderByDescending(m => m.FechaSolicitud)
            .ToListAsync();
    }
}