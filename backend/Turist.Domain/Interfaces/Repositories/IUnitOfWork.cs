namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Ejecuta operaciones de persistencia que deben completarse de forma atómica.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Ejecuta la operación dentro de una transacción y confirma los cambios si termina correctamente.
    /// </summary>
    /// <param name="operation">Operación asíncrona que debe ejecutarse dentro de la transacción.</param>
    Task ExecuteInTransactionAsync(Func<Task> operation);
}
