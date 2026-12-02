namespace AVGA.GraphVisControlLibrary;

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
        visualizer.TraverseEdge(U, V);
    }
}
