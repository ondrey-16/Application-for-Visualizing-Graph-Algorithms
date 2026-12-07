using AVGA.GraphLibrary;

namespace AVGA.GraphVisControl.Tests;

public class GraphEventRecorderTests
{
    private static VisGraph<Graph<double>, double> Path(int vertexCount)
    {
        var graph = new Graph<double>(vertexCount);
        for (int v = 1; v < vertexCount; v++)
        {
            graph.AddEdge(v - 1, v, 1.0);
        }
        return new VisGraph<Graph<double>, double>(graph);
    }

    [Fact]
    public void NewRecorder_HasNoEvents()
    {
        using var recorder = new GraphEventRecorder(Path(3));

        Assert.Equal(0, recorder.Count);
        Assert.Empty(recorder.Events);
    }

    [Fact]
    public void Recorder_StoresEventsInEmissionOrder()
    {
        var graph = Path(3);
        using var recorder = new GraphEventRecorder(graph);

        graph.VisitVertex(0);
        graph.TraverseEdge(0, 1);
        graph.MarkPath([0, 1]);

        Assert.Equal(new IGraphEvent[]
        {
            new VertexVisitedEvent(0),
            new EdgeTraversedEvent(0, 1),
            new PathMarkedEvent([0, 1]),
        }, recorder.Events);
    }

    [Fact]
    public void Recorder_WithBfs_RecordsVisitsAndTraversals()
    {
        var graph = Path(3);
        using var recorder = new GraphEventRecorder(graph);

        graph.BFS().SearchFrom(0).ToList();

        Assert.Equal(new IGraphEvent[]
        {
            new VertexVisitedEvent(0),
            new EdgeTraversedEvent(0, 1),
            new VertexVisitedEvent(1),
            new EdgeTraversedEvent(1, 0),
            new EdgeTraversedEvent(1, 2),
            new VertexVisitedEvent(2),
            new EdgeTraversedEvent(2, 1),
        }, recorder.Events);
    }

    [Fact]
    public void StoppedGraph_EmitsNoEvents()
    {
        var graph = Path(3);
        using var recorder = new GraphEventRecorder(graph);

        graph.Stop();
        graph.BFS().SearchFrom(0).ToList();
        graph.MarkPath([0, 1, 2]);

        Assert.Equal(0, recorder.Count);
    }

    [Fact]
    public void RestartedGraph_EmitsEventsAgain()
    {
        var graph = Path(2);
        using var recorder = new GraphEventRecorder(graph);

        graph.Stop();
        graph.VisitVertex(0);
        graph.Start();
        graph.VisitVertex(1);

        Assert.Equal([new VertexVisitedEvent(1)], recorder.Events);
    }

    [Fact]
    public void Dispose_StopsRecording()
    {
        var graph = Path(2);
        var recorder = new GraphEventRecorder(graph);

        recorder.Dispose();
        graph.VisitVertex(0);

        Assert.Equal(0, recorder.Count);
    }

    [Fact]
    public void Events_ReturnsSnapshotNotLiveView()
    {
        var graph = Path(2);
        using var recorder = new GraphEventRecorder(graph);
        graph.VisitVertex(0);

        var events = recorder.Events;
        graph.VisitVertex(1);

        Assert.Single(events);
        Assert.Equal(2, recorder.Count);
    }

    [Fact]
    public void GetEvents_ReturnsEventsFromIndex()
    {
        var graph = Path(3);
        using var recorder = new GraphEventRecorder(graph);
        graph.VisitVertex(0);
        graph.VisitVertex(1);
        graph.VisitVertex(2);

        Assert.Equal([new VertexVisitedEvent(1), new VertexVisitedEvent(2)], recorder.GetEvents(1));
        Assert.Empty(recorder.GetEvents(3));
        Assert.Empty(recorder.GetEvents(10));
    }

    [Fact]
    public void ExceedingEventLimit_StopsAlgorithmAndKeepsRecordedEvents()
    {
        var graph = Path(5);
        using var recorder = new GraphEventRecorder(graph, maxEvents: 3);

        Assert.Throws<InvalidOperationException>(() => graph.BFS().SearchFrom(0).ToList());
        Assert.Equal(3, recorder.Count);
    }

    [Fact]
    public void Cancellation_StopsAlgorithmAtNextEvent()
    {
        var graph = Path(5);
        using var cancellation = new CancellationTokenSource();
        using var recorder = new GraphEventRecorder(graph, cancellation: cancellation.Token);
        graph.VisitVertex(0);

        cancellation.Cancel();

        Assert.Throws<OperationCanceledException>(() => graph.VisitVertex(1));
        Assert.Equal(1, recorder.Count);
    }

    [Fact]
    public async Task ConcurrentReading_WhileAlgorithmRuns_SeesGrowingPrefix()
    {
        var graph = Path(2000);
        using var recorder = new GraphEventRecorder(graph);

        var search = Task.Run(() => graph.DFS().SearchFrom(0).ToList());
        int previous = 0;
        while (!search.IsCompleted)
        {
            int count = recorder.GetEvents(0).Count;
            Assert.True(count >= previous);
            previous = count;
        }
        await search;

        Assert.Equal(recorder.Count, recorder.GetEvents(0).Count);
    }

    [Fact]
    public void AllGraphTypes_AreVisualGraphs()
    {
        IVisGraph[] graphs =
        [
            new VisGraph<Graph>(new Graph(2)), 
            new VisGraph<Graph<double>, double>(new Graph<double>(2)), 
            new VisGraph<DirectedGraph>(new DirectedGraph(2)), 
            new VisGraph<DirectedGraph<double>, double>(new DirectedGraph<double>(2)),
            new VisNetwork<Network<double>, double>(new Network<double>(2)),
            new VisCostNetwork<double, double>(new CostNetwork<double, double>(2)),   
        ];

        foreach (var graph in graphs)
        {
            using var recorder = new GraphEventRecorder(graph);
            graph.TraverseEdge(0, 1);
            graph.MarkPath([0, 1]);
            Assert.Equal(new IGraphEvent[] { new EdgeTraversedEvent(0, 1), new PathMarkedEvent([0, 1]) }, recorder.Events);
        }
    }
}
