namespace AVGA.GraphVisControlLibrary;

public record VertexVisitedEvent : IGraphEvent
{
    public int V { get; private set; }
    public VertexVisitedEvent(int v)
    {
        V = v;
    }
    public void Apply(IGraphVisualizer visualizer)
    {
        visualizer.VisitVertex(V);
    }
}
