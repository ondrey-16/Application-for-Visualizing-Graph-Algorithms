using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

public interface IVisGraph : IGraphMethods
{
    public IGraphMethods InnerGraph { get; }
    public event EventHandler<IGraphEvent>? GraphEvent;
    /// <summary>
    /// Reports a visit of the vertex.
    /// </summary>
    public void VisitVertex(int v);

    /// <summary>
    /// Reports a move along the edge from u to v.
    /// </summary>
    public void TraverseEdge(int u, int v);

    /// <summary>
    /// Reports a vertex is currently operated in an algorihtm.
    /// </summary>
    /// <param name="v">Current vertex.</param>
    public void MarkCurrentVertex(int v);

    /// <summary>
    /// Reports a pair of vertices is currently operated in an algorihtm.
    /// </summary>
    /// <param name="u">The first vertex.</param>
    /// <param name="v">The second vertex.</param>
    public void MarkCurrentVertexPair(int u, int v);

    /// <summary>
    /// Reports a frontier keeping data of vertices distances for SP algorithms has been updated.
    /// </summary>
    /// <param name="source">A source vertex.</param>
    /// <param name="v">A target vertex.</param>
    public void UpdateFrontierVertex(int source, int v);

    /// <summary>
    /// Reportes an edge is being relaxed and must be marked.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    public void MarkEdge(int u, int v);

    /// <summary>
    /// Reports a path to mark (e.g. an algorithm's result); an empty path clears the mark.
    /// </summary>
    public void MarkPath(IEnumerable<int> vertices);

    /// <summary>
    /// Turns event reporting on.
    /// </summary>
    public void Start();

    /// <summary>
    /// Turns event reporting off (e.g. to measure an algorithm without visualization overhead).
    /// </summary>
    public void Stop();
}

public interface IVisGraph<T> : IVisGraph, IWeightedGraphMethods<T>
{
    /// <summary>
    /// Reports a modified edge weight.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <param name="w">New edge weight.</param>
    public void ModifyEdge(int u, int v, T w);
}
