using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Factory building Graph and VisGraph objects for CostNetwork graphs.
/// </summary>
/// <typeparam name="TCapacity">Type of capacity values.</typeparam>
/// <typeparam name="TCost">Type of cost values.</typeparam>
public class CostNetworkFactory<TCapacity, TCost> : GraphFactoryBase<VisCostNetwork<TCapacity, TCost>, CostNetwork<TCapacity, TCost>>
    where TCapacity : struct, INumber<TCapacity>
    where TCost : struct, INumber<TCost>
{
    protected override CostNetwork<TCapacity, TCost> CreateGraph(int V) => new CostNetwork<TCapacity, TCost>(V);
    protected override CostNetwork<TCapacity, TCost> CreateGraph(Stream s) => new CostNetwork<TCapacity, TCost>(s);
    protected override VisCostNetwork<TCapacity, TCost> CreateVisGraph(CostNetwork<TCapacity, TCost> graph)
        => new VisCostNetwork<TCapacity, TCost>(graph);
}
