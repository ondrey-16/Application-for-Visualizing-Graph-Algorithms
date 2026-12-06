namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Class represents a flow network with costs of any numeric value (capacities must be positive).
/// </summary>
/// <typeparam name="TCapacity">Type of capacity. Must implement INumber interface.</typeparam>
/// <typeparam name="TCost">Type of cost. Must implement INumber interface.</typeparam>
public class CostNetwork<TCapacity, TCost> : Network<TCapacity>
    where TCapacity : INumber<TCapacity>
    where TCost : INumber<TCost>
{
    /// <summary>
    /// A graph storing a cost values for each edge.
    /// </summary>
    public DirectedGraph<TCost> Cost { get; private set; }

    public CostNetwork(int V) : base(V)
    {
        Cost = new(V);
    }

    public CostNetwork(Stream s) : this(new DirectedGraph<(TCapacity, TCost)>(s, CostNetworkWeightReader<TCapacity, TCost>.Read))
    { }

    private CostNetwork(DirectedGraph<(TCapacity Capacity, TCost Cost)> digraph) : this(digraph.VertexCount)
    {
        for (int i = 0; i < digraph.VertexCount; i++)
        {
            foreach (var edge in digraph.GetOutEdges(i))
            {
                AddEdgeWithCost(edge.From, edge.To, edge.Weight.Capacity, edge.Weight.Cost);
                Flow.AddEdge(edge.From, edge.To, TCapacity.Zero);
                Flow.AddEdge(edge.To, edge.From, TCapacity.Zero);
            }
        }
    }

    /// <summary>
    /// Adds edge with given weight and cost.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <param name="w">Edge weight.</param>
    /// <param name="cost">Edge cost.</param>
    /// <returns>If edge were added properly.</returns>
    public bool AddEdgeWithCost(int u, int v, TCapacity w, TCost cost)
    {
        bool ifAdded = AddEdge(u, v, w);
        if (ifAdded)
        {
            Cost.SetEdgeWeight(u, v, cost);
            return true;
        }
        return false;
    }
    public override bool AddEdge(int u, int v, TCapacity w)
    {
        return base.AddEdge(u, v, w) && Cost.AddEdge(u, v, TCost.Zero);
    }
    public override bool RemoveEdge(int u, int v)
    {
        return base.RemoveEdge(u, v) && Cost.RemoveEdge(u, v);
    }

    /// <summary>
    /// Returns both edge capacity and cost.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <returns>A tuple of both values</returns>
    public (TCapacity Capacity, TCost Cost) GetEdgeWeightAndCost(int u, int v)
    {
        TCapacity capacity = GetEdgeWeight(u, v);
        TCost cost = Cost.GetEdgeWeight(u, v);

        return (capacity, cost);
    }

    public void ModifyMinCost(TCost cost) => InvokeEvent(new MinCostModified<TCost>(cost));
    public override object Clone()
    {
        CostNetwork<TCapacity, TCost> cloned = new(VertexCount);
        cloned._representation = (DictionaryRepresentation<TCapacity>)_representation.Clone();
        cloned.Cost = (DirectedGraph<TCost>)Cost.Clone();

        return cloned;
    }
}
