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

    /// <summary>
    /// Źródło kroków sterowane z testu - jak algorytm działający w tle.
    /// </summary>
    private sealed class GrowingSource : IStepSource
    {
        public List<IGraphEvent> Events { get; } = new();
        public bool IsComplete { get; set; }
        public IReadOnlyList<IGraphEvent> EventsFrom(int index) => Events.Skip(index).ToArray();
    }

    private static Playback CreatePlayback(int vertexCount, out CanvasManager canvas, out IGraphEvent[] events)
    {
        canvas = TestGraphs.Canvas(TestGraphs.Path(vertexCount));
        events = WalkEvents(vertexCount);
        var timeline = new Timeline(canvas);
        timeline.Append(events);
        timeline.Complete();
        return new Playback(canvas, timeline);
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
    public void Tick_AtEndOfCompleteTimeline_StopsPlaying()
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

    [Fact]
    public void LiveSession_PlaysStepsAsTheyArrive_AndWaitsForMore()
    {
        var session = new VisualizationSession(TestGraphs.Canvas(TestGraphs.Path(4))) { StepsPerSecond = 100 };
        var source = new GrowingSource();
        var events = WalkEvents(4);

        session.Start(source);
        source.Events.AddRange(events.Take(3));
        session.Tick(1f);

        Assert.Equal(3, session.Playback!.Position);
        Assert.True(session.Playback.IsPlaying); // algorytm jeszcze działa - czekamy

        source.Events.AddRange(events.Skip(3));
        source.IsComplete = true;
        session.Tick(1f);

        Assert.Equal(events.Length, session.Playback.Position);
        Assert.False(session.Playback.IsPlaying);
    }

    [Fact]
    public void LiveSession_DoesNotBurstAfterWaiting()
    {
        var session = new VisualizationSession(TestGraphs.Canvas(TestGraphs.Path(10))) { StepsPerSecond = 2 };
        var source = new GrowingSource();

        session.Start(source);
        for (int frame = 0; frame < 120; frame++) // 2 s czekania na pierwszy krok
        {
            session.Tick(1 / 60f);
        }
        source.Events.AddRange(WalkEvents(10));
        session.Tick(1 / 60f);

        Assert.Equal(1, session.Playback!.Position);
    }

    [Fact]
    public void Start_AgainResetsCanvasToInitialState()
    {
        var session = new VisualizationSession(TestGraphs.Canvas(TestGraphs.Path(3)));
        session.Start(new RecordedSteps(WalkEvents(3)));
        session.Playback!.JumpTo(5);

        session.Start(new RecordedSteps(WalkEvents(3)));

        Assert.Equal(0, session.Playback.Position);
        Assert.All(session.Canvas.Vertices, v => Assert.Equal(ElementState.Idle, v.State));
    }
}
