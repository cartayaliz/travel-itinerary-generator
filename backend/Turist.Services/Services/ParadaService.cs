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
/// Implementación de IParadaService con invalidación de caché RF-02.
/// </summary>
public class ParadaService
    : CrudServiceBase<Parada, ParadaCreateDto, ParadaResponseDto>, IParadaService
{
    private readonly IDistributedCache _cache;

    public ParadaService(
        IParadaRepository repository,
        IDistributedCache cache)
        : base(repository)
    {
        _cache = cache;
    }

    protected override ParadaResponseDto MapearARespuesta(Parada parada)
        => parada.ToDto();

    protected override Parada CrearEntidad(ParadaCreateDto dto)
        => dto.ToEntity();

    protected override void AplicarActualizacion(
        Parada parada,
        ParadaCreateDto dto)
        => dto.UpdateEntity(parada);

    protected override string MensajeNoEncontrado
        => "Parada no encontrada.";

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
    /// Actualiza una parada e invalida la caché del reporte RF-02.
    /// </summary>
    public override async Task UpdateAsync(int id, ParadaCreateDto dto)
    {
        await base.UpdateAsync(id, dto);

        await InvalidarCacheRF02Async();
    }

    /// <summary>
    /// Elimina una parada e invalida la caché del reporte RF-02.
    /// </summary>
    public override async Task DeleteAsync(int id)
    {
        await base.DeleteAsync(id);

        await InvalidarCacheRF02Async();
    }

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
}
