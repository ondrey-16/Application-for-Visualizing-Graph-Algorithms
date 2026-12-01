using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Algorytmy biblioteki zgłaszające kroki wizualizacji. Działają na każdym typie grafu.
/// Nowy algorytm (np. gdy kolejne algorytmy biblioteki dostaną zdarzenia) = nowy wpis.
/// </summary>
public static class AlgorithmCatalog
{
    private static readonly VertexParameter Source = new("source", "Wierzchołek startowy");
    private static readonly VertexParameter Target = new("target", "Wierzchołek docelowy", DefaultsToLastVertex: true);

    public static GraphAlgorithm BreadthFirstSearch { get; } =
        new("Przeszukiwanie wszerz (BFS)", [Source], (graph, args) => VisitOrder(graph, breadthFirst: true, args["source"]));

    public static GraphAlgorithm DepthFirstSearch { get; } =
        new("Przeszukiwanie w głąb (DFS)", [Source], (graph, args) => VisitOrder(graph, breadthFirst: false, args["source"]));

    public static GraphAlgorithm WholeGraphSearch { get; } =
        new("Przeszukiwanie całego grafu (DFS)", [], (graph, _) => SearchForest(graph));

    public static GraphAlgorithm PathSearch { get; } =
        new("Ścieżka metodą DFS", [Source, Target], (graph, args) => FindPath(graph, args["source"], args["target"]));

    public static IReadOnlyList<GraphAlgorithm> All { get; } =
        [BreadthFirstSearch, DepthFirstSearch, WholeGraphSearch, PathSearch];

    /// <summary>
    /// Kolejność odwiedzin: start, a potem wierzchołki w kolejności odkrycia.
    /// </summary>
    private static string VisitOrder(IVisualGraph graph, bool breadthFirst, int source)
    {
        var order = new List<int> { source };
        var visited = new HashSet<int> { source };
        foreach (var (_, to) in LibrarySearch.Edges(graph, breadthFirst, source))
        {
            if (visited.Add(to))
            {
                order.Add(to);
            }
        }
        return $"Kolejność odwiedzin ({order.Count}): {string.Join(", ", order)}";
    }

    /// <summary>
    /// Przeszukanie całego grafu tworzy las: każda krawędź odkrywająca wierzchołek należy do drzewa,
    /// więc liczba drzew = wierzchołki − krawędzie odkrywające.
    /// </summary>
    private static string SearchForest(IVisualGraph graph)
    {
        var seen = new HashSet<int>();
        int treeEdges = 0;
        foreach (var (from, to) in LibrarySearch.Edges(graph, breadthFirst: false, source: null))
        {
            seen.Add(from);
            if (seen.Add(to))
            {
                treeEdges++;
            }
        }
        return $"Przeszukano {graph.VertexCount} wierzchołków; drzewa przeszukiwania: {graph.VertexCount - treeEdges}.";
    }

    /// <summary>
    /// Szuka ścieżki przeszukiwaniem DFS biblioteki i zaznacza wynik na grafie.
    /// </summary>
    private static string FindPath(IVisualGraph graph, int source, int target)
    {
        IReadOnlyList<int>? path = LibrarySearch.PathDfs(graph, source, target);
        if (path is null)
        {
            return $"Brak ścieżki {source} → {target}.";
        }

        graph.MarkPath(path);
        return $"Ścieżka ({path.Count - 1} krawędzi): {string.Join(" → ", path)}";
    }
}
