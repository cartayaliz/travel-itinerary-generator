namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Contrato genérico de operaciones CRUD compartido por los repositorios de
/// entidades con ciclo de vida completo (crear, leer, actualizar, eliminar).
/// </summary>
/// <typeparam name="TEntity">Tipo de entidad que gestiona el repositorio.</typeparam>
public interface ICrudRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Obtiene todas las entidades registradas.
    /// </summary>
    /// <returns>Colección de entidades; vacía si no hay ninguna.</returns>
    Task<IEnumerable<TEntity>> GetAllAsync();

    /// <summary>
    /// Obtiene una entidad por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la entidad.</param>
    /// <returns>La entidad encontrada o <c>null</c> si no existe.</returns>
    Task<TEntity?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una nueva entidad y persiste los cambios.
    /// </summary>
    /// <param name="entity">Entidad a agregar.</param>
    Task AddAsync(TEntity entity);

    /// <summary>
    /// Actualiza una entidad existente y persiste los cambios.
    /// </summary>
    /// <param name="entity">Entidad con los valores actualizados.</param>
    Task UpdateAsync(TEntity entity);

    /// <summary>
    /// Elimina una entidad y persiste los cambios.
    /// </summary>
    /// <param name="entity">Entidad a eliminar.</param>
    Task DeleteAsync(TEntity entity);
}
