using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public static class MinCostMaxFlowCostNetworkExtender
{
    /// <summary>
    /// Modifies provided network object's flow graph with costs finding maximum possible flow with minimum cost.
    /// </summary>
    /// <typeparam name="TCapacity">Type of capacities.</typeparam>
    /// <typeparam name="TCost">Type of costs.</typeparam>
    /// <param name="visCostNetwork">Flow network with cost visualization decorator.</param>
    /// <param name="source">Network source vertex.</param>
    /// <param name="target">Network target vertex.</param>
    /// <returns></returns>
    /// <exception cref="NegativeEdgeWeightException"></exception>
    public static (TCapacity flow, TCost Cost) MinCostMaxFlow<TCapacity, TCost>(this VisCostNetwork<TCapacity, TCost> visCostNetwork, int source, int target)
        where TCapacity : INumber<TCapacity>, IMinMaxValue<TCapacity>
        where TCost : INumber<TCost>, IMinMaxValue<TCost>
    {
        visCostNetwork.FordFulkerson(source, target);
        TCapacity maxFlow = visCostNetwork.FordFulkerson(source, target);

        DirectedGraph<TCapacity> residual = new(visCostNetwork.VertexCount);
        DirectedGraph<TCost> residualCost = new(visCostNetwork.VertexCount);

        TCost minCost = TCost.Zero;

        for (int i = 0; i < visCostNetwork.VertexCount; i++)
        {
            foreach (var edge in visCostNetwork.GetOutEdges(i))
            {
                (TCapacity c, TCost cost) = visCostNetwork.GetEdgeWeightAndCost(edge.From, edge.To);
                TCapacity f = visCostNetwork.Graph.Flow.GetEdgeWeight(edge.From, edge.To);
                if (c <= TCapacity.Zero)
                {
                    throw new NegativeEdgeWeightException();
                }

                if (c - f > TCapacity.Zero)
                {
                    residual.AddEdge(edge.From, edge.To, c - f);
                    residualCost.AddEdge(edge.From, edge.To, cost);
                }
                if (f > TCapacity.Zero)
                {
                    residual.AddEdge(edge.To, edge.From, f);
                    residualCost.AddEdge(edge.To, edge.From, -cost);
                }

                minCost += cost * TCost.CreateChecked(f);
            }
        }

        List<int>? cycle;

        while ((cycle = residualCost.NegativeCycle()) is not null)
        {
            TCapacity Delta = residual.GetEdgeWeight(cycle[0], cycle[1]);
            TCost cycleCost = residualCost.GetEdgeWeight(cycle[0], cycle[1]);
            for (int i = 1; i < cycle.Count - 1; i++)
            {
                TCapacity currC = residual.GetEdgeWeight(cycle[i], cycle[i + 1]);
                if (currC < Delta)
                {
                    Delta = currC;
                }
                cycleCost += residualCost.GetEdgeWeight(cycle[i], cycle[i + 1]);
            }

            minCost += cycleCost * TCost.CreateChecked(Delta);
            visCostNetwork.ModifyMinCost(minCost);

            for (int i = 0; i < cycle.Count - 1; i++)
            {
                int from = cycle[i];
                int to = cycle[i + 1];
                TCapacity currC;
                if (visCostNetwork.HasEdge(cycle[i], cycle[i + 1]))
                {
                    currC = visCostNetwork.Graph.Flow.GetEdgeWeight(from, to);
                    visCostNetwork.Graph.Flow.SetEdgeWeight(from, to, currC + Delta);
                    visCostNetwork.ModifyEdgeFlow(from, to, currC + Delta);
                }
                else
                {
                    currC = visCostNetwork.Graph.Flow.GetEdgeWeight(to, from);
                    visCostNetwork.Graph.Flow.SetEdgeWeight(to, from, currC - Delta);
                    visCostNetwork.ModifyEdgeFlow(to, from, currC - Delta);
                }

                TCapacity front = residual.GetEdgeWeight(from, to) - Delta;
                if (front == TCapacity.Zero)
                {
                    residual.RemoveEdge(from, to);
                    residualCost.RemoveEdge(from, to);
                }
                else
                {
                    residual.SetEdgeWeight(from, to, front);
                }

                if (front != TCapacity.Zero && !residual.HasEdge(to, from))
                {
                    residual.AddEdge(to, from, Delta);
                    TCost cost = residualCost.GetEdgeWeight(from, to);
                    residualCost.AddEdge(to, from, -cost);
                }
                else
                {
                    TCapacity back = residual.GetEdgeWeight(to, from) + Delta;
                    residual.SetEdgeWeight(to, from, back);
                }
            }
        }

        return (maxFlow, minCost);
    }
}
