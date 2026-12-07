namespace AVGA.GraphLibrary;

public interface IGraphGetOutEdges
{
    IEnumerable<Edge> GetOutEdges(int v);
}

public interface IGraphGetOutEdges<T>
{
    IEnumerable<Edge<T>> GetOutEdges(int v);
}
