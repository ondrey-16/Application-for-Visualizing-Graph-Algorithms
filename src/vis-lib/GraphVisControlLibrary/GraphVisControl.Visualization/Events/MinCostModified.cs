namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Modifies min cost.
/// </summary>
public record MinCostModified<T> : IGraphEvent
{
    public T Cost { get; private set; }
    public MinCostModified(T flow)
    {
        Cost = flow;
    }
    public void Apply(IGraphVisualizer visualizer)
    {

    }
}
