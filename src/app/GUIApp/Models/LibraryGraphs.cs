using System.Globalization;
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
    public static bool IsDirected(IVisualGraph graph) =>
        graph is not Graph && !(graph.GetType().IsGenericType && graph.GetType().GetGenericTypeDefinition() == typeof(Graph<>));

    /// <summary>
    /// Krawędzie do narysowania - w grafie nieskierowanym każda raz (biblioteka przechowuje oba kierunki).
    /// </summary>
    public static IEnumerable<(int From, int To, string? Label)> Edges(IVisualGraph graph)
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
    public static string? Label(IVisualGraph graph, int u, int v) => graph switch
    {
        GraphBase<double> g => Format(g.GetEdgeWeight(u, v)),
        GraphBase<(double Capacity, double Cost)> g => $"{Format(g.GetEdgeWeight(u, v).Capacity)} / {Format(g.GetEdgeWeight(u, v).Cost)}",
        _ => null,
    };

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

    private static string Format(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
