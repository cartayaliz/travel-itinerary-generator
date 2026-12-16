using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces.Grupos;

namespace Turist.Services.Services.Grupos;

/// <summary>
/// Gestiona las altas, bajas y traslados de turistas entre grupos.
/// </summary>
public class GrupoMembresiaService : IGrupoMembresiaService
{
    private readonly IGrupoRepository _grupos;
    private readonly ITuristaRepository _turistas;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Inicializa el servicio de membresía de grupos.</summary>
    /// <param name="grupos">Repositorio de grupos.</param>
    /// <param name="turistas">Repositorio de turistas.</param>
    /// <param name="unitOfWork">Unidad de trabajo para operaciones atómicas.</param>
    public GrupoMembresiaService(
        IGrupoRepository grupos,
        ITuristaRepository turistas,
        IUnitOfWork unitOfWork)
    {
        _grupos = grupos;
        _turistas = turistas;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc/>
    public async Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds)
    {
        await ObtenerGrupoExistenteAsync(grupoId);

        var ids = (turistaIds ?? []).Distinct().ToList();
        var seleccionados = (await _turistas.GetByIdsAsync(ids)).ToList();
        var idsEncontrados = seleccionados.Select(turista => turista.UsuarioID).ToHashSet();
        var inexistentes = ids.Where(id => !idsEncontrados.Contains(id)).ToList();

        if (inexistentes.Count > 0)
        {
            throw new EntidadNoEncontradaException(
                $"No se encontró el turista con ID {inexistentes[0]}.");
        }

        var idsSeleccionados = ids.ToHashSet();
        var miembrosActuales = (await _turistas.GetByGroupIdAsync(grupoId)).ToList();

        var cambios = miembrosActuales
            .Where(turista => !idsSeleccionados.Contains(turista.UsuarioID))
            .ToList();

        cambios.AddRange(seleccionados.Where(turista => turista.GrupoID != grupoId));

        if (cambios.Count == 0)
            return;

        foreach (var turista in cambios)
            turista.GrupoID = idsSeleccionados.Contains(turista.UsuarioID) ? grupoId : null;

        await _unitOfWork.ExecuteInTransactionAsync(
            () => _turistas.UpdateRangeAsync(cambios));
    }

    /// <inheritdoc/>
    public async Task EliminarGrupoAsync(int grupoId)
    {
        var grupo = await ObtenerGrupoExistenteAsync(grupoId);
        var miembros = (await _turistas.GetByGroupIdAsync(grupoId)).ToList();

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            if (miembros.Count > 0)
            {
                foreach (var turista in miembros)
                    turista.GrupoID = null;

                await _turistas.UpdateRangeAsync(miembros);
            }

            await _grupos.DeleteAsync(grupo);
        });
    }

    private async Task<Grupo> ObtenerGrupoExistenteAsync(int grupoId) =>
        await _grupos.GetByIdAsync(grupoId)
            ?? throw new EntidadNoEncontradaException("Grupo no encontrado.");
}
