using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Parametr algorytmu wskazujący wierzchołek (np. start, cel).
/// </summary>
public sealed record AlgorithmParameter(string Key, string Label, bool DefaultsToLastVertex = false)
{
    public int DefaultValue(int vertexCount) => DefaultsToLastVertex ? vertexCount - 1 : 0;
}

/// <summary>
/// Algorytm dostępny w aplikacji: adapter wywołujący algorytm biblioteki i opisujący jego wynik.
/// Nowy algorytm = nowa klasa + wpis w <see cref="AlgorithmCatalog"/>.
/// </summary>
public interface IGraphAlgorithm
{
    public string Name { get; }
    public IReadOnlyList<AlgorithmParameter> Parameters { get; }

    /// <summary>
    /// Wykonuje algorytm na grafie emitującym zdarzenia i zwraca czytelny opis wyniku.
    /// </summary>
    public string Run(GraphBase<double> graph, IReadOnlyDictionary<string, int> arguments);
}
