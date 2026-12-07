using System.Numerics;
using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests;

/// <summary>
/// Małe grafy i obiekty pomocnicze używane w wielu testach.
/// </summary>
internal static class TestGraphs
{
    /// <summary>
    /// Ścieżka 0 – 1 – … – (n−1).
    /// </summary>
    public static VisGraph<Graph> Path(int vertexCount)
    {
        var graph = new Graph(vertexCount);
        for (int v = 1; v < vertexCount; v++)
        {
            graph.AddEdge(v - 1, v);
        }
        return new VisGraph<Graph>(graph);
    }

    /// <summary>
    /// Ścieżka skierowana 0 → 1 → … → (n−1).
    /// </summary>
    public static VisGraph<DirectedGraph> DirectedPath(int vertexCount)
    {
        var graph = new DirectedGraph(vertexCount);
        for (int v = 1; v < vertexCount; v++)
        {
            graph.AddEdge(v - 1, v);
        }
        return new VisGraph<DirectedGraph>(graph);
    }

    public static CanvasManager Canvas(IVisGraph graph) =>
        new(graph, Enumerable.Range(0, graph.VertexCount).Select(i => new Vector2(i / (float)graph.VertexCount, 0.5f)).ToArray());

    public static GraphSource Source(Func<IVisGraph> create) => new("test", create);

    public static GraphSource Example(string name) => ExampleGraphs.All.Single(g => g.Name == name);

    /// <summary>
    /// Kroki przejścia ścieżki 0 → 1 → …: odwiedzenie, krawędź, odwiedzenie, …
    /// </summary>
    public static IGraphEvent[] Walk(int vertexCount)
    {
        var events = new List<IGraphEvent> { new VertexVisitedEvent(0) };
        for (int v = 1; v < vertexCount; v++)
        {
            events.Add(new EdgeTraversedEvent(v - 1, v));
            events.Add(new VertexVisitedEvent(v));
        }
        return events.ToArray();
    }

    /// <summary>
    /// Stan rysunku po zastosowaniu zdarzeń od początku - wzorzec do porównań.
    /// </summary>
    public static CanvasSnapshot Replay(IVisGraph graph, IEnumerable<IGraphEvent> events)
    {
        var canvas = Canvas(graph);
        foreach (var graphEvent in events)
        {
            graphEvent.Apply(canvas);
        }
        return canvas.Snapshot();
    }
}

/// <summary>
/// Porównanie snapshotów po zawartości tablic (rekord porównuje tablice po referencji).
/// </summary>
internal sealed class SnapshotComparer : IEqualityComparer<CanvasSnapshot>
{
    public static SnapshotComparer Instance { get; } = new();

    public bool Equals(CanvasSnapshot? a, CanvasSnapshot? b) =>
        a is not null && b is not null
        && a.Vertices.SequenceEqual(b.Vertices)
        && a.Edges.SequenceEqual(b.Edges)
        && a.EdgeSources.SequenceEqual(b.EdgeSources);

    public int GetHashCode(CanvasSnapshot snapshot) => snapshot.Vertices.Length;
}
