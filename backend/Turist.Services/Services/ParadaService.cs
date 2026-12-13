using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Parada;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;
using Turist.Services.Mappers;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IParadaService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class ParadaService
    : CrudServiceBase<Parada, ParadaCreateDto, ParadaResponseDto>, IParadaService
{
    /// <summary>Inicializa una nueva instancia de <see cref="ParadaService"/>.</summary>
    /// <param name="repository">Repositorio de paradas.</param>
    public ParadaService(IParadaRepository repository)
        : base(repository)
    {
    }

    /// <inheritdoc/>
    protected override ParadaResponseDto MapearARespuesta(Parada parada) => parada.ToDto();

    /// <inheritdoc/>
    protected override Parada CrearEntidad(ParadaCreateDto dto) => dto.ToEntity();

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Parada parada, ParadaCreateDto dto) =>
        dto.UpdateEntity(parada);

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Parada no encontrada.";

    /// <summary>
    /// Impide crear dos paradas con el mismo nombre (ignorando mayúsculas).
    /// </summary>
    /// <param name="dto">Datos de la parada a crear.</param>
    /// <returns>Tarea asincrónica de la validación.</returns>
    /// <exception cref="ReglaDeNegocioException">
    /// Si ya existe una parada con ese nombre.
    /// </exception>
    protected override async Task ValidarCreacionAsync(ParadaCreateDto dto)
    {
        var paradasExistentes = await Repository.GetAllAsync();
        var existeNombre = paradasExistentes
            .Any(p => p.Nombre.Equals(dto.Nombre, StringComparison.OrdinalIgnoreCase));

        if (existeNombre)
        {
            throw new ReglaDeNegocioException(
                $"Ya existe una parada registrada con el nombre '{dto.Nombre}'.");
        }
    }
}
