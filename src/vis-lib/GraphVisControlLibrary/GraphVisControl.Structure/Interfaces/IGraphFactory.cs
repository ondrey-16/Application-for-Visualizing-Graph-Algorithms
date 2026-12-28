using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public interface IGraphFactory<VG, G>
    where G : IGraphMethods
    where VG : IVisGraph
{
    public G BuildGraph(int V);
    public G BuildGraph(Stream s);
    public VG BuildVisGraph(int V);
    public VG BuildVisGraph(Stream s);
    public VG BuildVisGraph(G graph);
}
