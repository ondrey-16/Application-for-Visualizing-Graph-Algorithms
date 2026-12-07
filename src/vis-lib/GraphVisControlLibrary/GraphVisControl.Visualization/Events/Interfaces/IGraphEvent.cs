namespace AVGA.GraphVisControlLibrary;

public interface IGraphEvent
{
    /// <summary>
    /// Applies the event to a visualization (double dispatch: the event selects the visualizer operation).
    /// </summary>
    /// <param name="visualizer">Visualization receiving the event.</param>
    public void Apply(IGraphVisualizer visualizer);
}
