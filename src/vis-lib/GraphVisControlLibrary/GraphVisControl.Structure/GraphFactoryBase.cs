using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public abstract class GraphFactoryBase<VG, G> : IGraphFactory<VG, G>
    where G : GraphBase
    where VG : IVisGraph
{
    protected abstract G createGraph(int V);
    protected abstract G createGraph(Stream s);
    protected abstract VG createVisGraph(G graph);

    public G buildGraph(int V) => createGraph(V);
    public G buildGraph(Stream s) => createGraph(s);
    public VG buildVisGraph(int V) => buildVisGraph(createGraph(V));

    public VG buildVisGraph(Stream s) => buildVisGraph(createGraph(s));

    public VG buildVisGraph(G graph) => createVisGraph(graph);
}

public abstract class GraphFactoryBase<VG, G, T> : IGraphFactory<VG, G, T>
    where G : GraphBase<T>
    where VG : IVisGraph<T>
{
    protected abstract G createGraph(int V);
    protected abstract G createGraph(Stream s);
    protected abstract VG createVisGraph(G graph);

    public G buildGraph(int V) => createGraph(V);
    public G buildGraph(Stream s) => createGraph(s);
    public VG buildVisGraph(int V) => buildVisGraph(createGraph(V));

    public VG buildVisGraph(Stream s) => buildVisGraph(createGraph(s));

    public virtual VG buildVisGraph(G graph) => createVisGraph(graph);
}
