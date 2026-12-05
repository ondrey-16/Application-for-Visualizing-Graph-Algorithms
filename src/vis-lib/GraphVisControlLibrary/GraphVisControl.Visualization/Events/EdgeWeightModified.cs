namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Modifies edge weight.
/// </summary>
public record EdgeWeightModified : IGraphEvent
{
    public int U { get; private set; }
    public int V { get; private set; }
    public EdgeWeightModified(int u, int v)
    {
        U = u;
        V = v;
    }
    public void Apply(IGraphVisualizer visualizer)
    {
        
    }
}
