using Turist.Domain.Graph;
using Turist.Domain.Models;

namespace Turist.Services.Interfaces;

/// <summary>
/// Servicio de grafo de paradas usado para proponer alternativas y calcular distancias.
/// </summary>
public interface ITransportWebService
{
    /// <summary>
    /// Carga los itinerarios y paradas y reconstruye el grafo de transporte.
    /// </summary>
    Task LoadAsync();

    /// <summary>
    /// Propone paradas alternativas entre un origen y un destino.
    /// </summary>
    /// <param name="maxStopsCnt">Cantidad máxima de alternativas a devolver.</param>
    /// <param name="originId">Identificador de la parada de origen.</param>
    /// <param name="destinationId">Identificador de la parada de destino.</param>
    /// <param name="maxWeight">Peso máximo (distancia total) permitido.</param>
    /// <param name="filterStop">Filtro que decide si una parada puede proponerse.</param>
    /// <returns>
    /// Alternativas ordenadas de mayor a menor peso; la última es la más cercana.
    /// Vacía si no hay alternativas válidas o la entrada no es válida.
    /// </returns>
    List<int> ProposeAlternatives(
        int maxStopsCnt,
        int originId,
        int destinationId,
        Weight maxWeight,
        Func<Parada, bool> filterStop);

    /// <summary>
    /// Intenta obtener una parada cargada en el grafo.
    /// </summary>
    /// <param name="paradaId">Identificador de la parada.</param>
    /// <param name="parada">Parada encontrada, si existe.</param>
    /// <returns><c>true</c> si la parada existe; en caso contrario, <c>false</c>.</returns>
    bool TryGetParada(int paradaId, out Parada parada);

    /// <summary>
    /// Calcula la distancia más corta entre dos paradas del grafo.
    /// </summary>
    /// <param name="fromParadaId">Parada de origen.</param>
    /// <param name="toParadaId">Parada de destino.</param>
    /// <param name="weight">Peso acumulado del camino más corto.</param>
    /// <returns><c>true</c> si existe un camino; en caso contrario, <c>false</c>.</returns>
    bool TryGetShortestWeight(int fromParadaId, int toParadaId, out Weight weight);

    /// <summary>
    /// Obtiene los identificadores de las paradas presentes en el grafo.
    /// </summary>
    /// <returns>Identificadores de nodos del grafo.</returns>
    IEnumerable<int> GetGraphNodeIds();
}
