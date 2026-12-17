using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para las validaciones de itinerarios.
/// </summary>
public class ValidacionRepository : IValidacionRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public ValidacionRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Validacion>> GetAllAsync()
    {
        return await _context.Validaciones.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Validacion?> GetByIdAsync(int id)
    {
        return await _context.Validaciones.FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Validacion validacion)
    {
        await _context.Validaciones.AddAsync(validacion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Validacion validacion)
    {
        _context.Validaciones.Update(validacion);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Validacion validacion)
    {
        _context.Validaciones.Remove(validacion);
        await _context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task EliminarValidacionesPorItinerarioIdAsync(int itinerarioId)
    {
        var validaciones = await _context.Validaciones
            .Where(v => v.ItinerarioID == itinerarioId)
            .ToListAsync();

        if (validaciones.Any())
        {
            _context.Validaciones.RemoveRange(validaciones);
            await _context.SaveChangesAsync();
        }
    }
    /// <inheritdoc/>
    public async Task<string?> ObtenerUserNameJefeAsync(int jefeId)
    {
        return await _context.Set<JefeOperaciones>()
            .Where(j => j.UsuarioID == jefeId)
            .Select(j => j.UserName)
            .FirstOrDefaultAsync();
    }
}
