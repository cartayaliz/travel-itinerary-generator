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

    /// <inheritdoc/>
    protected override Task ValidarCreacionAsync(GrupoCreateDto dto) =>
        ValidarNombreUnicoAsync(dto.Nombre, grupoExcluirId: null);

    /// <inheritdoc/>
    protected override Task ValidarActualizacionAsync(Grupo grupo, GrupoCreateDto dto) =>
        ValidarNombreUnicoAsync(dto.Nombre, grupo.GrupoID);

    /// <summary>
    /// Valida que el nombre no esté vacío y que ningún otro grupo lo use:
    /// el índice único de la tabla haría fallar la consulta con un 500 si
    /// no lo comprobamos antes.
    /// </summary>
    private async Task ValidarNombreUnicoAsync(string nombre, int? grupoExcluirId)
    {
        var limpio = (nombre ?? string.Empty).Trim();
        if (limpio.Length == 0)
        {
            throw new ReglaDeNegocioException(
                "El nombre del grupo no puede quedar vacío.");
        }

        var duplicado = (await Repository.GetAllAsync()).Any(g =>
            g.GrupoID != grupoExcluirId &&
            string.Equals(g.Nombre?.Trim(), limpio, StringComparison.OrdinalIgnoreCase));

        if (duplicado)
        {
            throw new ReglaDeNegocioException(
                $"Ya existe un grupo llamado \"{limpio}\".");
        }
    }

    /// <summary>
    /// Elimina un grupo: antes libera a sus miembros (los deja con
    /// <c>GrupoID = null</c>) para que nadie quede apuntando a una fila
    /// borrada, y después borra el grupo.
    /// </summary>
    /// <param name="id">Identificador del grupo.</param>
    /// <exception cref="EntidadNoEncontradaException">Si el grupo no existe.</exception>
    public override async Task DeleteAsync(int id)
    {
        var grupo = await ObtenerExistenteAsync(id);

        var miembros = (await _turistas.GetAllAsync()).OfType<Turista>()
            .Where(t => t.GrupoID == id)
            .ToList();

        foreach (var turista in miembros)
        {
            turista.GrupoID = null;
            await _turistas.UpdateAsync(turista);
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
}
