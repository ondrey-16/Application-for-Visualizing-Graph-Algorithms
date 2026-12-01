using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Pokazuje wynik algorytmu na rysunku, zgłaszając zdarzenia przez API grafu. Służy algorytmom biblioteki,
/// które same nie zgłaszają kroków (ścieżki, cykle, przepływy) - ich algorytmów nie zmieniamy.
/// </summary>
internal static class ResultPresenter
{
    public static string Format(IEnumerable<int> vertices) => string.Join(" → ", vertices);

    public static void Path(IVisualGraph graph, IReadOnlyList<int> path)
    {
        if (path.Count == 0)
        {
            return;
        }

        graph.VisitVertex(path[0]);
        for (int i = 1; i < path.Count; i++)
        {
            graph.TraverseEdge(path[i - 1], path[i]);
            graph.VisitVertex(path[i]);
        }
    }

    public static void Cycle(IVisualGraph graph, IReadOnlyList<int> cycle)
    {
        Path(graph, cycle);
        if (cycle.Count > 1 && cycle[^1] != cycle[0])
        {
            graph.TraverseEdge(cycle[^1], cycle[0]);
        }
    }

    /// <summary>
    /// Pokazuje krawędzie z dodatnim przepływem i zwraca ich opis "u→v: f/c".
    /// </summary>
    public static IReadOnlyList<string> Flow(IVisualGraph network, DirectedGraph<double> flow, Func<int, int, double> capacity)
    {
        var used = new List<string>();
        for (int u = 0; u < network.VertexCount; u++)
        {
            foreach (int v in network.GetNeighbours(u))
            {
                double value = flow.GetEdgeWeight(u, v);
                if (value > 0)
                {
                    network.TraverseEdge(u, v);
                    used.Add($"{u}→{v}: {value:0.##}/{capacity(u, v):0.##}");
                }
            }
        }
        return used;
    }
}
