using Turist.Services.DTOs.Itinerario;

namespace Turist.Services.Interfaces.Itinerarios;

/// <summary>
/// Asignaciones N:M de un itinerario: paradas, paquetes turísticos y turistas.
/// Es una de las caras de la fachada <see cref="IItinerarioService"/>.
/// </summary>
public interface IItinerarioAsignacionService
{
    /// <summary>
    /// Asigna y ordena paradas dentro de un itinerario, reemplazando la lista anterior.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="paradas">Paradas con su orden.</param>
    /// <exception cref="KeyNotFoundException">Si el itinerario no existe.</exception>
    /// <exception cref="InvalidOperationException">
    /// Si hay orden duplicado o una misma parada asignada dos veces.
    /// </exception>
    Task AsignarParadasAsync(int itinerarioId, List<AsignarParadaAItinerarioDto> paradas);

    /// <summary>
    /// Asigna paquetes turísticos a un itinerario, validando la autorización del guía.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="paquetes">Paquetes a asignar.</param>
    /// <exception cref="KeyNotFoundException">Si el itinerario no existe.</exception>
    /// <exception cref="UnauthorizedAccessException">
    /// Si el guía que creó el itinerario no está autorizado para un paquete.
    /// </exception>
    Task AsignarPaquetesAsync(int itinerarioId, List<AsignarPaqueteAItinerarioDto> paquetes);

    /// <summary>
    /// Asigna turistas a un itinerario, reemplazando la lista anterior.
    /// Cada turista queda, además, en un grupo de viaje: el indicado en
    /// <paramref name="grupoId"/> o <paramref name="nombreGrupo"/>, o uno
    /// automático con el nombre del itinerario si no se indica ninguno.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistas">Turistas y fecha de incorporación.</param>
    /// <param name="grupoId">Identificador de un grupo existente; tiene prioridad sobre <paramref name="nombreGrupo"/>.</param>
    /// <param name="nombreGrupo">Nombre de un grupo existente; si no existe, se crea con ese nombre.</param>
    /// <exception cref="KeyNotFoundException">Si el itinerario, el grupo o un turista no existe.</exception>
    /// <exception cref="InvalidOperationException">Si un turista aparece asignado dos veces.</exception>
    Task AsignarTuristasAsync(
        int itinerarioId,
        List<AsignarTuristaAItinerarioDto> turistas,
        int? grupoId = null,
        string? nombreGrupo = null);

    /// <summary>
    /// Elimina la asignación de los turistas indicados de un itinerario.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistaIds">Identificadores de los turistas a desapasignar.</param>
    /// <exception cref="KeyNotFoundException">Si el itinerario no existe.</exception>
    Task DesasignarTuristasAsync(int itinerarioId, List<int> turistaIds);
}
