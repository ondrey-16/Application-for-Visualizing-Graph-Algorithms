namespace AVGA.GraphLibrary;

/// <summary>
/// Class representing a basic graph.
/// </summary>
public class Graph : GraphBase
{
    /// <summary>
    /// Constructs an empty basic graph reserved for V vertices..
    /// </summary>
    /// <param name="V">Count of vertices</param>
    public Graph(int V)
        : base(V)
    { }
    /// <summary>
    /// Constructs a basic graph compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream</param>
    public Graph(Stream s)
        : base(s)
    {
        List<(int, int)> allEdges = new();
        foreach (var u in _representation.Representation.Keys)
        {
            foreach (var v in _representation.Representation[u])
            {
                allEdges.Add((u, v));
            }
        }

        foreach ((int u, int v) in allEdges)
        {
            if (!_representation.AddEdge(v, u))
            {
                throw new DuplicatedEdgeException(v, u);
            }
        }
    }

    public override int EdgeCount => _representation.EdgeCount / 2;

    public override bool AddEdge(int u, int v)
    {
        if (_representation.AddEdge(u, v))
        {
            return _representation.AddEdge(v, u);
        }
        return false;
    }

    public override bool RemoveEdge(int u, int v)
    {
        if (_representation.RemoveEdge(u, v))
        {
            return _representation.RemoveEdge(v, u);
        }
        return false;
    }

    public override object Clone()
    {
        Graph cloned = new(VertexCount);
        cloned._representation = (DictionaryRepresentation)_representation.Clone();

        return cloned;
    }
}


/// <summary>
/// Class representing a weighted basic graph.
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public class Graph<T> : GraphBase<T>
{
    /// <summary>
    /// Constructs an empty basic weighted graph reserved for V vertices..
    /// </summary>
    /// <param name="V">Count of vertices</param>
    public Graph(int V)
        : base(V)
    { }
    /// <summary>
    /// Constructs a basic weighted graph compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream</param>
    /// <param name="weightReader">Function for weights proper parsing.</param>
    public Graph(Stream s, Func<List<string>, T>? weightReader = null)
        : base(s, weightReader)
    {
        List<(int, int, T)> allEdges = new();
        foreach (var u in _representation.Representation.Keys)
        {
            foreach ((int v, T w) in _representation.Representation[u])
            {
                allEdges.Add((u, v, w));
            }
        }

        foreach ((int u, int v, T w) in allEdges)
        {
            if (!_representation.AddEdge(v, u, w))
            {
                throw new DuplicatedEdgeException(v, u);
            }
        }
    }

    public override int EdgeCount => _representation.EdgeCount / 2;

    public override bool AddEdge(int u, int v, T w)
    {
        if (_representation.AddEdge(u, v, w))
        {
            return _representation.AddEdge(v, u, w);
        }
        return false;
    }

    public override bool RemoveEdge(int u, int v)
    {
        if (_representation.RemoveEdge(u, v))
        {
            return _representation.RemoveEdge(v, u);
        }
        return false;
    }

    public override void SetEdgeWeight(int u, int v, T w)
    {
        base.SetEdgeWeight(u, v, w);
        _representation.SetEdgeWeight(v, u, w);
    }

    public override object Clone()
    {
        Graph<T> cloned = new(VertexCount);
        cloned._representation = (DictionaryRepresentation<T>)_representation.Clone();

        return cloned;
    }
}
