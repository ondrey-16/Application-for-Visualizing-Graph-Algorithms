namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Interface with methods which should be implemented by VisCostNetwork classes.
/// </summary>
/// <typeparam name="TCapacity">Type of capacity values.</typeparam>
/// <typeparam name="TCost">Type of cost values</typeparam>
public interface IVisCostNetwork<TCapacity, TCost> : IVisNetwork<TCapacity>
{
    /// <summary>
    /// Adds a new edge with cost value. Reports a new edge.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <param name="w">New edge weight (capacity).</param>
    /// <param name="cost">New edge cost.</param>
    /// <returns>A result of operation if edge were added properly.</returns>
    public bool AddEdgeWithCost(int u, int v, TCapacity w, TCost cost);
    /// <summary>
    /// Returns edge capacity and cost.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <returns>A tuple with two values.</returns>
    public (TCapacity Capacity, TCost Cost) GetEdgeWeightAndCost(int u, int v);
    /// <summary>
    /// Reports a minimum cost modification.
    /// </summary>
    /// <param name="cost">Minimum cost</param>
    public void ModifyMinCost(TCost cost);
}
