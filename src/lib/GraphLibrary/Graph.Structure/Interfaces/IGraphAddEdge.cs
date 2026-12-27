namespace AVGA.GraphLibrary;

public interface IGraphAddEdge
{
    public bool AddEdge(int u, int v);
}

public interface IGraphAddEdge<T>
{
    public bool AddEdge(int u, int v, T w);
}
