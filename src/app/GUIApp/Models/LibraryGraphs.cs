using System.Globalization;
using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;

namespace GUIApp.Models;

/// <summary>
/// Informacje o grafach biblioteki potrzebne do rysowania - jedyne miejsce w aplikacji, które rozróżnia ich klasy.
/// </summary>
public static class LibraryGraphs
{
    /// <summary>
    /// Graf nieskierowany to <see cref="Graph"/> lub <see cref="Graph{T}"/>; pozostałe klasy są skierowane.
    /// </summary>
    public static bool IsDirected(IVisGraph graph) =>
        graph.InnerGraph is not Graph && !(graph.InnerGraph.GetType().IsGenericType 
        && graph.InnerGraph.GetType().GetGenericTypeDefinition() == typeof(Graph<>));

    /// <summary>
    /// Krawędzie do narysowania - w grafie nieskierowanym każda raz (biblioteka przechowuje oba kierunki).
    /// </summary>
    public static IEnumerable<(int From, int To, string? Label)> Edges(IVisGraph graph)
    {
        bool directed = IsDirected(graph);
        for (int u = 0; u < graph.VertexCount; u++)
        {
            foreach (int v in graph.GetNeighbours(u))
            {
                if (u != v && (directed || u < v))
                {
                    yield return (u, v, Label(graph, u, v));
                }
            }
        }
    }

    /// <summary>
    /// Etykieta krawędzi: waga (przepustowość w sieci) albo "przepustowość / koszt"; brak dla grafów nieważonych.
    /// </summary>
    public static string? Label(IVisGraph graph, int u, int v) => graph.InnerGraph switch
    {
        CostNetwork<double, double> g => $"{Format(g.GetEdgeWeightAndCost(u, v).Capacity)} / {Format(g.GetEdgeWeightAndCost(u, v).Cost)}",
        GraphBase<double> g => Format(g.GetEdgeWeight(u, v)),
        _ => null,
    };

    /// <summary>
    /// Czytelna nazwa klasy biblioteki, np. "DirectedGraph&lt;double&gt;".
    /// </summary>
    public static string TypeName(IVisGraph graph)
    {
        Type type = graph.InnerGraph.GetType();
        string name = type.Name.Split('`')[0];
        return type.IsGenericType
            ? $"{name}<{string.Join(", ", type.GetGenericArguments().Select(a => a == typeof(double) ? "double" : a.Name))}>"
            : name;
    }

    private static string Format(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
