using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para los paquetes turísticos.
/// </summary>
public class PaqueteTuristicoRepository : IPaqueteTuristicoRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public PaqueteTuristicoRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<PaqueteTuristico>> GetAllAsync()
    {
        return await _context.PaquetesTuristicos.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<PaqueteTuristico?> GetByIdAsync(int id)
    {
        return await _context.PaquetesTuristicos.FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(PaqueteTuristico paquete)
    {
        await _context.PaquetesTuristicos.AddAsync(paquete);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(PaqueteTuristico paquete)
    {
        _context.PaquetesTuristicos.Update(paquete);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(PaqueteTuristico paquete)
    {
        _context.PaquetesTuristicos.Remove(paquete);
        await _context.SaveChangesAsync();
    }
    //============
    //Asignar Categorias
    //============
    /// <inheritdoc/>
    public async Task LimpiarCategoriasAsync(int paqueteId)
    {
        var categoriasExistentes = await _context.Paquete_Categorias
            .Where(pc => pc.PaqueteID == paqueteId)
            .ToListAsync();

        if (categoriasExistentes.Any())
        {
            _context.Paquete_Categorias.RemoveRange(categoriasExistentes);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task AsignarCategoriasAsync(List<Paquete_Categoria> categorias)
    {
        await _context.Paquete_Categorias.AddRangeAsync(categorias);
        await _context.SaveChangesAsync();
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