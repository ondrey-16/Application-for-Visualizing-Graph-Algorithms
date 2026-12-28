using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Factory building Graph and VisGraph objects for directed unweighted graphs.
/// </summary>
public class DirectedGraphFactory : GraphFactoryBase<VisGraph<DirectedGraph>, DirectedGraph>
{
    protected override DirectedGraph CreateGraph(int V) => new DirectedGraph(V);
    protected override DirectedGraph CreateGraph(Stream s) => new DirectedGraph(s);
    protected override VisGraph<DirectedGraph> CreateVisGraph(DirectedGraph graph) => new VisGraph<DirectedGraph>(graph);
}

/// <summary>
/// Factory building Graph and VisGraph objects for directed weighted graphs.
/// </summary>
/// <typeparam name="T">Type of weights values.</typeparam>
public class DirectedGraphFactory<T> : GraphFactoryBase<VisGraph<DirectedGraph<T>, T>, DirectedGraph<T>>
{
    protected override DirectedGraph<T> CreateGraph(int V) => new DirectedGraph<T>(V);
    protected override DirectedGraph<T> CreateGraph(Stream s) => new DirectedGraph<T>(s);
    protected override VisGraph<DirectedGraph<T>, T> CreateVisGraph(DirectedGraph<T> graph)
        => new VisGraph<DirectedGraph<T>, T>(graph);
}
