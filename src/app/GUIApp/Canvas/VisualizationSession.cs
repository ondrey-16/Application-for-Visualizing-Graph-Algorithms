using AVGA.GraphVisControlLibrary;

namespace GUIApp.Visualization;

/// <summary>
/// Rysunek jednego grafu + opcjonalnie odtwarzanie zarejestrowanego przebiegu.
/// Jedyny obiekt, który zna kontrolka widoku - nie wie nic o algorytmach.
/// </summary>
public sealed class VisualizationSession(CanvasManager canvas)
{
    private readonly CanvasSnapshot _initial = canvas.Snapshot();
    private double _stepsPerSecond = 2;

    public CanvasManager Canvas { get; } = canvas;
    public Playback? Playback { get; private set; }

    /// <summary>
    /// Zmiana pozycji, stanu odtwarzania lub załadowanie nowego przebiegu.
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

    public void Load(IReadOnlyList<IGraphEvent> events)
    {
        Playback = new Playback(Canvas, new Timeline(Canvas, events, _initial)) { StepsPerSecond = _stepsPerSecond };
        Playback.Changed += () => Changed?.Invoke();
        Changed?.Invoke();
    }

    /// <summary>
    /// Jedna klatka: zegar odtwarzania + animacje. Zwraca true, gdy trzeba przerysować.
    /// </summary>
    public bool Tick(float dt)
    {
        bool stepped = Playback?.Tick(dt) ?? false;
        // Przy szybkim odtwarzaniu animacje przyspieszają, żeby nadążać za krokami.
        float animationSpeed = (float)Math.Max(1, _stepsPerSecond / 2);
        return Canvas.Update(dt * animationSpeed) | stepped;
    }
}
