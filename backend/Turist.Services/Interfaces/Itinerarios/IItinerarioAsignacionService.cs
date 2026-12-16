using Turist.Services.DTOs.Itinerario;
using Turist.Services.Exceptions;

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
    /// <exception cref="EntidadNoEncontradaException">Si el itinerario no existe.</exception>
    /// <exception cref="ReglaDeNegocioException">Si hay órdenes duplicados o una misma parada aparece más de una vez.</exception>
    Task AsignarParadasAsync(int itinerarioId, List<AsignarParadaAItinerarioDto> paradas);

    /// <summary>
    /// Asigna paquetes turísticos a un itinerario, validando la autorización del guía.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="paquetes">Paquetes a asignar.</param>
    /// <exception cref="EntidadNoEncontradaException">Si el itinerario no existe.</exception>
    /// <exception cref="NoAutorizadoException">Si el guía no está autorizado para alguno de los paquetes.</exception>
    Task AsignarPaquetesAsync(int itinerarioId, List<AsignarPaqueteAItinerarioDto> paquetes);

    /// <summary>
    /// Agrega turistas al itinerario sin eliminar los participantes existentes.
    /// La pertenencia a grupos se conserva salvo que se indique
    /// explícitamente <paramref name="grupoId"/> o <paramref name="nombreGrupo"/>.
    /// </summary>
    /// <param name="itinerarioId">Identificador del itinerario.</param>
    /// <param name="turistas">Turistas y fecha de incorporación.</param>
    /// <param name="grupoId">Identificador de un grupo existente; tiene prioridad sobre <paramref name="nombreGrupo"/>.</param>
    /// <param name="nombreGrupo">Nombre del grupo de destino; si no existe, se crea.</param>
    /// <exception cref="EntidadNoEncontradaException">Si el itinerario, el grupo o algún turista no existe.</exception>
    /// <exception cref="ReglaDeNegocioException">Si un turista aparece duplicado en la solicitud.</exception>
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
    /// <exception cref="EntidadNoEncontradaException">Si el itinerario no existe.</exception>
    /// <exception cref="ReglaDeNegocioException">Si alguno de los turistas indicados no está asignado al itinerario.</exception>
    Task DesasignarTuristasAsync(int itinerarioId, List<int> turistaIds);
}
