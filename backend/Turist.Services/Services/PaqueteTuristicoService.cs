using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Paquete;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Servicio CRUD de paquetes turísticos con invalidación de caché del reporte RF-05.
/// </summary>
public class PaqueteTuristicoService
    : CrudServiceBase<PaqueteTuristico, PaqueteCreateDto, PaqueteResponseDto>,
      IPaqueteTuristicoService
{
    private readonly IPaqueteTuristicoRepository _repository;
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa el servicio de paquetes turísticos.
    /// </summary>
    /// <param name="repository">Repositorio de paquetes turísticos.</param>
    /// <param name="cache">Caché distribuida.</param>
    public PaqueteTuristicoService(
        IPaqueteTuristicoRepository repository,
        IDistributedCache cache)
        : base(repository)
    {
        _repository = repository;
        _cache = cache;
    }

    /// <inheritdoc/>
    protected override PaqueteResponseDto MapearARespuesta(PaqueteTuristico paquete) =>
        new(paquete.PaqueteID, paquete.Nombre, paquete.Destino);

    /// <inheritdoc/>
    protected override PaqueteTuristico CrearEntidad(PaqueteCreateDto dto) =>
        new() { Nombre = dto.Nombre, Destino = dto.Destino };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(
        PaqueteTuristico paquete,
        PaqueteCreateDto dto)
    {
        paquete.Nombre = dto.Nombre;
        paquete.Destino = dto.Destino;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Paquete no encontrado.";

    /// <inheritdoc/>
    public override async Task CreateAsync(PaqueteCreateDto dto)
    {
        await base.CreateAsync(dto);
        await InvalidarCacheRF05Async();
    }

    /// <inheritdoc/>
    public override async Task UpdateAsync(int id, PaqueteCreateDto dto)
    {
        await base.UpdateAsync(id, dto);
        await InvalidarCacheRF05Async();
    }

    /// <inheritdoc/>
    public override async Task DeleteAsync(int id)
    {
        await base.DeleteAsync(id);
        await InvalidarCacheRF05Async();
    }

    /// <summary>
    /// Asigna categorías a un paquete turístico, reemplazando las relaciones existentes.
    /// </summary>
    /// <param name="paqueteId">Identificador del paquete turístico.</param>
    /// <param name="categoriasIds">Lista de identificadores de las categorías.</param>
    public async Task AsignarCategoriasAsync(
        int paqueteId,
        List<int> categoriasIds)
    {
        await _repository.LimpiarCategoriasAsync(paqueteId);

        var relaciones = categoriasIds.Select(catId => new Paquete_Categoria
        {
            PaqueteID = paqueteId,
            CategoriaID = catId
        }).ToList();

        await _repository.AsignarCategoriasAsync(relaciones);
    }

    private async Task InvalidarCacheRF05Async()
    {
        try
        {
            await _cache.RemoveAsync("reportes:comparacion-paquetes");
        }
        catch (RedisException)
        {
            // La operación en la base de datos ya fue realizada.
            // Un fallo de Redis no debe provocar que parezca fallida.
        }
    }
}

