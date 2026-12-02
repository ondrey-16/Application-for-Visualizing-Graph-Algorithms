namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Common interface of all graphs reporting visualization events - unweighted (<see cref="GraphBase"/>)
/// and weighted (<see cref="GraphBase{T}"/>), including flow networks. Lets visualization code and own algorithms
/// work with any graph type.
/// </summary>
public interface IVisualGraph : IGraphMethods, IGraphWithEvent
{
    /// <summary>
    /// Reports a visit of the vertex.
    /// </summary>
    public void VisitVertex(int v);

    /// <summary>
    /// Reports a move along the edge from u to v.
    /// </summary>
    public void TraverseEdge(int u, int v);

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
