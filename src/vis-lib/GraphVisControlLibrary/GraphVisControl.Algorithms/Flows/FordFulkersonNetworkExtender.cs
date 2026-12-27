using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public static class FordFulkersonNetworkExtender
{
    /// <summary>
    /// Modifies provided network object's flow graph finding maximum possible flow using Ford-Fulkerson method.
    /// </summary>
    /// <typeparam name="T">Type of capacities.</typeparam>
    /// <param name="visNetwork">Flow network visualization decorator.</param>
    /// <param name="source">Network source vertex.</param>
    /// <param name="target">Network target vertex.</param>
    /// <returns>Value of found maximum flow</returns>
    /// <exception cref="SourceTargetEqualException">Thrown if source and target vertices are equal.</exception>
    /// <exception cref="NegativeEdgeWeightException">Thrown if an edge with negative capacity has been detected.</exception>
    public static T FordFulkerson<N, T>(this VisNetwork<N, T> visNetwork, int source, int target)
        where N : Network<T>
        where T : INumber<T>
    {
        if (source == target)
        {
            throw new SourceTargetEqualException();
        }

        DirectedGraph<T> residual = new(visNetwork.VertexCount);

        for (int i = 0; i < visNetwork.VertexCount; i++)
        {
            foreach (var edge in visNetwork.GetOutEdges(i))
            {
                T c = visNetwork.GetEdgeWeight(edge.From, edge.To);
                if (c <= T.Zero)
                {
                    throw new NegativeEdgeWeightException();
                }
                residual.AddEdge(edge.From, edge.To, c);
            }
        }


        T maxFlow = T.Zero;
        List<int>? path;
        while ((path = residual.GetPathDFS(source, target)) is not null)
        {
            T cmin = residual.GetEdgeWeight(path[0], path[1]);
            for (int i = 1; i < path.Count - 1; i++)
            {
                T c = residual.GetEdgeWeight(path[i], path[i + 1]);
                if (c < cmin)
                {
                    cmin = c;
                }
            }
            maxFlow += cmin;
            visNetwork.ModifyMaxFlow(maxFlow);
            for (int i = 0; i < path.Count - 1; i++)
            {
                int from = path[i];
                int to = path[i + 1];
                T currf;
                if (visNetwork.HasEdge(path[i], path[i + 1]))
                {
                    currf = visNetwork.Graph.Flow.GetEdgeWeight(from, to);
                    visNetwork.Graph.Flow.SetEdgeWeight(from, to, currf + cmin);
                    visNetwork.ModifyEdgeFlow(from, to, currf + cmin);
                }
                else
                {
                    currf = visNetwork.Graph.Flow.GetEdgeWeight(to, from);
                    visNetwork.Graph.Flow.SetEdgeWeight(to, from, currf - cmin);
                    visNetwork.ModifyEdgeFlow(from, to, currf - cmin);
                }

                T front = residual.GetEdgeWeight(from, to) - cmin;
                if (front == T.Zero)
                {
                    residual.RemoveEdge(from, to);
                }
                else
                {
                    residual.SetEdgeWeight(from, to, front);
                }

                if (!residual.HasEdge(to, from))
                {
                    residual.AddEdge(to, from, cmin);
                }
                else
                {
                    T back = residual.GetEdgeWeight(to, from) + cmin;
                    residual.SetEdgeWeight(to, from, back);
                }
            }
        }

        return maxFlow;
    }
}
