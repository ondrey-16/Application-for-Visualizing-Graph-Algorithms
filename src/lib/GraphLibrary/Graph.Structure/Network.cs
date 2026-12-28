namespace AVGA.GraphLibrary;

/// <summary>
/// Class represents a flow network (capacities must be positive).
/// </summary>
/// <typeparam name="T">Type of capacities. Must implement INumber interface</typeparam>
public class Network<T> : DirectedGraph<T> where T : INumber<T>
{
    /// <summary>
    /// A graph storing a flow function found by provided algorithms.
    /// </summary>
    public DirectedGraph<T> Flow { get; protected set; }

    public Network(int V) : base(V)
    {
        Flow = new(V);
    }

    public Network(Stream s) : base(s)
    {
        Flow = new(VertexCount);

        for (int i = 0; i < VertexCount; i++)
        {
            foreach (var edge in GetOutEdges(i))
            {
                if (Flow.HasEdge(edge.From, edge.To))
                {
                    throw new ReversedEdgeException(edge.From, edge.To);
                }
                if (edge.Weight <= T.Zero)
                {
                    throw new NegativeEdgeWeightException();
                }

                Flow.AddEdge(edge.From, edge.To, T.Zero);
                Flow.AddEdge(edge.To, edge.From, T.Zero);
            }
        }
    }

    /// <summary>
    /// Adds a new edge, if possible. Value "w" must be positive.
    /// </summary>
    /// <param name="u">Start vertex.</param>
    /// <param name="v">End vertex.</param>
    /// <param name="w">Edge weight.</param>
    /// <returns>If edge was added properly.</returns>
    public override bool AddEdge(int u, int v, T w)
    {
        if (CapacityValidator<T>.CheckIfValid(w))
        {
            return base.AddEdge(u, v, w) && Flow.AddEdge(u, v, T.Zero);
        }

        return false;
    }
    public override bool RemoveEdge(int u, int v)
    {
        return base.RemoveEdge(u, v) && Flow.RemoveEdge(u, v);
    }

    public override void SetEdgeWeight(int u, int v, T w)
    {
        CapacityValidator<T>.IsValid(w);
        base.SetEdgeWeight(u, v, w);
    }

    public override object Clone()
    {
        Network<T> cloned = new(VertexCount);
        cloned._representation = (DictionaryRepresentation<T>)_representation.Clone();
        cloned.Flow = (DirectedGraph<T>)Flow.Clone();

        return cloned;
    }
}
