using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public class DirectedGraphFactory : GraphFactoryBase<VisGraph<DirectedGraph>, DirectedGraph>
{
    protected override DirectedGraph createGraph(int V) => new DirectedGraph(V);
    protected override DirectedGraph createGraph(Stream s) => new DirectedGraph(s);
    protected override VisGraph<DirectedGraph> createVisGraph(DirectedGraph graph) => new VisGraph<DirectedGraph>(graph);
}

public class DirectedGraphFactory<T> : GraphFactoryBase<VisGraph<DirectedGraph<T>, T>, DirectedGraph<T>, T>
{
    protected override DirectedGraph<T> createGraph(int V) => new DirectedGraph<T>(V);
    protected override DirectedGraph<T> createGraph(Stream s) => new DirectedGraph<T>(s);
    protected override VisGraph<DirectedGraph<T>, T> createVisGraph(DirectedGraph<T> graph)
        => new VisGraph<DirectedGraph<T>, T>(graph);
}
