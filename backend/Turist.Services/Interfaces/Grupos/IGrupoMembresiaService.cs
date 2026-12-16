namespace Turist.Services.Interfaces.Grupos;

/// <summary>
/// Operaciones que modifican la pertenencia de turistas a los grupos.
/// </summary>
public interface IGrupoMembresiaService
{
    /// <summary>
    /// Reemplaza la membresía: los seleccionados se incorporan y los omitidos salen.
    /// Los turistas seleccionados se trasladan desde su grupo anterior si corresponde.
    /// </summary>
    /// <param name="grupoId">Identificador del grupo a modificar.</param>
    /// <param name="turistaIds">Nueva lista completa de miembros.</param>
    Task ReemplazarMiembrosAsync(int grupoId, List<int> turistaIds);

    /// <summary>
    /// Libera a los miembros de un grupo y elimina el grupo en una sola transacción.
    /// </summary>
    /// <param name="grupoId">Identificador del grupo que se eliminará.</param>
    Task EliminarGrupoAsync(int grupoId);
}
