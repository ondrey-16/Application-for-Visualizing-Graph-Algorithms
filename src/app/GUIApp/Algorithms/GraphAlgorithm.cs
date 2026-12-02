using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Parametr algorytmu wskazujący wierzchołek.
/// </summary>
public sealed record VertexParameter(string Key, string Label, bool DefaultsToLastVertex = false)
{
    public int DefaultValue(int vertexCount) => DefaultsToLastVertex ? vertexCount - 1 : 0;
}

/// <summary>
/// Algorytm dostępny w aplikacji: nazwa, parametry i wywołanie algorytmu biblioteki na grafie zgłaszającym zdarzenia.
/// </summary>
/// <param name="Run">Wykonuje algorytm i zwraca czytelny opis wyniku.</param>
public sealed record GraphAlgorithm(
    string Name,
    IReadOnlyList<VertexParameter> Parameters,
    Func<IVisualGraph, IReadOnlyDictionary<string, int>, string> Run)
{
    public override string ToString() => Name;
}
