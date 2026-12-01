using AVGA.GraphVisControlLibrary;

namespace GUIApp.Visualization;

/// <summary>
/// Przebieg do odtworzenia: zdarzenia biblioteki + snapshoty stanu rysunku co <see cref="KeyframeInterval"/> kroków.
/// Rośnie w trakcie działania algorytmu (<see cref="Append"/>). Stan po k krokach = najbliższy wcześniejszy snapshot
/// + co najwyżej KeyframeInterval − 1 zdarzeń.
/// </summary>
public sealed class Timeline
{
    public const int KeyframeInterval = 64;

    private readonly List<IGraphEvent> _events = new();
    private readonly List<CanvasSnapshot> _keyframes = new();
    private readonly CanvasManager _head;

    /// <param name="canvas">Rysunek, którego dotyczy przebieg; sam nie jest tu zmieniany.</param>
    public Timeline(CanvasManager canvas)
    {
        _head = canvas.CreateIdleCopy(); // stan po wszystkich dopisanych krokach - źródło snapshotów
        _keyframes.Add(_head.Snapshot());
    }

    public int Count => _events.Count;

    /// <summary>
    /// Czy przebieg jest zamknięty (algorytm zakończył się i wszystkie kroki zostały dopisane).
    /// </summary>
    public bool IsComplete { get; private set; }

    public IGraphEvent this[int index] => _events[index];

    public void Append(IEnumerable<IGraphEvent> events)
    {
        foreach (var graphEvent in events)
        {
            graphEvent.Apply(_head);
            _events.Add(graphEvent);
            if (_events.Count % KeyframeInterval == 0)
            {
                _keyframes.Add(_head.Snapshot());
            }
        }
    }

    public void Complete() => IsComplete = true;

    /// <summary>
    /// Przeprowadza rysunek ze stanu po <paramref name="from"/> krokach do stanu po <paramref name="to"/> krokach.
    /// </summary>
    public void Seek(CanvasManager canvas, int from, int to)
    {
        int keyframe = to - to % KeyframeInterval;
        if (to < from || keyframe > from)
        {
            canvas.Restore(_keyframes[keyframe / KeyframeInterval]);
            from = keyframe;
        }
        for (; from < to; from++)
        {
            _events[from].Apply(canvas);
        }
    }
}
