using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IGrupoService"/> para gestionar grupos y su membresía.
/// </summary>
public class GrupoService
    : CrudServiceBase<Grupo, GrupoCreateDto, GrupoResponseDto>, IGrupoService
{
    private readonly ITuristaRepository _turistas;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa el servicio con los repositorios de grupos y turistas y la unidad de trabajo.
    /// </summary>
    /// <param name="repository">Repositorio CRUD de grupos.</param>
    /// <param name="turistas">Repositorio de turistas que pertenecen a los grupos.</param>
    /// <param name="unitOfWork">Unidad de trabajo para aplicar cambios de membresía de forma atómica.</param>
    public GrupoService(
        IGrupoRepository repository,
        ITuristaRepository turistas,
        IUnitOfWork unitOfWork)
        : base(repository)
    {
        _turistas = turistas;
        _unitOfWork = unitOfWork;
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

        var duplicado = (await Repository.GetAllAsync()).Any(grupo =>
            grupo.GrupoID != excluirId &&
            string.Equals(grupo.Nombre.Trim(), limpio, StringComparison.OrdinalIgnoreCase));

        if (duplicado)
            throw new ReglaDeNegocioException($"Ya existe un grupo llamado \"{limpio}\".");
    }

    /// <inheritdoc/>
    public override async Task DeleteAsync(int id)
    {
        var grupo = await ObtenerExistenteAsync(id);
        var miembros = (await _turistas.GetAllAsync()).OfType<Turista>()
            .Where(turista => turista.GrupoID == id)
            .ToList();

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var turista in miembros)
            {
                turista.GrupoID = null;
                await _turistas.UpdateAsync(turista);
            }

            await Repository.DeleteAsync(grupo);
        });
    }

    /// <inheritdoc/>
    public async Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds)
    {
        await ObtenerExistenteAsync(grupoId);

        var ids = (turistaIds ?? []).ToHashSet();
        var todos = (await _turistas.GetAllAsync()).OfType<Turista>().ToList();
        var idsDisponibles = todos.Select(turista => turista.UsuarioID).ToHashSet();
        var inexistentes = ids.Where(id => !idsDisponibles.Contains(id)).ToList();

        if (inexistentes.Count > 0)
        {
            throw new EntidadNoEncontradaException(
                $"No se encontró el turista con ID {inexistentes[0]}.");
        }

        var cambios = todos.Where(turista =>
            (ids.Contains(turista.UsuarioID) && turista.GrupoID != grupoId) ||
            (!ids.Contains(turista.UsuarioID) && turista.GrupoID == grupoId))
            .ToList();

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var turista in cambios)
            {
                turista.GrupoID = ids.Contains(turista.UsuarioID) ? grupoId : null;
                await _turistas.UpdateAsync(turista);
            }
        });
    }
}
