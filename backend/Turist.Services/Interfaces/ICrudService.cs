using Turist.Services.Exceptions;

namespace Turist.Services.Interfaces;

/// <summary>
/// Contrato genérico de operaciones CRUD para los servicios de la aplicación.
/// </summary>
/// <typeparam name="TResponse">Tipo de dato que devuelven las consultas.</typeparam>
/// <typeparam name="TCreate">Tipo de dato que se recibe para crear o actualizar.</typeparam>
public interface ICrudService<TResponse, TCreate>
{
    /// <summary>
    /// Obtiene todos los registros.
    /// </summary>
    /// <returns>Colección de registros; vacía si no hay ninguno.</returns>
    Task<IEnumerable<TResponse>> GetAllAsync();

    /// <summary>
    /// Obtiene un registro por su identificador.
    /// </summary>
    /// <param name="id">Identificador del registro.</param>
    /// <returns>El registro encontrado.</returns>
    /// <exception cref="EntidadNoEncontradaException">Si el registro no existe.</exception>
    Task<TResponse> GetByIdAsync(int id);

    /// <summary>
    /// Crea un nuevo registro.
    /// </summary>
    /// <param name="dto">Datos necesarios para la creación.</param>
    Task CreateAsync(TCreate dto);

    /// <summary>
    /// Actualiza un registro existente.
    /// </summary>
    /// <param name="id">Identificador del registro.</param>
    /// <param name="dto">Datos actualizados.</param>
    /// <exception cref="EntidadNoEncontradaException">Si el registro no existe.</exception>
    Task UpdateAsync(int id, TCreate dto);

    /// <summary>
    /// Elimina un registro existente.
    /// </summary>
    /// <param name="id">Identificador del registro.</param>
    /// <exception cref="EntidadNoEncontradaException">Si el registro no existe.</exception>
    Task DeleteAsync(int id);
}
