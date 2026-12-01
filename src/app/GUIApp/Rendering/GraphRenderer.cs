using System.Globalization;
using GUIApp.Models;
using GUIApp.Visualization;
using SkiaSharp;

namespace GUIApp.Rendering;

/// <summary>
/// Rysowanie rysunku grafu na płótnie Skia. Nie zna Avalonii ani algorytmów: odczytuje stan obiektów
/// (pozycje, Fill, Progress, Emphasis) i zamienia go na piksele.
/// </summary>
public sealed class GraphRenderer(VisualTheme theme)
{
    public void Render(SKCanvas canvas, CanvasManager graph, Viewport viewport, SKRect bounds)
    {
        using var stroke = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeCap = SKStrokeCap.Round };
        using var fill = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill };
        using var font = new SKFont(SKTypeface.Default) { Edging = SKFontEdging.Antialias };

        fill.Color = theme.Background;
        canvas.DrawRect(bounds, fill);

        lock (graph.SyncRoot)
        {
            foreach (var edge in graph.Edges)
            {
                DrawEdge(canvas, graph, edge, viewport, stroke, fill);
            }

            font.Size = Math.Max(10, viewport.VertexRadius * 0.55f);
            foreach (var edge in graph.Edges)
            {
                DrawWeight(canvas, graph, edge, viewport, fill, font);
            }

            font.Size = Math.Max(9, viewport.VertexRadius * 0.8f);
            foreach (var vertex in graph.Vertices)
            {
                DrawVertex(canvas, vertex, viewport, stroke, fill, font);
            }
        }
    }

    private void DrawEdge(SKCanvas canvas, CanvasManager graph, Edge edge, Viewport viewport, SKPaint stroke, SKPaint fill)
    {
        SKColor color = Mix(theme.Accent, theme.Highlight, edge.Emphasis);
        SKPoint source = viewport.ToScreen(graph.Vertices[edge.Source].Position);
        SKPoint target = viewport.ToScreen(graph.Vertices[edge.Target].Position);
        SKPoint direction = Normalize(target - source);

        if (graph.Graph.Directed)
        {
            target -= Scale(direction, viewport.VertexRadius + 2); // grot dotyka brzegu koła
        }

        stroke.Color = theme.Edge;
        stroke.StrokeWidth = theme.EdgeWidth;
        canvas.DrawLine(source, target, stroke);

        if (edge.Progress > 0)
        {
            stroke.Color = color;
            stroke.StrokeWidth = Lerp(theme.EdgeWidth, theme.ActiveEdgeWidth, edge.Emphasis);
            canvas.DrawLine(source, source + Scale(target - source, edge.Progress), stroke);
        }

        if (graph.Graph.Directed)
        {
            fill.Color = edge.Progress >= 1 ? color : theme.Edge;
            DrawArrowHead(canvas, target, direction, viewport.VertexRadius * 0.55f, fill);
        }
    }

    private static void DrawArrowHead(SKCanvas canvas, SKPoint tip, SKPoint direction, float size, SKPaint fill)
    {
        var normal = new SKPoint(-direction.Y, direction.X);
        SKPoint back = tip - Scale(direction, size);
        using var path = new SKPath();
        path.MoveTo(tip);
        path.LineTo(back + Scale(normal, size * 0.5f));
        path.LineTo(back - Scale(normal, size * 0.5f));
        path.Close();
        canvas.DrawPath(path, fill);
    }

    private void DrawWeight(SKCanvas canvas, CanvasManager graph, Edge edge, Viewport viewport, SKPaint fill, SKFont font)
    {
        if (edge.Definition.Weight is not double weight)
        {
            return;
        }

        string text = graph.Graph.Kind == GraphKind.CostNetwork && edge.Definition.Cost is double cost
            ? $"{Format(weight)} / {Format(cost)}"
            : Format(weight);
        SKPoint a = viewport.ToScreen(graph.Vertices[edge.From].Position);
        SKPoint b = viewport.ToScreen(graph.Vertices[edge.To].Position);
        var middle = new SKPoint((a.X + b.X) / 2, (a.Y + b.Y) / 2);

        float halfWidth = font.MeasureText(text) / 2 + 4;
        float halfHeight = font.Size * 0.7f;
        fill.Color = theme.Background.WithAlpha(220);
        canvas.DrawRoundRect(middle.X - halfWidth, middle.Y - halfHeight, 2 * halfWidth, 2 * halfHeight, 4, 4, fill);
        fill.Color = theme.WeightLabel;
        DrawCentered(canvas, text, middle, font, fill);
    }

    private void DrawVertex(SKCanvas canvas, Vertex vertex, Viewport viewport, SKPaint stroke, SKPaint fill, SKFont font)
    {
        SKPoint center = viewport.ToScreen(vertex.Position);
        float radius = viewport.VertexRadius * Lerp(1, theme.ActiveVertexScale, vertex.Emphasis);

        if (vertex.Emphasis > 0.01f)
        {
            using var glow = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, radius * 0.5f);
            fill.MaskFilter = glow;
            fill.Color = theme.Highlight.WithAlpha((byte)(140 * vertex.Emphasis));
            canvas.DrawCircle(center, radius * 1.25f, fill);
            fill.MaskFilter = null;
        }

        fill.Color = Mix(Mix(theme.VertexFill, theme.Accent, vertex.Fill), theme.Highlight, vertex.Emphasis * 0.5f);
        canvas.DrawCircle(center, radius, fill);

        stroke.Color = Mix(theme.VertexStroke, theme.Highlight, Math.Max(vertex.Fill * 0.6f, vertex.Emphasis));
        stroke.StrokeWidth = Lerp(1.5f, 3f, vertex.Emphasis);
        canvas.DrawCircle(center, radius, stroke);

        if (viewport.VertexRadius >= 8) // przy bardzo gęstych grafach etykiety tylko zaśmiecają rysunek
        {
            fill.Color = theme.Label;
            DrawCentered(canvas, vertex.Id.ToString(CultureInfo.InvariantCulture), center, font, fill);
        }
    }

    private static void DrawCentered(SKCanvas canvas, string text, SKPoint center, SKFont font, SKPaint paint) =>
        canvas.DrawText(text, center.X - font.MeasureText(text) / 2, center.Y + font.Size * 0.35f, font, paint);

    private static string Format(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;

    private static SKColor Mix(SKColor a, SKColor b, float t) => new(
        (byte)Lerp(a.Red, b.Red, t),
        (byte)Lerp(a.Green, b.Green, t),
        (byte)Lerp(a.Blue, b.Blue, t),
        (byte)Lerp(a.Alpha, b.Alpha, t));

    private static SKPoint Scale(SKPoint p, float s) => new(p.X * s, p.Y * s);

    private static SKPoint Normalize(SKPoint p)
    {
        float length = p.Length;
        return length < 1e-3f ? new SKPoint(1, 0) : new SKPoint(p.X / length, p.Y / length);
    }
}
