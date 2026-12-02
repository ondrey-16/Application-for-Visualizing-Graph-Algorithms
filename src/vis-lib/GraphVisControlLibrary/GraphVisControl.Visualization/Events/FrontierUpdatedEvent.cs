namespace AVGA.GraphVisControlLibrary;

public record FrontierUpdatedEvent : IGraphEvent
{
    public int Source { get; private set; }
    public int V { get; private set; }
    public FrontierUpdatedEvent(int source, int v)
    {
        Source = source;
        V = v;
    }

    public void Apply(IGraphVisualizer visualizer)
    {
        throw new NotImplementedException();
    }
}
