using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Class extending weighted graphs on Bellman-Ford algorithm.
/// </summary>
public static class NegativeCycleGraphExtender
{
    /// <summary>
    /// Finds a negative cycle in provided weighted graph using modified version of Bellman-Ford algorithm which are reachable from provided vertex.
    /// </summary>
    /// <typeparam name="T">Type of edges weights.</typeparam>
    /// <param name="visGraph">Weighted graph visualization decorator.</param>
    /// <param name="source">A vertex from which shortest paths are being found.</param>
    /// <returns>Found cycle as List of integers or null if a cycle does not exist.</returns>
    public static List<int>? NegativeCycleFromSource<G, T>(this VisGraph<G, T> visGraph, int source)
        where G : GraphBase<T>
        where T : INumber<T>, IMinMaxValue<T>
    {
        Paths<T> paths = new(visGraph.VertexCount);

        paths.InitSourceRow(source);
        paths.AddPathNode(source, source, source, T.Zero);

        int changed = -1;

        for (int i = 1; i <= visGraph.VertexCount; i++)
        {
            changed = -1;
            for (int v = 0; v < visGraph.VertexCount; v++)
            {
                visGraph.MarkCurrentVertex(v);
                foreach (var edge in visGraph.GetOutEdges(v))
                {
                    if (paths.IsReachable(source, edge.From))
                    {
                        if (!paths.IsReachable(source, edge.To) ||
                            paths.GetDistance(source, edge.To) > paths.GetDistance(source, edge.From) + edge.Weight)
                        {
                            paths.AddPathNode(source, edge.To, edge.From, paths.GetDistance(source, edge.From) + edge.Weight);
                            visGraph.UpdateFrontierVertex(source, edge.To);
                            visGraph.MarkEdge(edge.From, edge.To);
                            changed = edge.To;
                        }
                    }
                }
            }
        }

        if (changed == -1)
        {
            return null;
        }

        LinkedList<int> cycle = new();
        int u = changed;
        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            u = paths.GetPrevious(source, u);
        }

        cycle.AddFirst(u);
        int currU = paths.GetPrevious(source, u);

        while (currU != u)
        {
            cycle.AddFirst(currU);
            currU = paths.GetPrevious(source, currU);
        }

        return cycle.ToList();
    }

    /// <summary>
    /// Finds a negative cycle in provided weighted graph using modified version of Bellman-Ford algorithm.
    /// </summary>
    /// <typeparam name="T">Type of edges weights.</typeparam>
    /// <param name="visGraph">Weighted graph visualization decorator.</param>
    /// <returns>Found cycle as List of integers or null if a cycle does not exist.</returns>
    public static List<int>? NegativeCycle<G, T>(this VisGraph<G, T> visGraph)
        where G : GraphBase<T>
        where T : INumber<T>, IMinMaxValue<T>
    {
        DirectedGraph<T> tmpGraph = new(visGraph.VertexCount + 1);

        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            foreach (var edge in visGraph.GetOutEdges(i))
            {
                tmpGraph.AddEdge(edge.From, edge.To, edge.Weight);
            }
            tmpGraph.AddEdge(visGraph.VertexCount, i, T.Zero);
        }

        return tmpGraph.NegativeCycleFromSource(visGraph.VertexCount);
    }
}
