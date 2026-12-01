using GUIApp.Models;

namespace GUIApp.Visualization;

/// <summary>
/// Krawędź na rysunku: stan logiczny i animowane wypełnienie od strony, z której przeszedł algorytm.
/// </summary>
public class Edge(int id, EdgeDefinition definition)
{
    private const float SweepSeconds = 0.45f;

    public int Id { get; } = id;
    public EdgeDefinition Definition { get; } = definition;
    public int From => Definition.From;
    public int To => Definition.To;

    /// <summary>
    /// Koniec, od którego krawędź jest kolorowana (w grafie nieskierowanym zależy od kierunku przejścia).
    /// </summary>
    public int Source { get; internal set; } = definition.From;
    public int Target => Source == From ? To : From;

    public ElementState State { get; internal set; }

    /// <summary>
    /// Animowane: jaka część krawędzi (licząc od <see cref="Source"/>) jest pokolorowana.
    /// </summary>
    public float Progress { get; private set; }

    /// <summary>
    /// Animowane: 0 = zwykła, 1 = wyróżniona (krok bieżący).
    /// </summary>
    public float Emphasis { get; private set; }

    private float ProgressTarget => State == ElementState.Idle ? 0 : 1;
    private float EmphasisTarget => State == ElementState.Active ? 1 : 0;

    internal bool Update(float dt)
    {
        float progress = Animation.Linear(Progress, ProgressTarget, dt / SweepSeconds);
        float emphasis = Animation.Smooth(Emphasis, EmphasisTarget, dt);
        bool changed = progress != Progress || emphasis != Emphasis;
        Progress = progress;
        Emphasis = emphasis;
        return changed;
    }

    internal void Snap()
    {
        Progress = ProgressTarget;
        Emphasis = EmphasisTarget;
    }
}
