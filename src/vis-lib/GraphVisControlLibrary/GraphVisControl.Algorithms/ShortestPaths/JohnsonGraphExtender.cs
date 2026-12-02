namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Class extending weighted graphs on Johnson algorithm.
/// </summary>
public static class JohnsonGraphExtender
{
    /// <summary>
    /// Finds shortest paths from every vertex to all reachable vertices using Johnson algorithm operating
    /// on weighted graphs without a negative-weighted cycle in their structure.
    /// </summary>
    /// <typeparam name="T">Type of edges weights.</typeparam>
    /// <param name="graph">Weighted graph</param>
    /// <returns>Object with found shortest paths information.</returns>
    public static Paths<T> Johnson<T>(this GraphBase<T> graph) where T : INumber<T>, IMinMaxValue<T>
    {
        DirectedGraph<T> tmpGraph = new(graph.VertexCount + 1);
        DirectedGraph<T> newWeightedGraph = new(graph.VertexCount);
        for (int i = 0; i < graph.VertexCount; i++)
        {
            foreach (var edge in graph.GetOutEdges(i))
            {
                tmpGraph.AddEdge(edge.From, edge.To, edge.Weight);
                newWeightedGraph.AddEdge(edge.From, edge.To, edge.Weight);
            }
            tmpGraph.AddEdge(graph.VertexCount, i, T.Zero);
        }

        Paths<T> tmpPaths = tmpGraph.BellmanFord(graph.VertexCount);

        for (int i = 0; i < graph.VertexCount; i++)
        {
            foreach (var edge in graph.GetOutEdges(i))
            {
                tmpGraph.SetEdgeWeight(edge.From, edge.To,
                    edge.Weight + tmpPaths.GetDistance(graph.VertexCount, edge.From) - tmpPaths.GetDistance(graph.VertexCount, edge.To));
            }
        }

        for (int i = 0; i < graph.VertexCount; i++)
        {
            foreach (var edge in graph.GetOutEdges(i))
            {
                newWeightedGraph.SetEdgeWeight(edge.From, edge.To,
                    edge.Weight + tmpPaths.GetDistance(graph.VertexCount, edge.From) - tmpPaths.GetDistance(graph.VertexCount, edge.To));
            }
        }

        Paths<T> paths = new(newWeightedGraph.VertexCount);
        for (int i = 0; i < newWeightedGraph.VertexCount; i++)
        {
            paths = newWeightedGraph.Dijkstra(i, paths);
        }

        for (int i = 0; i < graph.VertexCount; i++)
        {
            for (int j = 0; j < graph.VertexCount; j++)
            {
                T currDist = paths.GetDistance(i, j);

                if (currDist == T.MaxValue)
                {
                    continue;
                }

                T swappedDist = currDist - tmpPaths.GetDistance(graph.VertexCount, i) + tmpPaths.GetDistance(graph.VertexCount, j);

                paths.AddPathNode(i, j, paths.GetPrevious(i, j), swappedDist);
            }
        }

        return paths;
    }
}
