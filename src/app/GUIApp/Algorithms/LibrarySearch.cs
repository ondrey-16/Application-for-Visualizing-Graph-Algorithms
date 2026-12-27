using System.Numerics;
using AVGA.GraphLibrary;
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
    public static IEnumerable<(int From, int To)> Edges(IVisGraph graph, bool breadthFirst, int? source) => graph switch
    {
        VisGraph<Graph> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        VisGraph<Graph<double>, double> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        VisGraph<DirectedGraph> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        VisGraph<DirectedGraph<double>, double> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        VisNetwork<Network<double>, double> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        VisGraph<Network<double>, double> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        VisCostNetwork<double, double> g => Edges(breadthFirst ? g.BFS() : g.DFS(), source),
        _ => throw Unsupported(graph),
    };

    /// <summary>
    /// Ścieżka znaleziona przez <c>GetPathDFS</c> albo null, gdy jej nie ma.
    /// </summary>
    public static IReadOnlyList<int>? PathDfs(IVisGraph graph, int source, int target) => graph switch
    {
        VisGraph<Graph> g => g.GetPathDFS(source, target) is { Count: > 0 } path ? path : null,
        VisGraph<Graph<double>, double> g => g.GetPathDFS(source, target),
        VisGraph<DirectedGraph> g => g.GetPathDFS(source, target) is { Count: > 0 } path ? path : null,
        VisGraph<DirectedGraph<double>, double> g => g.GetPathDFS(source, target),
        VisNetwork<Network<double>, double> g => g.GetPathDFS(source, target),
        VisGraph<Network<double>, double> g => g.GetPathDFS(source, target),
        VisCostNetwork<double, double> g => g.GetPathDFS(source, target),
        _ => throw Unsupported(graph),
    };

    private static IEnumerable<(int, int)> Edges<G>(AVGA.GraphVisControlLibrary.GraphSearcher<G> searcher, int? source) where G : GraphBase =>
        (source is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));

    private static IEnumerable<(int, int)> Edges<G, T>(GraphSearcher<G, T> searcher, int? source) where G : GraphBase<T> =>
        (source is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));

    private static IEnumerable<(int, int)> Edges<T>(GraphSearcher<Network<T>, T> searcher, int? source) where T : INumber<T> =>
        (source is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));

    private static IEnumerable<(int, int)> Edges<T>(GraphSearcher<CostNetwork<T, T>, T> searcher, int? source) where T : INumber<T> =>
        (source is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));

    private static NotSupportedException Unsupported(IVisGraph graph) =>
        new($"Nieobsługiwany typ grafu: {graph.GetType().Name}.");
}
