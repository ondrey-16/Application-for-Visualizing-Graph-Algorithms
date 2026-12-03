namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Traverses an edge.
/// </summary>
public record EdgeTraversedEvent : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public EdgeTraversedEvent(int u, int v)
    {
        U = u;
        V = v;
    }
    public void Apply(IGraphVisualizer visualizer)
    {
        visualizer.TraverseEdge(U, V);
    }
}
