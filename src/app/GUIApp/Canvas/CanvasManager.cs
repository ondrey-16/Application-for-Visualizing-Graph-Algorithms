using System.Numerics;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;

namespace GUIApp.Visualization;

/// <summary>
/// Pełny stan logiczny rysunku. Pozycji nie zapisujemy - przeciągnięte wierzchołki zostają na miejscu przy przewijaniu.
/// </summary>
public sealed record CanvasSnapshot(
    ElementState[] Vertices, ElementState[] Edges, int[] EdgeSources, int ActiveVertex, int ActiveEdge);

/// <summary>
/// Model rysunku grafu: obiekty wierzchołków i krawędzi pamiętające swój stan. Jako <see cref="IGraphVisualizer"/>
/// przyjmuje zdarzenia biblioteki. Rysowanie odbywa się w wątku renderującym Avalonii, dlatego zmiany i odczyt
/// chroni <see cref="SyncRoot"/>.
/// </summary>
public class CanvasManager : IGraphVisualizer
{
    private readonly Vertex[] _vertices;
    private readonly Edge[] _edges;
    private readonly Dictionary<(int, int), int> _edgeIndex = new();
    private int _activeVertex = -1;
    private int _activeEdge = -1;
    private bool _dirty = true;

    public CanvasManager(GraphDefinition graph, IReadOnlyList<Vector2> positions)
    {
        Graph = graph;
        _vertices = positions.Select((position, i) => new Vertex(i, position)).ToArray();
        _edges = graph.Edges.Select((edge, i) => new Edge(i, edge)).ToArray();

        foreach (var edge in _edges)
        {
            _edgeIndex.TryAdd((edge.From, edge.To), edge.Id);
            if (!graph.Directed)
            {
                _edgeIndex.TryAdd((edge.To, edge.From), edge.Id);
            }
        }
    }

    public Lock SyncRoot { get; } = new();
    public GraphDefinition Graph { get; }
    public IReadOnlyList<Vertex> Vertices => _vertices;
    public IReadOnlyList<Edge> Edges => _edges;

    // ---------- IGraphVisualizer: operacje semantyczne ----------

    public void VisitVertex(int v)
    {
        if ((uint)v >= (uint)_vertices.Length)
        {
            return;
        }

        lock (SyncRoot)
        {
            DemoteActive();
            _vertices[v].State = ElementState.Active;
            _activeVertex = v;
        }
    }

    public void TraverseEdge(int u, int v)
    {
        if (!_edgeIndex.TryGetValue((u, v), out int index))
        {
            return;
        }

        lock (SyncRoot)
        {
            DemoteActive();
            _edges[index].State = ElementState.Active;
            _edges[index].Source = u;
            _activeEdge = index;
        }
    }

    /// <summary>
    /// Wyróżniony jest tylko element bieżącego kroku; poprzedni zostaje oznaczony jako odwiedzony.
    /// </summary>
    private void DemoteActive()
    {
        if (_activeVertex >= 0)
        {
            _vertices[_activeVertex].State = ElementState.Visited;
        }
        if (_activeEdge >= 0)
        {
            _edges[_activeEdge].State = ElementState.Visited;
        }
        _activeVertex = -1;
        _activeEdge = -1;
    }

    // ---------- układ i interakcja ----------

    public void MoveVertex(int v, Vector2 position)
    {
        lock (SyncRoot)
        {
            _vertices[v].Position = Vector2.Clamp(position, Vector2.Zero, Vector2.One);
            _dirty = true;
        }
    }

    public void ApplyLayout(IReadOnlyList<Vector2> positions)
    {
        lock (SyncRoot)
        {
            for (int i = 0; i < _vertices.Length; i++)
            {
                _vertices[i].Position = positions[i];
            }
            _dirty = true;
        }
    }

    /// <summary>
    /// Nowy rysunek tego samego grafu w stanie początkowym (np. do liczenia snapshotów poza widokiem).
    /// </summary>
    public CanvasManager CreateIdleCopy() => new(Graph, Positions());

    public Vector2[] Positions()
    {
        lock (SyncRoot)
        {
            return _vertices.Select(v => v.Position).ToArray();
        }
    }

    /// <summary>
    /// Wierzchołek pod punktem (w przestrzeni wirtualnej) albo -1. Sprawdza od ostatnio narysowanego.
    /// </summary>
    public int HitTest(Vector2 point, float radius)
    {
        lock (SyncRoot)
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

    // ---------- snapshoty ----------

    public CanvasSnapshot Snapshot()
    {
        lock (SyncRoot)
        {
            return new CanvasSnapshot(
                _vertices.Select(v => v.State).ToArray(),
                _edges.Select(e => e.State).ToArray(),
                _edges.Select(e => e.Source).ToArray(),
                _activeVertex,
                _activeEdge);
        }
    }

    public void Restore(CanvasSnapshot snapshot)
    {
        lock (SyncRoot)
        {
            for (int i = 0; i < _vertices.Length; i++)
            {
                _vertices[i].State = snapshot.Vertices[i];
            }
            for (int i = 0; i < _edges.Length; i++)
            {
                _edges[i].State = snapshot.Edges[i];
                _edges[i].Source = snapshot.EdgeSources[i];
            }
            _activeVertex = snapshot.ActiveVertex;
            _activeEdge = snapshot.ActiveEdge;
            _dirty = true;
        }
    }

    // ---------- animacja ----------

    /// <summary>
    /// Przesuwa animacje o dt sekund. Zwraca true, jeśli trzeba przerysować.
    /// </summary>
    public bool Update(float dt)
    {
        lock (SyncRoot)
        {
            bool changed = _dirty;
            _dirty = false;
            foreach (var vertex in _vertices)
            {
                changed |= vertex.Update(dt);
            }
            foreach (var edge in _edges)
            {
                changed |= edge.Update(dt);
            }
            return changed;
        }
    }

    /// <summary>
    /// Ustawia wartości animowane od razu na docelowe (po dużym skoku w czasie).
    /// </summary>
    public void SnapVisuals()
    {
        lock (SyncRoot)
        {
            foreach (var vertex in _vertices)
            {
                vertex.Snap();
            }
            foreach (var edge in _edges)
            {
                edge.Snap();
            }
            _dirty = true;
        }
    }
}
