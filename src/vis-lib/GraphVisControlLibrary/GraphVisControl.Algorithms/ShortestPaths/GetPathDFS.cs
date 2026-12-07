using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

public static class GetPathDFSGraphExtender
{
    /// <summary>
    /// Finds a path connecting provided vertices.
    /// </summary>
    /// <param name="visGraph">Unweighted graph visualization decorator.</param>
    /// <param name="source">Source vertex.</param>
    /// <param name="target">Target vertex.</param>
    /// <returns>Found path as List of integers. A source vertex if is equal to the target or empty List if a path does not exist.</returns>
    public static List<int> GetPathDFS<G>(this VisGraph<G> visGraph, int source, int target)
        where G : GraphBase
    {
        if (source == target)
        {
            return new List<int> { source };
        }
        Paths<int> paths = new(visGraph.VertexCount);
        paths.InitSourceRow(source);
        paths.AddPathNode(source, source, source, 0);

        foreach (var edge in visGraph.DFS().SearchFrom(source))
        {
            if (!paths.IsReachable(source, edge.To))
            {
                paths.AddPathNode(source, edge.To, edge.From, paths.GetDistance(source, edge.From) + 1);
                visGraph.MarkEdge(edge.From, edge.To);
                if (edge.To == target)
                {
                    break;
                }
            }
        }

        if (!paths.IsReachable(source, target))
        {
            return new List<int>();
        }

        return paths.GetPath(source, target);
    }

    /// <summary>
    /// Finds a path connecting provided vertices.
    /// </summary>
    /// <param name="visGraph">Weighted graph visualization decorator.</param>
    /// <param name="source">Source vertex.</param>
    /// <param name="target">Target vertex.</param>
    /// <returns>Found path as List of integers. A source vertex if is equal to the target or empty List if a path does not exist.</returns>
    public static List<int>? GetPathDFS<G, T>(this VisGraph<G, T> visGraph, int source, int target)
        where G : GraphBase<T>
        where T : INumber<T>, IMinMaxValue<T>
    {
        if (source == target)
        {
            return new List<int> { source };
        }
        Paths<int> paths = new(visGraph.VertexCount);
        paths.InitSourceRow(source);
        paths.AddPathNode(source, source, source, 0);

        foreach (var edge in visGraph.DFS().SearchFrom(source))
        {
            if (!paths.IsReachable(source, edge.To))
            {
                paths.AddPathNode(source, edge.To, edge.From, paths.GetDistance(source, edge.From) + 1);
                visGraph.MarkEdge(edge.From, edge.To);
                if (edge.To == target)
                {
                    break;
                }
            }
        }

        if (!paths.IsReachable(source, target))
        {
            return null;
        }

        return paths.GetPath(source, target);
    }
}
