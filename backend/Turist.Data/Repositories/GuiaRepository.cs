using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para los guías turísticos.
/// </summary>
public class GuiaRepository : IGuiaRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public GuiaRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        return await _context.Usuarios.OfType<GuiaTuristico>().ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Usuario?> GetByIdAsync(int id)
    {
        return await _context.Usuarios.OfType<GuiaTuristico>().FirstOrDefaultAsync(g => g.UsuarioID == id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Usuario usuario)
    {
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task LimpiarPaquetesAutorizadosAsync(int guiaId)
    {
        var paquetes = await _context.Guia_Paquetes.Where(gp => gp.GuiaID == guiaId).ToListAsync();
        if (paquetes.Any())
        {
            _context.Guia_Paquetes.RemoveRange(paquetes);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task AsignarPaquetesAutorizadosAsync(List<Guia_Paquete> paquetes)
    {
        await _context.Guia_Paquetes.AddRangeAsync(paquetes);
        await _context.SaveChangesAsync();
    }
    
    /// <inheritdoc/>
    public async Task<bool> IsAuthorizedForPackageAsync(int guiaId, int paqueteId)
    {
        return await _context.Guia_Paquetes
            .AnyAsync(gp => gp.GuiaID == guiaId && gp.PaqueteID == paqueteId);
    }

    /// <inheritdoc/>
    public async Task<List<int>> ObtenerIdsAutorizadosParaGuiaAsync(int guiaId, List<int> paqueteIds)
    {
        if (paqueteIds is null || paqueteIds.Count == 0)
        {
            return new List<int>();
        }

        return await _context.Guia_Paquetes
            .AsNoTracking()
            .Where(gp => gp.GuiaID == guiaId && paqueteIds.Contains(gp.PaqueteID))
            .Select(gp => gp.PaqueteID)
            .Distinct()
            .ToListAsync();
    }
}