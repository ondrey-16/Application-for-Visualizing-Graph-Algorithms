namespace GUIApp.Visualization;

/// <summary>
/// Stan logiczny wierzchołka lub krawędzi. To on trafia do snapshotów; animacja jedynie płynnie do niego dąży.
/// </summary>
public enum ElementState : byte
{
    Idle,
    Visited,
    Active,
}

/// <summary>
/// Funkcje przejścia wartości animowanych w kolejnych klatkach.
/// </summary>
internal static class Animation
{
    private const float Rate = 12f;

    /// <summary>
    /// Wygładzanie wykładnicze - tempo nie zależy od liczby klatek na sekundę.
    /// </summary>
    public static float Smooth(float value, float target, float dt)
    {
        float next = value + (target - value) * (1 - MathF.Exp(-Rate * dt));
        return MathF.Abs(target - next) < 0.002f ? target : next;
    }

    /// <summary>
    /// Ruch ze stałą prędkością (np. wypełnianie krawędzi).
    /// </summary>
    public static float Linear(float value, float target, float maxDelta) =>
        value < target ? MathF.Min(value + maxDelta, target) : MathF.Max(value - maxDelta, target);
}
