using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Categoria;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Servicio CRUD de categorías con invalidación de caché del reporte RF-05.
/// </summary>
public class CategoriaService
    : CrudServiceBase<Categoria, CategoriaCreateDto, CategoriaResponseDto>, ICategoriaService
{
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Inicializa el servicio de categorías.
    /// </summary>
    /// <param name="repository">Repositorio de categorías.</param>
    /// <param name="cache">Caché distribuida.</param>
    public CategoriaService(
        ICategoriaRepository repository,
        IDistributedCache cache)
        : base(repository)
    {
        _cache = cache;
    }

    /// <inheritdoc/>
    protected override CategoriaResponseDto MapearARespuesta(Categoria categoria) =>
        new(categoria.CategoriaID, categoria.Nombre);

    /// <inheritdoc/>
    protected override Categoria CrearEntidad(CategoriaCreateDto dto) =>
        new() { Nombre = dto.Nombre };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Categoria categoria, CategoriaCreateDto dto) =>
        categoria.Nombre = dto.Nombre;

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Categoría no encontrada.";

    /// <inheritdoc/>
    public override async Task CreateAsync(CategoriaCreateDto dto)
    {
        await base.CreateAsync(dto);
        await InvalidarCacheRF05Async();
    }

    /// <inheritdoc/>
    public override async Task UpdateAsync(int id, CategoriaCreateDto dto)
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
