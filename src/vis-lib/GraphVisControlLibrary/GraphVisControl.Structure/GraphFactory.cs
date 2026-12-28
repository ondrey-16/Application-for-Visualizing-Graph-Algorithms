using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public class GraphFactory : GraphFactoryBase<VisGraph<Graph>, Graph>
{
    protected override Graph CreateGraph(int V) => new Graph(V);
    protected override Graph CreateGraph(Stream s) => new Graph(s);
    protected override VisGraph<Graph> CreateVisGraph(Graph graph) => new VisGraph<Graph>(graph);
}

public class GraphFactory<T> : GraphFactoryBase<VisGraph<Graph<T>, T>, Graph<T>>
{
    protected override Graph<T> CreateGraph(int V) => new Graph<T>(V);
    protected override Graph<T> CreateGraph(Stream s) => new Graph<T>(s);
    protected override VisGraph<Graph<T>, T> CreateVisGraph(Graph<T> graph) => new VisGraph<Graph<T>, T>(graph);
}
