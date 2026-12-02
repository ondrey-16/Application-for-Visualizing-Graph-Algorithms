namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Receiver of graph events - a visualization front-end (e.g. the application's canvas).
/// Each method is one semantic operation an algorithm can report; events dispatch to it in <see cref="IGraphEvent.Apply"/>.
/// </summary>
/// <remarks>
/// A new kind of event = a new method here + a new <see cref="IGraphEvent"/> record + an emitting method in the graph.
/// The compiler then points out every visualizer that has to support it.
/// </remarks>
public interface IGraphVisualizer
{
    /// <summary>
    /// Shows that a vertex has been visited.
    /// </summary>
    /// <param name="v">Visited vertex.</param>
    public void VisitVertex(int v);

    /// <summary>
    /// Shows a move along an edge in the given direction.
    /// </summary>
    /// <param name="u">Start of the traversal.</param>
    /// <param name="v">End of the traversal.</param>
    public void TraverseEdge(int u, int v);

    /// <summary>
    /// Marks a path (consecutive vertices); replaces a previously marked path. An empty path clears the mark.
    /// </summary>
    /// <param name="vertices">Vertices of the path in order.</param>
    public void MarkPath(IReadOnlyList<int> vertices);
}
