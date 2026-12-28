using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public abstract class GraphFactoryBase<VG, G> : IGraphFactory<VG, G>
    where G : IGraphMethods
    where VG : IVisGraph
{
    protected abstract G CreateGraph(int V);
    protected abstract G CreateGraph(Stream s);
    protected abstract VG CreateVisGraph(G graph);

    public G BuildGraph(int V) => CreateGraph(V);
    public G BuildGraph(Stream s) => CreateGraph(s);
    public VG BuildVisGraph(int V) => BuildVisGraph(CreateGraph(V));

    public VG BuildVisGraph(Stream s) => BuildVisGraph(CreateGraph(s));

    public VG BuildVisGraph(G graph) => CreateVisGraph(graph);
}
