using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Przeszukiwanie BFS/DFS (<see cref="GraphSearcher"/>) z wierzchołka lub całego grafu. Działa na każdym grafie;
/// kroki zgłasza sam algorytm biblioteki.
/// </summary>
public sealed class SearchAlgorithm(string name, bool breadthFirst, bool wholeGraph) : IGraphAlgorithm
{
    public string Name => name;

    public IReadOnlyList<AlgorithmParameter> Parameters => wholeGraph ? CommonParameters.None : CommonParameters.Start;

    public bool Supports(IVisualGraph graph) => true;

    public string Run(IVisualGraph graph, IReadOnlyDictionary<string, int> arguments)
    {
        int? start = wholeGraph ? null : arguments["source"];
        var visited = new bool[graph.VertexCount];
        var order = new List<int>();

        void Discover(int v)
        {
            if (!visited[v])
            {
                visited[v] = true;
                order.Add(v);
            }
        }

        if (start is int s)
        {
            Discover(s);
        }
        foreach (var (from, to) in LibrarySearch.Edges(graph, breadthFirst, start))
        {
            Discover(from);
            Discover(to);
        }

        return $"Kolejność odwiedzin ({order.Count}): {string.Join(", ", order)}";
    }
}

/// <summary>
/// Dowolna ścieżka metodą DFS (<c>GetPathDFS</c>); kroki zgłasza przeszukiwanie DFS biblioteki.
/// </summary>
public sealed class PathDfsAlgorithm : IGraphAlgorithm
{
    public string Name => "Ścieżka metodą DFS";

    public IReadOnlyList<AlgorithmParameter> Parameters => CommonParameters.SourceAndTarget;

    public bool Supports(IVisualGraph graph) => true;

    public string Run(IVisualGraph graph, IReadOnlyDictionary<string, int> arguments)
    {
        int source = arguments["source"];
        int target = arguments["target"];
        List<int>? path = graph switch
        {
            GraphBase g => g.GetPathDFS(source, target),
            GraphBase<double> g => g.GetPathDFS(source, target),
            GraphBase<(double, double)> g => g.GetPathDFS(source, target),
            _ => throw LibrarySearch.Unsupported(graph),
        };

        return path is { Count: > 0 }
            ? $"Znaleziona ścieżka: {ResultPresenter.Format(path)}"
            : $"Brak ścieżki {source} → {target}.";
    }
}

/// <summary>
/// Biblioteka ma osobne przeszukiwania dla grafów nieważonych i ważonych - tu wybieramy właściwe.
/// </summary>
internal static class LibrarySearch
{
    public static IEnumerable<(int From, int To)> Edges(IVisualGraph graph, bool breadthFirst, int? start) => graph switch
    {
        GraphBase g => Unweighted(breadthFirst ? g.BFS() : g.DFS(), start),
        GraphBase<double> g => Weighted(breadthFirst ? g.BFS() : g.DFS(), start),
        GraphBase<(double, double)> g => Weighted(breadthFirst ? g.BFS() : g.DFS(), start),
        _ => throw Unsupported(graph),
    };

    public static NotSupportedException Unsupported(IVisualGraph graph) =>
        new($"Nieobsługiwany typ grafu: {graph.GetType().Name}.");

    private static IEnumerable<(int, int)> Unweighted(GraphSearcher searcher, int? start) =>
        (start is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));

    private static IEnumerable<(int, int)> Weighted<T>(GraphSearcher<T> searcher, int? start) =>
        (start is int s ? searcher.SearchFrom(s) : searcher.SearchAllEdges()).Select(e => (e.From, e.To));
}
