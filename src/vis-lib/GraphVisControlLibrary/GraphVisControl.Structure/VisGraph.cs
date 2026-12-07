using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public class VisGraph<G> : IGraphMethods, IGraphGetOutEdges, IVisGraph where G : GraphBase
{
    public readonly G Graph;
    private bool _activeEventInvoke = true;
    public event EventHandler<IGraphEvent>? GraphEvent;
    public int EdgeCount => Graph.EdgeCount;
    public int VertexCount => Graph.VertexCount;
    public IGraphMethods InnerGraph => Graph;

    public VisGraph(G graph)
    {
        Graph = graph;
    }
    public bool AddEdge(int u, int v)
    {
        bool ifAdded = Graph.AddEdge(u, v);
        if (ifAdded)
        {
            InvokeEvent(new EdgeAddedEvent(u, v));
        }
        return ifAdded;
    }

    public bool RemoveEdge(int u, int v)
    {
        bool ifRemoved = Graph.RemoveEdge(u, v);
        if (ifRemoved)
        {
            InvokeEvent(new EdgeRemovedEvent(u, v));
        }
        return ifRemoved;
    }
    public int GetInDegree(int v) => Graph.GetInDegree(v);
    public int GetOutDegree(int v) => Graph.GetOutDegree(v);
    public IEnumerable<int> GetNeighbours(int v) => Graph.GetNeighbours(v);
    public bool HasEdge(int u, int v) => Graph.HasEdge(u, v);
    public IEnumerable<Edge> GetOutEdges(int v) => Graph.GetOutEdges(v);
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
    public void Start()
    {
        _activeEventInvoke = true;
    }
    public void Stop()
    {
        _activeEventInvoke = false;
    }
}

public class VisGraph<G, T> : IWeightedGraphMethods<T>, IGraphGetOutEdges<T>, IVisGraph<T> where G : GraphBase<T>
{
    public readonly G Graph;
    private bool _activeEventInvoke = true;
    public event EventHandler<IGraphEvent>? GraphEvent;
    public int EdgeCount => Graph.EdgeCount;
    public int VertexCount => Graph.VertexCount;
    public IGraphMethods InnerGraph => Graph;

    public VisGraph(G graph)
    {
        Graph = graph;
    }
    public bool AddEdge(int u, int v, T w)
    {
        bool ifAdded = Graph.AddEdge(u, v, w);
        if (ifAdded)
        {
            InvokeEvent(new WeightedEdgeAddedEvent<T>(u, v, w));
        }
        return ifAdded;
    }

    public bool RemoveEdge(int u, int v)
    {
        bool ifRemoved = Graph.RemoveEdge(u, v);
        if (ifRemoved)
        {
            InvokeEvent(new EdgeRemovedEvent(u, v));
        }
        return ifRemoved;
    }
    public int GetInDegree(int v) => Graph.GetInDegree(v);
    public int GetOutDegree(int v) => Graph.GetOutDegree(v);
    public IEnumerable<int> GetNeighbours(int v) => Graph.GetNeighbours(v);
    public T GetEdgeWeight(int u, int v) => Graph.GetEdgeWeight(u, v);

    public void SetEdgeWeight(int u, int v, T w)
    {
        Graph.SetEdgeWeight(u, v, w);
        InvokeEvent(new EdgeWeightModified<T>(u, v, w));
    }
    public bool HasEdge(int u, int v) => Graph.HasEdge(u, v);
    public IEnumerable<Edge<T>> GetOutEdges(int v) => Graph.GetOutEdges(v);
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
    public void ModifyEdge(int u, int v, T w) => InvokeEvent(new EdgeWeightModified<T>(u, v, w));
    public void Start()
    {
        _activeEventInvoke = true;
    }
    public void Stop()
    {
        _activeEventInvoke = false;
    }
}
