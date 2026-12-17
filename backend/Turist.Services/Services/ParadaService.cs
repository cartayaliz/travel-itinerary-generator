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
/// de caché de los reportes RF-02, RF-04, RF-05 y RF-06.
/// </summary>
public class ParadaService
    : CrudServiceBase<Parada, ParadaCreateDto, ParadaResponseDto>, IParadaService
{
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa el servicio de paradas.
    /// </summary>
    public ParadaService(
        IParadaRepository repository,
        IDistributedCache cache)
        : base(repository)
    {
        _cache = cache;
    }

    /// <inheritdoc/>
    protected override ParadaResponseDto MapearARespuesta(Parada parada)
        => parada.ToDto();

    /// <inheritdoc/>
    protected override Parada CrearEntidad(ParadaCreateDto dto)
        => dto.ToEntity();

    /// <inheritdoc/>
    protected override void AplicarActualizacion(
        Parada parada,
        ParadaCreateDto dto)
        => dto.UpdateEntity(parada);

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado
        => "Parada no encontrada.";

    /// <summary>
    /// Valida que no exista otra parada con el mismo nombre.
    /// </summary>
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
    /// Crea una parada e invalida las cachés de los reportes afectados.
    /// </summary>
    public override async Task CreateAsync(ParadaCreateDto dto)
    {
        await base.CreateAsync(dto);

        await InvalidarCacheRF02Async();
        await InvalidarCacheRF05Async();
        await InvalidarCacheRF06Async();
    }

    /// <summary>
    /// Actualiza una parada e invalida las cachés de los reportes afectados.
    /// RF-02 y RF-05 se invalidan para cualquier parada.
    /// RF-04 se invalida cuando se trata de una actividad.
    /// RF-06 se invalida por posibles cambios en actividades y niveles de esfuerzo.
    /// </summary>
    public override async Task UpdateAsync(int id, ParadaCreateDto dto)
    {
        var paradaExistente = await ObtenerExistenteAsync(id);
        bool esActividad = paradaExistente is Actividad;

        await base.UpdateAsync(id, dto);

        await InvalidarCacheRF02Async();
        await InvalidarCacheRF05Async();
        await InvalidarCacheRF06Async();

        if (esActividad)
        {
            await InvalidarCacheRF04Async();
        }
    }

    /// <summary>
    /// Elimina una parada e invalida las cachés de los reportes afectados.
    /// RF-02 y RF-05 se invalidan para cualquier parada.
    /// RF-04 se invalida cuando se trata de una actividad.
    /// RF-06 se invalida por posibles cambios en actividades.
    /// </summary>
    public override async Task DeleteAsync(int id)
    {
        var paradaExistente = await ObtenerExistenteAsync(id);
        bool esActividad = paradaExistente is Actividad;

        await base.DeleteAsync(id);

        await InvalidarCacheRF02Async();
        await InvalidarCacheRF05Async();
        await InvalidarCacheRF06Async();

        if (esActividad)
        {
            await InvalidarCacheRF04Async();
        }
    }

    /// <summary>
    /// Invalida la caché del reporte RF-02.
    /// </summary>
    private async Task InvalidarCacheRF02Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:actividades-mas-usadas");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
        }
    }

    /// <summary>
    /// Invalida la caché del reporte RF-04.
    /// </summary>
    private async Task InvalidarCacheRF04Async()
    {
        try
        {
            await _cache.RemoveAsync("satisfaccion-esfuerzo");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
        }
    }

    /// <summary>
    /// Invalida la caché del reporte RF-05.
    /// </summary>
    private async Task InvalidarCacheRF05Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:comparacion-paquetes");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
        }
    }

    /// <summary>
    /// Invalida las cachés de los reportes RF-06:
    /// correlación entre esfuerzo y valoración, y actividades con mayor abandono.
    /// </summary>
    private async Task InvalidarCacheRF06Async()
    {
        try
        {
            await _cache.RemoveAsync(
                "reportes:top-10-actividades-abandono");

            await _cache.RemoveAsync(
                "reportes:correlacion-esfuerzo-valoracion");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue completada.
        }
    }
}
