using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public class CostNetworkFactory<TCapacity, TCost> : GraphFactoryBase<VisCostNetwork<TCapacity, TCost>, CostNetwork<TCapacity, TCost>, TCapacity>
    where TCapacity : struct, INumber<TCapacity>
    where TCost : struct, INumber<TCost>
{
    protected override CostNetwork<TCapacity, TCost> createGraph(int V) => new CostNetwork<TCapacity, TCost>(V);
    protected override CostNetwork<TCapacity, TCost> createGraph(Stream s) => new CostNetwork<TCapacity, TCost>(s);
    protected override VisCostNetwork<TCapacity, TCost> createVisGraph(CostNetwork<TCapacity, TCost> graph)
        => new VisCostNetwork<TCapacity, TCost>(graph);
}
