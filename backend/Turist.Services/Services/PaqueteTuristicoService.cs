using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Paquete;
using Turist.Services.Interfaces;
using Turist.Services.Exceptions;
namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IPaqueteTuristicoService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class PaqueteTuristicoService
    : CrudServiceBase<PaqueteTuristico, PaqueteCreateDto, PaqueteResponseDto>,
      IPaqueteTuristicoService
{
    private readonly IPaqueteTuristicoRepository _repository;

    /// <summary>Inicializa una nueva instancia de <see cref="PaqueteTuristicoService"/>.</summary>
    /// <param name="repository">Repositorio de paquetes turísticos.</param>
    public PaqueteTuristicoService(IPaqueteTuristicoRepository repository)
        : base(repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    protected override PaqueteResponseDto MapearARespuesta(PaqueteTuristico paquete) =>
        new(paquete.PaqueteID, paquete.Nombre, paquete.Destino);

    /// <inheritdoc/>
    protected override PaqueteTuristico CrearEntidad(PaqueteCreateDto dto) =>
        new() { Nombre = dto.Nombre, Destino = dto.Destino };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(PaqueteTuristico paquete, PaqueteCreateDto dto)
    {
        paquete.Nombre = dto.Nombre;
        paquete.Destino = dto.Destino;
    }

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Paquete no encontrado.";

    /// <inheritdoc/>
    public async Task AsignarCategoriasAsync(int paqueteId, List<int> categoriasIds)
    {
        await _repository.LimpiarCategoriasAsync(paqueteId);
        var relaciones = categoriasIds.Select(catId => new Paquete_Categoria
        {
            PaqueteID = paqueteId,
            CategoriaID = catId
        }).ToList();
        await _repository.AsignarCategoriasAsync(relaciones);
    }

    /// <inheritdoc/>
    public async Task<int> ObtenerIdPorNombreAsync(string nombre)
    {
        var paquete = await _repository.GetByNombreAsync(nombre)
            ?? throw new EntidadNoEncontradaException($"No existe un paquete con nombre '{nombre}'.");
        return paquete.PaqueteID;
    }
}
