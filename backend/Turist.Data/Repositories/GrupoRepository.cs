using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para los grupos de turistas.
/// </summary>
public class GrupoRepository : IGrupoRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public GrupoRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Grupo>> GetAllAsync()
    {
        return await _context.Grupos.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Grupo?> GetByIdAsync(int id)
    {
        return await _context.Grupos.FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Grupo grupo)
    {
        await _context.Grupos.AddAsync(grupo);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Grupo grupo)
    {
        _context.Grupos.Update(grupo);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Grupo grupo)
    {
        _context.Grupos.Remove(grupo);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public Task<bool> ExistsByNameAsync(string nombre, int? excluirId = null)
    {
        var nombreNormalizado = nombre.Trim().ToLower();

        return _context.Grupos.AnyAsync(grupo =>
            grupo.Nombre.Trim().ToLower() == nombreNormalizado &&
            (!excluirId.HasValue || grupo.GrupoID != excluirId.Value));
    }
}
