using SkiaSharp;

namespace GUIApp.Rendering;

/// <summary>
/// Kolory i proporcje rysunku. Zmiana wyglądu = inna instancja tego rekordu.
/// </summary>
public sealed record VisualTheme
{
    public SKColor Background { get; init; } = SKColor.Parse("#16181D");
    public SKColor Edge { get; init; } = SKColor.Parse("#3A3F4B");
    public SKColor VertexFill { get; init; } = SKColor.Parse("#262A33");
    public SKColor VertexStroke { get; init; } = SKColor.Parse("#5A6070");
    public SKColor Label { get; init; } = SKColor.Parse("#E6E8EE");
    public SKColor WeightLabel { get; init; } = SKColor.Parse("#A0A6B4");

    /// <summary>
    /// Kolor przebiegu algorytmu (elementy odwiedzone).
    /// </summary>
    public SKColor Accent { get; init; } = SKColor.Parse("#3B82F6");

    /// <summary>
    /// Kolor elementu bieżącego kroku.
    /// </summary>
    public SKColor Highlight { get; init; } = SKColor.Parse("#93C5FD");

    public float EdgeWidth { get; init; } = 2f;
    public float ActiveEdgeWidth { get; init; } = 5f;
    public float ActiveVertexScale { get; init; } = 1.35f;

    public static VisualTheme Default { get; } = new();
}
