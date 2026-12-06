namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Abstract class for unweighted graphs objects.
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public abstract class GraphBase : IGraphMethods, IGraphWithEvent, IVisualGraph
{
    /// <summary>
    /// A graph representation based on a adjacency dictionary.
    /// </summary>
    protected DictionaryRepresentation _representation;
    protected bool _activeEventInvoke = true;
    public event EventHandler<IGraphEvent>? GraphEvent;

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

    /// <summary>
    /// Adds a new edge from vertex u to v.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <returns>A state if the edge was added properly</returns>
    public abstract bool AddEdge(int u, int v);
    public abstract bool RemoveEdge(int u, int v);
    public abstract object Clone();

    public int VertexCount => _representation.VertexCount;
    public int GetInDegree(int v) => _representation.GetInDegree(v);
    public int GetOutDegree(int v) => _representation.GetOutDegree(v);
    public IEnumerable<int> GetNeighbours(int v) => _representation.GetNeighbours(v);

    /// <summary>
    /// Returns a collection of edges which start from vertex v.
    /// </summary>
    /// <param name="v">Start of the edges.</param>
    public IEnumerable<Edge> GetOutEdges(int v) => _representation.GetOutEdges(v);
    public bool HasEdge(int u, int v) => _representation.HasEdge(u, v);

    /// <summary>
    /// Invokes an event and sends a proper IGraphEvent object, if is active. 
    /// </summary>
    /// <param name="graphEvent">IGraphEvent object containing proper data for visualization.</param>
    protected void InvokeEvent(IGraphEvent graphEvent)
    {
        if (_activeEventInvoke)
        {
            GraphEvent?.Invoke(this, graphEvent);
        }
    }

    public void VisitVertex(int v) => InvokeEvent(new VertexVisitedEvent(v));
    public void TraverseEdge(int u, int v) => InvokeEvent(new EdgeTraversedEvent(u, v));
    public void MarkCurrentVertex(int v) => InvokeEvent(new VertexCurrentEvent(v));
    public void MarkCurrentVertexPair(int u, int v) => InvokeEvent(new VertexPairCurrentEvent(u, v));
    public void UpdateFrontierVertex(int source, int v) => InvokeEvent(new FrontierUpdatedEvent(source, v));
    public void MarkEdge(int u, int v) => InvokeEvent(new EdgeMarkedEvent(u, v));
    public void MarkPath(IEnumerable<int> vertices) => InvokeEvent(new PathMarkedEvent(vertices));
    public void ModifyEdge(int u, int v) => InvokeEvent(new EdgeWeightModified(u, v));

    public void Start()
    {
        _activeEventInvoke = true;
    }

    public void Stop()
    {
        _activeEventInvoke = false;
    }
}


/// <summary>
/// Abstract class for weighted graphs objects.
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public abstract class GraphBase<T> : IWeightedGraphMethods<T>, IGraphWithEvent, IVisualGraph
{
    /// <summary>
    /// A graph representation based on a adjacency dictionary.
    /// </summary>
    protected DictionaryRepresentation<T> _representation;
    protected bool _activeEventInvoke = true;
    public event EventHandler<IGraphEvent>? GraphEvent;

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

    /// <summary>
    /// Adds a new edge from vertex u to v.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <returns>A state if the edge was added properly</returns>
    public abstract bool AddEdge(int u, int v, T w);
    public abstract bool RemoveEdge(int u, int v);
    public abstract object Clone();

    public int VertexCount => _representation.VertexCount;
    public int GetInDegree(int v) => _representation.GetInDegree(v);
    public int GetOutDegree(int v) => _representation.GetOutDegree(v);
    public IEnumerable<int> GetNeighbours(int v) => _representation.GetNeighbours(v);
    public bool HasEdge(int u, int v) => _representation.HasEdge(u, v);

    /// <summary>
    /// Returns a collection of edges which start from vertex v.
    /// </summary>
    /// <param name="v">Start of the edges.</param>
    public IEnumerable<Edge<T>> GetOutEdges(int v) => _representation.GetOutEdges(v);
    public T GetEdgeWeight(int u, int v) => _representation.GetEdgeWeight(u, v);
    public void SetEdgeWeight(int u, int v, T w) => _representation.SetEdgeWeight(u, v, w);

    /// <summary>
    /// Invokes an event and sends a proper IGraphEvent object, if is active. 
    /// </summary>
    /// <param name="graphEvent">IGraphEvent object containing proper data for visualization.</param>
    protected void InvokeEvent(IGraphEvent graphEvent)
    {
        if (_activeEventInvoke)
        {
            GraphEvent?.Invoke(this, graphEvent);
        }
    }

    public void VisitVertex(int v) => InvokeEvent(new VertexVisitedEvent(v));
    public void TraverseEdge(int u, int v) => InvokeEvent(new EdgeTraversedEvent(u, v));
    public void MarkCurrentVertex(int v) => InvokeEvent(new VertexCurrentEvent(v));
    public void MarkCurrentVertexPair(int u, int v) => InvokeEvent(new VertexPairCurrentEvent(u, v));
    public void UpdateFrontierVertex(int source, int v) => InvokeEvent(new FrontierUpdatedEvent(source, v));
    public void MarkEdge(int u, int v) => InvokeEvent(new EdgeMarkedEvent(u, v));
    public void MarkPath(IEnumerable<int> vertices) => InvokeEvent(new PathMarkedEvent(vertices));
    public void ModifyEdge(int u, int v) => InvokeEvent(new EdgeWeightModified(u, v));

    public void Start()
    {
        _activeEventInvoke = true;
    }

    public void Stop()
    {
        _activeEventInvoke = false;
    }
}
