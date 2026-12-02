using AVGA.GraphVisControlLibrary;

namespace GUIApp.Models;

/// <summary>
/// Wbudowane grafy przykładowe, budowane bezpośrednio klasami biblioteki: grafy klasyczne, ważone, skierowane,
/// sieci przepływowe oraz duże grafy. Grafy pseudolosowe mają stałe ziarno, więc są zawsze takie same.
/// </summary>
public static class ExampleGraphs
{
    public static IReadOnlyList<GraphSource> All { get; } =
    [
        // ---------- małe grafy klasyczne ----------
        new("Graf ważony", () => Weighted(new Graph<double>(9),
        [
            (0, 1, 4), (0, 7, 8), (1, 2, 8), (1, 7, 11), (2, 3, 7), (2, 8, 2), (2, 5, 4),
            (3, 4, 9), (3, 5, 14), (4, 5, 10), (5, 6, 2), (6, 7, 1), (6, 8, 6), (7, 8, 7),
        ])),
        new("Siatka 5×5", () => Grid(5, 5)),
        new("Drzewo binarne", () => BinaryTree(15)),
        new("Graf Petersena", () => Unweighted(new Graph(10), Enumerable.Range(0, 5)
            .SelectMany(i => new[] { (i, (i + 1) % 5), (i, i + 5), (i + 5, (i + 2) % 5 + 5) }))),
        new("Graf niespójny", () => Unweighted(new Graph(10),
        [
            (0, 1), (1, 2), (2, 0), (3, 4), (4, 5), (5, 6), (6, 3), (4, 6), (8, 9),
        ])),
        new("Cykl C12", () => Unweighted(new Graph(12), Enumerable.Range(0, 12).Select(v => (v, (v + 1) % 12)))),
        new("Graf pełny K7", () => Complete(7)),
        new("Graf dwudzielny K3,4", () => CompleteBipartite(3, 4)),
        new("Koło W10", () => Wheel(10)),
        new("Hiperkostka Q4", () => Hypercube(4)),
        new("Dwie kliki z mostem", () => Barbell(5, 3)),

        // ---------- grafy ważone ----------
        new("Sieć dróg (ważony)", () => Weighted(new Graph<double>(12),
        [
            (0, 1, 85), (0, 2, 120), (1, 2, 60), (1, 3, 110), (2, 4, 95), (2, 6, 150), (3, 4, 70), (3, 5, 130),
            (4, 6, 80), (5, 6, 55), (5, 7, 140), (6, 8, 100), (7, 8, 65), (7, 9, 90), (8, 10, 120),
            (9, 10, 75), (9, 11, 60), (10, 11, 85),
        ])),
        new("Skierowany ważony (ujemne wagi)", () => Weighted(new DirectedGraph<double>(8),
        [
            (0, 1, 4), (0, 2, 2), (1, 3, 5), (2, 1, -1), (2, 4, 3), (3, 5, 2), (4, 3, -2),
            (4, 6, 6), (5, 7, 1), (6, 5, -3), (6, 7, 4), (7, 0, 9),
        ])),

        // ---------- grafy skierowane ----------
        new("Graf skierowany (DAG)", () => Unweighted(new DirectedGraph(8),
        [
            (0, 1), (0, 2), (1, 3), (2, 3), (2, 4), (3, 5), (4, 5), (4, 6), (5, 7), (6, 7),
        ])),
        new("Cykl skierowany", () => Unweighted(new DirectedGraph(10), Enumerable.Range(0, 10).Select(v => (v, (v + 1) % 10)))),
        new("Silnie spójne składowe", () => Unweighted(new DirectedGraph(12),
        [
            (0, 1), (1, 2), (2, 0), (2, 3), (3, 4), (4, 5), (5, 6), (6, 3), (4, 6),
            (5, 7), (7, 8), (8, 9), (9, 7), (9, 10), (10, 11), (1, 11),
        ])),
        new("Turniej regularny T7", () => Unweighted(new DirectedGraph(7), Enumerable.Range(0, 7)
            .SelectMany(v => new[] { (v, (v + 1) % 7), (v, (v + 2) % 7), (v, (v + 3) % 7) }))),

        // ---------- sieci przepływowe ----------
        new("Sieć przepływowa", () => Weighted(new Network<double>(6),
        [
            (0, 1, 16), (0, 2, 13), (2, 1, 4), (1, 3, 12), (3, 2, 9), (2, 4, 14), (4, 3, 7), (3, 5, 20), (4, 5, 4),
        ])),
        new("Sieć z kosztami", () => WithCosts(new CostNetwork<double, double>(4),
        [
            (0, 1, 4, 2), (0, 2, 2, 2), (1, 2, 2, 1), (1, 3, 3, 3), (2, 3, 5, 1),
        ])),
        new("Sieć warstwowa", () => LayeredNetwork(layers: 4, width: 4, seed: 3)),

        // ---------- duże grafy ----------
        new("Siatka 20×20", () => Grid(20, 20)),
        new("Labirynt 15×15", () => Maze(15, 15, seed: 3)),
        new("Drzewo binarne (255)", () => BinaryTree(255)),
        new("Hiperkostka Q8", () => Hypercube(8)),
        new("Graf losowy (300)", () => RandomConnected(300, extraEdges: 120, seed: 11)),
        new("DAG warstwowy (120)", () => LayeredDag(layers: 10, width: 12, seed: 5)),
    ];

    // ---------- grafy nieskierowane ----------

    private static Graph Grid(int width, int height) =>
        Unweighted(new Graph(width * height), Enumerable.Range(0, width * height)
            .SelectMany(v => GridNeighbours(v, width, height).Where(u => u > v).Select(u => (v, u))));

    private static Graph BinaryTree(int count) =>
        Unweighted(new Graph(count), Enumerable.Range(1, count - 1).Select(v => ((v - 1) / 2, v)));

    private static Graph Complete(int n) =>
        Unweighted(new Graph(n), Enumerable.Range(0, n).SelectMany(u => Enumerable.Range(u + 1, n - u - 1).Select(v => (u, v))));

    /// <summary>
    /// Wierzchołki 0..a−1 po jednej stronie, a..a+b−1 po drugiej.
    /// </summary>
    private static Graph CompleteBipartite(int a, int b) =>
        Unweighted(new Graph(a + b), Enumerable.Range(0, a).SelectMany(u => Enumerable.Range(a, b).Select(v => (u, v))));

    /// <summary>
    /// Środek 0 połączony z cyklem 1..n−1.
    /// </summary>
    private static Graph Wheel(int n) =>
        Unweighted(new Graph(n), Enumerable.Range(1, n - 1).SelectMany(v => new[] { (0, v), (v, v % (n - 1) + 1) }));

    /// <summary>
    /// Wierzchołki to liczby d-bitowe; krawędź łączy liczby różniące się jednym bitem.
    /// </summary>
    private static Graph Hypercube(int dimension) =>
        Unweighted(new Graph(1 << dimension), Enumerable.Range(0, 1 << dimension)
            .SelectMany(v => Enumerable.Range(0, dimension).Where(bit => (v & (1 << bit)) == 0).Select(bit => (v, v | (1 << bit)))));

    /// <summary>
    /// Dwie kliki o <paramref name="clique"/> wierzchołkach połączone ścieżką przez <paramref name="bridge"/> wierzchołków.
    /// </summary>
    private static Graph Barbell(int clique, int bridge)
    {
        int n = 2 * clique + bridge;
        var edges = new List<(int, int)>();
        foreach (int offset in new[] { 0, clique + bridge })
        {
            for (int u = 0; u < clique; u++)
            {
                for (int v = u + 1; v < clique; v++)
                {
                    edges.Add((offset + u, offset + v));
                }
            }
        }
        for (int v = clique - 1; v < clique + bridge; v++)
        {
            edges.Add((v, v + 1));
        }
        return Unweighted(new Graph(n), edges);
    }

    /// <summary>
    /// Labirynt: drzewo rozpinające siatki wyznaczone losowym przeszukiwaniem w głąb.
    /// </summary>
    private static Graph Maze(int width, int height, int seed)
    {
        var random = new Random(seed);
        var graph = new Graph(width * height);
        var visited = new bool[width * height];
        var path = new List<int> { 0 };
        visited[0] = true;

        while (path.Count > 0)
        {
            int v = path[^1];
            var next = GridNeighbours(v, width, height).Where(u => !visited[u]).ToList();
            if (next.Count == 0)
            {
                path.RemoveAt(path.Count - 1);
                continue;
            }
            int u = next[random.Next(next.Count)];
            visited[u] = true;
            graph.AddEdge(v, u);
            path.Add(u);
        }
        return graph;
    }

    /// <summary>
    /// Losowe drzewo (każdy wierzchołek łączy się z wcześniejszym) uzupełnione o dodatkowe krawędzie.
    /// </summary>
    private static Graph RandomConnected(int n, int extraEdges, int seed)
    {
        var random = new Random(seed);
        var graph = new Graph(n);
        for (int v = 1; v < n; v++)
        {
            graph.AddEdge(random.Next(v), v);
        }
        for (int i = 0; i < extraEdges; i++)
        {
            int u = random.Next(n);
            int v = random.Next(n);
            if (u != v && !graph.HasEdge(u, v))
            {
                graph.AddEdge(u, v);
            }
        }
        return graph;
    }

    private static IEnumerable<int> GridNeighbours(int v, int width, int height)
    {
        int x = v % width;
        int y = v / width;
        if (x > 0)
        {
            yield return v - 1;
        }
        if (x + 1 < width)
        {
            yield return v + 1;
        }
        if (y > 0)
        {
            yield return v - width;
        }
        if (y + 1 < height)
        {
            yield return v + width;
        }
    }

    // ---------- grafy skierowane i sieci ----------

    /// <summary>
    /// Warstwy po <paramref name="width"/> wierzchołków; każdy wierzchołek prowadzi do dwóch losowych w następnej warstwie.
    /// </summary>
    private static DirectedGraph LayeredDag(int layers, int width, int seed)
    {
        var random = new Random(seed);
        var graph = new DirectedGraph(layers * width);
        for (int layer = 0; layer + 1 < layers; layer++)
        {
            for (int i = 0; i < width; i++)
            {
                int from = layer * width + i;
                foreach (int j in RandomDistinct(random, width, 2))
                {
                    graph.AddEdge(from, (layer + 1) * width + j);
                }
            }
        }
        return graph;
    }

    /// <summary>
    /// Źródło 0, warstwy wierzchołków pośrednich i ujście jako ostatni wierzchołek; przepustowości losowe 1–20.
    /// </summary>
    private static Network<double> LayeredNetwork(int layers, int width, int seed)
    {
        var random = new Random(seed);
        int sink = layers * width + 1;
        var network = new Network<double>(sink + 1);
        int Vertex(int layer, int i) => 1 + layer * width + i;

        for (int i = 0; i < width; i++)
        {
            network.AddEdge(0, Vertex(0, i), random.Next(10, 21));
            network.AddEdge(Vertex(layers - 1, i), sink, random.Next(10, 21));
        }
        for (int layer = 0; layer + 1 < layers; layer++)
        {
            for (int i = 0; i < width; i++)
            {
                foreach (int j in RandomDistinct(random, width, 2))
                {
                    network.AddEdge(Vertex(layer, i), Vertex(layer + 1, j), random.Next(1, 21));
                }
            }
        }
        return network;
    }

    private static IEnumerable<int> RandomDistinct(Random random, int range, int count) =>
        Enumerable.Range(0, range).OrderBy(_ => random.Next()).Take(count).ToArray();

    // ---------- budowanie z listy krawędzi ----------

    private static TGraph Unweighted<TGraph>(TGraph graph, IEnumerable<(int From, int To)> edges) where TGraph : GraphBase
    {
        foreach (var (from, to) in edges)
        {
            graph.AddEdge(from, to);
        }
        return graph;
    }

    private static TGraph Weighted<TGraph>(TGraph graph, IEnumerable<(int From, int To, double Weight)> edges)
        where TGraph : GraphBase<double>
    {
        foreach (var (from, to, weight) in edges)
        {
            graph.AddEdge(from, to, weight);
        }
        return graph;
    }

    private static CostNetwork<double, double> WithCosts(
        CostNetwork<double, double> network, IEnumerable<(int From, int To, double Capacity, double Cost)> edges)
    {
        foreach (var (from, to, capacity, cost) in edges)
        {
            network.AddEdge(from, to, (capacity, cost));
        }
        return network;
    }
}
