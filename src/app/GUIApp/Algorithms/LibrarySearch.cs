using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Wywołania przeszukiwań biblioteki dla dowolnego grafu. Biblioteka ma osobne klasy dla grafów nieważonych
/// (<see cref="GraphSearcher"/>) i ważonych (<see cref="GraphSearcher{T}"/>), więc tu wybieramy właściwą.
/// </summary>
internal static class LibrarySearch
{
    /// <summary>
    /// Krawędzie w kolejności przeszukiwania: z wierzchołka <paramref name="source"/> albo całego grafu (null).
    /// </summary>
    public static IEnumerable<(int From, int To)> Edges(IVisualGraph graph, bool breadthFirst, int? source) => graph switch
    {
        GraphBase g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        GraphBase<double> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        GraphBase<(double, double)> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        _ => throw Unsupported(graph),
    };

    /// <summary>
    /// Ścieżka znaleziona przez <c>GetPathDFS</c> albo null, gdy jej nie ma.
    /// </summary>
    public static IReadOnlyList<int>? PathDfs(IVisualGraph graph, int source, int target) => graph switch
    {
        GraphBase g => g.GetPathDFS(source, target) is { Count: > 0 } path ? path : null,
        GraphBase<double> g => g.GetPathDFS(source, target),
        GraphBase<(double, double)> g => g.GetPathDFS(source, target),
        _ => throw Unsupported(graph),
    };

    private static IEnumerable<(int, int)> Edges(GraphSearcher searcher, int? source) =>
        (source is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));

    private static IEnumerable<(int, int)> Edges<T>(GraphSearcher<T> searcher, int? source) =>
        (source is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));

    private static NotSupportedException Unsupported(IVisualGraph graph) =>
        new($"Nieobsługiwany typ grafu: {graph.GetType().Name}.");
}
