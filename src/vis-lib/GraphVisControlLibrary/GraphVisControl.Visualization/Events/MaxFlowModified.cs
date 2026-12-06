namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Modifies max flow.
/// </summary>
public record MaxFlowModified<T> : IGraphEvent
{
    public T Flow { get; private set; }
    public MaxFlowModified(T flow)
    {
        Flow = flow;
    }
    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
