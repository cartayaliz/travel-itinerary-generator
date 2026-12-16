using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;

namespace Turist.Data;

/// <summary>
/// Unidad de trabajo que gestiona transacciones compartidas por los repositorios del mismo contexto.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly TuristDbContext _context;

    /// <summary>
    /// Inicializa la unidad de trabajo con el contexto de persistencia de la aplicación.
    /// </summary>
    /// <param name="context">Contexto de Entity Framework Core.</param>
    public UnitOfWork(TuristDbContext context) => _context = context;

    /// <inheritdoc/>
    public async Task ExecuteInTransactionAsync(Func<Task> operation)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await operation();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
