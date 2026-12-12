using Turist.Domain.Graph;
using Xunit;

namespace Turist.Tests.Domain.Graph;

public class WeightedGraphTests
{
    // ------------------------------------------------------------------
    // Estado inicial / operaciones sobre nodos
    // ------------------------------------------------------------------

    [Fact]
    public void NewGraph_IsEmpty()
    {
        var g = new WeightedGraph<Weight>();
        Assert.Equal(0, g.NodesCount);
        Assert.Equal(0, g.EdgesCount);
        Assert.Empty(g.Nodes);
        Assert.Empty(g.Edges);
    }

    [Fact]
    public void AddNode_IncreasesNodesCount()
    {
        var g = new WeightedGraph<Weight>();
        g.AddNode(1);
        g.AddNode(2);

        Assert.Equal(2, g.NodesCount);
        Assert.True(g.ContainsNode(1));
        Assert.True(g.ContainsNode(2));
    }

    [Fact]
    public void AddNode_Duplicate_IsIdempotent()
    {
        var g = new WeightedGraph<Weight>();
        g.AddNode(1);
        g.AddNode(1);
        Assert.Equal(1, g.NodesCount);
    }

    [Fact]
    public void ContainsNode_ReturnsCorrectResult()
    {
        var g = new WeightedGraph<Weight>();
        g.AddNode(1);

        Assert.True(g.ContainsNode(1));
        Assert.False(g.ContainsNode(2));
    }

    [Fact]
    public void RemoveNode_RemovesNodeAndItsIncomingEdges()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 3, new Weight(2));
        g.AddEdge(3, 1, new Weight(3));

        g.RemoveNode(2);

        Assert.False(g.ContainsNode(2));
        Assert.False(g.ContainsEdge(1, 2));
        Assert.False(g.ContainsEdge(2, 3));
        Assert.True(g.ContainsEdge(3, 1));
        Assert.Equal(2, g.NodesCount);
        Assert.Equal(1, g.EdgesCount);
    }

    [Fact]
    public void RemoveNode_NonExistent_DoesNotThrow()
    {
        var g = new WeightedGraph<Weight>();
        g.RemoveNode(99); // no debe lanzar
        Assert.Equal(0, g.NodesCount);
    }

    [Fact]
    public void Clear_RemovesEverything()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 3, new Weight(2));

        g.Clear();

        Assert.Equal(0, g.NodesCount);
        Assert.Equal(0, g.EdgesCount);
        Assert.Empty(g.Nodes);
    }

    // ------------------------------------------------------------------
    // Operaciones sobre aristas
    // ------------------------------------------------------------------

    [Fact]
    public void AddEdge_AutoAddsNodes()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(5));

        Assert.Equal(2, g.NodesCount);
        Assert.True(g.ContainsEdge(1, 2));
        Assert.Equal(1, g.EdgesCount);
    }

    [Fact]
    public void AddEdge_IsDirected()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(3));

        Assert.True(g.ContainsEdge(1, 2));
        Assert.False(g.ContainsEdge(2, 1));
    }

    [Fact]
    public void AddEdge_Duplicate_KeepsMinimumWeight()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(10));
        g.AddEdge(1, 2, new Weight(5));   // menor → reemplaza
        g.AddEdge(1, 2, new Weight(20));  // mayor → no reemplaza

        Assert.Equal(5, g.GetWeight(1, 2).Cost);
        Assert.Equal(1, g.EdgesCount);
    }

    [Fact]
    public void AddEdge_DuplicateWithEqualWeight_KeepsEdge()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(5));
        g.AddEdge(1, 2, new Weight(5));

        Assert.Equal(5, g.GetWeight(1, 2).Cost);
        Assert.Equal(1, g.EdgesCount);
    }

    [Fact]
    public void RemoveEdge_RemovesEdge()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.RemoveEdge(1, 2);

        Assert.False(g.ContainsEdge(1, 2));
        Assert.Equal(0, g.EdgesCount);
        // el nodo destino sigue existiendo
        Assert.True(g.ContainsNode(2));
    }

    [Fact]
    public void RemoveEdge_NonExistent_DoesNotThrow()
    {
        var g = new WeightedGraph<Weight>();
        g.RemoveEdge(1, 2);
        Assert.Equal(0, g.EdgesCount);
    }

    [Fact]
    public void ContainsEdge_NonExistentNodes_ReturnsFalse()
    {
        var g = new WeightedGraph<Weight>();
        Assert.False(g.ContainsEdge(1, 2));
    }

    [Fact]
    public void GetNeighbors_ReturnsAllAdjacentEdges()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(3));
        g.AddEdge(1, 3, new Weight(4));

        var neighbors = g.GetNeighbors(1).ToList();

        Assert.Equal(2, neighbors.Count);
        Assert.Contains((2, new Weight(3)), neighbors);
        Assert.Contains((3, new Weight(4)), neighbors);
    }

    [Fact]
    public void GetNeighbors_NonExistentNode_ReturnsEmpty()
    {
        var g = new WeightedGraph<Weight>();
        Assert.Empty(g.GetNeighbors(99));
    }

    [Fact]
    public void SetWeight_UpdatesExistingEdge()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(5));
        g.SetWeight(1, 2, new Weight(10));

        Assert.Equal(10, g.GetWeight(1, 2).Cost);
    }

    [Fact]
    public void SetWeight_NonExistentEdge_IsNoOp()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(5));

        g.SetWeight(1, 99, new Weight(10)); // arista inexistente

        Assert.Equal(5, g.GetWeight(1, 2).Cost);
        Assert.False(g.ContainsEdge(1, 99));
    }

    // ------------------------------------------------------------------
    // Comportamientos documentados (smells conocidos)
    // ------------------------------------------------------------------

    [Fact]
    public void GetWeight_NonExistentEdge_ReturnsDefault()
    {
        // Comportamiento documentado: FirstOrDefault de un tuplo devuelve
        // default(TWeight), que para Weight es Cost = 0. No distingue
        // "sin arista" de "arista con peso 0". Conviene documentarlo.
        var g = new WeightedGraph<Weight>();
        g.AddNode(1);
        g.AddNode(2);

        var w = g.GetWeight(1, 2);

        Assert.Equal(0, w.Cost);
    }

    [Fact]
    public void GetWeight_NonExistentFromNode_Throws()
    {
        var g = new WeightedGraph<Weight>();
        Assert.Throws<KeyNotFoundException>(() => g.GetWeight(1, 2));
    }

    [Fact]
    public void SetWeight_NonExistentFromNode_Throws()
    {
        var g = new WeightedGraph<Weight>();
        Assert.Throws<KeyNotFoundException>(() => g.SetWeight(1, 2, new Weight(1)));
    }

    // ------------------------------------------------------------------
    // Enumeraciones
    // ------------------------------------------------------------------

    [Fact]
    public void Nodes_EnumeratesAllNodes()
    {
        var g = new WeightedGraph<Weight>();
        g.AddNode(1);
        g.AddNode(2);
        g.AddNode(3);

        var nodes = g.Nodes.ToHashSet();
        Assert.Equal(new HashSet<int> { 1, 2, 3 }, nodes);
    }

    [Fact]
    public void Edges_EnumeratesAllEdges()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 3, new Weight(2));

        var edges = g.Edges.ToList();

        Assert.Equal(2, edges.Count);
        Assert.Contains((1, 2, new Weight(1)), edges);
        Assert.Contains((2, 3, new Weight(2)), edges);
    }

    // ------------------------------------------------------------------
    // Dijkstra
    // ------------------------------------------------------------------

    [Fact]
    public void Dijkstra_SingleIsolatedNode_DistanceZero()
    {
        var g = new WeightedGraph<Weight>();
        g.AddNode(1);

        var (parents, distances, hasDistance) = g.Dijkstra(1);

        Assert.True(hasDistance[1]);
        Assert.Equal(0, distances[1].Cost);
        Assert.Equal(-1, parents[1]);
    }

    [Fact]
    public void Dijkstra_LineGraph_ComputesCumulativeDistances()
    {
        // 1 --(1)-- 2 --(2)-- 3 --(3)-- 4
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 3, new Weight(2));
        g.AddEdge(3, 4, new Weight(3));

        var (parents, distances, hasDistance) = g.Dijkstra(1);

        Assert.Equal(0, distances[1].Cost);
        Assert.Equal(1, distances[2].Cost);
        Assert.Equal(3, distances[3].Cost);
        Assert.Equal(6, distances[4].Cost);

        Assert.Equal(1, parents[2]);
        Assert.Equal(2, parents[3]);
        Assert.Equal(3, parents[4]);

        Assert.All(new[] { 1, 2, 3, 4 }, n => Assert.True(hasDistance[n]));
    }

    [Fact]
    public void Dijkstra_Diamond_ChoosesShortestPath()
    {
        // 1 --1--> 2 --10--> 4
        // 1 --5--> 3 --1-->  4   (ruta óptima: 1→3→4 = 6)
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 4, new Weight(10));
        g.AddEdge(1, 3, new Weight(5));
        g.AddEdge(3, 4, new Weight(1));

        var (parents, distances, _) = g.Dijkstra(1);

        Assert.Equal(6, distances[4].Cost);
        Assert.Equal(3, parents[4]);
    }

    [Fact]
    public void Dijkstra_ReachesNodesViaLongerInitialButShorterPath()
    {
        // 1 -10-> 3  ;  1 -1-> 2 -1-> 3
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 3, new Weight(10));
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 3, new Weight(1));

        var (parents, distances, _) = g.Dijkstra(1);

        Assert.Equal(2, distances[3].Cost);
        Assert.Equal(2, parents[3]);
    }

    [Fact]
    public void Dijkstra_UnreachableNodes_HaveNoDistance()
    {
        var g = new WeightedGraph<Weight>();
        g.AddNode(1);
        g.AddNode(2);              // aislado
        g.AddEdge(3, 4, new Weight(1)); // otro componente

        var (_, _, hasDistance) = g.Dijkstra(1);

        Assert.True(hasDistance[1]);
        Assert.False(hasDistance[2]);
        Assert.False(hasDistance[3]);
        Assert.False(hasDistance[4]);
    }

    [Fact]
    public void Dijkstra_SourceNotInGraph_ReturnsFalseForSource()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));

        var (_, _, hasDistance) = g.Dijkstra(99);

        Assert.False(hasDistance[99]);
    }

    [Fact]
    public void Dijkstra_WithCycle_FindsShortestDistances()
    {
        // Triángulo: 1-2(1), 2-3(1), 3-1(1)
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 3, new Weight(1));
        g.AddEdge(3, 1, new Weight(1));

        var (_, distances, _) = g.Dijkstra(1);

        Assert.Equal(0, distances[1].Cost);
        Assert.Equal(1, distances[2].Cost);
        Assert.Equal(2, distances[3].Cost);
    }

    [Fact]
    public void Dijkstra_ZeroWeightEdges_AreHandled()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(0));
        g.AddEdge(2, 3, new Weight(5));
        g.AddEdge(1, 3, new Weight(10));

        var (_, distances, _) = g.Dijkstra(1);

        Assert.Equal(0, distances[2].Cost);
        Assert.Equal(5, distances[3].Cost);
    }

    [Fact]
    public void Dijkstra_PathCanBeReconstructed()
    {
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(2, 3, new Weight(1));
        g.AddEdge(3, 4, new Weight(1));

        var (parents, _, _) = g.Dijkstra(1);

        var path = new List<int>();
        for (int node = 4; node != -1; node = parents[node])
            path.Add(node);
        path.Reverse();

        Assert.Equal(new[] { 1, 2, 3, 4 }, path);
    }

    [Fact]
    public void Dijkstra_EqualLengthPaths_StillYieldsCorrectDistance()
    {
        // Dos rutas de igual longitud a 4: 1→2→4 y 1→3→4
        var g = new WeightedGraph<Weight>();
        g.AddEdge(1, 2, new Weight(1));
        g.AddEdge(1, 3, new Weight(1));
        g.AddEdge(2, 4, new Weight(1));
        g.AddEdge(3, 4, new Weight(1));

        var (_, distances, _) = g.Dijkstra(1);

        Assert.Equal(2, distances[4].Cost);
    }

    // ------------------------------------------------------------------
    // Uso con TWeight ≠ Weight (verifica la genericidad)
    // ------------------------------------------------------------------

    [Fact]
    public void WeightedGraph_WithIntWeights_ComputesShortestPaths()
    {
        var g = new WeightedGraph<int>();
        g.AddEdge(1, 2, 5);
        g.AddEdge(2, 3, 3);
        g.AddEdge(1, 3, 20);

        var (parents, distances, _) = g.Dijkstra(1);

        Assert.Equal(0, distances[1]);
        Assert.Equal(5, distances[2]);
        Assert.Equal(8, distances[3]);
        Assert.Equal(2, parents[3]);
    }

    [Fact]
    public void WeightedGraph_WithIntWeights_AddEdgeKeepsMinimum()
    {
        var g = new WeightedGraph<int>();
        g.AddEdge(1, 2, 10);
        g.AddEdge(1, 2, 3);
        g.AddEdge(1, 2, 7);

        Assert.Equal(3, g.GetWeight(1, 2));
    }
}