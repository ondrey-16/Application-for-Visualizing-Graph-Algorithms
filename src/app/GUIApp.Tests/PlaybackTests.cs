using AVGA.GraphVisControlLibrary;
using GUIApp.Visualization;

namespace GUIApp.Tests;

public class PlaybackTests
{
    /// <summary>
    /// Przejście ścieżki 0 → 1 → … : odwiedzenie, krawędź, odwiedzenie, …
    /// </summary>
    private static IGraphEvent[] WalkEvents(int vertexCount)
    {
        var events = new List<IGraphEvent> { new VertexVisitedEvent(0) };
        for (int v = 1; v < vertexCount; v++)
        {
            events.Add(new EdgeTraversedEvent(v - 1, v));
            events.Add(new VertexVisitedEvent(v));
        }
        return events.ToArray();
    }

    private static Playback CreatePlayback(int vertexCount, out CanvasManager canvas, out IGraphEvent[] events)
    {
        canvas = TestGraphs.Canvas(TestGraphs.Path(vertexCount));
        events = WalkEvents(vertexCount);
        return new Playback(canvas, new Timeline(canvas, events, canvas.Snapshot()));
    }

    [Fact]
    public void NewPlayback_StartsInInitialState()
    {
        var playback = CreatePlayback(3, out var canvas, out _);

        Assert.Equal(0, playback.Position);
        Assert.Null(playback.CurrentEvent);
        Assert.All(canvas.Vertices, v => Assert.Equal(ElementState.Idle, v.State));
    }

    [Fact]
    public void Step_MovesWithinBounds()
    {
        var playback = CreatePlayback(3, out _, out var events);

        playback.Step(-1);
        Assert.Equal(0, playback.Position);

        playback.JumpTo(events.Length);
        playback.Step(1);
        Assert.Equal(events.Length, playback.Position);
    }

    [Fact]
    public void SeekTo_AnyPosition_MatchesSequentialApplication()
    {
        // Długi przebieg, żeby przewijanie przechodziło przez wiele snapshotów.
        var playback = CreatePlayback(150, out var canvas, out var events);
        var reference = TestGraphs.Canvas(TestGraphs.Path(150));
        var expected = new List<CanvasSnapshot> { reference.Snapshot() };
        foreach (var graphEvent in events)
        {
            graphEvent.Apply(reference);
            expected.Add(reference.Snapshot());
        }

        var random = new Random(1);
        for (int i = 0; i < 300; i++)
        {
            int target = random.Next(events.Length + 1);
            playback.SeekTo(target);
            Assert.Equal(expected[target], canvas.Snapshot(), SnapshotComparer.Instance);
        }
    }

    [Fact]
    public void Tick_WhilePlaying_AdvancesByStepsPerSecond()
    {
        var playback = CreatePlayback(5, out _, out _);
        playback.StepsPerSecond = 4;

        playback.Play();          // pierwszy krok od razu
        playback.Tick(0.001f);
        playback.Tick(0.5f);      // + 2 kroki

        Assert.Equal(3, playback.Position);
    }

    [Fact]
    public void Tick_AtEnd_StopsPlaying()
    {
        var playback = CreatePlayback(3, out _, out var events);
        playback.StepsPerSecond = 100;

        playback.Play();
        playback.Tick(1f);

        Assert.Equal(events.Length, playback.Position);
        Assert.False(playback.IsPlaying);
    }

    [Fact]
    public void Play_AtEnd_RestartsFromBeginning()
    {
        var playback = CreatePlayback(3, out _, out var events);
        playback.JumpTo(events.Length);

        playback.Play();

        Assert.True(playback.IsPlaying);
        Assert.Equal(0, playback.Position);
    }

    [Fact]
    public void CurrentEvent_IsLastAppliedEvent()
    {
        var playback = CreatePlayback(3, out _, out var events);

        playback.JumpTo(2);

        Assert.Equal(events[1], playback.CurrentEvent);
        Assert.Equal("Przejście krawędzią 0 → 1", StepDescriber.Describe(playback.CurrentEvent));
    }
}
