using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Grupos;

namespace Turist.Services.Services.Grupos;

/// <summary>
/// Operaciones CRUD y validaciones propias de los grupos.
/// </summary>
public class GrupoCrudService
    : CrudServiceBase<Grupo, GrupoCreateDto, GrupoResponseDto>, IGrupoCrudService
{
    private readonly IGrupoRepository _repository;

    /// <summary>Inicializa el servicio CRUD de grupos.</summary>
    /// <param name="repository">Repositorio de grupos.</param>
    public GrupoCrudService(IGrupoRepository repository)
        : base(repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    protected override GrupoResponseDto MapearARespuesta(Grupo grupo) =>
        new(grupo.GrupoID, grupo.Nombre);

    /// <inheritdoc/>
    protected override Grupo CrearEntidad(GrupoCreateDto dto) =>
        new() { Nombre = dto.Nombre.Trim() };

    /// <inheritdoc/>
    protected override void AplicarActualizacion(Grupo grupo, GrupoCreateDto dto) =>
        grupo.Nombre = dto.Nombre.Trim();

    /// <inheritdoc/>
    protected override string MensajeNoEncontrado => "Grupo no encontrado.";

    /// <inheritdoc/>
    protected override Task ValidarCreacionAsync(GrupoCreateDto dto) =>
        ValidarNombreUnicoAsync(dto.Nombre, null);

    /// <inheritdoc/>
    protected override Task ValidarActualizacionAsync(Grupo grupo, GrupoCreateDto dto) =>
        ValidarNombreUnicoAsync(dto.Nombre, grupo.GrupoID);

    private async Task ValidarNombreUnicoAsync(string nombre, int? excluirId)
    {
        var limpio = (nombre ?? string.Empty).Trim();
        if (limpio.Length == 0)
            throw new ReglaDeNegocioException("El nombre del grupo no puede quedar vacío.");

        if (await _repository.ExistsByNameAsync(limpio, excluirId))
            throw new ReglaDeNegocioException($"Ya existe un grupo llamado \"{limpio}\".");
    }
}
