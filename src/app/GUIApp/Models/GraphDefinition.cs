namespace GUIApp.Models;

public sealed record EdgeDefinition(int From, int To, double? Weight = null, double? Cost = null);

/// <summary>
/// Opis grafu wybranego w aplikacji (z pliku lub przykładów). Z niego powstaje graf biblioteki
/// (<see cref="GraphFactory"/>) oraz scena wizualizacji.
/// </summary>
public sealed record GraphDefinition(string Name, int VertexCount, IReadOnlyList<EdgeDefinition> Edges, bool Directed)
{
    public bool IsWeighted => Edges.Any(e => e.Weight is not null);

    public override string ToString() => Name;
}
