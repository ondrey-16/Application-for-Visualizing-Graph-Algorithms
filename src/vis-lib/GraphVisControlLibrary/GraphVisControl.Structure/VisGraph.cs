using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// A visualization decorator for graphs objects.
/// </summary>
/// <typeparam name="G">Type of a decorated graph object inheriting from GraphBase class.</typeparam>
public class VisGraph<G> : VisGraphBase<G>, IVisUnweightedGraph where G : GraphBase
{
    public VisGraph(G graph) : base(graph)
    { }
    public bool AddEdge(int u, int v)
    {
        bool ifAdded = Graph.AddEdge(u, v);
        if (ifAdded)
        {
            InvokeEvent(new EdgeAddedEvent(u, v));
        }
        return ifAdded;
    }
    public IEnumerable<Edge> GetOutEdges(int v) => Graph.GetOutEdges(v);
}

/// <summary>
/// A decorator for graphs objects.
/// </summary>
/// <typeparam name="G">Type of a decorated graph object inheriting from GraphBase&lt;T&gt; class.</typeparam>
/// <typeparam name="T">Type of weights values.</typeparam>
public class VisGraph<G, T> : VisGraphBase<G>, IVisWeightedGraph<T> where G : GraphBase<T>
{
    public VisGraph(G graph) : base(graph)
    { }
    public bool AddEdge(int u, int v, T w)
    {
        bool ifAdded = Graph.AddEdge(u, v, w);
        if (ifAdded)
        {
            InvokeEvent(new WeightedEdgeAddedEvent<T>(u, v, w));
        }
        return ifAdded;
    }
    public T GetEdgeWeight(int u, int v) => Graph.GetEdgeWeight(u, v);
    public void SetEdgeWeight(int u, int v, T w)
    {
        Graph.SetEdgeWeight(u, v, w);
        InvokeEvent(new EdgeWeightModified<T>(u, v, w));
    }
    public IEnumerable<Edge<T>> GetOutEdges(int v) => Graph.GetOutEdges(v);
    public void ModifyEdge(int u, int v, T w) => InvokeEvent(new EdgeWeightModified<T>(u, v, w));
}
