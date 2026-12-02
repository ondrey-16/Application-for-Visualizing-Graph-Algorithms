using System.Numerics;
using GUIApp.Rendering;
using GUIApp.Visualization;
using SkiaSharp;

namespace GUIApp.Tests.Rendering;

/// <summary>
/// Testy rysowania na rastrze Skia w pamięci (bez okna): sprawdzają kolory w wybranych punktach rysunku.
/// </summary>
public class GraphRendererTests
{
    private const int Size = 400;
    private static readonly VisualTheme Theme = VisualTheme.Default;

    /// <summary>
    /// Dwa wierzchołki na poziomej linii, połączone krawędzią.
    /// </summary>
    private static CanvasManager TwoVertices() =>
        new([new Vector2(0.2f, 0.5f), new Vector2(0.8f, 0.5f)], [(0, 1, null)], directed: false);

    private static (SKBitmap Bitmap, Viewport Viewport) Render(CanvasManager canvas)
    {
        var viewport = Viewport.Fit(Size, Size, canvas.Vertices.Count);
        using var surface = SKSurface.Create(new SKImageInfo(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul));
        new GraphRenderer(Theme).Render(surface.Canvas, canvas.CaptureFrame(), viewport, new SKRect(0, 0, Size, Size));
        using var image = surface.Snapshot();
        return (SKBitmap.FromImage(image), viewport);
    }

    /// <summary>
    /// Punkt wewnątrz koła wierzchołka, pod etykietą z numerem.
    /// </summary>
    private static SKColor VertexFill(SKBitmap bitmap, Viewport viewport, Vector2 position)
    {
        SKPoint center = viewport.ToScreen(position);
        return bitmap.GetPixel((int)center.X, (int)(center.Y + viewport.VertexRadius * 0.6f));
    }

    private static SKColor EdgeMiddle(SKBitmap bitmap, Viewport viewport)
    {
        SKPoint middle = viewport.ToScreen(new Vector2(0.5f, 0.5f));
        return bitmap.GetPixel((int)middle.X, (int)middle.Y);
    }

    [Fact]
    public void Background_UsesThemeColor()
    {
        var (bitmap, _) = Render(TwoVertices());

        Assert.Equal(Theme.Background, bitmap.GetPixel(1, 1));
    }

    [Fact]
    public void IdleAndVisitedVertices_HaveThemeColors()
    {
        var canvas = TwoVertices();
        canvas.VisitVertex(1);
        canvas.VisitVertex(0); // 1 zostaje odwiedzony, 0 jest bieżący

        var (bitmap, viewport) = Render(canvas);

        Assert.Equal(Theme.Current, VertexFill(bitmap, viewport, canvas.Vertices[0].Position));
        Assert.Equal(Theme.Visited, VertexFill(bitmap, viewport, canvas.Vertices[1].Position));
    }

    [Fact]
    public void MarkedPath_IsDrawnInPathColor()
    {
        var canvas = TwoVertices();
        var (idle, viewport) = Render(canvas);

        canvas.MarkPath([0, 1]);
        var (marked, _) = Render(canvas);

        Assert.Equal(Theme.Idle, EdgeMiddle(idle, viewport));
        Assert.Equal(Theme.Path, EdgeMiddle(marked, viewport));
    }

    [Fact]
    public void Transition_BlendsColorsHalfway()
    {
        var canvas = TwoVertices();
        canvas.TransitionSeconds = 1;
        var before = canvas.Snapshot();
        canvas.MarkPath([0, 1]);
        canvas.AnimateFrom(before);
        canvas.Advance(0.5);

        var (bitmap, viewport) = Render(canvas);
        SKColor fill = VertexFill(bitmap, viewport, canvas.Vertices[0].Position);

        Assert.InRange(fill.Red, Math.Min(Theme.IdleVertex.Red, Theme.Path.Red) + 10, Math.Max(Theme.IdleVertex.Red, Theme.Path.Red) - 10);
    }

    [Fact]
    public void GainedMark_SweepsAlongEdgeFromSource()
    {
        var canvas = TwoVertices();
        canvas.TransitionSeconds = 1;
        var before = canvas.Snapshot();
        canvas.MarkPath([0, 1]); // ścieżka od lewego wierzchołka
        canvas.AnimateFrom(before);
        canvas.Advance(0.5);

        var (bitmap, viewport) = Render(canvas);
        SKPoint nearSource = viewport.ToScreen(new Vector2(0.35f, 0.5f));
        SKPoint nearTarget = viewport.ToScreen(new Vector2(0.65f, 0.5f));

        Assert.Equal(Theme.Path, bitmap.GetPixel((int)nearSource.X, (int)nearSource.Y));
        Assert.Equal(Theme.Idle, bitmap.GetPixel((int)nearTarget.X, (int)nearTarget.Y));
    }
}
