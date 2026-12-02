using AVGA.GraphVisControlLibrary;
using GUIApp.Visualization;

namespace GUIApp.Tests.Unit;

public class PlaybackTests
{
    /// <summary>
    /// Źródło kroków sterowane z testu - jak algorytm działający w tle.
    /// </summary>
    private sealed class GrowingSource : IStepSource
    {
        public List<IGraphEvent> Events { get; } = new();
        public bool IsComplete { get; set; }
        public IReadOnlyList<IGraphEvent> EventsFrom(int index) => Events.Skip(index).ToArray();
    }

    private static Playback Recorded(int vertexCount, out CanvasManager canvas)
    {
        canvas = TestGraphs.Canvas(TestGraphs.Path(vertexCount));
        return new Playback(canvas, new RecordedSteps(TestGraphs.Walk(vertexCount)));
    }

    [Fact]
    public void NewPlayback_HasAllRecordedSteps_AndStartsAtInitialState()
    {
        var playback = Recorded(3, out var canvas);

        Assert.Equal(5, playback.Count);
        Assert.True(playback.IsComplete);
        Assert.Equal(0, playback.Position);
        Assert.Null(playback.CurrentEvent);
        Assert.False(playback.IsPlaying);
    }

    [Fact]
    public void NewPlayback_ClearsPreviousRun_WithAnimation()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        canvas.VisitVertex(0);

        _ = new Playback(canvas, new RecordedSteps([]));

        Assert.Equal(Mark.None, canvas.Vertices[0].Marks);
        Assert.Equal(Mark.Visited | Mark.Current, canvas.Vertices[0].PreviousMarks);
        Assert.True(canvas.IsAnimating);
    }

    [Fact]
    public void Step_StaysWithinBounds()
    {
        var playback = Recorded(3, out _);

        playback.Step(-1);
        Assert.Equal(0, playback.Position);

        playback.JumpTo(100);
        Assert.Equal(5, playback.Position);

        playback.Step(1);
        Assert.Equal(5, playback.Position);
    }

    [Fact]
    public void MovingThroughSteps_UpdatesCanvasAndCurrentEvent()
    {
        var playback = Recorded(3, out var canvas);

        playback.JumpTo(2);

        Assert.Equal(new EdgeTraversedEvent(0, 1), playback.CurrentEvent);
        Assert.True(canvas.Edges[0].Marks.HasFlag(Mark.Current));

        playback.Step(-1);
        Assert.Equal(Mark.None, canvas.Edges[0].Marks);
    }

    [Fact]
    public void Tick_WhilePlaying_AdvancesByStepsPerSecond()
    {
        var playback = Recorded(5, out _);
        playback.StepsPerSecond = 4;

        playback.Play();          // pierwszy krok od razu
        playback.Tick(0.001);
        playback.Tick(0.5);       // + 2 kroki

        Assert.Equal(3, playback.Position);
    }

    [Fact]
    public void Tick_AtEndOfCompleteRun_StopsPlaying()
    {
        var playback = Recorded(3, out _);
        playback.StepsPerSecond = 100;

        playback.Play();
        playback.Tick(1);

        Assert.Equal(5, playback.Position);
        Assert.False(playback.IsPlaying);
    }

    [Fact]
    public void Play_AtEnd_RestartsFromBeginning()
    {
        var playback = Recorded(3, out _);
        playback.JumpTo(5);

        playback.Play();

        Assert.True(playback.IsPlaying);
        Assert.Equal(0, playback.Position);
    }

    [Fact]
    public void Play_WithEmptyCompleteRun_DoesNothing()
    {
        var playback = new Playback(TestGraphs.Canvas(TestGraphs.Path(2)), new RecordedSteps([]));

        playback.Play();

        Assert.False(playback.IsPlaying);
    }

    [Fact]
    public void LivePlayback_PlaysStepsAsTheyArrive_AndWaitsForMore()
    {
        var source = new GrowingSource();
        var playback = new Playback(TestGraphs.Canvas(TestGraphs.Path(4)), source) { StepsPerSecond = 100 };
        var events = TestGraphs.Walk(4);

        playback.Play();
        source.Events.AddRange(events.Take(3));
        playback.Tick(1);

        Assert.Equal(3, playback.Position);
        Assert.True(playback.IsPlaying); // algorytm jeszcze działa - czekamy

        source.Events.AddRange(events.Skip(3));
        source.IsComplete = true;
        playback.Tick(1);

        Assert.Equal(events.Length, playback.Position);
        Assert.False(playback.IsPlaying);
    }

    [Fact]
    public void LivePlayback_DoesNotBurstAfterWaiting()
    {
        var source = new GrowingSource();
        var playback = new Playback(TestGraphs.Canvas(TestGraphs.Path(10)), source) { StepsPerSecond = 2 };

        playback.Play();
        for (int frame = 0; frame < 120; frame++) // 2 s czekania na pierwszy krok
        {
            playback.Tick(1 / 60.0);
        }
        source.Events.AddRange(TestGraphs.Walk(10));
        playback.Tick(1 / 60.0);

        Assert.Equal(1, playback.Position);
    }

    [Fact]
    public void PausedPlayback_StillCollectsNewSteps()
    {
        var source = new GrowingSource();
        var playback = new Playback(TestGraphs.Canvas(TestGraphs.Path(3)), source);
        int changes = 0;
        playback.Changed += () => changes++;

        source.Events.AddRange(TestGraphs.Walk(3));
        playback.Tick(1);

        Assert.Equal(5, playback.Count);
        Assert.Equal(0, playback.Position);
        Assert.Equal(1, changes);
    }

    [Theory]
    [InlineData(1, 0.35)]
    [InlineData(8, 0.1)]
    [InlineData(100, 0.05)]
    public void StepsPerSecond_ScalesTransitionDuration(double stepsPerSecond, double expectedSeconds)
    {
        var playback = Recorded(2, out var canvas);

        playback.StepsPerSecond = stepsPerSecond;

        Assert.Equal(expectedSeconds, canvas.TransitionSeconds, 3);
    }
}
