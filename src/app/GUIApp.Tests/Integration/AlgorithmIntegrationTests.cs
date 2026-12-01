using AVGA.GraphVisControlLibrary;
using GUIApp.Algorithms;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests.Integration;

/// <summary>
/// Aplikacja → algorytmy biblioteki → zdarzenia → rysunek.
/// </summary>
public class AlgorithmIntegrationTests
{
    private static readonly AlgorithmRunner Runner = new(TimeSpan.FromSeconds(5));

    private static Task<RunOutcome> RunAsync(GraphAlgorithm algorithm, GraphSource graph, int source = 0, int? target = null)
    {
        var arguments = new Dictionary<string, int> { ["source"] = source, ["target"] = target ?? graph.Create().VertexCount - 1 };
        return Runner.Start(algorithm, graph, arguments).Completion;
    }

    private static CanvasManager FinalCanvas(GraphSource source, RunOutcome outcome)
    {
        var canvas = TestGraphs.Canvas(source.Create());
        canvas.Restore(TestGraphs.Replay(source.Create(), outcome.Events));
        return canvas;
    }

    public static TheoryData<string, string> SearchesOnConnectedExamples => new()
    {
        { "Przeszukiwanie wszerz (BFS)", "Graf ważony" },
        { "Przeszukiwanie wszerz (BFS)", "Siatka 5×5" },
        { "Przeszukiwanie w głąb (DFS)", "Graf Petersena" },
        { "Przeszukiwanie w głąb (DFS)", "Drzewo binarne" },
    };

    [Fact]
    public async Task EveryAlgorithm_OnEveryExample_CompletesWithMeasuredTime()
    {
        foreach (var source in ExampleGraphs.All)
        {
            foreach (var algorithm in AlgorithmCatalog.All)
            {
                var outcome = await RunAsync(algorithm, source);

                Assert.True(outcome.Status == RunStatus.Completed, $"{algorithm.Name} / {source.Name}: {outcome.Message}");
                Assert.NotNull(outcome.Elapsed);
            }
        }
    }

    [Fact]
    public async Task Bfs_RecordsExactlyTheLibraryEvents_WithoutTheMeasurementRun()
    {
        var outcome = await RunAsync(AlgorithmCatalog.BreadthFirstSearch, TestGraphs.Source(() => TestGraphs.Path(3)));

        Assert.Equal(new IGraphEvent[]
        {
            new VertexVisitedEvent(0), new EdgeTraversedEvent(0, 1), new VertexVisitedEvent(1),
            new EdgeTraversedEvent(1, 0), new EdgeTraversedEvent(1, 2), new VertexVisitedEvent(2),
            new EdgeTraversedEvent(2, 1),
        }, outcome.Events);
        Assert.Equal("Kolejność odwiedzin (3): 0, 1, 2", outcome.Message);
    }

    [Theory]
    [MemberData(nameof(SearchesOnConnectedExamples))]
    public async Task Search_OnConnectedGraph_LeavesSpanningTreeOnCanvas(string algorithmName, string exampleName)
    {
        var source = TestGraphs.Example(exampleName);
        var algorithm = AlgorithmCatalog.All.Single(a => a.Name == algorithmName);

        var canvas = FinalCanvas(source, await RunAsync(algorithm, source));

        Assert.All(canvas.Vertices, v => Assert.True(v.Marks.HasFlag(Mark.Visited)));
        Assert.Equal(canvas.Vertices.Count - 1, canvas.Edges.Count(e => e.Marks.HasFlag(Mark.Visited)));
    }

    [Fact]
    public async Task Bfs_TreeGivesShortestHopDistances()
    {
        var source = TestGraphs.Example("Siatka 5×5");
        var canvas = FinalCanvas(source, await RunAsync(AlgorithmCatalog.BreadthFirstSearch, source));

        // Na siatce odległość od rogu 0 to suma współrzędnych - głębokość w drzewie BFS musi być taka sama.
        var tree = canvas.Edges.Where(e => e.Marks.HasFlag(Mark.Visited)).ToList();
        var depth = new Dictionary<int, int> { [0] = 0 };
        var order = new List<int> { 0 };
        for (int i = 0; i < order.Count; i++)
        {
            int v = order[i];
            foreach (var edge in tree.Where(e => e.From == v || e.To == v))
            {
                int next = edge.From == v ? edge.To : edge.From;
                if (depth.TryAdd(next, depth[v] + 1))
                {
                    order.Add(next);
                }
            }
        }
        Assert.All(Enumerable.Range(0, 25), v => Assert.Equal(v / 5 + v % 5, depth[v]));
    }

    [Fact]
    public async Task WholeGraphSearch_VisitsEveryComponent()
    {
        var source = TestGraphs.Example("Graf niespójny");

        var outcome = await RunAsync(AlgorithmCatalog.WholeGraphSearch, source);
        var canvas = FinalCanvas(source, outcome);

        Assert.Contains("drzewa przeszukiwania: 4", outcome.Message);
        Assert.All(canvas.Vertices, v => Assert.True(v.Marks.HasFlag(Mark.Visited)));
        Assert.Equal(10 - 4, canvas.Edges.Count(e => e.Marks.HasFlag(Mark.Visited)));
    }

    [Fact]
    public async Task SearchFromVertex_DoesNotLeaveItsComponent()
    {
        var source = TestGraphs.Example("Graf niespójny");

        var canvas = FinalCanvas(source, await RunAsync(AlgorithmCatalog.DepthFirstSearch, source, source: 3));

        Assert.Equal([3, 4, 5, 6], canvas.Vertices.Where(v => v.Marks.HasFlag(Mark.Visited)).Select(v => v.Id));
    }

    [Fact]
    public async Task PathSearch_EndsWithMarkedPathOfExistingEdges()
    {
        var source = TestGraphs.Example("Graf skierowany (DAG)");
        var graph = source.Create();

        var outcome = await RunAsync(AlgorithmCatalog.PathSearch, source, 0, 7);
        var path = Assert.IsType<PathMarkedEvent>(outcome.Events[^1]).Vertices;
        var canvas = FinalCanvas(source, outcome);

        Assert.Equal(0, path[0]);
        Assert.Equal(7, path[^1]);
        Assert.All(path.Zip(path.Skip(1)), step => Assert.True(graph.HasEdge(step.First, step.Second)));
        Assert.Equal(path.Count - 1, canvas.Edges.Count(e => e.Marks.HasFlag(Mark.Path)));
        Assert.Contains(string.Join(" → ", path), outcome.Message);
    }

    [Fact]
    public async Task PathSearch_WithoutPath_MarksNothing()
    {
        var outcome = await RunAsync(AlgorithmCatalog.PathSearch, TestGraphs.Example("Graf skierowany (DAG)"), 7, 0);

        Assert.Equal("Brak ścieżki 7 → 0.", outcome.Message);
        Assert.DoesNotContain(outcome.Events, e => e is PathMarkedEvent);
    }

    [Fact]
    public async Task Search_OnNetworks_UsesWeightedLibrarySearchers()
    {
        foreach (var name in new[] { "Sieć przepływowa", "Sieć z kosztami" })
        {
            var outcome = await RunAsync(AlgorithmCatalog.BreadthFirstSearch, TestGraphs.Example(name));

            Assert.Equal(RunStatus.Completed, outcome.Status);
            Assert.Contains(outcome.Events, e => e is EdgeTraversedEvent);
        }
    }

    [Fact]
    public async Task AlgorithmException_BecomesFailedOutcome_AndKeepsSteps()
    {
        var failing = new GraphAlgorithm("błąd", [], (graph, _) =>
        {
            graph.VisitVertex(0);
            graph.VisitVertex(1);
            throw new InvalidOperationException("awaria");
        });

        var outcome = await Runner.Start(failing, TestGraphs.Source(() => TestGraphs.Path(3)), new Dictionary<string, int>()).Completion;

        Assert.Equal(RunStatus.Failed, outcome.Status);
        Assert.Contains("awaria", outcome.Message);
        Assert.Equal(2, outcome.Events.Count);
        Assert.Null(outcome.Elapsed);
    }

    [Fact]
    public async Task GraphCreationError_BecomesFailedOutcome()
    {
        var source = new GraphSource("zły", () => throw new InvalidDataException("brak danych"));

        var outcome = await Runner.Start(AlgorithmCatalog.BreadthFirstSearch, source, new Dictionary<string, int> { ["source"] = 0 }).Completion;

        Assert.Equal(RunStatus.Failed, outcome.Status);
        Assert.Empty(outcome.Events);
    }

    [Fact]
    public async Task InvalidStartVertex_IsReportedByLibrary()
    {
        var outcome = await RunAsync(AlgorithmCatalog.BreadthFirstSearch, TestGraphs.Source(() => TestGraphs.Path(3)), source: 7);

        Assert.Equal(RunStatus.Failed, outcome.Status);
    }

    [Fact]
    public async Task EventLimit_StopsRunawayAlgorithm()
    {
        var runner = new AlgorithmRunner(TimeSpan.FromSeconds(5), maxEvents: 10);

        var outcome = await runner.Start(EndlessAlgorithm(), TestGraphs.Source(() => TestGraphs.Path(3)), new Dictionary<string, int>()).Completion;

        Assert.Equal(RunStatus.Failed, outcome.Status);
        Assert.Equal(10, outcome.Events.Count);
    }

    [Fact]
    public async Task Timeout_KeepsStepsRecordedSoFar()
    {
        var runner = new AlgorithmRunner(TimeSpan.FromMilliseconds(200));

        var outcome = await runner.Start(EndlessAlgorithm(), TestGraphs.Source(() => TestGraphs.Path(3)), new Dictionary<string, int>()).Completion;

        Assert.Equal(RunStatus.TimedOut, outcome.Status);
        Assert.NotEmpty(outcome.Events);
    }

    [Fact]
    public async Task StepsAreAvailableWhileAlgorithmRuns_AndCancelStopsIt()
    {
        var run = Runner.Start(EndlessAlgorithm(), TestGraphs.Source(() => TestGraphs.Path(3)), new Dictionary<string, int>());

        while (run.EventsFrom(0).Count < 5)
        {
            await Task.Delay(5, TestContext.Current.CancellationToken);
        }
        Assert.False(run.IsComplete);

        run.Cancel();
        var outcome = await run.Completion;

        Assert.Equal(RunStatus.Cancelled, outcome.Status);
        Assert.True(outcome.Events.Count >= 5);
    }

    internal static GraphAlgorithm EndlessAlgorithm() => new("pętla", [], (graph, _) =>
    {
        for (int i = 0; ; i++)
        {
            graph.VisitVertex(i % graph.VertexCount);
            Thread.Sleep(1);
        }
    });
}
