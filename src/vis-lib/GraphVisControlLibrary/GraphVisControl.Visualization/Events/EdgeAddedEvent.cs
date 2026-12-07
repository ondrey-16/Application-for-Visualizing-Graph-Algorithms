namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Adds an edge.
/// </summary>
public record EdgeAddedEvent : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public EdgeAddedEvent(int u, int v)
    {
        U = u;
        V = v;
    }

    public void Apply(IGraphVisualizer visualizer)
    {

    }
}

/// <summary>
/// Adds an edge.
/// </summary>
public record WeightedEdgeAddedEvent<T> : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public T W { get; private set; }
    public WeightedEdgeAddedEvent(int u, int v, T w)
    {
        U = u;
        V = v;
        W = w;
    }

    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
