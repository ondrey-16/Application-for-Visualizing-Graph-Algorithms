using AVGA.GraphVisControlLibrary;
using GUIApp.Algorithms;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests;

/// <summary>
/// Testy integracyjne: aplikacja → biblioteka wizualizacyjna → kroki → rysunek.
/// </summary>
public class AlgorithmRunnerTests
{
    private static readonly AlgorithmRunner Runner = new(TimeSpan.FromSeconds(5));

    private sealed class EndlessAlgorithm : IGraphAlgorithm
    {
        public string Name => "pętla";
        public IReadOnlyList<AlgorithmParameter> Parameters => [];
        public bool Supports(IVisualGraph graph) => true;

        public string Run(IVisualGraph graph, IReadOnlyDictionary<string, int> arguments)
        {
            for (int i = 0; ; i++)
            {
                graph.VisitVertex(i % graph.VertexCount);
                Thread.Sleep(1);
            }
        }
    }

    private sealed class ThrowingAlgorithm : IGraphAlgorithm
    {
        public string Name => "błąd";
        public IReadOnlyList<AlgorithmParameter> Parameters => [];
        public bool Supports(IVisualGraph graph) => true;

        public string Run(IVisualGraph graph, IReadOnlyDictionary<string, int> arguments)
        {
            graph.VisitVertex(0);
            graph.VisitVertex(1);
            throw new InvalidOperationException("awaria");
        }
    }

    private static Dictionary<string, int> DefaultArguments(IGraphAlgorithm algorithm, GraphDefinition graph) =>
        algorithm.Parameters.ToDictionary(p => p.Key, p => p.DefaultValue(graph.VertexCount));

    private static Task<RunOutcome> RunAsync(IGraphAlgorithm algorithm, GraphDefinition graph,
        Dictionary<string, int>? arguments = null) =>
        Runner.Start(algorithm, graph, arguments ?? DefaultArguments(algorithm, graph)).Completion;

    private static T Algorithm<T>() where T : IGraphAlgorithm => AlgorithmCatalog.All.OfType<T>().Single();

    private static GraphDefinition Example(string name) => ExampleGraphs.All.Single(g => g.Name.StartsWith(name));

    [Fact]
    public async Task EverySupportedAlgorithm_OnEveryExample_EndsWithoutThrowing()
    {
        foreach (var graph in ExampleGraphs.All)
        {
            var libraryGraph = GraphFactory.Create(graph);
            foreach (var algorithm in AlgorithmCatalog.All.Where(a => a.Supports(libraryGraph)))
            {
                var outcome = await RunAsync(algorithm, graph);

                Assert.True(outcome.Status is RunStatus.Completed or RunStatus.Failed, $"{algorithm.Name} / {graph.Name}");
            }
        }
    }

    [Fact]
    public void Catalog_OffersAlgorithmsMatchingLibraryTypes()
    {
        var unweighted = GraphFactory.Create(Example("Siatka"));
        var network = GraphFactory.Create(Example("Sieć przepływowa"));

        Assert.Contains("Najkrótsza ścieżka (BFS)", AlgorithmCatalog.All.Where(a => a.Supports(unweighted)).Select(a => a.Name));
        Assert.DoesNotContain("Najkrótsza ścieżka (Dijkstra)", AlgorithmCatalog.All.Where(a => a.Supports(unweighted)).Select(a => a.Name));
        Assert.Contains("Maksymalny przepływ (Ford–Fulkerson)", AlgorithmCatalog.All.Where(a => a.Supports(network)).Select(a => a.Name));
    }

    [Fact]
    public async Task Bfs_VisitsEveryVertexOfConnectedGraph()
    {
        var outcome = await RunAsync(AlgorithmCatalog.All[0], TestGraphs.Path(4));

        Assert.Equal([0, 1, 2, 3], outcome.Events.OfType<VertexVisitedEvent>().Select(e => e.V));
        Assert.Contains("0, 1, 2, 3", outcome.Message);
    }

    [Fact]
    public async Task Dijkstra_ReportsDistanceAndShowsPath()
    {
        var outcome = await RunAsync(AlgorithmCatalog.All[5], Example("Graf ważony"),
            new() { ["source"] = 0, ["target"] = 8 });

        Assert.Contains("Odległość 0 → 8: 14", outcome.Message);
        Assert.Equal([0, 1, 2, 8], outcome.Events.OfType<VertexVisitedEvent>().Select(e => e.V));
    }

    [Fact]
    public async Task BellmanFord_HandlesNegativeWeights_WhileDijkstraReportsError()
    {
        var graph = Example("Ujemne wagi");
        var arguments = new Dictionary<string, int> { ["source"] = 0, ["target"] = 4 };

        var bellmanFord = await RunAsync(AlgorithmCatalog.All[6], graph, arguments);
        var dijkstra = await RunAsync(AlgorithmCatalog.All[5], graph, arguments);

        Assert.Contains("Odległość 0 → 4: -2", bellmanFord.Message);
        Assert.Equal(RunStatus.Failed, dijkstra.Status);
    }

    [Fact]
    public async Task NegativeCycle_IsFoundAndShown()
    {
        var outcome = await RunAsync(Algorithm<NegativeCycleAlgorithm>(), Example("Ujemny cykl"));

        Assert.Contains("Ujemny cykl", outcome.Message);
        Assert.NotEmpty(outcome.Events.OfType<EdgeTraversedEvent>());
    }

    [Fact]
    public async Task MaxFlow_OfExampleNetwork_Is23()
    {
        var outcome = await RunAsync(Algorithm<MaxFlowAlgorithm>(), Example("Sieć przepływowa"));

        Assert.Contains("Maksymalny przepływ 0 → 5: 23", outcome.Message);
        Assert.NotEmpty(outcome.Events);
    }

    [Fact]
    public async Task MinCostMaxFlow_ReportsFlowAndCost()
    {
        var outcome = await RunAsync(Algorithm<MinCostMaxFlowAlgorithm>(), Example("Sieć z kosztami"));

        Assert.Equal(RunStatus.Completed, outcome.Status);
        Assert.Contains("Przepływ 0 → 3: 6, minimalny koszt", outcome.Message);
    }

    [Fact]
    public async Task AlgorithmException_BecomesFailedOutcome_AndKeepsSteps()
    {
        var outcome = await RunAsync(new ThrowingAlgorithm(), TestGraphs.Path(3));

        Assert.Equal(RunStatus.Failed, outcome.Status);
        Assert.Contains("awaria", outcome.Message);
        Assert.Equal(2, outcome.Events.Count);
    }

    [Fact]
    public async Task StepsAreAvailableWhileAlgorithmRuns_AndCancelStopsIt()
    {
        var run = Runner.Start(new EndlessAlgorithm(), TestGraphs.Path(3), new Dictionary<string, int>());

        while (run.EventsFrom(0).Count < 5)
        {
            await Task.Delay(5);
        }
        Assert.False(run.IsComplete);

        run.Cancel();
        var outcome = await run.Completion;

        Assert.Equal(RunStatus.Cancelled, outcome.Status);
        Assert.True(outcome.Events.Count >= 5);
    }

    [Fact]
    public async Task Timeout_KeepsStepsRecordedSoFar()
    {
        var runner = new AlgorithmRunner(TimeSpan.FromMilliseconds(200));

        var outcome = await runner.Start(new EndlessAlgorithm(), TestGraphs.Path(3), new Dictionary<string, int>()).Completion;

        Assert.Equal(RunStatus.TimedOut, outcome.Status);
        Assert.NotEmpty(outcome.Events);
    }

    [Fact]
    public async Task LiveRun_ReplayedOnCanvas_MarksEverythingVisited()
    {
        var graph = Example("Siatka");
        var session = new VisualizationSession(TestGraphs.Canvas(graph)) { StepsPerSecond = 1000 };
        var run = Runner.Start(AlgorithmCatalog.All[1], graph, DefaultArguments(AlgorithmCatalog.All[1], graph));

        session.Start(run);
        await run.Completion;
        session.Tick(1f);

        Assert.True(session.Playback!.IsComplete);
        Assert.All(session.Canvas.Vertices, v => Assert.NotEqual(ElementState.Idle, v.State));
    }
}
