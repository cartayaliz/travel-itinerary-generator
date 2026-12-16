using Microsoft.EntityFrameworkCore;
using Turist.Domain.Interfaces.Repositories;

namespace Turist.Data;

/// <summary>Unidad de trabajo compartida por los repositorios del mismo contexto.</summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly TuristDbContext _context;

    public UnitOfWork(TuristDbContext context) => _context = context;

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