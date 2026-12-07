using AVGA.GraphLibrary;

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
    /// <param name="visGraph">Weighted graph visualization decorator.</param>
    /// <returns>Object with found shortest paths information.</returns>
    public static Paths<T> Johnson<G, T>(this VisGraph<G, T> visGraph)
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

        Paths<T> tmpPaths = tmpGraph.BellmanFord(visGraph.VertexCount);

        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            foreach (var edge in visGraph.GetOutEdges(i).ToList())
            {
                visGraph.SetEdgeWeight(edge.From, edge.To,
                    edge.Weight + tmpPaths.GetDistance(visGraph.VertexCount, edge.From) - tmpPaths.GetDistance(visGraph.VertexCount, edge.To));
                visGraph.ModifyEdge(edge.From, edge.To, edge.Weight);
            }
        }

        Paths<T> paths = new(visGraph.VertexCount);
        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            paths = visGraph.Dijkstra(i, paths);
        }

        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            for (int j = 0; j < visGraph.VertexCount; j++)
            {
                T currDist = paths.GetDistance(i, j);

                if (currDist == T.MaxValue)
                {
                    continue;
                }

                T swappedDist = currDist - tmpPaths.GetDistance(visGraph.VertexCount, i) + tmpPaths.GetDistance(visGraph.VertexCount, j);
                paths.AddPathNode(i, j, paths.GetPrevious(i, j), swappedDist);
            }
        }

        for (int i = 0; i < visGraph.VertexCount; i++)
        {
            foreach (var edge in visGraph.GetOutEdges(i).ToList())
            {
                visGraph.SetEdgeWeight(edge.From, edge.To,
                    edge.Weight - tmpPaths.GetDistance(visGraph.VertexCount, edge.From) + tmpPaths.GetDistance(visGraph.VertexCount, edge.To));
                visGraph.ModifyEdge(edge.From, edge.To, edge.Weight);
            }
        }

        return paths;
    }
}
