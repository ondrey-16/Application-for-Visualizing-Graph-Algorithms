using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Class extending unweighted graphs on BFS algorithm for finding shortest paths.
/// </summary>
public static class BFSShortestPathsGraphExtender
{
    /// <summary>
    /// Finds shortest paths from source vertex to all reachable vertices using Breadth-First-Search algorithm operating
    /// on unweighted graphs. A distance of reachable vertices from the source corresponds to the smallest number of edges 
    /// connecting these vertices.
    /// </summary>
    /// <param name="visGraph">Unweighted graph visualization decorator.</param>
    /// <param name="source">A vertex from which shortest paths are being found.</param>
    /// <param name="paths">Object of found paths information.</param>
    /// <returns>Object with found shortest paths information.</returns>
    public static Paths<int> BFSShortestPaths<G>(this VisGraph<G> visGraph, int source, Paths<int>? paths = null)
        where G : GraphBase
    {
        if (paths is null)
        {
            paths = new(visGraph.VertexCount);
        }

        paths.InitSourceRow(source);
        paths.AddPathNode(source, source, source, 0);

        GraphLibrary.Queue<int> Q = new();
        Q.Push(source);

        while (!Q.IsEmpty())
        {
            int u = Q.Pop();
            visGraph.MarkCurrentVertex(u);

            foreach (var edge in visGraph.GetOutEdges(u))
            {
                if (!paths.IsReachable(source, edge.To))
                {
                    paths.AddPathNode(source, edge.To, u, paths.GetDistance(source, u) + 1);
                    visGraph.UpdateFrontierVertex(source, edge.To);
                    visGraph.MarkEdge(edge.From, edge.To);
                    Q.Push(edge.To);
                }
            }
        }

        return paths;
    }
}

