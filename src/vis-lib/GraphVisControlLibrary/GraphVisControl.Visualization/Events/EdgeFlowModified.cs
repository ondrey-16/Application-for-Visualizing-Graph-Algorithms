namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Modifies edge flow.
/// </summary>
public record EdgeFlowModified<T> : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public T W { get; private set; }
    public EdgeFlowModified(int u, int v, T w)
    {
        U = u;
        V = v;
        W = w;
    }
    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
