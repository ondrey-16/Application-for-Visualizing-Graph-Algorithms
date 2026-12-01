using AVGA.GraphVisControlLibrary;

namespace GUIApp.Models;

/// <summary>
/// Jedyne miejsce tłumaczące <see cref="GraphDefinition"/> na graf biblioteki wizualizacyjnej.
/// </summary>
public static class GraphFactory
{
    /// <summary>
    /// Tworzy graf emitujący zdarzenia. Krawędzie nieważone dostają wagę 1,
    /// dzięki czemu wszystkie algorytmy aplikacji działają na jednym typie grafu.
    /// </summary>
    /// <exception cref="GraphFormatException">Gdy krawędź powtarza się (dla grafu nieskierowanego także odwrócona).</exception>
    public static GraphBase<double> Create(GraphDefinition definition)
    {
        GraphBase<double> graph = definition.Directed
            ? new DirectedGraph<double>(definition.VertexCount)
            : new Graph<double>(definition.VertexCount);

        foreach (var edge in definition.Edges)
        {
            if (!graph.AddEdge(edge.From, edge.To, edge.Weight ?? 1))
            {
                throw new GraphFormatException($"Krawędź {edge.From}–{edge.To} występuje więcej niż raz.");
            }
        }

        return graph;
    }
}
