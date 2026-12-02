namespace AVGA.GraphVisControlLibrary;

public record OptimalEdgeFoundEvent : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public OptimalEdgeFoundEvent(int u, int v)
    {
        U = u;
        V = v;
    }

    public void Apply(IGraphVisualizer visualizer)
    {
        throw new NotImplementedException();
    }
}
