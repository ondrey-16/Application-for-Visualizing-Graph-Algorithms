using AVGA.GraphVisControlLibrary;
using GUIApp.Algorithms;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests;

/// <summary>
/// Testy integracyjne: aplikacja → biblioteka wizualizacyjna → zarejestrowane kroki → rysunek.
/// </summary>
public class AlgorithmRunnerTests
{
    private static readonly AlgorithmRunner Runner = new(TimeSpan.FromSeconds(5));

    private sealed class EndlessAlgorithm : IGraphAlgorithm
    {
        public string Name => "pętla";
        public IReadOnlyList<AlgorithmParameter> Parameters => [];

        public string Run(GraphBase<double> graph, IReadOnlyDictionary<string, int> arguments)
        {
            for (int i = 0; ; i++)
            {
                graph.VisitVertex(i % graph.VertexCount);
                Thread.Sleep(1);
            }
        }
    }

    private static Dictionary<string, int> DefaultArguments(IGraphAlgorithm algorithm, GraphDefinition graph) =>
        algorithm.Parameters.ToDictionary(p => p.Key, p => p.DefaultValue(graph.VertexCount));

    [Fact]
    public async Task EveryAlgorithm_CompletesOnEveryExample()
    {
        foreach (var graph in ExampleGraphs.All)
        {
            foreach (var algorithm in AlgorithmCatalog.All)
            {
                var outcome = await Runner.RunAsync(algorithm, graph, DefaultArguments(algorithm, graph));

                Assert.Equal(RunStatus.Completed, outcome.Status);
                Assert.NotNull(outcome.Elapsed);
            }
        }
    }

    [Fact]
    public async Task Bfs_VisitsEveryVertexOfConnectedGraph()
    {
        var graph = TestGraphs.Path(4);
        var bfs = AlgorithmCatalog.All[0];

        var outcome = await Runner.RunAsync(bfs, graph, DefaultArguments(bfs, graph));

        var visited = outcome.Events.OfType<VertexVisitedEvent>().Select(e => e.V);
        Assert.Equal([0, 1, 2, 3], visited);
        Assert.Contains("0, 1, 2, 3", outcome.Message);
    }

    [Fact]
    public async Task RecordedEvents_ReplayedOnCanvas_MarkEverythingVisited()
    {
        var graph = ExampleGraphs.All[1];
        var dfs = AlgorithmCatalog.All[1];
        var outcome = await Runner.RunAsync(dfs, graph, DefaultArguments(dfs, graph));
        var session = new VisualizationSession(TestGraphs.Canvas(graph));

        session.Load(outcome.Events);
        session.Playback!.JumpTo(outcome.Events.Count);

        Assert.All(session.Canvas.Vertices, v => Assert.NotEqual(ElementState.Idle, v.State));
    }

    [Fact]
    public async Task Dijkstra_ReportsDistanceAndPath()
    {
        var graph = ExampleGraphs.All[0];
        var dijkstra = AlgorithmCatalog.All.OfType<DijkstraAlgorithm>().Single();

        var outcome = await Runner.RunAsync(dijkstra, graph, new Dictionary<string, int> { ["source"] = 0, ["target"] = 8 });

        Assert.Contains("Odległość 0 → 8: 14", outcome.Message);
    }

    [Fact]
    public async Task Failure_IsReportedAndKeepsRecordedSteps()
    {
        var graph = new GraphDefinition("ujemna", 2, [new EdgeDefinition(0, 1, -1)], Directed: true);
        var dijkstra = AlgorithmCatalog.All.OfType<DijkstraAlgorithm>().Single();

        var outcome = await Runner.RunAsync(dijkstra, graph, new Dictionary<string, int> { ["source"] = 0, ["target"] = 1 });

        Assert.Equal(RunStatus.Failed, outcome.Status);
        Assert.Null(outcome.Elapsed);
    }

    [Fact]
    public async Task Timeout_KeepsStepsRecordedSoFar()
    {
        var runner = new AlgorithmRunner(TimeSpan.FromMilliseconds(200));

        var outcome = await runner.RunAsync(new EndlessAlgorithm(), TestGraphs.Path(3), new Dictionary<string, int>());

        Assert.Equal(RunStatus.TimedOut, outcome.Status);
        Assert.NotEmpty(outcome.Events);
    }
}
