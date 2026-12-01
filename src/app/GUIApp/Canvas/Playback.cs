using AVGA.GraphVisControlLibrary;

namespace GUIApp.Visualization;

/// <summary>
/// Sterowanie odtwarzaniem: pozycja (liczba zastosowanych kroków 0..Count), zegar, start/pauza/przewijanie.
/// Gdy odtwarzanie dogoni działający algorytm, czeka na kolejne kroki; kończy się dopiero po zamknięciu przebiegu.
/// </summary>
public sealed class Playback(CanvasManager canvas, Timeline timeline)
{
    private double _pendingSteps;

    public int Position { get; private set; }
    public int Count => timeline.Count;
    public bool IsComplete => timeline.IsComplete;
    public bool IsPlaying { get; private set; }
    public double StepsPerSecond { get; set; } = 2;

    /// <summary>
    /// Ostatnio zastosowane zdarzenie (null w stanie początkowym).
    /// </summary>
    public IGraphEvent? CurrentEvent => Position > 0 ? timeline[Position - 1] : null;

    public event Action? Changed;

    public void Play()
    {
        if (IsComplete && Count == 0)
        {
            return;
        }
        if (IsComplete && Position >= Count)
        {
            MoveTo(0, snap: true);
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

    /// <summary>
    /// Pojedynczy krok jest animowany; dłuższy skok ustawia wygląd natychmiast.
    /// </summary>
    public void SeekTo(int target)
    {
        target = Math.Clamp(target, 0, Count);
        MoveTo(target, snap: Math.Abs(target - Position) > 1);
    }

    /// <summary>
    /// Wywoływane co klatkę. Przy dużym tempie w jednej klatce może przejść kilka kroków.
    /// </summary>
    public bool Tick(float dt)
    {
        if (!IsPlaying)
        {
            return false;
        }

        // Czekając na algorytm nie zbieramy zaległości - nowy krok pokaże się od razu, ale bez "przeskoku".
        _pendingSteps = Math.Min(_pendingSteps + dt * StepsPerSecond, Math.Max(1, Count - Position));
        int steps = Math.Min((int)_pendingSteps, Count - Position);
        if (steps > 0)
        {
            _pendingSteps -= steps;
            MoveTo(Position + steps, snap: false);
        }
        if (Position == Count && IsComplete)
        {
            SetPlaying(false);
        }
        return steps > 0;
    }

    private void SetPlaying(bool value)
    {
        if (IsPlaying == value)
        {
            return;
        }
        IsPlaying = value;
        _pendingSteps = value ? 1 : 0; // pierwszy krok od razu po naciśnięciu "Start"
        Changed?.Invoke();
    }

    private void MoveTo(int target, bool snap)
    {
        if (target == Position)
        {
            return;
        }
        timeline.Seek(canvas, Position, target);
        if (snap)
        {
            canvas.SnapVisuals();
        }
        Position = target;
        Changed?.Invoke();
    }
}
