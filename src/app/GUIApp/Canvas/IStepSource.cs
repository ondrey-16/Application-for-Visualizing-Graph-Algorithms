using AVGA.GraphVisControlLibrary;

namespace GUIApp.Visualization;

/// <summary>
/// Źródło kroków wizualizacji, które może rosnąć w trakcie odtwarzania (algorytm działający na żywo).
/// </summary>
public interface IStepSource
{
    /// <summary>
    /// Czy źródło nie dostarczy już nowych kroków.
    /// </summary>
    public bool IsComplete { get; }

    /// <summary>
    /// Kroki zarejestrowane dotąd, począwszy od podanego indeksu.
    /// </summary>
    public IReadOnlyList<IGraphEvent> EventsFrom(int index);
}

/// <summary>
/// Gotowa, zamknięta lista kroków (np. z własnego projektu albo testu).
/// </summary>
public sealed class RecordedSteps(IReadOnlyList<IGraphEvent> events) : IStepSource
{
    public bool IsComplete => true;

    public IReadOnlyList<IGraphEvent> EventsFrom(int index) => events.Skip(index).ToArray();
}
