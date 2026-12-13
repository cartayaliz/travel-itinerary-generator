using Turist.Domain.Distances;
using Turist.Domain.Graph;
using Turist.Domain.Models;
using Turist.Domain.Interfaces.Repositories;
using Turist.Services.Interfaces;

namespace Turist.Services.Services;

/// <summary>
/// Implementación de <see cref="ITransportWebService"/>.
/// </summary>
public class TransportWebService : ITransportWebService
{
    private readonly IItinerarioParadasRepository _itinerarioRepository;
    private readonly IParadaRepository _paradaRepository;
    private IEnumerable<Itinerario> _orderedItinerarios = [];
    private readonly Dictionary<int, Parada> _paradasById = [];
    private readonly WeightedGraph<Weight> _graph = new();
    private readonly double _closeRadiusKm;

    /// <summary>Inicializa una nueva instancia de <see cref="TransportWebService"/>.</summary>
    public TransportWebService(
        IItinerarioParadasRepository itinerarioRepository,
        IParadaRepository paradaRepository,
        double closeRadiusKm)
    {
        _itinerarioRepository = itinerarioRepository;
        _paradaRepository = paradaRepository;
        _closeRadiusKm = closeRadiusKm;
    }

    private bool TryWeightFunc(int from, int to, out Weight weight)
    {
        weight = Weight.AdditiveIdentity;
        if (!_paradasById.TryGetValue(from, out var fromParada)
            || !_paradasById.TryGetValue(to, out var toParada))
            return false;

        weight = new(GeodesicCalculator.HaversineKm(
            fromParada.Latitud,
            fromParada.Longitud,
            toParada.Latitud,
            toParada.Longitud));
        return weight.Cost <= _closeRadiusKm;
    }

    /// <inheritdoc/>
    public async Task LoadAsync()
    {
        _orderedItinerarios = await _itinerarioRepository.GetAllWithParadasOrderedAsync();
        var paradas = await _paradaRepository.GetAllAsync();
        _paradasById.Clear();
        foreach (var item in paradas)
        {
            _paradasById[item.ParadaID] = item;
        }
        BuildGraph();
    }

    private void BuildGraph()
    {
        _graph.Clear();
        foreach (var item in _paradasById)
        {
            _graph.AddNode(item.Key);
        }
        foreach (var itinerario in _orderedItinerarios)
        {
            for (int i = 0; i < itinerario.ItinerarioParadas.Count - 1; i++)
            {
                int from = itinerario.ItinerarioParadas[i].ParadaID;
                int to = itinerario.ItinerarioParadas[i + 1].ParadaID;
                if (!TryWeightFunc(from, to, out Weight weight)) continue;
                _graph.AddEdge(from, to, weight);
                _graph.AddEdge(to, from, weight);
            }
        }
    }

    /// <inheritdoc/>
    public List<int> ProposeAlternatives(
        int maxStopsCnt,
        int originId,
        int destinationId,
        Weight maxWeight,
        Func<Parada, bool> filterStop)
    {
        if (!IsValidInput(
            maxStopsCnt,
            originId,
            destinationId,
            maxWeight,
            filterStop))
            return [];

        var fDijkstra = _graph.Dijkstra(originId);
        var bDijkstra = _graph.Dijkstra(destinationId);

        var candidates = new List<(int Id, Weight TotalWeight)>();

        foreach (var id in _graph.Nodes)
        {
            if (id == originId
                || id == destinationId
                || !_graph.ContainsNode(id)
                || !_paradasById.TryGetValue(id, out var paradaAlt)
                || !filterStop(paradaAlt)
                || !fDijkstra.hasDistance.TryGetValue(id, out var fd)
                || !fd
                || !bDijkstra.hasDistance.TryGetValue(id, out var bd)
                || !bd
                || !fDijkstra.distances.TryGetValue(id, out var fWeight)
                || !bDijkstra.distances.TryGetValue(id, out var bWeight))
                continue;

            var totalWeight = fWeight + bWeight;
            if (totalWeight.CompareTo(maxWeight) > 0)
                continue;

            candidates.Add((id, totalWeight));
        }

        // Conserva las alternativas más cercanas y las devuelve de mayor a menor
        // peso, de modo que la última (la que consumen los llamadores) sea la mejor.
        return candidates
            .OrderBy(candidate => candidate.TotalWeight)
            .Take(maxStopsCnt)
            .OrderByDescending(candidate => candidate.TotalWeight)
            .Select(candidate => candidate.Id)
            .ToList();

        bool IsValidInput(
            int maxStopsCnt,
            int originId,
            int destinationId,
            Weight maxWeight,
            Func<Parada, bool> filterStop)
        {
            return maxStopsCnt > 0
                && filterStop is not null
                && maxWeight.CompareTo(Weight.AdditiveIdentity) > 0
                && _paradasById.ContainsKey(originId)
                && _paradasById.ContainsKey(destinationId);
        }
    }

    /// <inheritdoc/>
    public bool TryGetParada(int paradaId, out Parada parada)
    => _paradasById.TryGetValue(paradaId, out parada!);

    /// <inheritdoc/>
    public IEnumerable<int> GetGraphNodeIds()
        => _graph.Nodes;

    /// <inheritdoc/>
    public bool TryGetShortestWeight(int fromParadaId, int toParadaId, out Weight weight)
    {
        weight = Weight.AdditiveIdentity;

        if (fromParadaId == toParadaId)
            return true;

        if (!_graph.ContainsNode(fromParadaId) || !_graph.ContainsNode(toParadaId))
            return false;

        var dijkstra = _graph.Dijkstra(fromParadaId);
        if (!dijkstra.hasDistance.TryGetValue(toParadaId, out bool reachable) || !reachable)
            return false;

        if (!dijkstra.distances.TryGetValue(toParadaId, out Weight dist))
            return false;

        weight = dist;
        return true;
    }
}
