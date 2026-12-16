using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>Gestión de grupos y de su membresía.</summary>
public class GrupoService
    : CrudServiceBase<Grupo, GrupoCreateDto, GrupoResponseDto>, IGrupoService
{
    private readonly ITuristaRepository _turistas;
    private readonly IUnitOfWork _unitOfWork;

    public GrupoService(IGrupoRepository repository, ITuristaRepository turistas, IUnitOfWork unitOfWork)
        : base(repository)
    {
        _turistas = turistas;
        _unitOfWork = unitOfWork;
    }

    protected override GrupoResponseDto MapearARespuesta(Grupo grupo) => new(grupo.GrupoID, grupo.Nombre);
    protected override Grupo CrearEntidad(GrupoCreateDto dto) => new() { Nombre = dto.Nombre.Trim() };
    protected override void AplicarActualizacion(Grupo grupo, GrupoCreateDto dto) => grupo.Nombre = dto.Nombre.Trim();
    protected override string MensajeNoEncontrado => "Grupo no encontrado.";
    protected override Task ValidarCreacionAsync(GrupoCreateDto dto) => ValidarNombreUnicoAsync(dto.Nombre, null);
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

    public override async Task DeleteAsync(int id)
    {
        var grupo = await ObtenerExistenteAsync(id);
        var miembros = (await _turistas.GetAllAsync()).OfType<Turista>()
            .Where(turista => turista.GrupoID == id).ToList();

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

    public async Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds)
    {
        await ObtenerExistenteAsync(grupoId);
        var ids = (turistaIds ?? []).ToHashSet();
        var todos = (await _turistas.GetAllAsync()).OfType<Turista>().ToList();
        var idsDisponibles = todos.Select(turista => turista.UsuarioID).ToHashSet();
        var inexistentes = ids.Where(id => !idsDisponibles.Contains(id)).ToList();
        if (inexistentes.Count > 0)
            throw new EntidadNoEncontradaException(
                $"No se encontró el turista con ID {inexistentes[0]}.");

        var cambios = todos.Where(turista =>
            (ids.Contains(turista.UsuarioID) && turista.GrupoID != grupoId) ||
            (!ids.Contains(turista.UsuarioID) && turista.GrupoID == grupoId)).ToList();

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