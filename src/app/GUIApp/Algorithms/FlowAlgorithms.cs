using AVGA.GraphVisControlLibrary;

namespace GUIApp.Algorithms;

/// <summary>
/// Maksymalny przepływ metodą Forda–Fulkersona - dla sieci z kosztami i bez nich.
/// Na rysunku pokazujemy krawędzie, którymi płynie przepływ.
/// </summary>
public sealed class MaxFlowAlgorithm : IGraphAlgorithm
{
    public string Name => "Maksymalny przepływ (Ford–Fulkerson)";

    public IReadOnlyList<AlgorithmParameter> Parameters => CommonParameters.SourceAndTarget;

    public bool Supports(IVisualGraph graph) => graph is Network<double> or CostNetwork<double, double>;

    public string Run(IVisualGraph graph, IReadOnlyDictionary<string, int> arguments)
    {
        int source = arguments["source"];
        int target = arguments["target"];

        var (value, flow, capacity) = graph switch
        {
            Network<double> n => (n.FordFulkerson(source, target), n.Flow, (Func<int, int, double>)n.GetEdgeWeight),
            CostNetwork<double, double> c => (c.FordFulkerson(source, target), c.Flow, (u, v) => c.GetEdgeWeight(u, v).Capacity),
            _ => throw LibrarySearch.Unsupported(graph),
        };

        var used = ResultPresenter.Flow(graph, flow, capacity);
        return $"Maksymalny przepływ {source} → {target}: {value:0.##}\n{string.Join("\n", used)}";
    }
}

/// <summary>
/// Maksymalny przepływ o minimalnym koszcie (<c>MinCostMaxFlow</c>).
/// </summary>
public sealed class MinCostMaxFlowAlgorithm : GraphAlgorithm<CostNetwork<double, double>>
{
    public override string Name => "Przepływ o minimalnym koszcie";

    public override IReadOnlyList<AlgorithmParameter> Parameters => CommonParameters.SourceAndTarget;

    protected override string Run(CostNetwork<double, double> network, IReadOnlyDictionary<string, int> arguments)
    {
        int source = arguments["source"];
        int target = arguments["target"];
        var (flow, cost) = network.MinCostMaxFlow(source, target);

        var used = ResultPresenter.Flow(network, network.Flow, (u, v) => network.GetEdgeWeight(u, v).Capacity);
        return $"Przepływ {source} → {target}: {flow:0.##}, minimalny koszt: {cost:0.##}\n{string.Join("\n", used)}";
    }
}
