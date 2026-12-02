using AVGA.GraphVisControlLibrary;

namespace GUIApp.Visualization;

/// <summary>
/// Opis kroku dla użytkownika. Jest też <see cref="IGraphVisualizer"/>, więc nowe zdarzenie
/// wymusza (błędem kompilacji) dopisanie jego opisu.
/// </summary>
public sealed class StepDescriber : IGraphVisualizer
{
    private string _text = "";

    public static string Describe(IGraphEvent? graphEvent)
    {
        if (graphEvent is null)
        {
            return "Stan początkowy";
        }
        var describer = new StepDescriber();
        graphEvent.Apply(describer);
        return describer._text;
    }

    public void VisitVertex(int v) => _text = $"Odwiedzono wierzchołek {v}";

    public void TraverseEdge(int u, int v) => _text = $"Przejście krawędzią {u} → {v}";

    public void MarkPath(IReadOnlyList<int> vertices) => _text = vertices.Count == 0
        ? "Usunięto zaznaczenie ścieżki"
        : $"Ścieżka: {string.Join(" → ", vertices)}";
}
