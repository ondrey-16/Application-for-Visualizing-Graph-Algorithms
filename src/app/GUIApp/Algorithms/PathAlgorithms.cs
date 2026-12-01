using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Szukanie dowolnej ścieżki metodą DFS (emituje kroki przez przeszukiwanie DFS biblioteki).
/// </summary>
public sealed class PathDfsAlgorithm : IGraphAlgorithm
{
    public string Name => "Ścieżka metodą DFS";

    public IReadOnlyList<AlgorithmParameter> Parameters { get; } = PathParameters.SourceAndTarget;

    public string Run(GraphBase<double> graph, IReadOnlyDictionary<string, int> arguments)
    {
        int source = arguments["source"];
        int target = arguments["target"];
        List<int>? path = graph.GetPathDFS(source, target);

        return path is null
            ? $"Brak ścieżki {source} → {target}."
            : $"Znaleziona ścieżka: {string.Join(" → ", path)}";
    }
}

/// <summary>
/// Najkrótsza ścieżka algorytmem Dijkstry. Algorytm biblioteki nie zgłasza kroków - pokazywany jest sam wynik.
/// </summary>
public sealed class DijkstraAlgorithm : IGraphAlgorithm
{
    public string Name => "Najkrótsza ścieżka (Dijkstra)";

    public IReadOnlyList<AlgorithmParameter> Parameters { get; } = PathParameters.SourceAndTarget;

    public string Run(GraphBase<double> graph, IReadOnlyDictionary<string, int> arguments)
    {
        int source = arguments["source"];
        int target = arguments["target"];
        Paths<double> paths = graph.Dijkstra(source);

        if (!paths.IsReachable(source, target))
        {
            return $"Wierzchołek {target} jest nieosiągalny z {source}.";
        }

        List<int> path = source == target ? [source] : paths.GetPath(source, target);
        return $"Odległość {source} → {target}: {paths.GetDistance(source, target):0.##}. Ścieżka: {string.Join(" → ", path)}";
    }
}

internal static class PathParameters
{
    public static IReadOnlyList<AlgorithmParameter> SourceAndTarget { get; } =
    [
        new("source", "Wierzchołek startowy"),
        new("target", "Wierzchołek docelowy", DefaultsToLastVertex: true),
    ];
}
