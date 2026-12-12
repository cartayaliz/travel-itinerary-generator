using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia para los itinerarios y sus relaciones
/// (paradas, paquetes y turistas).
/// </summary>
public interface IItinerarioRepository
{
    /// <summary>
    /// Obtiene todos los itinerarios registrados.
    /// </summary>
    /// <returns>Colección de itinerarios; vacía si no hay ninguno.</returns>
    Task<IEnumerable<Itinerario>> GetAllAsync();

    /// <summary>
    /// Obtiene un itinerario por su identificador.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <returns>El itinerario encontrado o <c>null</c> si no existe.</returns>
    Task<Itinerario?> GetByIdAsync(int id);

    /// <summary>
    /// Agrega un nuevo itinerario y persiste los cambios.
    /// </summary>
    /// <param name="itinerario">Itinerario a agregar.</param>
    Task AddAsync(Itinerario itinerario);

    /// <summary>
    /// Actualiza un itinerario existente y persiste los cambios.
    /// </summary>
    /// <param name="itinerario">Itinerario con los valores actualizados.</param>
    Task UpdateAsync(Itinerario itinerario);

    /// <summary>
    /// Elimina un itinerario y persiste los cambios.
    /// </summary>
    /// <param name="itinerario">Itinerario a eliminar.</param>
    Task DeleteAsync(Itinerario itinerario);

    /// <summary>
    /// Elimina todas las paradas asociadas a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    Task LimpiarParadasAsync(int itinerarioId);

    /// <summary>
    /// Asigna paradas a itinerarios y persiste los cambios.
    /// </summary>
    /// <param name="paradas">Relaciones itinerario–parada a persistir.</param>
    Task AsignarParadasAsync(List<Itinerario_Parada> paradas);

    /// <summary>
    /// Elimina todas las relaciones entre un itinerario y sus paquetes.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    Task LimpiarPaquetesAsync(int itinerarioId);

    /// <summary>
    /// Asigna paquetes a itinerarios y persiste los cambios.
    /// </summary>
    /// <param name="paquetes">Relaciones itinerario–paquete a persistir.</param>
    Task AsignarPaquetesAsync(List<Itinerario_Paquete> paquetes);

    /// <summary>
    /// Elimina todas las relaciones entre un itinerario y sus turistas.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    Task LimpiarTuristasAsync(int itinerarioId);

    /// <summary>
    /// Asigna turistas a itinerarios y persiste los cambios.
    /// </summary>
    /// <param name="turistas">Relaciones itinerario–turista a persistir.</param>
    Task AsignarTuristasAsync(List<Itinerario_Turista> turistas);

    /// <summary>
    /// Obtiene todos los itinerarios con sus paradas ordenadas por el campo <c>Orden</c>.
    /// </summary>
    /// <returns>Itinerarios con <see cref="Itinerario.ItinerarioParadas"/> ordenado.</returns>
    Task<IEnumerable<Itinerario>> GetAllWithParadasOrderedAsync();

    /// <summary>
    /// Comprueba si un turista está asignado a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns><c>true</c> si existe la asignación; en caso contrario, <c>false</c>.</returns>
    Task<bool> IsTuristaAssignedAsync(int itinerarioId, int turistaId);

    /// <summary>
    /// Obtiene un itinerario incluyendo sus validaciones.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <returns>El itinerario con sus validaciones o <c>null</c> si no existe.</returns>
    Task<Itinerario?> GetByIdWithValidacionesAsync(int id);

    /// <summary>
    /// Obtiene los itinerarios de un turista con sus paradas ordenadas.
    /// </summary>
    /// <param name="turistaId">Identificador del turista.</param>
    /// <returns>Itinerarios del turista; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<Itinerario>> GetByTuristaIdWithParadasOrderedAsync(int turistaId);

    /// <summary>
    /// Obtiene un itinerario incluyendo sus paradas.
    /// </summary>
    /// <param name="id">Identificador del itinerario.</param>
    /// <returns>El itinerario con sus paradas o <c>null</c> si no existe.</returns>
    Task<Itinerario?> GetByIdWithParadasAsync(int id);

    /// <summary>
    /// Reemplaza una parada del itinerario por otra, conservando su posición.
    /// </summary>
    /// <param name="itinerario">Itinerario afectado.</param>
    /// <param name="itemAnterior">Relación de la parada que se retira.</param>
    /// <param name="itemNuevo">Relación de la parada que se incorpora.</param>
    Task ReemplazarParadaAsync(
        Itinerario itinerario,
        Itinerario_Parada itemAnterior,
        Itinerario_Parada itemNuevo);

    /// <summary>
    /// Obtiene los itinerarios creados por un guía.
    /// </summary>
    /// <param name="guiaId">Identificador del guía.</param>
    /// <returns>Itinerarios del guía; vacía si no tiene ninguno.</returns>
    Task<IEnumerable<Itinerario>> GetByGuiaIdAsync(int guiaId);

    /// <summary>
    /// Obtiene todos los itinerarios incluyendo su última validación.
    /// </summary>
    /// <returns>Itinerarios con la información de su última validación.</returns>
    Task<IEnumerable<Itinerario>> GetAllWithUltimaValidacionAsync();
}
