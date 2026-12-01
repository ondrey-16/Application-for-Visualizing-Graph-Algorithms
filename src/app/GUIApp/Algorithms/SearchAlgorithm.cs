using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Przeszukiwanie grafu z wierzchołka startowego; BFS i DFS różnią się tylko obiektem przeszukującym.
/// </summary>
public sealed class SearchAlgorithm(string name, Func<GraphBase<double>, GraphSearcher<double>> createSearcher) : IGraphAlgorithm
{
    public string Name => name;

    public IReadOnlyList<AlgorithmParameter> Parameters { get; } = [new("start", "Wierzchołek startowy")];

    public string Run(GraphBase<double> graph, IReadOnlyDictionary<string, int> arguments)
    {
        int start = arguments["start"];
        var visited = new bool[graph.VertexCount];
        var order = new List<int> { start };
        visited[start] = true;

        foreach (var edge in createSearcher(graph).SearchFrom(start))
        {
            if (!visited[edge.To])
            {
                visited[edge.To] = true;
                order.Add(edge.To);
            }
        }

        return $"Odwiedzono {order.Count} wierzchołków: {string.Join(", ", order)}";
    }
}
