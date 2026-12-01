namespace GUIApp.Models;

/// <summary>
/// Wbudowane grafy przykładowe - po co najmniej jednym dla każdego rodzaju grafu i grupy algorytmów biblioteki.
/// </summary>
public static class ExampleGraphs
{
    public static IReadOnlyList<GraphDefinition> All { get; } =
    [
        Weighted(),
        Grid(5, 5),
        BinaryTree(15),
        Petersen(),
        DirectedAcyclic(),
        NegativeWeights(),
        NegativeCycle(),
        FlowNetwork(),
        CostNetwork(),
    ];

    private static GraphDefinition Weighted() => new("Graf ważony (Dijkstra)", 9,
    [
        new(0, 1, 4), new(0, 7, 8), new(1, 2, 8), new(1, 7, 11), new(2, 3, 7), new(2, 8, 2), new(2, 5, 4),
        new(3, 4, 9), new(3, 5, 14), new(4, 5, 10), new(5, 6, 2), new(6, 7, 1), new(6, 8, 6), new(7, 8, 7),
    ], GraphKind.Undirected);

    private static GraphDefinition Grid(int width, int height)
    {
        var edges = new List<EdgeDefinition>();
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                int v = row * width + col;
                if (col + 1 < width)
                {
                    edges.Add(new(v, v + 1));
                }
                if (row + 1 < height)
                {
                    edges.Add(new(v, v + width));
                }
            }
        }
        return new($"Siatka {width}×{height}", width * height, edges, GraphKind.Undirected);
    }

    private static GraphDefinition BinaryTree(int count) => new($"Drzewo binarne ({count})", count,
        Enumerable.Range(1, count - 1).Select(v => new EdgeDefinition((v - 1) / 2, v)).ToArray(), GraphKind.Undirected);

    private static GraphDefinition Petersen()
    {
        var edges = new List<EdgeDefinition>();
        for (int i = 0; i < 5; i++)
        {
            edges.Add(new(i, (i + 1) % 5));
            edges.Add(new(i, i + 5));
            edges.Add(new(i + 5, (i + 2) % 5 + 5));
        }
        return new("Graf Petersena", 10, edges, GraphKind.Undirected);
    }

    private static GraphDefinition DirectedAcyclic() => new("Graf skierowany (DAG)", 8,
    [
        new(0, 1), new(0, 2), new(1, 3), new(2, 3), new(2, 4), new(3, 5), new(4, 5), new(4, 6), new(5, 7), new(6, 7),
    ], GraphKind.Directed);

    private static GraphDefinition NegativeWeights() => new("Ujemne wagi (Bellman–Ford)", 5,
    [
        new(0, 1, 6), new(0, 3, 7), new(1, 2, 5), new(1, 3, 8), new(1, 4, -4), new(2, 1, -2),
        new(3, 2, -3), new(3, 4, 9), new(4, 0, 2), new(4, 2, 7),
    ], GraphKind.Directed);

    private static GraphDefinition NegativeCycle() => new("Ujemny cykl", 5,
    [
        new(0, 1, 1), new(1, 2, -2), new(2, 3, 1), new(3, 1, -1), new(3, 4, 2),
    ], GraphKind.Directed);

    private static GraphDefinition FlowNetwork() => new("Sieć przepływowa", 6,
    [
        new(0, 1, 16), new(0, 2, 13), new(2, 1, 4), new(1, 3, 12), new(3, 2, 9),
        new(2, 4, 14), new(4, 3, 7), new(3, 5, 20), new(4, 5, 4),
    ], GraphKind.FlowNetwork);

    private static GraphDefinition CostNetwork() => new("Sieć z kosztami", 4,
    [
        new(0, 1, 4, 2), new(0, 2, 2, 2), new(1, 2, 2, 1), new(1, 3, 3, 3), new(2, 3, 5, 1),
    ], GraphKind.CostNetwork);
}
