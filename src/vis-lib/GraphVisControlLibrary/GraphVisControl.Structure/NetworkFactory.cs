using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Interface with methods which should be implemented by VisNetwork classes.
/// </summary>
/// <typeparam name="T">Type of weights values.</typeparam>
public class NetworkFactory<T> : GraphFactoryBase<VisNetwork<Network<T>, T>, Network<T>> where T : INumber<T>
{
    protected override Network<T> CreateGraph(int V) => new Network<T>(V);
    protected override Network<T> CreateGraph(Stream s) => new Network<T>(s);
    protected override VisNetwork<Network<T>, T> CreateVisGraph(Network<T> graph)
        => new VisNetwork<Network<T>, T>(graph);
}
