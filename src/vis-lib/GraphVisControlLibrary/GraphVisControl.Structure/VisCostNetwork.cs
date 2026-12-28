using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// A decorator for CostNetwork graphs objects.
/// </summary>
/// <typeparam name="TCapacity">Type of capacity values.</typeparam>
/// <typeparam name="TCost">Type of cost values.</typeparam>
public class VisCostNetwork<TCapacity, TCost> : VisNetwork<CostNetwork<TCapacity, TCost>, TCapacity>
    where TCapacity : INumber<TCapacity>
    where TCost : INumber<TCost>
{
    public VisCostNetwork(CostNetwork<TCapacity, TCost> costNetwork) : base(costNetwork) { }
    public bool AddEdgeWithCost(int u, int v, TCapacity w, TCost cost)
    {
        bool ifAdded = Graph.AddEdgeWithCost(u, v, w, cost);
        if (ifAdded)
        {
            InvokeEvent(new WeightedEdgeAddedEvent<TCapacity>(u, v, w));
        }
        return ifAdded;
    }
    public (TCapacity Capacity, TCost Cost) GetEdgeWeightAndCost(int u, int v) => Graph.GetEdgeWeightAndCost(u, v);
    public void ModifyMinCost(TCost cost) => InvokeEvent(new MinCostModified<TCost>(cost));
}
