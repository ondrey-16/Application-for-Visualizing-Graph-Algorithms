namespace AVGA.GraphLibrary;

/// <summary>
/// Interface of methods used for edges weights operations in weighted graphs. 
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public interface IWeightedGraphMethods<T> : IGraphMethods
{
    /// <summary>
    /// Adds a new edge, if possible.
    /// </summary>
    /// <param name="u">Start vertex.</param>
    /// <param name="v">End vertex.</param>
    /// <param name="w">Edge weight.</param>
    /// <returns>If edge was added properly.</returns>
    public bool AddEdge(int u, int v, T w);

    /// <summary>
    /// Returns a weight of the edge if exists.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <returns>Weight of the edge.</returns>
    public T GetEdgeWeight(int u, int v);

    /// <summary>
    /// Sets edge weight if exists.
    /// </summary>
    /// <param name="v">Vertex.</param>
    /// <param name="w">Weight of the edge.</param>
    public void SetEdgeWeight(int u, int v, T w);

    /// <summary>
    /// Return edges comming out a vertex.
    /// </summary>
    /// <param name="v">Vertex.</param>
    /// <returns>An enumerable collection of Edge objects.</returns>
    public IEnumerable<Edge<T>> GetOutEdges(int v);
}
