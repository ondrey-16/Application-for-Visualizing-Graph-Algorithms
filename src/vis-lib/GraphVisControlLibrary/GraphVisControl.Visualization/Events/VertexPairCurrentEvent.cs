namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Marks a currently operated pair of vertices.
/// </summary>
public record VertexPairCurrentEvent : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public VertexPairCurrentEvent(int u, int v)
    {
        U = u;
        V = v;
    }
    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
