using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public class GraphFactory : GraphFactoryBase<VisGraph<Graph>, Graph>
{
    protected override Graph createGraph(int V) => new Graph(V);
    protected override Graph createGraph(Stream s) => new Graph(s);
    protected override VisGraph<Graph> createVisGraph(Graph graph) => new VisGraph<Graph>(graph);
}

public class GraphFactory<T> : GraphFactoryBase<VisGraph<Graph<T>, T>, Graph<T>, T>
{
    protected override Graph<T> createGraph(int V) => new Graph<T>(V);
    protected override Graph<T> createGraph(Stream s) => new Graph<T>(s);
    protected override VisGraph<Graph<T>, T> createVisGraph(Graph<T> graph) => new VisGraph<Graph<T>, T>(graph);
}
