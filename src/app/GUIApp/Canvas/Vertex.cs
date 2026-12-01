using System.Numerics;

namespace GUIApp.Visualization;

/// <summary>
/// Wierzchołek na rysunku: pozycja wirtualna, stan logiczny i animowane wartości wyglądu.
/// </summary>
public class Vertex(int id, Vector2 position)
{
    public int Id { get; } = id;

    /// <summary>
    /// Pozycja w przestrzeni wirtualnej [0,1]², niezależna od rozmiaru widoku.
    /// </summary>
    public Vector2 Position { get; internal set; } = position;

    public ElementState State { get; internal set; }

    /// <summary>
    /// Animowane: 0 = kolor bazowy, 1 = kolor przebiegu.
    /// </summary>
    public float Fill { get; private set; }

    /// <summary>
    /// Animowane: 0 = zwykły, 1 = wyróżniony (powiększony, z poświatą).
    /// </summary>
    public float Emphasis { get; private set; }

    private float FillTarget => State == ElementState.Idle ? 0 : 1;
    private float EmphasisTarget => State == ElementState.Active ? 1 : 0;

    /// <summary>
    /// Przesuwa animację o dt sekund. Zwraca true, jeśli wygląd się zmienił.
    /// </summary>
    internal bool Update(float dt)
    {
        float fill = Animation.Smooth(Fill, FillTarget, dt);
        float emphasis = Animation.Smooth(Emphasis, EmphasisTarget, dt);
        bool changed = fill != Fill || emphasis != Emphasis;
        Fill = fill;
        Emphasis = emphasis;
        return changed;
    }

    /// <summary>
    /// Ustawia wartości animowane od razu na docelowe.
    /// </summary>
    internal void Snap()
    {
        Fill = FillTarget;
        Emphasis = EmphasisTarget;
    }
}
