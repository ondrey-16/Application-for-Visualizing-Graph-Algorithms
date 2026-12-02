using GUIApp.Visualization;

namespace GUIApp.Tests.Unit;

public class TimelineTests
{
    [Fact]
    public void NewTimeline_IsEmptyAndOpen_WithIdleInitialState()
    {
        var timeline = new Timeline(TestGraphs.Canvas(TestGraphs.Path(3)));

        Assert.Equal(0, timeline.Count);
        Assert.False(timeline.IsComplete);
        Assert.All(timeline.Initial.Vertices, m => Assert.Equal(Mark.None, m));
    }

    [Fact]
    public void Append_DoesNotTouchDisplayedCanvas()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        var timeline = new Timeline(canvas);

        timeline.Append(TestGraphs.Walk(3));

        Assert.Equal(5, timeline.Count);
        Assert.All(canvas.Vertices, v => Assert.Equal(Mark.None, v.Marks));
    }

    [Fact]
    public void Seek_ToAnyPosition_EqualsReplayFromStart()
    {
        // Długi przebieg, żeby przewijanie przechodziło przez wiele snapshotów (co 64 kroki).
        var graph = TestGraphs.Path(150);
        var events = TestGraphs.Walk(150);
        var canvas = TestGraphs.Canvas(graph);
        var timeline = new Timeline(canvas);
        timeline.Append(events);

        var random = new Random(7);
        int position = 0;
        for (int i = 0; i < 200; i++)
        {
            int target = random.Next(events.Length + 1);
            timeline.Seek(canvas, position, target);
            position = target;

            Assert.Equal(TestGraphs.Replay(graph, events.Take(target)), canvas.Snapshot(), SnapshotComparer.Instance);
        }
    }

    [Fact]
    public void Append_InChunks_GivesSameResultAsAtOnce()
    {
        var graph = TestGraphs.Path(100);
        var events = TestGraphs.Walk(100);
        var canvas = TestGraphs.Canvas(graph);
        var timeline = new Timeline(canvas);

        foreach (var chunk in events.Chunk(7))
        {
            timeline.Append(chunk);
        }
        timeline.Seek(canvas, 0, events.Length);

        Assert.Equal(TestGraphs.Replay(graph, events), canvas.Snapshot(), SnapshotComparer.Instance);
    }

    [Fact]
    public void Complete_ClosesTimeline()
    {
        var timeline = new Timeline(TestGraphs.Canvas(TestGraphs.Path(2)));

        timeline.Complete();

        Assert.True(timeline.IsComplete);
    }
}
