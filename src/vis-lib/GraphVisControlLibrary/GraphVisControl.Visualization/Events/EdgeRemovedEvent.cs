namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Removes an edge.
/// </summary>
public record EdgeRemovedEvent : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public EdgeRemovedEvent(int u, int v)
    {
        U = u;
        V = v;
    }

    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
