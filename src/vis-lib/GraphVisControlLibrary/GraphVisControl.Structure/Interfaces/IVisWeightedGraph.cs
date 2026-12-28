using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

public interface IVisWeightedGraph<T> : IVisGraph, IWeightedGraphMethods<T>
{
    /// <summary>
    /// Reports a modified edge weight.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <param name="w">New edge weight.</param>
    public void ModifyEdge(int u, int v, T w);
}