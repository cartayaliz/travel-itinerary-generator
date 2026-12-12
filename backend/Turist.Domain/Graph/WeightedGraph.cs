using System.Numerics;

namespace Turist.Domain.Graph;

/// <summary>
/// Peso de una arista o de un camino, expresado como un coste numérico
/// que se puede sumar y comparar.
/// </summary>
/// <param name="Cost">Coste acumulado del peso.</param>
public readonly record struct Weight(double Cost) :
    IAdditiveIdentity<Weight, Weight>,
    IAdditionOperators<Weight, Weight, Weight>,
    IComparable<Weight>
{
    /// <summary>
    /// Peso neutro de la suma, equivalente a un coste de cero.
    /// </summary>
    public static Weight AdditiveIdentity => new(0);

    /// <summary>
    /// Compara este peso con otro según su coste.
    /// </summary>
    /// <param name="other">Peso con el que se compara.</param>
    /// <returns>
    /// Un valor negativo si este peso es menor, cero si son iguales
    /// y un valor positivo si es mayor.
    /// </returns>
    public int CompareTo(Weight other) => Cost.CompareTo(other.Cost);

    /// <summary>
    /// Suma dos pesos, acumulando sus costes.
    /// </summary>
    /// <param name="left">Primer peso.</param>
    /// <param name="right">Segundo peso.</param>
    /// <returns>Un peso con la suma de ambos costes.</returns>
    public static Weight operator +(Weight left, Weight right) => new(left.Cost + right.Cost);
}

/// <summary>
/// Representa un grafo dirigido y ponderado cuyos nodos se identifican con enteros.
/// </summary>
/// <typeparam name="TWeight">
/// Tipo del peso de las aristas; debe poder sumarse, compararse y tener un elemento neutro.
/// </typeparam>
public class WeightedGraph<TWeight> where TWeight :
    IAdditiveIdentity<TWeight, TWeight>,
    IAdditionOperators<TWeight, TWeight, TWeight>,
    IComparable<TWeight>
{
    private readonly Dictionary<int, List<(int to, TWeight weight)>> _adj = [];

    /// <summary>
    /// Número de nodos del grafo.
    /// </summary>
    public int NodesCount => _adj.Keys.Count;

    /// <summary>
    /// Número de aristas dirigidas del grafo.
    /// </summary>
    public int EdgesCount
    {
        get
        {
            var count = 0;
            foreach (var item in _adj)
            {
                if (item.Value.Count <= 0) continue;
                count += item.Value.Count;
            }
            return count;
        }
    }

    /// <summary>
    /// Identificadores de los nodos del grafo.
    /// </summary>
    public IEnumerable<int> Nodes => _adj.Keys;

    /// <summary>
    /// Aristas dirigidas del grafo en formato (origen, destino, peso).
    /// </summary>
    public IEnumerable<(int from, int to, TWeight weight)> Edges
    {
        get
        {
            foreach (var kvp in _adj)
            {
                foreach (var (to, weight) in kvp.Value)
                {
                    yield return (kvp.Key, to, weight);
                }
            }
        }
    }

    /// <summary>
    /// Agrega un nodo al grafo si no existe.
    /// </summary>
    /// <param name="node">Identificador del nodo.</param>
    public void AddNode(int node) => _adj.TryAdd(node, []);

    /// <summary>
    /// Elimina un nodo y todas las aristas que apuntan a él.
    /// </summary>
    /// <param name="node">Identificador del nodo.</param>
    public void RemoveNode(int node)
    {
        foreach (var neighbors in _adj.Values)
            neighbors.RemoveAll(edge => edge.to == node);
        _adj.Remove(node);
    }

    /// <summary>
    /// Elimina todos los nodos y aristas del grafo.
    /// </summary>
    public void Clear() => _adj.Clear();

    /// <summary>
    /// Indica si un nodo existe en el grafo.
    /// </summary>
    /// <param name="node">Identificador del nodo.</param>
    /// <returns><c>true</c> si el nodo existe; en caso contrario, <c>false</c>.</returns>
    public bool ContainsNode(int node) => _adj.ContainsKey(node);

    /// <summary>
    /// Agrega una arista dirigida entre dos nodos.
    /// Crea los nodos si no existen y, si la arista ya existe, conserva el menor de los pesos.
    /// </summary>
    /// <param name="from">Nodo de origen.</param>
    /// <param name="to">Nodo de destino.</param>
    /// <param name="weight">Peso de la arista.</param>
    public void AddEdge(int from, int to, TWeight weight)
    {
        _adj.TryAdd(from, []);
        _adj.TryAdd(to, []);

        var neighbors = _adj[from];
        for (int i = 0; i < neighbors.Count; i++)
        {
            if (neighbors[i].to == to)
            {
                // Conserva el menor peso si ya existe la arista
                if (weight.CompareTo(neighbors[i].weight) < 0)
                    neighbors[i] = (to, weight);
                return;
            }
        }

        neighbors.Add((to, weight));
    }

    /// <summary>
    /// Elimina la arista dirigida entre dos nodos, si existe.
    /// </summary>
    /// <param name="from">Nodo de origen.</param>
    /// <param name="to">Nodo de destino.</param>
    public void RemoveEdge(int from, int to)
    {
        if (_adj.TryGetValue(from, out var neighbors))
        neighbors.RemoveAll(n => n.to == to);
    }

    /// <summary>
    /// Indica si existe una arista dirigida entre dos nodos.
    /// </summary>
    /// <param name="from">Nodo de origen.</param>
    /// <param name="to">Nodo de destino.</param>
    /// <returns><c>true</c> si la arista existe; en caso contrario, <c>false</c>.</returns>
    public bool ContainsEdge(int from, int to) 
        => _adj.TryGetValue(from, out var neighbors) && neighbors.Any(n => n.to == to);

    /// <summary>
    /// Obtiene las aristas salientes de un nodo.
    /// </summary>
    /// <param name="from">Nodo de origen.</param>
    /// <returns>
    /// Pares (destino, peso) de las aristas salientes; vacío si el nodo no existe
    /// o no tiene aristas.
    /// </returns>
    public IEnumerable<(int to, TWeight weight)> GetNeighbors(int from) => _adj.TryGetValue(from, out var neighbors) ? neighbors : [];

    /// <summary>
    /// Obtiene el peso de una arista dirigida.
    /// </summary>
    /// <param name="from">Nodo de origen.</param>
    /// <param name="to">Nodo de destino.</param>
    /// <returns>
    /// El peso de la arista, o el valor por defecto de <typeparamref name="TWeight"/>
    /// si la arista no existe.
    /// </returns>
    /// <exception cref="KeyNotFoundException">
    /// Si el nodo de origen no existe en el grafo.
    /// </exception>
    public TWeight? GetWeight(int from, int to) => _adj[from].FirstOrDefault(e => e.to == to).weight;

    /// <summary>
    /// Actualiza el peso de una arista dirigida existente.
    /// Si la arista no existe, no se modifica el grafo.
    /// </summary>
    /// <param name="from">Nodo de origen.</param>
    /// <param name="to">Nodo de destino.</param>
    /// <param name="newWeight">Nuevo peso de la arista.</param>
    /// <exception cref="KeyNotFoundException">
    /// Si el nodo de origen no existe en el grafo.
    /// </exception>
    public void SetWeight(int from, int to, TWeight newWeight)
    {
        var neighbors = _adj[from];
        for (var i = 0; i < neighbors.Count; i++)
        {
            if (neighbors[i].to != to) continue;
            neighbors[i] = (to, newWeight);
        }
    }

    /// <summary>
    /// Calcula los caminos más cortos desde un nodo mediante el algoritmo de Dijkstra.
    /// </summary>
    /// <param name="source">Nodo de origen.</param>
    /// <returns>
    /// Una tupla con:
    /// <c>parents</c> (nodo anterior en el camino),
    /// <c>distances</c> (peso acumulado desde el origen) y
    /// <c>hasDistance</c> (indica si el nodo es alcanzable).
    /// Los nodos no alcanzables conservan <c>hasDistance</c> en <c>false</c>.
    /// </returns>
    /// <remarks>
    /// El algoritmo asume que los pesos de las aristas no son negativos.
    /// </remarks>
    public (Dictionary<int, int> parents, Dictionary<int, TWeight> distances, Dictionary<int, bool> hasDistance) Dijkstra(int source)
    {
        InitSingleSource(out var hasDistance, out var distances, out var parents);
        if (!hasDistance.TryGetValue(source, out var sourceHas) || !sourceHas) 
            return (parents, distances, hasDistance);

        var queue = new PriorityQueue<int, TWeight>(
            Comparer<TWeight>.Create((left, right) => left.CompareTo(right)));
        queue.Enqueue(source, distances[source]);
        while (queue.TryDequeue(out var u, out var queuedDistance))
        {
            if (!hasDistance.TryGetValue(u, out var uHas) || !uHas || queuedDistance.CompareTo(distances[u]) != 0)
                continue;

            foreach (var (to, weight) in GetNeighbors(u))
            {
                Relax(u, to, weight);
            }
        }
        return (parents, distances, hasDistance);

        void Relax(int u, int to, TWeight weight)
        {
            var candidate = distances[u] + weight;

            if (!hasDistance.TryGetValue(to, out var toHas) || !toHas || candidate.CompareTo(distances[to]) < 0)
            {
                distances[to] = candidate;
                hasDistance[to] = true;
                parents[to] = u;
                queue.Enqueue(to, candidate);
            }
        }

        void InitSingleSource(out Dictionary<int, bool> hasDistance, out Dictionary<int, TWeight> distances, out Dictionary<int, int> parents)
        {
            parents = [];
            distances = [];
            hasDistance = [];
            foreach (var item in Nodes)
            {
                distances[item] = TWeight.AdditiveIdentity;
                parents[item] = -1;
                hasDistance[item] = false;
            }
            hasDistance[source] = _adj.ContainsKey(source);
        }
    }
}
