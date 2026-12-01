using AVGA.GraphVisControlLibrary;
using GUIApp.Algorithms;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests.Integration;

/// <summary>
/// Cały przepływ aplikacji bez GUI: plik → biblioteka → układ → algorytm w tle → odtwarzanie na żywo → rysunek.
/// </summary>
public class PipelineIntegrationTests
{
    private static readonly AlgorithmRunner Runner = new(TimeSpan.FromSeconds(5));

    /// <summary>
    /// Odtwarza przebieg tak jak widok: klatka po klatce, aż przebieg się zamknie i odtwarzanie dojdzie do końca.
    /// </summary>
    private static async Task<Playback> PlayToEndAsync(CanvasManager canvas, AlgorithmRun run, double stepsPerSecond = 1000)
    {
        var playback = new Playback(canvas, run) { StepsPerSecond = stepsPerSecond };
        playback.Play();
        while (!playback.IsComplete || playback.IsPlaying)
        {
            playback.Tick(1 / 60.0);
            canvas.Advance(1 / 60.0);
            await Task.Yield();
        }
        return playback;
    }

    [Fact]
    public async Task FileToCanvas_DepthFirstSearch_EndsInSameStateAsReplay()
    {
        var source = GraphFile.Load("plik", "# trójkąt z ogonem\n0 1 1.5\n1 2 2\n2 0 1\n2 3 4\n", GraphKind.Undirected);
        var graph = source.Create();
        var canvas = new CanvasManager(graph, new ViewPlanner().ArrangeStressMajorization(graph));
        var run = Runner.Start(AlgorithmCatalog.DepthFirstSearch, source, new Dictionary<string, int> { ["source"] = 0 });

        var playback = await PlayToEndAsync(canvas, run);
        var outcome = await run.Completion;

        Assert.Equal(outcome.Events.Count, playback.Count);
        Assert.Equal(TestGraphs.Replay(graph, outcome.Events), canvas.Snapshot(), SnapshotComparer.Instance);
        Assert.Equal(["1", "1.5", "2", "4"], canvas.Edges.Select(e => e.Label!).Order());
    }

    [Fact]
    public async Task LivePlayback_ShowsStepsBeforeAlgorithmFinishes()
    {
        var gate = new ManualResetEventSlim();
        var slow = new GraphAlgorithm("wolny", [], (graph, _) =>
        {
            graph.VisitVertex(0);
            graph.TraverseEdge(0, 1);
            gate.Wait(TimeSpan.FromSeconds(5)); // algorytm "myśli"
            graph.VisitVertex(1);
            return "gotowe";
        });
        var source = TestGraphs.Source(() => TestGraphs.Path(2));
        var canvas = TestGraphs.Canvas(source.Create());
        var run = Runner.Start(slow, source, new Dictionary<string, int>());
        var playback = new Playback(canvas, run) { StepsPerSecond = 1000 };
        playback.Play();

        while (playback.Position < 2)
        {
            playback.Tick(1 / 60.0);
            await Task.Delay(1, TestContext.Current.CancellationToken);
        }
        Assert.False(run.IsComplete);
        Assert.True(playback.IsPlaying);
        Assert.True(canvas.Edges[0].Marks.HasFlag(Mark.Current));

        gate.Set();
        await run.Completion;
        playback.Tick(1);
        playback.Tick(1);

        Assert.Equal(3, playback.Position);
        Assert.False(playback.IsPlaying);
    }

    [Fact]
    public async Task FailedRun_RemainsReplayable()
    {
        var failing = new GraphAlgorithm("błąd", [], (graph, _) =>
        {
            graph.VisitVertex(0);
            graph.TraverseEdge(0, 1);
            throw new InvalidOperationException("awaria");
        });
        var source = TestGraphs.Source(() => TestGraphs.Path(2));
        var canvas = TestGraphs.Canvas(source.Create());
        var run = Runner.Start(failing, source, new Dictionary<string, int>());

        var playback = await PlayToEndAsync(canvas, run);
        playback.JumpTo(1);

        Assert.Equal(RunStatus.Failed, (await run.Completion).Status);
        Assert.Equal(2, playback.Count);
        Assert.Equal(Mark.Visited | Mark.Current, canvas.Vertices[0].Marks);
    }

    [Fact]
    public async Task SecondRun_OnSameCanvas_StartsFromCleanState()
    {
        var source = TestGraphs.Example("Graf Petersena");
        var canvas = TestGraphs.Canvas(source.Create());
        var arguments = new Dictionary<string, int> { ["source"] = 0, ["target"] = 9 };

        await PlayToEndAsync(canvas, Runner.Start(AlgorithmCatalog.BreadthFirstSearch, source, arguments));
        var second = Runner.Start(AlgorithmCatalog.PathSearch, source, arguments);
        await PlayToEndAsync(canvas, second);

        var expected = TestGraphs.Replay(source.Create(), (await second.Completion).Events);
        Assert.Equal(expected, canvas.Snapshot(), SnapshotComparer.Instance);
    }

    [Fact]
    public async Task Rewinding_AfterLiveRun_ReproducesEveryIntermediateState()
    {
        var source = TestGraphs.Example("Graf ważony");
        var graph = source.Create();
        var canvas = TestGraphs.Canvas(graph);
        var run = Runner.Start(AlgorithmCatalog.DepthFirstSearch, source, new Dictionary<string, int> { ["source"] = 4 });
        var playback = await PlayToEndAsync(canvas, run);
        var events = (await run.Completion).Events;

        for (int position = playback.Count; position >= 0; position--)
        {
            playback.JumpTo(position);
            Assert.Equal(TestGraphs.Replay(graph, events.Take(position)), canvas.Snapshot(), SnapshotComparer.Instance);
        }
    }
}
