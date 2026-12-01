namespace GUIApp.Models;

/// <summary>
/// Rodzaj grafu wczytywanego z pliku - wskazuje klasę biblioteki (wersję ważoną wybiera liczba kolumn pliku).
/// </summary>
public enum GraphKind
{
    /// <summary><c>Graph</c> / <c>Graph&lt;double&gt;</c></summary>
    Undirected,

    /// <summary><c>DirectedGraph</c> / <c>DirectedGraph&lt;double&gt;</c></summary>
    Directed,

    /// <summary><c>Network&lt;double&gt;</c> - trzecia kolumna to przepustowość.</summary>
    FlowNetwork,

    /// <summary><c>CostNetwork&lt;double, double&gt;</c> - przepustowość i koszt.</summary>
    CostNetwork,
}

/// <summary>
/// Pozycja listy wyboru rodzaju grafu w GUI.
/// </summary>
public sealed record GraphKindOption(GraphKind Kind, string Name)
{
    public static IReadOnlyList<GraphKindOption> All { get; } =
    [
        new(GraphKind.Undirected, "Nieskierowany"),
        new(GraphKind.Directed, "Skierowany"),
        new(GraphKind.FlowNetwork, "Sieć przepływowa"),
        new(GraphKind.CostNetwork, "Sieć przepływowa z kosztami"),
    ];
}
