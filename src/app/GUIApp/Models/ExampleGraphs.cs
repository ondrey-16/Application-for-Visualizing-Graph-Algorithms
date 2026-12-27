using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;

namespace GUIApp.Models;

/// <summary>
/// Wbudowane grafy przykładowe, budowane bezpośrednio klasami biblioteki - po co najmniej jednym każdego rodzaju.
/// </summary>
public static class ExampleGraphs
{
    public static IReadOnlyList<GraphSource> All { get; } =
    [
        new("Graf ważony", () => Weighted(new Graph<double>(9),
        [
            (0, 1, 4), (0, 7, 8), (1, 2, 8), (1, 7, 11), (2, 3, 7), (2, 8, 2), (2, 5, 4),
            (3, 4, 9), (3, 5, 14), (4, 5, 10), (5, 6, 2), (6, 7, 1), (6, 8, 6), (7, 8, 7),
        ])),
        new("Siatka 5×5", () => Grid(5, 5)),
        new("Drzewo binarne", () => Unweighted(new Graph(15), Enumerable.Range(1, 14).Select(v => ((v - 1) / 2, v)))),
        new("Graf Petersena", () => Unweighted(new Graph(10), Enumerable.Range(0, 5)
            .SelectMany(i => new[] { (i, (i + 1) % 5), (i, i + 5), (i + 5, (i + 2) % 5 + 5) }))),
        new("Graf niespójny", () => Unweighted(new Graph(10),
        [
            (0, 1), (1, 2), (2, 0), (3, 4), (4, 5), (5, 6), (6, 3), (4, 6), (8, 9),
        ])),
        new("Graf skierowany (DAG)", () => Unweighted(new DirectedGraph(8),
        [
            (0, 1), (0, 2), (1, 3), (2, 3), (2, 4), (3, 5), (4, 5), (4, 6), (5, 7), (6, 7),
        ])),
        new("Sieć przepływowa", () => Weighted(new Network<double>(6),
        [
            (0, 1, 16), (0, 2, 13), (2, 1, 4), (1, 3, 12), (3, 2, 9), (2, 4, 14), (4, 3, 7), (3, 5, 20), (4, 5, 4),
        ])),
        new("Sieć z kosztami", () => WithCosts(new CostNetwork<double, double>(4),
        [
            (0, 1, 4, 2), (0, 2, 2, 2), (1, 2, 2, 1), (1, 3, 3, 3), (2, 3, 5, 1),
        ])),
    ];

    private static VisGraph<Graph> Grid(int width, int height)
    {
        var graph = new Graph(width * height);
        for (int v = 0; v < width * height; v++)
        {
            if (v % width + 1 < width)
            {
                graph.AddEdge(v, v + 1);
            }
            if (v + width < width * height)
            {
                graph.AddEdge(v, v + width);
            }
        }
        return new VisGraph<Graph>(graph);
    }

    private static VisGraph<TGraph> Unweighted<TGraph>(TGraph graph, IEnumerable<(int From, int To)> edges) where TGraph : GraphBase
    {
        foreach (var (from, to) in edges)
        {
            graph.AddEdge(from, to);
        }
        return new VisGraph<TGraph>(graph);
    }

    private static VisGraph<TGraph, double> Weighted<TGraph>(TGraph graph, IEnumerable<(int From, int To, double Weight)> edges)
        where TGraph : GraphBase<double>
    {
        foreach (var (from, to, weight) in edges)
        {
            graph.AddEdge(from, to, weight);
        }
        return new VisGraph<TGraph, double>(graph);
    }

    private static VisCostNetwork<double, double> WithCosts(
        CostNetwork<double, double> network, IEnumerable<(int From, int To, double Capacity, double Cost)> edges)
    {
        foreach (var (from, to, capacity, cost) in edges)
        {
            network.AddEdgeWithCost(from, to, capacity, cost);
        }
        return new VisCostNetwork<double, double>(network);
    }
}
