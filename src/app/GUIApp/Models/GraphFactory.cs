using AVGA.GraphVisControlLibrary;

namespace GUIApp.Models;

/// <summary>
/// Jedyne miejsce tłumaczące <see cref="GraphDefinition"/> na graf biblioteki wizualizacyjnej.
/// </summary>
public static class GraphFactory
{
    /// <summary>
    /// Tworzy graf biblioteki odpowiedni dla rodzaju i danych: Graph, DirectedGraph (nieważone lub &lt;double&gt;),
    /// Network&lt;double&gt; albo CostNetwork&lt;double, double&gt;.
    /// </summary>
    /// <exception cref="GraphFormatException">Gdy dane nie pasują do rodzaju grafu.</exception>
    public static IVisualGraph Create(GraphDefinition definition)
    {
        int n = definition.VertexCount;
        return (definition.Kind, definition.IsWeighted) switch
        {
            (GraphKind.Undirected, false) => Build(new Graph(n), definition, (g, e) => g.AddEdge(e.From, e.To)),
            (GraphKind.Undirected, true) => Build(new Graph<double>(n), definition, (g, e) => g.AddEdge(e.From, e.To, e.Weight ?? 1)),
            (GraphKind.Directed, false) => Build(new DirectedGraph(n), definition, (g, e) => g.AddEdge(e.From, e.To)),
            (GraphKind.Directed, true) => Build(new DirectedGraph<double>(n), definition, (g, e) => g.AddEdge(e.From, e.To, e.Weight ?? 1)),
            (GraphKind.FlowNetwork, _) => BuildNetwork(new Network<double>(n), definition,
                (g, e) => g.AddEdge(e.From, e.To, e.Weight!.Value)),
            (GraphKind.CostNetwork, _) => BuildNetwork(new CostNetwork<double, double>(n), definition,
                (g, e) => g.AddEdge(e.From, e.To, (e.Weight!.Value, e.Cost!.Value))),
            _ => throw new ArgumentOutOfRangeException(nameof(definition), definition.Kind, "Nieznany rodzaj grafu."),
        };
    }

    /// <summary>
    /// Czytelna nazwa klasy biblioteki, np. "DirectedGraph&lt;double&gt;".
    /// </summary>
    public static string TypeName(IVisualGraph graph)
    {
        Type type = graph.GetType();
        string name = type.Name.Split('`')[0];
        return type.IsGenericType
            ? $"{name}<{string.Join(", ", type.GetGenericArguments().Select(a => a == typeof(double) ? "double" : a.Name))}>"
            : name;
    }

    private static TGraph Build<TGraph>(TGraph graph, GraphDefinition definition, Func<TGraph, EdgeDefinition, bool> addEdge)
        where TGraph : IVisualGraph
    {
        foreach (var edge in definition.Edges)
        {
            if (!addEdge(graph, edge))
            {
                throw new GraphFormatException($"Krawędź {edge.From}–{edge.To} występuje więcej niż raz.");
            }
        }
        return graph;
    }

    /// <summary>
    /// Sprawdza wymagania sieci przepływowych biblioteki (jak konstruktor sieci czytający strumień).
    /// </summary>
    private static TGraph BuildNetwork<TGraph>(TGraph network, GraphDefinition definition, Func<TGraph, EdgeDefinition, bool> addEdge)
        where TGraph : IVisualGraph
    {
        bool withCosts = definition.Kind == GraphKind.CostNetwork;
        var pairs = definition.Edges.Select(e => (e.From, e.To)).ToHashSet();

        foreach (var edge in definition.Edges)
        {
            if (edge.Weight is not double capacity || capacity <= 0)
            {
                throw new GraphFormatException($"Krawędź {edge.From}–{edge.To}: sieć wymaga dodatniej przepustowości (3. kolumna).");
            }
            if (withCosts && edge.Cost is null)
            {
                throw new GraphFormatException($"Krawędź {edge.From}–{edge.To}: sieć z kosztami wymaga kosztu (4. kolumna).");
            }
            if (pairs.Contains((edge.To, edge.From)))
            {
                throw new GraphFormatException($"Krawędzie {edge.From}→{edge.To} i {edge.To}→{edge.From}: sieć nie dopuszcza krawędzi przeciwnych.");
            }
        }

        return Build(network, definition, addEdge);
    }
}
