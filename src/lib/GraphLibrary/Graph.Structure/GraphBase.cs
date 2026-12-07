namespace AVGA.GraphLibrary;

/// <summary>
/// Abstract class for unweighted graphs objects.
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public abstract class GraphBase : IGraphMethods, IGraphGetOutEdges
{
    /// <summary>
    /// A graph representation based on a adjacency dictionary.
    /// </summary>
    protected DictionaryRepresentation _representation;

    /// <summary>
    /// Constructs an empty graph reserved for V vertices.
    /// </summary>
    /// <param name="V">Count of vertices.</param>
    public GraphBase(int V)
    {
        _representation = new DictionaryRepresentation(V);
    }
    /// <summary>
    /// Constructs a graph compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream</param>
    public GraphBase(Stream s)
    {
        _representation = new DictionaryRepresentation(s);
    }

    public abstract int EdgeCount { get; }
    public abstract bool AddEdge(int u, int v);
    public abstract bool RemoveEdge(int u, int v);
    public abstract object Clone();

    public int VertexCount => _representation.VertexCount;
    public int GetInDegree(int v) => _representation.GetInDegree(v);
    public int GetOutDegree(int v) => _representation.GetOutDegree(v);
    public IEnumerable<int> GetNeighbours(int v) => _representation.GetNeighbours(v);
    public IEnumerable<Edge> GetOutEdges(int v) => _representation.GetOutEdges(v);
    public bool HasEdge(int u, int v) => _representation.HasEdge(u, v);
}


/// <summary>
/// Abstract class for weighted graphs objects.
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public abstract class GraphBase<T> : IWeightedGraphMethods<T>, IGraphGetOutEdges<T>
{
    /// <summary>
    /// A graph representation based on a adjacency dictionary.
    /// </summary>
    protected DictionaryRepresentation<T> _representation;

    /// <summary>
    /// Constructs a weighted graph reserved for V vertices.
    /// </summary>
    /// <param name="V">Count of vertices.</param>
    public GraphBase(int V)
    {
        _representation = new DictionaryRepresentation<T>(V);
    }
    /// <summary>
    /// Constructs a weighted graph compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream</param>
    /// <param name="weightReader">Function for weights proper parsing.</param>
    public GraphBase(Stream s, Func<List<string>, T>? weightReader = null)
    {
        _representation = new DictionaryRepresentation<T>(s,
            (weightReader is not null) ? weightReader : WeightReader<T>.Read);
    }

    public abstract int EdgeCount { get; }
    public abstract bool AddEdge(int u, int v, T w);
    public abstract bool RemoveEdge(int u, int v);
    public abstract object Clone();

    public int VertexCount => _representation.VertexCount;
    public int GetInDegree(int v) => _representation.GetInDegree(v);
    public int GetOutDegree(int v) => _representation.GetOutDegree(v);
    public IEnumerable<int> GetNeighbours(int v) => _representation.GetNeighbours(v);
    public bool HasEdge(int u, int v) => _representation.HasEdge(u, v);
    public IEnumerable<Edge<T>> GetOutEdges(int v) => _representation.GetOutEdges(v);
    public T GetEdgeWeight(int u, int v) => _representation.GetEdgeWeight(u, v);
    public void SetEdgeWeight(int u, int v, T w) => _representation.SetEdgeWeight(u, v, w);
}
