using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public class NetworkFactory<T> : GraphFactoryBase<VisNetwork<Network<T>, T>, Network<T>> where T : INumber<T>
{
    protected override Network<T> CreateGraph(int V) => new Network<T>(V);
    protected override Network<T> CreateGraph(Stream s) => new Network<T>(s);
    protected override VisNetwork<Network<T>, T> CreateVisGraph(Network<T> graph)
        => new VisNetwork<Network<T>, T>(graph);
}
