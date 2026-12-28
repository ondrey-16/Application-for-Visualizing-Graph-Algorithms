using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Generic interface with methods implemented by Factories classes building Graph and VisGraph objects.
/// </summary>
/// <typeparam name="VG"></typeparam>
/// <typeparam name="G"></typeparam>
public interface IGraphFactory<VG, G>
    where G : IGraphMethods
    where VG : IVisGraph
{
    /// <summary>
    /// Builds a Graph object from a number of vertices.
    /// </summary>
    /// <param name="V">Number of vertices.</param>
    /// <returns></returns>
    public G BuildGraph(int V);
    /// <summary>
    /// Builds a Graph object from a stream.
    /// </summary>
    /// <param name="s">Stream with a graph structure information.</param>
    /// <returns></returns>
    public G BuildGraph(Stream s);
    /// <summary>
    /// Builds a VisGraph object from a number of vertices.
    /// </summary>
    /// <param name="V">Number of vertices.</param>
    /// <returns></returns>
    public VG BuildVisGraph(int V);
    /// <summary>
    /// Builds a VisGraph object from a stream.
    /// </summary>
    /// <param name="s">Stream with a graph structure information.</param>
    /// <returns></returns>
    public VG BuildVisGraph(Stream s);
    /// <summary>
    /// Builds a VisGraph object from a given Graph object.
    /// </summary>
    /// <param name="graph">Graph object.</param>
    /// <returns></returns>
    public VG BuildVisGraph(G graph);
}
