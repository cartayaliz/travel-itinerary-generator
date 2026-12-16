namespace Turist.Domain.Interfaces.Repositories;

/// <summary>Ejecuta operaciones que deben persistirse de forma atómica.</summary>
public interface IUnitOfWork
{
    Task ExecuteInTransactionAsync(Func<Task> operation);
}