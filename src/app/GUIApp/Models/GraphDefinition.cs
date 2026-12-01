namespace GUIApp.Models;

/// <param name="Weight">Waga krawędzi, a w sieciach przepływowych - przepustowość.</param>
/// <param name="Cost">Koszt jednostki przepływu (sieć z kosztami).</param>
public sealed record EdgeDefinition(int From, int To, double? Weight = null, double? Cost = null);

/// <summary>
/// Opis grafu wybranego w aplikacji (z pliku lub przykładów). Z niego powstaje graf biblioteki
/// (<see cref="GraphFactory"/>) oraz rysunek.
/// </summary>
public sealed record GraphDefinition(string Name, int VertexCount, IReadOnlyList<EdgeDefinition> Edges, GraphKind Kind)
{
    public bool Directed => Kind != GraphKind.Undirected;

    public bool IsWeighted => Edges.Any(e => e.Weight is not null);

    public override string ToString() => Name;
}
