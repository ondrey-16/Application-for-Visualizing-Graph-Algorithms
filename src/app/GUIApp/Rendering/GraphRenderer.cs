using System.Globalization;
using GUIApp.Visualization;
using SkiaSharp;

namespace GUIApp.Rendering;

/// <summary>
/// Rysuje klatkę rysunku na płótnie Skia. Nie zna Avalonii ani algorytmów: oznaczenia elementów zamienia na style
/// motywu i miesza je według postępu przejścia.
/// </summary>
public sealed class GraphRenderer(VisualTheme theme)
{
    public void Render(SKCanvas canvas, CanvasFrame frame, Viewport viewport, SKRect bounds)
    {
        using var stroke = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeCap = SKStrokeCap.Round };
        using var fill = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill };
        using var font = new SKFont(SKTypeface.Default) { Edging = SKFontEdging.Antialias };

        fill.Color = theme.Background;
        canvas.DrawRect(bounds, fill);

        foreach (var edge in frame.Edges)
        {
            DrawEdge(canvas, frame, edge, viewport, stroke, fill);
        }

        font.Size = Math.Max(10, viewport.VertexRadius * 0.55f);
        foreach (var edge in frame.Edges)
        {
            DrawLabel(canvas, frame, edge, viewport, fill, font);
        }

        font.Size = Math.Max(9, viewport.VertexRadius * 0.8f);
        foreach (var vertex in frame.Vertices)
        {
            DrawVertex(canvas, vertex, viewport, stroke, fill, font);
        }
    }

    /// <summary>
    /// Zyskane oznaczenie "rozlewa się" wzdłuż krawędzi od strony przejścia; utracone - płynnie wygasa.
    /// </summary>
    private void DrawEdge(SKCanvas canvas, CanvasFrame frame, EdgeFrame edge, Viewport viewport, SKPaint stroke, SKPaint fill)
    {
        SKPoint source = viewport.ToScreen(frame.Vertices[edge.Source].Position);
        SKPoint target = viewport.ToScreen(frame.Vertices[edge.Target].Position);
        SKPoint direction = Normalize(target - source);
        if (frame.Directed)
        {
            target -= Scale(direction, viewport.VertexRadius + 2); // grot dotyka brzegu koła
        }

        ElementStyle before = theme.EdgeStyle(edge.From);
        ElementStyle after = theme.EdgeStyle(edge.To);
        bool sweep = (edge.To & ~edge.From) != Mark.None;
        ElementStyle tip;

        if (sweep)
        {
            DrawLine(canvas, source, target, before, stroke);
            DrawLine(canvas, source, source + Scale(target - source, edge.Progress), after, stroke);
            tip = edge.Progress >= 1 ? after : before;
        }
        else
        {
            tip = ElementStyle.Mix(before, after, edge.Progress);
            DrawLine(canvas, source, target, tip, stroke);
        }

        if (frame.Directed)
        {
            DrawArrowHead(canvas, target, direction, viewport.VertexRadius * 0.55f, tip.Color, fill);
        }
    }

    private static void DrawLine(SKCanvas canvas, SKPoint from, SKPoint to, ElementStyle style, SKPaint stroke)
    {
        stroke.Color = style.Color;
        stroke.StrokeWidth = style.Size;
        canvas.DrawLine(from, to, stroke);
    }

    private static void DrawArrowHead(SKCanvas canvas, SKPoint tip, SKPoint direction, float size, SKColor color, SKPaint fill)
    {
        var normal = new SKPoint(-direction.Y, direction.X);
        SKPoint back = tip - Scale(direction, size);
        using var path = new SKPath();
        path.MoveTo(tip);
        path.LineTo(back + Scale(normal, size * 0.5f));
        path.LineTo(back - Scale(normal, size * 0.5f));
        path.Close();
        fill.Color = color;
        canvas.DrawPath(path, fill);
    }

    private void DrawLabel(SKCanvas canvas, CanvasFrame frame, EdgeFrame edge, Viewport viewport, SKPaint fill, SKFont font)
    {
        if (edge.Label is not string text)
        {
            return;
        }

        SKPoint a = viewport.ToScreen(frame.Vertices[edge.Source].Position);
        SKPoint b = viewport.ToScreen(frame.Vertices[edge.Target].Position);
        var middle = new SKPoint((a.X + b.X) / 2, (a.Y + b.Y) / 2);
        float halfWidth = font.MeasureText(text) / 2 + 4;
        float halfHeight = font.Size * 0.7f;

        fill.Color = theme.Background.WithAlpha(220);
        canvas.DrawRoundRect(middle.X - halfWidth, middle.Y - halfHeight, 2 * halfWidth, 2 * halfHeight, 4, 4, fill);
        fill.Color = theme.WeightLabel;
        DrawCentered(canvas, text, middle, font, fill);
    }

    private void DrawVertex(SKCanvas canvas, VertexFrame vertex, Viewport viewport, SKPaint stroke, SKPaint fill, SKFont font)
    {
        ElementStyle style = ElementStyle.Mix(theme.VertexStyle(vertex.From), theme.VertexStyle(vertex.To), vertex.Progress);
        SKPoint center = viewport.ToScreen(vertex.Position);
        float radius = viewport.VertexRadius * style.Size;

        if (style.Glow > 0.01f)
        {
            using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, radius * 0.5f);
            fill.MaskFilter = blur;
            fill.Color = style.Color.WithAlpha((byte)(140 * style.Glow));
            canvas.DrawCircle(center, radius * 1.3f, fill);
            fill.MaskFilter = null;
        }

        fill.Color = style.Color;
        canvas.DrawCircle(center, radius, fill);
        stroke.Color = ElementStyle.Mix(style, new ElementStyle(theme.Label, 0, 0), 0.35f).Color;
        stroke.StrokeWidth = 1.5f;
        canvas.DrawCircle(center, radius, stroke);

        if (viewport.VertexRadius >= 8) // przy bardzo gęstych grafach etykiety tylko zaśmiecają rysunek
        {
            fill.Color = theme.Label;
            DrawCentered(canvas, vertex.Id.ToString(CultureInfo.InvariantCulture), center, font, fill);
        }
    }

    private static void DrawCentered(SKCanvas canvas, string text, SKPoint center, SKFont font, SKPaint paint) =>
        canvas.DrawText(text, center.X - font.MeasureText(text) / 2, center.Y + font.Size * 0.35f, font, paint);

    private static SKPoint Scale(SKPoint p, float s) => new(p.X * s, p.Y * s);

    private static SKPoint Normalize(SKPoint p)
    {
        float length = p.Length;
        return length < 1e-3f ? new SKPoint(1, 0) : new SKPoint(p.X / length, p.Y / length);
    }
}
