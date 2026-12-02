namespace GUIApp.Visualization;

/// <summary>
/// Stan elementu rysunku: oznaczenia oraz ostatnie przejście (od jakich oznaczeń i od kiedy), z którego renderer
/// wylicza animację. Zmienia go wyłącznie <see cref="CanvasManager"/>.
/// </summary>
public abstract class CanvasElement
{
    public Mark Marks { get; internal set; }

    /// <summary>
    /// Oznaczenia sprzed ostatniej widocznej zmiany - animacja przechodzi od nich do <see cref="Marks"/>.
    /// </summary>
    public Mark PreviousMarks { get; internal set; }

    /// <summary>
    /// Czas zegara rysunku, w którym zaczęło się ostatnie przejście.
    /// </summary>
    public double ChangedAt { get; internal set; } = double.NegativeInfinity;
}
