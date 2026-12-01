using System.Numerics;
using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Najkrótsza ścieżka liczona algorytmem biblioteki (BFS, Dijkstra, Bellman–Ford, Floyd–Warshall, Johnson).
/// Algorytmy te nie zgłaszają kroków, więc na rysunku pokazujemy znalezioną ścieżkę.
/// </summary>
/// <param name="computePaths">Wywołanie biblioteki: (graf, źródło) → ścieżki.</param>
public sealed class ShortestPathAlgorithm<TGraph, TDistance>(string name, Func<TGraph, int, Paths<TDistance>> computePaths)
    : GraphAlgorithm<TGraph>
    where TGraph : class, IVisualGraph
    where TDistance : INumber<TDistance>, IMinMaxValue<TDistance>
{
    public override string Name => name;

    public override IReadOnlyList<AlgorithmParameter> Parameters => CommonParameters.SourceAndTarget;

    protected override string Run(TGraph graph, IReadOnlyDictionary<string, int> arguments)
    {
        int source = arguments["source"];
        int target = arguments["target"];
        Paths<TDistance> paths = computePaths(graph, source);

        if (!paths.IsReachable(source, target))
        {
            return $"Wierzchołek {target} jest nieosiągalny z {source}.";
        }

        List<int> path = source == target ? [source] : paths.GetPath(source, target);
        ResultPresenter.Path(graph, path);
        return $"Odległość {source} → {target}: {paths.GetDistance(source, target):0.##}. Ścieżka: {ResultPresenter.Format(path)}";
    }
}

/// <summary>
/// Wykrywanie ujemnego cyklu (<c>NegativeCycle</c>); znaleziony cykl jest pokazywany na rysunku.
/// </summary>
public sealed class NegativeCycleAlgorithm : GraphAlgorithm<GraphBase<double>>
{
    public override string Name => "Wykrywanie ujemnego cyklu";

    public override IReadOnlyList<AlgorithmParameter> Parameters => CommonParameters.None;

    protected override string Run(GraphBase<double> graph, IReadOnlyDictionary<string, int> arguments)
    {
        List<int>? cycle = graph.NegativeCycle();
        if (cycle is null)
        {
            return "Graf nie zawiera ujemnego cyklu.";
        }

        ResultPresenter.Cycle(graph, cycle);
        return $"Ujemny cykl: {ResultPresenter.Format(cycle)}";
    }
}
