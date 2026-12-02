namespace AVGA.GraphVisControlLibrary;

public record VertexCurrentEvent : IGraphEvent
{
    public int V { get; private set; }
    public VertexCurrentEvent(int v)
    {
        V = v;
    }

    public void Apply(IGraphVisualizer visualizer)
    {
        throw new NotImplementedException();
    }
}
