using System.Numerics;
using SkiaSharp;

namespace GUIApp.Rendering;

/// <summary>
/// Odwzorowanie przestrzeni wirtualnej [0,1]² na kwadrat wpisany w kontrolkę (wyśrodkowany, z marginesem na promień
/// wierzchołka). Używane i przy rysowaniu, i przy obsłudze myszy, więc obie strony zawsze się zgadzają.
/// </summary>
public readonly record struct Viewport(float Left, float Top, float Size, float VertexRadius)
{
    public static Viewport Fit(double width, double height, int vertexCount)
    {
        float side = (float)Math.Min(width, height);
        float radius = Math.Max(5f, Math.Min(side * 0.3f / MathF.Sqrt(Math.Max(vertexCount, 1)), side * 0.025f + 4f));
        float size = Math.Max(side - 3.2f * radius, 1);
        return new Viewport((float)(width - size) / 2, (float)(height - size) / 2, size, radius);
    }

    /// <summary>
    /// Promień wierzchołka w jednostkach wirtualnych (do testu trafienia).
    /// </summary>
    public float VirtualRadius => VertexRadius / Size;

    public SKPoint ToScreen(Vector2 p) => new(Left + p.X * Size, Top + p.Y * Size);

    public Vector2 ToVirtual(double x, double y) => new((float)((x - Left) / Size), (float)((y - Top) / Size));
}
