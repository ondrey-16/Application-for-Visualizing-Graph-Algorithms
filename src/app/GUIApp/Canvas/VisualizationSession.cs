namespace GUIApp.Visualization;

/// <summary>
/// Rysunek jednego grafu + odtwarzanie przebiegu. Co klatkę dopisuje do osi czasu kroki, które źródło
/// (np. działający algorytm) zgłosiło od poprzedniej klatki - wizualizacja biegnie równolegle z algorytmem.
/// Jedyny obiekt, który zna kontrolka widoku.
/// </summary>
public sealed class VisualizationSession(CanvasManager canvas)
{
    private readonly CanvasSnapshot _initial = canvas.Snapshot();
    private IStepSource? _source;
    private Timeline? _timeline;
    private double _stepsPerSecond = 2;

    public CanvasManager Canvas { get; } = canvas;
    public Playback? Playback { get; private set; }

    /// <summary>
    /// Zmiana pozycji, stanu odtwarzania lub liczby kroków.
    /// </summary>
    public event Action? Changed;

    public double StepsPerSecond
    {
        get => _stepsPerSecond;
        set
        {
            _stepsPerSecond = value;
            if (Playback is not null)
            {
                Playback.StepsPerSecond = value;
            }
        }
    }

    /// <summary>
    /// Zaczyna nowy przebieg od stanu początkowego rysunku i od razu go odtwarza.
    /// </summary>
    public void Start(IStepSource source)
    {
        Canvas.Restore(_initial);
        Canvas.SnapVisuals();
        _source = source;
        _timeline = new Timeline(Canvas);
        Playback = new Playback(Canvas, _timeline) { StepsPerSecond = _stepsPerSecond };
        Playback.Changed += () => Changed?.Invoke();
        PullSteps();
        Playback.Play();
        Changed?.Invoke();
    }

    /// <summary>
    /// Jedna klatka: nowe kroki ze źródła, zegar odtwarzania, animacje. Zwraca true, gdy trzeba przerysować.
    /// </summary>
    public bool Tick(float dt)
    {
        PullSteps();
        bool stepped = Playback?.Tick(dt) ?? false;
        // Przy szybkim odtwarzaniu animacje przyspieszają, żeby nadążać za krokami.
        float animationSpeed = (float)Math.Max(1, _stepsPerSecond / 2);
        return Canvas.Update(dt * animationSpeed) | stepped;
    }

    private void PullSteps()
    {
        if (_source is null || _timeline is null || _timeline.IsComplete)
        {
            return;
        }

        bool complete = _source.IsComplete; // odczyt przed pobraniem: żaden krok sprzed zakończenia nie przepadnie
        var steps = _source.EventsFrom(_timeline.Count);
        _timeline.Append(steps);
        if (complete)
        {
            _timeline.Complete();
        }
        if (steps.Count > 0 || complete)
        {
            Changed?.Invoke();
        }
    }
}
