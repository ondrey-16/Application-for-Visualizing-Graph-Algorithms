namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Class representing a directed graph.
/// </summary>
public class DirectedGraph : GraphBase
{
    /// <summary>
    /// Constructs an empty digraph reserved for V vertices.
    /// </summary>
    /// <param name="V">Count of vertices</param>
    public DirectedGraph(int V)
        : base(V)
    { }
    /// <summary>
    /// Constructs a digraph compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream</param>
    public DirectedGraph(Stream s)
        : base(s)
    { }

    public override int EdgeCount => _representation.EdgeCount;
    public override bool AddEdge(int u, int v) => _representation.AddEdge(u, v);
    public override bool RemoveEdge(int u, int v) => _representation.RemoveEdge(u, v);
    public override object Clone()
    {
        DirectedGraph cloned = new(VertexCount);
        cloned._representation = (DictionaryRepresentation)_representation.Clone();

        return cloned;
    }
}


/// <summary>
/// Class representing a directed weighted graph.
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public class DirectedGraph<T> : GraphBase<T>
{
    /// <summary>
    /// Constructs an empty weighted digraph reserved for V vertices.
    /// </summary>
    /// <param name="V">Count of vertices</param>
    public DirectedGraph(int V)
        : base(V)
    { }
    /// <summary>
    /// Constructs a weighted digraph compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream</param>/// <param name="weightReader">Function for weights proper parsing.</param>
    public DirectedGraph(Stream s, Func<List<string>, T>? weightReader = null)
        : base(s, weightReader)
    { }

    public override int EdgeCount => _representation.EdgeCount;
    public override bool AddEdge(int u, int v, T w) => _representation.AddEdge(u, v, w);
    public override bool RemoveEdge(int u, int v) => _representation.RemoveEdge(u, v);
    public override object Clone()
    {
        DirectedGraph<T> cloned = new(VertexCount);
        cloned._representation = (DictionaryRepresentation<T>)_representation.Clone();

        return cloned;
    }
}
