using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IGrupoService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class GrupoService
    : CrudServiceBase<Grupo, GrupoCreateDto, GrupoResponseDto>, IGrupoService
{
    /// <summary>Inicializa una nueva instancia de <see cref="GrupoService"/>.</summary>
    /// <param name="repository">Repositorio de grupos.</param>
    public GrupoService(IGrupoRepository repository)
        : base(repository)
    {
    }

    /// <inheritdoc/>
    protected override GrupoResponseDto MapearARespuesta(Grupo grupo) =>
        new(grupo.GrupoID, grupo.Nombre);

    /// <inheritdoc/>
    protected override Grupo CrearEntidad(GrupoCreateDto dto) =>
        new() { Nombre = dto.Nombre };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Grupo grupo, GrupoCreateDto dto) =>
        grupo.Nombre = dto.Nombre;

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Grupo no encontrado.";
}
