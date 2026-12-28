using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Abstract class for IGraphMethods objects decorators with additional methods for a proper visualization process and special events invocation.
/// </summary>
/// <typeparam name="G">Type of decorated object.</typeparam>
public abstract class VisGraphBase<G> : IVisGraph
    where G : IGraphMethods
{
    public readonly G Graph;
    private bool _activeEventInvoke = true;
    public event EventHandler<IGraphEvent>? GraphEvent;
    public int EdgeCount => Graph.EdgeCount;
    public int VertexCount => Graph.VertexCount;
    public IGraphMethods InnerGraph => Graph;

    protected VisGraphBase(G graph)
    {
        Graph = graph;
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

    /// <summary>
    /// If events invocation is active, stream event's object.
    /// </summary>
    /// <param name="graphEvent">An object representing an event to invoke.</param>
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
