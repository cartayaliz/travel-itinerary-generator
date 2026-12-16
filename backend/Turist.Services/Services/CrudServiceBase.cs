using Turist.Domain.Interfaces.Repositories;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Base genérica de los servicios con ciclo de vida CRUD completo
/// (patrón Template Method: <c>Turist.Services.Interfaces.ICrudService</c>).
/// </summary>
/// <remarks>
/// El esqueleto de <c>GetAll</c>, <c>GetById</c>, <c>Create</c>, <c>Update</c> y
/// <c>Delete</c> vive aquí una sola vez —incluida la comprobación de existencia
/// que lanza <see cref="EntidadNoEncontradaException"/>— y cada subclase solo
/// aporta lo que realmente varía: el mapeo a DTO, la construcción de la entidad,
/// la aplicación de los campos actualizados y, opcionalmente, validaciones o un
/// mensaje de "no encontrado" propio.
/// </remarks>
/// <typeparam name="TEntity">Entidad de dominio que gestiona el repositorio.</typeparam>
/// <typeparam name="TCreateDto">DTO de entrada para crear o actualizar.</typeparam>
/// <typeparam name="TResponseDto">DTO de salida de las consultas.</typeparam>
public abstract class CrudServiceBase<TEntity, TCreateDto, TResponseDto>
    : ICrudService<TResponseDto, TCreateDto>
    where TEntity : class
{
    /// <summary>
    /// Inicializa la base con el repositorio de la entidad.
    /// </summary>
    /// <param name="repository">Repositorio genérico usado por el esqueleto CRUD.</param>
    protected CrudServiceBase(ICrudRepository<TEntity> repository)
    {
        Repository = repository;
    }

    /// <summary>
    /// Repositorio genérico compartido por las operaciones de la plantilla.
    /// </summary>
    protected ICrudRepository<TEntity> Repository { get; }

    /// <inheritdoc/>
    public virtual async Task<IEnumerable<TResponseDto>> GetAllAsync()
    {
        var entidades = await Repository.GetAllAsync();
        return entidades.Select(MapearARespuesta).ToList();
    }

    /// <inheritdoc/>
    public virtual async Task<TResponseDto> GetByIdAsync(int id)
    {
        var entidad = await ObtenerExistenteAsync(id);
        return MapearARespuesta(entidad);
    }

    /// <inheritdoc/>
    public virtual async Task CreateAsync(TCreateDto dto)
    {
        await ValidarCreacionAsync(dto);
        await Repository.AddAsync(CrearEntidad(dto));
    }

    /// <inheritdoc/>
    public virtual async Task UpdateAsync(int id, TCreateDto dto)
    {
        var entidad = await ObtenerExistenteAsync(id);
        await ValidarActualizacionAsync(entidad, dto);
        AplicarActualizacion(entidad, dto);
        await Repository.UpdateAsync(entidad);
    }

    /// <inheritdoc/>
    public virtual async Task DeleteAsync(int id)
    {
        var entidad = await ObtenerExistenteAsync(id);
        await Repository.DeleteAsync(entidad);
    }

    /// <summary>
    /// Obtiene la entidad con el identificador indicado o lanza
    /// <see cref="EntidadNoEncontradaException"/> si no existe.
    /// </summary>
    /// <param name="id">Identificador de la entidad.</param>
    /// <returns>La entidad encontrada.</returns>
    /// <exception cref="EntidadNoEncontradaException">
    /// Si no hay ninguna entidad con ese identificador.
    /// </exception>
    protected async Task<TEntity> ObtenerExistenteAsync(int id) =>
        await Repository.GetByIdAsync(id)
            ?? throw new EntidadNoEncontradaException(MensajeNoEncontrado);

    /// <summary>
    /// Convierte una entidad de dominio en su DTO de respuesta.
    /// </summary>
    /// <param name="entity">Entidad a convertir.</param>
    /// <returns>El DTO de respuesta correspondiente.</returns>
    protected abstract TResponseDto MapearARespuesta(TEntity entity);

    /// <summary>
    /// Construye la nueva entidad a partir del DTO de creación.
    /// </summary>
    /// <param name="dto">Datos de creación.</param>
    /// <returns>La entidad lista para persistirse.</returns>
    protected abstract TEntity CrearEntidad(TCreateDto dto);

    /// <summary>
    /// Copia sobre la entidad existente los campos actualizados del DTO.
    /// </summary>
    /// <param name="entity">Entidad existente; se modifica in place.</param>
    /// <param name="dto">Datos de actualización.</param>
    protected abstract void AplicarActualizacion(TEntity entity, TCreateDto dto);

    /// <summary>
    /// Mensaje de la <see cref="EntidadNoEncontradaException"/> cuando la
    /// entidad no existe. Cada servicio lo personaliza con su nombre.
    /// </summary>
    protected virtual string MensajeNoEncontrado => "Entidad no encontrada.";

    /// <summary>
    /// Punto de extensión para validaciones previas a la creación.
    /// Por defecto no hace nada.
    /// </summary>
    /// <param name="dto">Datos de creación.</param>
    /// <returns>Tarea asincrónica de la validación.</returns>
    protected virtual Task ValidarCreacionAsync(TCreateDto dto) => Task.CompletedTask;

    /// <summary>
    /// Punto de extensión para validaciones previas a la actualización.
    /// Por defecto no hace nada.
    /// </summary>
    /// <param name="entity">Entidad que se va a actualizar.</param>
    /// <param name="dto">Datos de actualización.</param>
    /// <returns>Tarea asincrónica de la validación.</returns>
    protected virtual Task ValidarActualizacionAsync(TEntity entity, TCreateDto dto) =>
        Task.CompletedTask;
}
