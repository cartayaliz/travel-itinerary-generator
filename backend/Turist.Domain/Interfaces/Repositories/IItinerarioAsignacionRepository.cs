using Turist.Domain.Models;

namespace Turist.Domain.Interfaces.Repositories;

/// <summary>
/// Operaciones de persistencia sobre las relaciones N:M de un itinerario
/// (paradas, paquetes turísticos y turistas).
/// </summary>
/// <remarks>
/// Separada de <see cref="IItinerarioRepository"/> (ISP): los servicios que
/// solo gestionan asignaciones dependen de esta interfaz estrecha y no ven
/// las consultas enriquecidas de itinerarios, y viceversa.
/// </remarks>
public interface IItinerarioAsignacionRepository
{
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
    /// Reemplaza todas las paradas de un itinerario en una única operación.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="paradas">Nuevas relaciones itinerario-parada.</param>
    Task ReemplazarParadasAsync(int itinerarioId, List<Itinerario_Parada> paradas);

    /// <summary>
    /// Obtiene los identificadores de los paquetes asociados a un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <returns>Identificadores de los paquetes asociados.</returns>
    Task<List<int>> ObtenerPaqueteIdsPorItinerarioAsync(int itinerarioId);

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
    /// Elimina las relaciones entre un itinerario y los turistas indicados.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistaIds">Identificadores de los turistas a desapasignar.</param>
    Task DesasignarTuristasAsync(int itinerarioId, List<int> turistaIds);
}
