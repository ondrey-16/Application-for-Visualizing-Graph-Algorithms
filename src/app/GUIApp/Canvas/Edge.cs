namespace GUIApp.Visualization;

/// <summary>
/// Krawędź na rysunku.
/// </summary>
public sealed class Edge(int from, int to, string? label) : CanvasElement
{
    public int From { get; } = from;
    public int To { get; } = to;

    /// <summary>
    /// Waga, przepustowość lub "przepustowość / koszt"; null dla grafu nieważonego.
    /// </summary>
    public string? Label { get; } = label;

    /// <summary>
    /// Koniec, od którego krawędź jest kolorowana - w grafie nieskierowanym zależy od kierunku przejścia.
    /// </summary>
    public int Source { get; internal set; } = from;

    public int Target => Source == From ? To : From;
}
