using Avalonia;
using Avalonia.Media;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using GUIApp.Visualization;
using SkiaSharp;

namespace GUIApp.Rendering;

/// <summary>
/// Most Avalonia ↔ SkiaSharp. Avalonia wywołuje <see cref="Render"/> w wątku renderującym; przez
/// <see cref="ISkiaSharpApiLeaseFeature"/> dostajemy na chwilę natywne płótno Skia (na GPU, jeśli jest dostępne).
/// </summary>
internal sealed class GraphDrawOperation(Rect bounds, CanvasManager graph, Viewport viewport, GraphRenderer renderer)
    : ICustomDrawOperation
{
    public Rect Bounds => bounds;

    public bool HitTest(Point p) => bounds.Contains(p);

    public bool Equals(ICustomDrawOperation? other) => false; // rysunek jest animowany - zawsze rysuj od nowa

    public void Render(ImmediateDrawingContext context)
    {
        if (context.TryGetFeature<ISkiaSharpApiLeaseFeature>() is not { } feature)
        {
            return;
        }

        using var lease = feature.Lease();
        SKCanvas canvas = lease.SkCanvas;
        var rect = new SKRect(0, 0, (float)bounds.Width, (float)bounds.Height);

        canvas.Save();
        canvas.ClipRect(rect);
        renderer.Render(canvas, graph, viewport, rect);
        canvas.Restore();
    }

    public void Dispose()
    {
    }
}
