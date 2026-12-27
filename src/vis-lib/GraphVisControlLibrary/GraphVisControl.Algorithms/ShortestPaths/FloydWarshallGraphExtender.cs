using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Class extending weighted graphs on Floyd-Warshall algorithm.
/// </summary>
public static class FloydWarshallGraphExtender
{
    /// <summary>
    /// Finds shortest paths from every vertex to all reachable vertices using Floyd-Warshall algorithm operating
    /// on weighted graphs without a negative-weighted cycle in their structure.
    /// </summary>
    /// <typeparam name="T">Type of edges weights.</typeparam>
    /// <param name="visGraph">Weighted graph visualization decorator.</param>
    /// <returns>Object with found shortest paths information.</returns>
    /// <exception cref="NegativeCycleException">Thrown when a nagative cycle was detected.</exception>
    public static Paths<T> FloydWarshall<G, T>(this VisGraph<G, T> visGraph)
        where G : GraphBase<T>
        where T : INumber<T>, IMinMaxValue<T>
    {
        Paths<T> paths = new(visGraph.VertexCount);

        paths.InitAllRows();

        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            foreach (var edge in visGraph.GetOutEdges(i))
            {
                paths.AddPathNode(edge.From, edge.To, edge.From, edge.Weight);
            }
            paths.AddPathNode(i, i, i, T.Zero);
        }

        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            for (int v1 = 0; v1 < visGraph.VertexCount; v1++)
            {
                for (int v2 = 0; v2 < visGraph.VertexCount; v2++)
                {
                    visGraph.MarkCurrentVertexPair(v1, v2);
                    if (paths.IsReachable(v1, i) && paths.IsReachable(i, v2))
                    {
                        if (!paths.IsReachable(v1, v2) || paths.GetDistance(v1, v2) > paths.GetDistance(v1, i) + paths.GetDistance(i, v2))
                        {
                            paths.AddPathNode(v1, v2, paths.GetPrevious(i, v2), paths.GetDistance(v1, i) + paths.GetDistance(i, v2));
                            visGraph.UpdateFrontierVertex(v1, v2);
                            visGraph.MarkEdge(v1, v2);
                        }
                    }
                }
            }
        }

        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            for (int v1 = 0; v1 < visGraph.VertexCount; v1++)
            {
                for (int v2 = 0; v2 < visGraph.VertexCount; v2++)
                {
                    if (paths.IsReachable(v1, i) && paths.IsReachable(i, v2))
                    {
                        if (!paths.IsReachable(v1, v2) || paths.GetDistance(v1, v2) > paths.GetDistance(v1, i) + paths.GetDistance(i, v2))
                        {
                            throw new InfiniteCycleException();
                        }
                    }
                }
            }
        }

        return paths;
    }
}
