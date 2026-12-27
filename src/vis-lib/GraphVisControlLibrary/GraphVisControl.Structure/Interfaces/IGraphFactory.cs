using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public interface IGraphFactory<VG, G>
    where G : GraphBase
    where VG : IVisGraph
{
    public VG buildVisGraph(int V);
    public VG buildVisGraph(Stream s);
    public VG buildVisGraph(G graph);
}

public interface IGraphFactory<VG, G, T>
    where VG : IVisGraph
{
    public VG buildVisGraph(int V);
    public VG buildVisGraph(Stream s);
}
