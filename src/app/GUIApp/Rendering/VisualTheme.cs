using GUIApp.Visualization;
using SkiaSharp;

namespace GUIApp.Rendering;

/// <summary>
/// Wygląd elementu: kolor, rozmiar (skala promienia wierzchołka albo grubość krawędzi) i siła poświaty.
/// </summary>
public readonly record struct ElementStyle(SKColor Color, float Size, float Glow)
{
    public static ElementStyle Mix(ElementStyle a, ElementStyle b, float t) => new(
        new SKColor(Lerp(a.Color.Red, b.Color.Red, t), Lerp(a.Color.Green, b.Color.Green, t),
            Lerp(a.Color.Blue, b.Color.Blue, t), Lerp(a.Color.Alpha, b.Color.Alpha, t)),
        a.Size + (b.Size - a.Size) * t,
        a.Glow + (b.Glow - a.Glow) * t);

    private static byte Lerp(byte a, byte b, float t) => (byte)Math.Round(a + (b - a) * t);
}

/// <summary>
/// Kolory rysunku i przypisanie stylów do oznaczeń. Nowe oznaczenie = nowy kolor + gałąź w <see cref="VertexStyle"/>
/// i <see cref="EdgeStyle"/> (kolejność gałęzi to priorytet).
/// </summary>
public sealed record VisualTheme
{
    public SKColor Background { get; init; } = SKColor.Parse("#141518");
    public SKColor Label { get; init; } = SKColor.Parse("#F1F3F7");
    public SKColor WeightLabel { get; init; } = SKColor.Parse("#A9AFBC");

    public SKColor Idle { get; init; } = SKColor.Parse("#3C4049");
    public SKColor IdleVertex { get; init; } = SKColor.Parse("#24272E");
    public SKColor Examined { get; init; } = SKColor.Parse("#2E4A73");
    public SKColor Visited { get; init; } = SKColor.Parse("#3B82F6");
    public SKColor Current { get; init; } = SKColor.Parse("#93C5FD");
    public SKColor Path { get; init; } = SKColor.Parse("#F59E0B");

    public static VisualTheme Default { get; } = new();

    public ElementStyle VertexStyle(Mark marks) => marks switch
    {
        _ when marks.HasFlag(Mark.Current) => new(Current, 1.35f, 1f),
        _ when marks.HasFlag(Mark.Path) => new(Path, 1.15f, 0.5f),
        _ when marks.HasFlag(Mark.Visited) => new(Visited, 1f, 0f),
        _ => new(IdleVertex, 1f, 0f),
    };

    public ElementStyle EdgeStyle(Mark marks) => marks switch
    {
        _ when marks.HasFlag(Mark.Current) => new(Current, 5f, 1f),
        _ when marks.HasFlag(Mark.Path) => new(Path, 5f, 0.5f),
        _ when marks.HasFlag(Mark.Visited) => new(Visited, 3f, 0f),
        _ when marks.HasFlag(Mark.Examined) => new(Examined, 2f, 0f),
        _ => new(Idle, 2f, 0f),
    };
}
