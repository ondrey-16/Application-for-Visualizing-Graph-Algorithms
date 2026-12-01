using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Algorytmy dostępne w aplikacji.
/// </summary>
public static class AlgorithmCatalog
{
    public static IReadOnlyList<IGraphAlgorithm> All { get; } =
    [
        new SearchAlgorithm("Przeszukiwanie wszerz (BFS)", graph => graph.BFS()),
        new SearchAlgorithm("Przeszukiwanie w głąb (DFS)", graph => graph.DFS()),
        new PathDfsAlgorithm(),
        new DijkstraAlgorithm(),
    ];
}
