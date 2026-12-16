using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Parada;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Mappers;

namespace Turist.Services.Services;

/// <summary>
/// Implementa las operaciones de gestión de paradas y la invalidación
/// de caché de los reportes RF-02 y RF-04.
/// </summary>
public class ParadaService
    : CrudServiceBase<Parada, ParadaCreateDto, ParadaResponseDto>, IParadaService
{
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa el servicio de paradas.
    /// </summary>
    /// <param name="repository">Repositorio para acceder a las paradas.</param>
    /// <param name="cache">Servicio de caché distribuida.</param>
    public ParadaService(
        IParadaRepository repository,
        IDistributedCache cache)
        : base(repository)
    {
        _cache = cache;
    }

    /// <summary>
    /// Convierte una parada en su DTO de respuesta.
    /// </summary>
    /// <param name="parada">Parada que se desea convertir.</param>
    /// <returns>DTO de respuesta de la parada.</returns>
    protected override ParadaResponseDto MapearARespuesta(Parada parada)
        => parada.ToDto();

    /// <summary>
    /// Crea una entidad de parada a partir de los datos recibidos.
    /// </summary>
    /// <param name="dto">Datos necesarios para crear la parada.</param>
    /// <returns>Nueva entidad de parada.</returns>
    protected override Parada CrearEntidad(ParadaCreateDto dto)
        => dto.ToEntity();

    /// <summary>
    /// Aplica los datos recibidos a una parada existente.
    /// </summary>
    /// <param name="parada">Entidad que se actualizará.</param>
    /// <param name="dto">Nuevos datos de la parada.</param>
    protected override void AplicarActualizacion(
        Parada parada,
        ParadaCreateDto dto)
        => dto.UpdateEntity(parada);

    /// <summary>
    /// Obtiene el mensaje utilizado cuando una parada no existe.
    /// </summary>
    protected override string MensajeNoEncontrado
        => "Parada no encontrada.";

    /// <summary>
    /// Valida que no exista otra parada con el mismo nombre.
    /// </summary>
    /// <param name="dto">Datos de la parada que se desea crear.</param>
    /// <returns>Tarea que representa la validación.</returns>
    /// <exception cref="ReglaDeNegocioException">
    /// Se produce cuando ya existe una parada con el mismo nombre.
    /// </exception>
    protected override async Task ValidarCreacionAsync(ParadaCreateDto dto)
    {
        var paradasExistentes = await Repository.GetAllAsync();

        var existeNombre = paradasExistentes
            .Any(p => p.Nombre.Equals(
                dto.Nombre,
                StringComparison.OrdinalIgnoreCase));

        if (existeNombre)
        {
            throw new ReglaDeNegocioException(
                $"Ya existe una parada registrada con el nombre '{dto.Nombre}'.");
        }
    }

    /// <summary>
    /// Actualiza una parada e invalida las cachés de los reportes afectados.
    /// RF-02 se invalida para cualquier parada y RF-04 para actividades.
    /// </summary>
    /// <param name="id">Identificador de la parada que se actualizará.</param>
    /// <param name="dto">Nuevos datos de la parada.</param>
    public override async Task UpdateAsync(int id, ParadaCreateDto dto)
    {
        var paradaExistente = await ObtenerExistenteAsync(id);
        bool esActividad = paradaExistente is Actividad;

        await base.UpdateAsync(id, dto);

        await InvalidarCacheRF02Async();

        if (esActividad)
        {
            await InvalidarCacheRF04Async();
        }
    }

    /// <summary>
    /// Elimina una parada e invalida las cachés de los reportes afectados.
    /// RF-02 se invalida para cualquier parada y RF-04 para actividades.
    /// </summary>
    /// <param name="id">Identificador de la parada que se eliminará.</param>
    public override async Task DeleteAsync(int id)
    {
        var paradaExistente = await ObtenerExistenteAsync(id);
        bool esActividad = paradaExistente is Actividad;

        await base.DeleteAsync(id);

        await InvalidarCacheRF02Async();

        if (esActividad)
        {
            await InvalidarCacheRF04Async();
        }
    }

    /// <summary>
    /// Elimina de la caché la información del reporte RF-02.
    /// </summary>
    /// <returns>Tarea que representa la operación de invalidación.</returns>
    private async Task InvalidarCacheRF02Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:actividades-mas-usadas");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
            // La caché expirará según su política de expiración.
        }
    }

    /// <summary>
    /// Elimina de la caché la información del reporte RF-04.
    /// </summary>
    /// <returns>Tarea que representa la operación de invalidación.</returns>
    private async Task InvalidarCacheRF04Async()
    {
        try
        {
            await _cache.RemoveAsync("satisfaccion-esfuerzo");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
            // La caché expirará según su política de expiración.
        }
    }
}
