namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Modifies edge weight.
/// </summary>
public record EdgeWeightModified<T> : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public T W { get; private set; }
    public EdgeWeightModified(int u, int v, T w)
    {
        U = u;
        V = v;
        W = w;
    }
    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
