using Turist.Domain.Interfaces.Repositories;
using Turist.Domain.Models;
using Turist.Services.DTOs.Grupo;
using Turist.Services.Exceptions;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="IGrupoService"/> sobre
/// <see cref="CrudServiceBase{TEntity, TCreateDto, TResponseDto}"/>.
/// </summary>
public class GrupoService
    : CrudServiceBase<Grupo, GrupoCreateDto, GrupoResponseDto>, IGrupoService
{
    private readonly ITuristaRepository _turistas;

    /// <summary>Inicializa una nueva instancia de <see cref="GrupoService"/>.</summary>
    /// <param name="repository">Repositorio de grupos.</param>
    /// <param name="turistas">Repositorio de turistas, para la membresía.</param>
    public GrupoService(IGrupoRepository repository, ITuristaRepository turistas)
        : base(repository)
    {
        _turistas = turistas;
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

    /// <summary>
    /// Elimina el grupo solo si está vacío: si tiene miembros lanza
    /// <see cref="ReglaDeNegocioException"/> en vez de dejar que la clave
    /// foránea falle con un error 500.
    /// </summary>
    /// <param name="id">Identificador del grupo.</param>
    /// <exception cref="EntidadNoEncontradaException">Si el grupo no existe.</exception>
    /// <exception cref="ReglaDeNegocioException">Si el grupo tiene miembros.</exception>
    public override async Task DeleteAsync(int id)
    {
        var grupo = await ObtenerExistenteAsync(id);

        var miembros = await ContarMiembrosAsync(id);
        if (miembros > 0)
        {
            throw new ReglaDeNegocioException(
                $"El grupo \"{grupo.Nombre}\" tiene {miembros} miembro(s); " +
                "asígnalos a otro grupo antes de eliminarlo.");
        }

        await Repository.DeleteAsync(grupo);
    }

    /// <inheritdoc/>
    public async Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds)
    {
        await ObtenerExistenteAsync(grupoId);

        var ids = (turistaIds ?? new List<int>()).Distinct().ToList();

        // Cargamos y validamos todos los turistas antes de tocar nada para no
        // dejar la membresía a medias si alguno no existe.
        foreach (var id in ids)
        {
            if (await _turistas.GetByIdAsync(id) is not Turista)
                throw new EntidadNoEncontradaException(
                    $"No se encontró el turista con ID {id}.");
        }

        var todos = (await _turistas.GetAllAsync()).OfType<Turista>();

        foreach (var turista in todos)
        {
            var debeEstar = ids.Contains(turista.UsuarioID);
            var yaEsta = turista.GrupoID == grupoId;
            if (debeEstar == yaEsta) continue;

            turista.GrupoID = debeEstar ? grupoId : null;
            await _turistas.UpdateAsync(turista);
        }
    }

    /// <summary>Cuenta los turistas que actualmente pertenecen al grupo.</summary>
    private async Task<int> ContarMiembrosAsync(int grupoId) =>
        (await _turistas.GetAllAsync()).OfType<Turista>()
            .Count(t => t.GrupoID == grupoId);
}
