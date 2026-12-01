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
    /// Czy algorytm biblioteki przyjmuje graf tego typu.
    /// </summary>
    public bool Supports(IVisualGraph graph);

    /// <summary>
    /// Wykonuje algorytm na grafie emitującym zdarzenia i zwraca czytelny opis wyniku.
    /// </summary>
    public string Run(IVisualGraph graph, IReadOnlyDictionary<string, int> arguments);
}

/// <summary>
/// Algorytm działający na jednym typie grafu biblioteki (np. <see cref="GraphBase{T}"/> dla algorytmów ważonych).
/// </summary>
public abstract class GraphAlgorithm<TGraph> : IGraphAlgorithm where TGraph : class, IVisualGraph
{
    public abstract string Name { get; }
    public abstract IReadOnlyList<AlgorithmParameter> Parameters { get; }

    public bool Supports(IVisualGraph graph) => graph is TGraph;

    public string Run(IVisualGraph graph, IReadOnlyDictionary<string, int> arguments) => Run((TGraph)graph, arguments);

    protected abstract string Run(TGraph graph, IReadOnlyDictionary<string, int> arguments);
}

internal static class CommonParameters
{
    public static IReadOnlyList<AlgorithmParameter> None { get; } = [];

    public static IReadOnlyList<AlgorithmParameter> Start { get; } = [new("source", "Wierzchołek startowy")];

    public static IReadOnlyList<AlgorithmParameter> SourceAndTarget { get; } =
    [
        new("source", "Wierzchołek startowy"),
        new("target", "Wierzchołek docelowy", DefaultsToLastVertex: true),
    ];
}
