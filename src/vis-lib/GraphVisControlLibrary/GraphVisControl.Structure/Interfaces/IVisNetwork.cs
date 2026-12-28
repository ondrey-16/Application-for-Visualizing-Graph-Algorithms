namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Interface with methods which should be implemented by VisNetwork classes.
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IVisNetwork<T> : IVisWeightedGraph<T>
{
    /// <summary>
    /// Reports a modified edge flow.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <param name="w">New edge weight (capacity).</param>
    public void ModifyEdgeFlow(int u, int v, T w);
    /// <summary>
    /// Reports a maximum flow modification.
    /// </summary>
    /// <param name="flow">Maximum flow.</param>
    public void ModifyMaxFlow(T flow);
}
