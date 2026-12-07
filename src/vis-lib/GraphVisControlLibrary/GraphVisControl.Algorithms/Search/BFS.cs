using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

public static class BFSGraphExtender
{
    /// <summary>
    /// Returns an object of graph searcher with a queue structure to invoke BFS search methods.
    /// </summary>
    /// <param name="visGraph">An unweighted graph visualization decorator to search.</param>
    public static GraphSearcher<G> BFS<G>(this VisGraph<G> visGraph)
        where G : GraphBase => new GraphSearcher<G>(new GraphLibrary.Queue<int>(), visGraph);

    /// <summary>
    /// Returns an object of graph searcher with a queue structure to invoke BFS search methods.
    /// </summary>
    /// <param name="visGraph">A weighted graph visualization decorator to search.</param>
    public static GraphSearcher<G, T> BFS<G, T>(this VisGraph<G, T> visGraph)
        where G : GraphBase<T>
        where T : INumber<T>, IMinMaxValue<T> => new GraphSearcher<G, T>(new GraphLibrary.Queue<int>(), visGraph);
}
