using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;

namespace Turist.Data.Repositories;

/// <summary>
/// Repositorio EF Core para los turistas.
/// </summary>
public class TuristaRepository : ITuristaRepository
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Crea el repositorio con el contexto de base de datos indicado.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public TuristaRepository(TuristDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        return await _context.Usuarios.OfType<Turista>().ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Usuario?> GetByIdAsync(int id)
    {
        return await _context.Usuarios
            .OfType<Turista>()
            .Include(t => t.Grupo)
            .FirstOrDefaultAsync(t => t.UsuarioID == id);
    }

    /// <inheritdoc/>
    public async Task<Usuario?> GetByIdWithGroupMembersAsync(int id)
    {
        return await _context.Usuarios
            .OfType<Turista>()
            .Include(t => t.Grupo)
                .ThenInclude(grupo => grupo!.Turistas)
            .FirstOrDefaultAsync(t => t.UsuarioID == id);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Turista>> GetByGroupIdAsync(int grupoId)
    {
        return await _context.Usuarios
            .OfType<Turista>()
            .Where(turista => turista.GrupoID == grupoId)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Turista>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idsBuscados = ids.Distinct().ToList();
        if (idsBuscados.Count == 0)
            return [];

        return await _context.Usuarios
            .OfType<Turista>()
            .Where(turista => idsBuscados.Contains(turista.UsuarioID))
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task UpdateRangeAsync(IEnumerable<Turista> turistas)
    {
        var lista = turistas.ToList();
        if (lista.Count == 0)
            return;

        _context.Usuarios.UpdateRange(lista);
        await _context.SaveChangesAsync();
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
    public async Task LimpiarPaquetesAsync(int turistaId)
    {
        var paquetes = await _context.Turista_Paquetes.Where(tp => tp.TuristaID == turistaId).ToListAsync();
        if (paquetes.Any())
        {
            _context.Turista_Paquetes.RemoveRange(paquetes);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task AsignarPaquetesAsync(List<Turista_Paquete> paquetes)
    {
        await _context.Turista_Paquetes.AddRangeAsync(paquetes);
        await _context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task<Turista?> GetByUserNameAsync(string userName)
    {
        return await _context.Usuarios.OfType<Turista>()
            .FirstOrDefaultAsync(t => t.UserName == userName);
    }
}
