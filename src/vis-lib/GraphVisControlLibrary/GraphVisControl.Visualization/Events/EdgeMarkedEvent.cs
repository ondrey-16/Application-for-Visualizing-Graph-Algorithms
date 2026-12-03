namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Marks an edge which was previously relaxed.
/// </summary>
public record EdgeMarkedEvent : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public EdgeMarkedEvent(int u, int v)
    {
        U = u;
        V = v;
    }

    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
