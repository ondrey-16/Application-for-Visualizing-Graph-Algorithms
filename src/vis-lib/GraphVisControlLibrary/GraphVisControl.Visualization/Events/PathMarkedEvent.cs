namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Marks a path on the graph (e.g. a found result); replaces a previously marked path.
/// </summary>
public record PathMarkedEvent : IGraphEvent
{
    public IReadOnlyList<int> Vertices { get; private set; }
    public PathMarkedEvent(IEnumerable<int> vertices)
    {
        Vertices = vertices.ToArray();
    }
    public void Execute()
    {
        // Connects with GraphVisualizer
    }
    public void Apply(IGraphVisualizer visualizer)
    {
        visualizer.MarkPath(Vertices);
    }

    /// <summary>
    /// Events are equal when they mark the same sequence of vertices.
    /// </summary>
    public virtual bool Equals(PathMarkedEvent? other)
    {
        return other is not null && Vertices.SequenceEqual(other.Vertices);
    }
    public override int GetHashCode()
    {
        return Vertices.Aggregate(17, (hash, v) => hash * 31 + v);
    }
}
