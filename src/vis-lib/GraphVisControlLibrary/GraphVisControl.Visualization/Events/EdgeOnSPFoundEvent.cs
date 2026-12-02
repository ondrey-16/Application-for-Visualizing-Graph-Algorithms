namespace AVGA.GraphVisControlLibrary;

public record EdgeOnSPFoundEvent : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public EdgeOnSPFoundEvent(int u, int v)
    {
        U = u;
        V = v;
    }

    public void Apply(IGraphVisualizer visualizer)
    {
        throw new NotImplementedException();
    }
}
