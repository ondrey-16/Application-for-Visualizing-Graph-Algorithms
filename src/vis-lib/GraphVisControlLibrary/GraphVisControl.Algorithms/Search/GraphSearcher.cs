using AVGA.GraphLibrary;

namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Class with methods which searches a given graph to return edges in a correct order.
/// <typeparam name="G">Type of decorated graph class</typeparam>
/// </summary>
public class GraphSearcher<G> where G : GraphBase
{
    /// <summary>
    /// An array of enumerators iterating on a collecion of outgoing edges from vertices.
    /// </summary>
    private readonly IEnumerator<Edge>[] _enumerators;
    /// <summary>
    /// A structure storing visited vertices in a right order.
    /// </summary>
    private readonly IOrderStructure<int> _O;
    /// <summary>
    /// A searched graph.
    /// </summary>
    private readonly VisGraph<G> _graph;

    public GraphSearcher(IOrderStructure<int> O, VisGraph<G> graph)
    {
        _O = O;
        _graph = graph;
        _enumerators = new IEnumerator<Edge>[graph.VertexCount];
    }

    /// <summary>
    /// Searches a whole graph by repeatedly called SearchFrom method.
    /// </summary>
    /// <returns>A collection of all edges in a correct order.</returns>
    public IEnumerable<Edge> SearchAllEdges()
    {
        for (int i = 0; i < _graph.VertexCount; i++)
        {
            if (_enumerators[i] is null)
            {
                foreach (var e in SearchFrom(i))
                {
                    yield return e;
                }
            }
        }
    }

    /// <summary>
    /// Searches a graph starting from a given vertex.
    /// </summary>
    /// <param name="v">Vertex.</param>
    /// <returns>A collection of searched edges in a correct order.</returns>
    public IEnumerable<Edge> SearchFrom(int v)
    {
        int currV, to;
        _enumerators[v] = _graph.GetOutEdges(v).GetEnumerator();
        _O.Push(v);
        _graph.VisitVertex(v);

        try
        {
            while (!_O.IsEmpty())
            {
                currV = _O.Peek();

                if (!_enumerators[currV].MoveNext())
                {
                    _O.Pop();
                    continue;
                }
                to = _enumerators[currV].Current.To;
                _graph.TraverseEdge(currV, to);

                if (_enumerators[to] is null)
                {
                    _graph.VisitVertex(to);
                    _enumerators[to] = _graph.GetOutEdges(to).GetEnumerator();
                    _O.Push(to);
                }

                yield return _enumerators[currV].Current;
            }
        }
        finally
        {
            foreach (var en in _enumerators)
            {
                if (en is not null)
                {
                    en.Dispose();
                }
            }
        }
    }
}


/// <summary>
/// Class with methods which searches a given weighted graph to return edges in a correct order.
/// </summary>
/// <typeparam name="G">Type of decorated graph class</typeparam>
/// <typeparam name="T">Type of edges weight</typeparam>
public class GraphSearcher<G, T> where G : GraphBase<T>
{
    /// <summary>
    /// An array of enumerators iterating on a collecion of outgoing edges from vertices.
    /// </summary>
    private readonly IEnumerator<Edge<T>>[] _enumerators;
    /// <summary>
    /// A structure storing visited vertices in a right order.
    /// </summary>
    private readonly IOrderStructure<int> _O;
    /// <summary>
    /// A searched graph.
    /// </summary>
    private readonly VisGraph<G, T> _graph;

    public GraphSearcher(IOrderStructure<int> O, VisGraph<G, T> graph)
    {
        _O = O;
        _graph = graph;
        _enumerators = new IEnumerator<Edge<T>>[graph.VertexCount];
    }

    /// <summary>
    /// Searches a whole graph by repeatedly called SearchFrom method.
    /// </summary>
    /// <returns>A collection of all edges in a correct order.</returns>
    public IEnumerable<Edge<T>> SearchAllEdges()
    {
        for (int i = 0; i < _graph.VertexCount; i++)
        {
            if (_enumerators[i] is null)
            {
                foreach (var e in SearchFrom(i))
                {
                    yield return e;
                }
            }
        }
    }

    /// <summary>
    /// Searches a graph starting from a given vertex.
    /// </summary>
    /// <param name="v">Vertex.</param>
    /// <returns>A collection of searched edges in a correct order.</returns>
    public IEnumerable<Edge<T>> SearchFrom(int v)
    {
        int currV, to;
        _enumerators[v] = _graph.GetOutEdges(v).GetEnumerator();
        _O.Push(v);
        _graph.VisitVertex(v);

        try
        {
            while (!_O.IsEmpty())
            {
                currV = _O.Peek();

                if (!_enumerators[currV].MoveNext())
                {
                    _O.Pop();
                    continue;
                }
                to = _enumerators[currV].Current.To;
                _graph.TraverseEdge(currV, to);

                if (_enumerators[to] is null)
                {
                    _graph.VisitVertex(to);
                    _enumerators[to] = _graph.GetOutEdges(to).GetEnumerator();
                    _O.Push(to);
                }

                yield return _enumerators[currV].Current;
            }
        }
        finally
        {
            foreach (var en in _enumerators)
            {
                if (en is not null)
                {
                    en.Dispose();
                }
            }
        }
    }
}
