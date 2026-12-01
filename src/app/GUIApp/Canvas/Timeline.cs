using AVGA.GraphVisControlLibrary;

namespace GUIApp.Visualization;

/// <summary>
/// Zarejestrowany przebieg: zdarzenia biblioteki + snapshoty stanu rysunku co <see cref="KeyframeInterval"/> kroków.
/// Stan po k krokach = najbliższy wcześniejszy snapshot + co najwyżej KeyframeInterval − 1 zdarzeń.
/// </summary>
public sealed class Timeline
{
    public const int KeyframeInterval = 64;

    private readonly IReadOnlyList<IGraphEvent> _events;
    private readonly List<CanvasSnapshot> _keyframes = new();

    /// <param name="canvas">Rysunek, na którym liczone są snapshoty; po utworzeniu jest w stanie początkowym.</param>
    /// <param name="events">Zarejestrowane zdarzenia.</param>
    /// <param name="initial">Stan początkowy (przed pierwszym krokiem).</param>
    public Timeline(CanvasManager canvas, IReadOnlyList<IGraphEvent> events, CanvasSnapshot initial)
    {
        _events = events;
        _keyframes.Add(initial);
        canvas.Restore(initial);
        for (int i = 0; i < events.Count; i++)
        {
            events[i].Apply(canvas);
            if ((i + 1) % KeyframeInterval == 0)
            {
                _keyframes.Add(canvas.Snapshot());
            }
        }
        canvas.Restore(initial);
        canvas.SnapVisuals();
    }

    public int Count => _events.Count;

    public IGraphEvent this[int index] => _events[index];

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
