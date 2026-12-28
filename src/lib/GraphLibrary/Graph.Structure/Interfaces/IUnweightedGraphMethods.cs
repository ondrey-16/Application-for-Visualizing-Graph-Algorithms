namespace AVGA.GraphLibrary;

public interface IUnweightedGraphMethods : IGraphMethods
{
    /// <summary>
    /// Adds a new edge, if possible.
    /// </summary>
    /// <param name="u">Start vertex.</param>
    /// <param name="v">End vertex.</param>
    /// <returns>If edge was added properly.</returns>
    public bool AddEdge(int u, int v);
    
    /// <summary>
    /// Return edges comming out a vertex.
    /// </summary>
    /// <param name="v">Vertex.</param>
    /// <returns>An enumerable collection of Edge objects.</returns>
    public IEnumerable<Edge> GetOutEdges(int v);
}