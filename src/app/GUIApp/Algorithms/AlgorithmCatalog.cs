using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Algorytmy biblioteki dostępne w aplikacji. Lista w GUI pokazuje tylko te, które obsługują bieżący typ grafu.
/// </summary>
public static class AlgorithmCatalog
{
    public static IReadOnlyList<IGraphAlgorithm> All { get; } =
    [
        new SearchAlgorithm("Przeszukiwanie wszerz (BFS)", breadthFirst: true, wholeGraph: false),
        new SearchAlgorithm("Przeszukiwanie w głąb (DFS)", breadthFirst: false, wholeGraph: false),
        new SearchAlgorithm("Przeszukiwanie całego grafu (DFS)", breadthFirst: false, wholeGraph: true),
        new PathDfsAlgorithm(),
        new ShortestPathAlgorithm<GraphBase, int>("Najkrótsza ścieżka (BFS)", (g, s) => g.BFSShortestPaths(s)),
        new ShortestPathAlgorithm<GraphBase<double>, double>("Najkrótsza ścieżka (Dijkstra)", (g, s) => g.Dijkstra(s)),
        new ShortestPathAlgorithm<GraphBase<double>, double>("Najkrótsza ścieżka (Bellman–Ford)", (g, s) => g.BellmanFord(s)),
        new ShortestPathAlgorithm<GraphBase<double>, double>("Wszystkie pary (Floyd–Warshall)", (g, _) => g.FloydWarshall()),
        new ShortestPathAlgorithm<GraphBase<double>, double>("Wszystkie pary (Johnson)", (g, _) => g.Johnson()),
        new NegativeCycleAlgorithm(),
        new MaxFlowAlgorithm(),
        new MinCostMaxFlowAlgorithm(),
    ];
}
