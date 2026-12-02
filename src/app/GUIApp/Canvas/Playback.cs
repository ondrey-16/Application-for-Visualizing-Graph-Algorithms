using AVGA.GraphVisControlLibrary;

namespace GUIApp.Visualization;

/// <summary>
/// Odtwarzanie jednego przebiegu na rysunku: pozycja (liczba zastosowanych kroków 0..Count), tempo, start/pauza/przewijanie.
/// Co klatkę pobiera ze źródła nowe kroki, więc działa równolegle z algorytmem: gdy dogoni algorytm, czeka na kolejne kroki.
/// </summary>
public sealed class Playback
{
    private readonly CanvasManager _canvas;
    private readonly IStepSource _source;
    private readonly Timeline _timeline;
    private double _pendingSteps;
    private double _stepsPerSecond;

    /// <summary>
    /// Przygotowuje odtwarzanie od stanu początkowego rysunku (z animowanym wyczyszczeniem poprzedniego przebiegu).
    /// </summary>
    public Playback(CanvasManager canvas, IStepSource source)
    {
        _canvas = canvas;
        _source = source;
        _timeline = new Timeline(canvas);

        var before = canvas.Snapshot();
        canvas.Restore(_timeline.Initial);
        canvas.AnimateFrom(before);

        StepsPerSecond = 2;
        PullSteps();
    }

    public int Position { get; private set; }
    public int Count => _timeline.Count;
    public bool IsComplete => _timeline.IsComplete;
    public bool IsPlaying { get; private set; }

    /// <summary>
    /// Ostatnio zastosowane zdarzenie (null w stanie początkowym).
    /// </summary>
    public IGraphEvent? CurrentEvent => Position > 0 ? _timeline[Position - 1] : null;

    /// <summary>
    /// Tempo odtwarzania; przy szybkim odtwarzaniu przejścia na rysunku skracają się, żeby nadążały za krokami.
    /// </summary>
    public double StepsPerSecond
    {
        get => _stepsPerSecond;
        set
        {
            _stepsPerSecond = value;
            _canvas.TransitionSeconds = Math.Clamp(0.8 / value, 0.05, 0.35);
        }
    }

    /// <summary>
    /// Zmiana pozycji, stanu odtwarzania lub liczby kroków.
    /// </summary>
    public event Action? Changed;

    public void Play()
    {
        if (IsComplete && Count == 0)
        {
            return;
        }
        if (IsComplete && Position >= Count)
        {
            MoveTo(0);
        }
        SetPlaying(true);
    }

    public void Pause() => SetPlaying(false);

    public void Toggle()
    {
        if (IsPlaying)
        {
            Pause();
        }
        else
        {
            Play();
        }
    }

    public void Step(int delta) => JumpTo(Position + delta);

    public void JumpTo(int target)
    {
        Pause();
        SeekTo(target);
    }

    public void SeekTo(int target) => MoveTo(Math.Clamp(target, 0, Count));

    /// <summary>
    /// Wywoływane co klatkę: nowe kroki ze źródła, a podczas odtwarzania - kolejne kroki według tempa.
    /// </summary>
    public void Tick(double seconds)
    {
        PullSteps();
        if (!IsPlaying)
        {
            return;
        }

        // Czekając na algorytm nie zbieramy zaległości - nowy krok pokaże się od razu, ale bez przeskoku.
        _pendingSteps = Math.Min(_pendingSteps + seconds * StepsPerSecond, Math.Max(1, Count - Position));
        int steps = Math.Min((int)_pendingSteps, Count - Position);
        if (steps > 0)
        {
            _pendingSteps -= steps;
            MoveTo(Position + steps);
        }
        if (Position == Count && IsComplete)
        {
            SetPlaying(false);
        }
    }

    private void PullSteps()
    {
        if (IsComplete)
        {
            return;
        }

        bool complete = _source.IsComplete; // odczyt przed pobraniem: żaden krok sprzed zakończenia nie przepadnie
        var steps = _source.EventsFrom(Count);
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

    private void SetPlaying(bool value)
    {
        if (IsPlaying != value)
        {
            IsPlaying = value;
            _pendingSteps = value ? 1 : 0; // pierwszy krok od razu po naciśnięciu "Start"
            Changed?.Invoke();
        }
    }

    private void MoveTo(int target)
    {
        if (target == Position)
        {
            return;
        }

        var before = _canvas.Snapshot();
        _timeline.Seek(_canvas, Position, target);
        _canvas.AnimateFrom(before);
        Position = target;
        Changed?.Invoke();
    }
}
