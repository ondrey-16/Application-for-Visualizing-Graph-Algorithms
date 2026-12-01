using System.Numerics;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;

namespace GUIApp.Visualization;

/// <summary>
/// Stan logiczny rysunku: oznaczenia wierzchołków i krawędzi oraz kierunek przejścia krawędzi.
/// </summary>
public sealed record CanvasSnapshot(Mark[] Vertices, Mark[] Edges, int[] EdgeSources);

/// <summary>
/// Model rysunku grafu. Jako <see cref="IGraphVisualizer"/> zamienia zdarzenia biblioteki na oznaczenia elementów.
/// Animacja nie jest tu liczona klatka po klatce: <see cref="AnimateFrom"/> zapamiętuje, co się zmieniło i kiedy,
/// a renderer wylicza z tego wygląd. Używany wyłącznie w wątku UI.
/// </summary>
public sealed class CanvasManager : IGraphVisualizer
{
    private readonly Vertex[] _vertices;
    private readonly Edge[] _edges;
    private readonly Dictionary<(int, int), Edge> _edgeIndex = new();
    private readonly List<CanvasElement> _current = new();
    private readonly List<CanvasElement> _path = new();
    private double _lastTransition = double.NegativeInfinity;

    /// <summary>
    /// Rysunek grafu biblioteki w podanym układzie.
    /// </summary>
    public CanvasManager(IVisualGraph graph, IReadOnlyList<Vector2> positions)
        : this(positions, LibraryGraphs.Edges(graph), LibraryGraphs.IsDirected(graph))
    {
    }

    public CanvasManager(IReadOnlyList<Vector2> positions, IEnumerable<(int From, int To, string? Label)> edges, bool directed)
    {
        Directed = directed;
        _vertices = positions.Select((position, i) => new Vertex(i, position)).ToArray();
        _edges = edges.Select(e => new Edge(e.From, e.To, e.Label)).ToArray();
        foreach (var edge in _edges)
        {
            _edgeIndex.TryAdd((edge.From, edge.To), edge);
            if (!directed)
            {
                _edgeIndex.TryAdd((edge.To, edge.From), edge);
            }
        }
    }

    public bool Directed { get; }
    public IReadOnlyList<Vertex> Vertices => _vertices;
    public IReadOnlyList<Edge> Edges => _edges;

    /// <summary>
    /// Zegar rysunku w sekundach (przesuwany przez widok co klatkę).
    /// </summary>
    public double Time { get; private set; }

    /// <summary>
    /// Czas trwania przejścia elementu między wyglądami.
    /// </summary>
    public double TransitionSeconds { get; set; } = 0.35;

    /// <summary>
    /// Rośnie przy każdej widocznej zmianie - widok przerysowuje się tylko wtedy, gdy się zmienił.
    /// </summary>
    public int Version { get; private set; }

    public bool IsAnimating => Time - _lastTransition < TransitionSeconds;

    // ---------- IGraphVisualizer ----------

    public void VisitVertex(int v)
    {
        if ((uint)v < (uint)_vertices.Length)
        {
            ClearCurrent();
            AddMarks(_vertices[v], Mark.Visited | Mark.Current);
        }
    }

    /// <summary>
    /// Krawędź prowadząca do nieodwiedzonego wierzchołka to krawędź drzewa przeszukiwania (<see cref="Mark.Visited"/>);
    /// do odwiedzonego - tylko sprawdzona (<see cref="Mark.Examined"/>).
    /// </summary>
    public void TraverseEdge(int u, int v)
    {
        if (!_edgeIndex.TryGetValue((u, v), out var edge))
        {
            return;
        }

        bool discovers = !_vertices[v].Marks.HasFlag(Mark.Visited);
        ClearCurrent();
        edge.Source = u;
        AddMarks(edge, (discovers ? Mark.Visited : Mark.Examined) | Mark.Current);
    }

    public void MarkPath(IReadOnlyList<int> vertices)
    {
        ClearCurrent();
        foreach (var element in _path)
        {
            element.Marks &= ~Mark.Path;
        }
        _path.Clear();

        for (int i = 0; i < vertices.Count; i++)
        {
            if ((uint)vertices[i] >= (uint)_vertices.Length)
            {
                continue;
            }
            AddMarks(_vertices[vertices[i]], Mark.Path);
            if (i > 0 && _edgeIndex.TryGetValue((vertices[i - 1], vertices[i]), out var edge))
            {
                edge.Source = vertices[i - 1];
                AddMarks(edge, Mark.Path);
            }
        }
    }

    private void AddMarks(CanvasElement element, Mark marks)
    {
        element.Marks |= marks;
        if (marks.HasFlag(Mark.Current))
        {
            _current.Add(element);
        }
        if (marks.HasFlag(Mark.Path))
        {
            _path.Add(element);
        }
    }

    private void ClearCurrent()
    {
        foreach (var element in _current)
        {
            element.Marks &= ~Mark.Current;
        }
        _current.Clear();
    }

    // ---------- snapshoty i animacja ----------

    public CanvasSnapshot Snapshot() => new(
        _vertices.Select(v => v.Marks).ToArray(),
        _edges.Select(e => e.Marks).ToArray(),
        _edges.Select(e => e.Source).ToArray());

    public void Restore(CanvasSnapshot snapshot)
    {
        for (int i = 0; i < _vertices.Length; i++)
        {
            _vertices[i].Marks = snapshot.Vertices[i];
        }
        for (int i = 0; i < _edges.Length; i++)
        {
            _edges[i].Marks = snapshot.Edges[i];
            _edges[i].Source = snapshot.EdgeSources[i];
        }

        _current.Clear();
        _path.Clear();
        foreach (var element in _vertices.Concat<CanvasElement>(_edges))
        {
            if (element.Marks.HasFlag(Mark.Current))
            {
                _current.Add(element);
            }
            if (element.Marks.HasFlag(Mark.Path))
            {
                _path.Add(element);
            }
        }
    }

    /// <summary>
    /// Rozpoczyna przejścia elementów, których oznaczenia różnią się od stanu <paramref name="before"/>.
    /// </summary>
    public void AnimateFrom(CanvasSnapshot before)
    {
        for (int i = 0; i < _vertices.Length; i++)
        {
            BeginTransition(_vertices[i], before.Vertices[i]);
        }
        for (int i = 0; i < _edges.Length; i++)
        {
            BeginTransition(_edges[i], before.Edges[i]);
        }
    }

    private void BeginTransition(CanvasElement element, Mark previous)
    {
        if (element.Marks != previous)
        {
            element.PreviousMarks = previous;
            element.ChangedAt = Time;
            _lastTransition = Time;
            Version++;
        }
    }

    public void Advance(double seconds) => Time += seconds;

    public CanvasFrame CaptureFrame() => new(
        _vertices.Select(v => new VertexFrame(v.Id, v.Position, v.PreviousMarks, v.Marks, Progress(v))).ToArray(),
        _edges.Select(e => new EdgeFrame(e.Source, e.Target, e.Label, e.PreviousMarks, e.Marks, Progress(e))).ToArray(),
        Directed);

    private float Progress(CanvasElement element) =>
        (float)Math.Clamp((Time - element.ChangedAt) / TransitionSeconds, 0, 1);

    // ---------- układ i interakcja ----------

    /// <summary>
    /// Ten sam graf w stanie początkowym (np. do liczenia snapshotów poza widokiem).
    /// </summary>
    public CanvasManager CreateIdleCopy() => new(Positions(), _edges.Select(e => (e.From, e.To, e.Label)), Directed);

    public Vector2[] Positions() => _vertices.Select(v => v.Position).ToArray();

    public void MoveVertex(int v, Vector2 position)
    {
        _vertices[v].Position = Vector2.Clamp(position, Vector2.Zero, Vector2.One);
        Version++;
    }

    public void ApplyLayout(IReadOnlyList<Vector2> positions)
    {
        for (int i = 0; i < _vertices.Length; i++)
        {
            _vertices[i].Position = positions[i];
        }
        Version++;
    }

    /// <summary>
    /// Wierzchołek pod punktem (w przestrzeni wirtualnej) albo -1. Sprawdza od ostatnio narysowanego.
    /// </summary>
    public int HitTest(Vector2 point, float radius)
    {
        for (int i = _vertices.Length - 1; i >= 0; i--)
        {
            if (Vector2.DistanceSquared(_vertices[i].Position, point) <= radius * radius)
            {
                return i;
            }
        }
        return -1;
    }
}
