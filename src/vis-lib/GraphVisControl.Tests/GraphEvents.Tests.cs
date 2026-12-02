namespace AVGA.GraphVisControl.Tests;

public class GraphEventsTests
{
    private sealed class FakeVisualizer : IGraphVisualizer
    {
        public List<string> Calls { get; } = new();
        public void VisitVertex(int v) => Calls.Add($"visit {v}");
        public void TraverseEdge(int u, int v) => Calls.Add($"traverse {u} {v}");
        public void MarkPath(IReadOnlyList<int> vertices) => Calls.Add($"path {string.Join(" ", vertices)}");
    }

    [Fact]
    public void VertexVisitedEvent_StoresVertex()
    {
        var e = new VertexVisitedEvent(5);

        Assert.Equal(5, e.V);
    }

    [Fact]
    public void VertexVisitedEvent_WithSameVertex_AreEqual()
    {
        Assert.Equal(new VertexVisitedEvent(2), new VertexVisitedEvent(2));
    }

    [Fact]
    public void VertexVisitedEvent_WithDifferentVertex_AreNotEqual()
    {
        Assert.NotEqual(new VertexVisitedEvent(2), new VertexVisitedEvent(3));
    }

    [Fact]
    public void EdgeTraversedEvent_StoresBothEndpoints()
    {
        var e = new EdgeTraversedEvent(1, 4);

        Assert.Equal(1, e.U);
        Assert.Equal(4, e.V);
    }

    [Fact]
    public void EdgeTraversedEvent_WithSameEndpoints_AreEqual()
    {
        Assert.Equal(new EdgeTraversedEvent(1, 4), new EdgeTraversedEvent(1, 4));
    }

    [Fact]
    public void EdgeTraversedEvent_WithReversedEndpoints_AreNotEqual()
    {
        Assert.NotEqual(new EdgeTraversedEvent(1, 4), new EdgeTraversedEvent(4, 1));
    }

    [Fact]
    public void PathMarkedEvent_StoresCopyOfVertices()
    {
        var vertices = new List<int> { 0, 2, 3 };

        var e = new PathMarkedEvent(vertices);
        vertices.Add(9);

        Assert.Equal([0, 2, 3], e.Vertices);
    }

    [Fact]
    public void PathMarkedEvent_WithSameVertices_AreEqualWithEqualHashCodes()
    {
        var a = new PathMarkedEvent([1, 2, 3]);
        var b = new PathMarkedEvent(new List<int> { 1, 2, 3 });

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void PathMarkedEvent_WithDifferentOrder_AreNotEqual()
    {
        Assert.NotEqual(new PathMarkedEvent([1, 2, 3]), new PathMarkedEvent([3, 2, 1]));
    }

    [Fact]
    public void Apply_DispatchesEachEventToItsVisualizerOperation()
    {
        var visualizer = new FakeVisualizer();

        new VertexVisitedEvent(3).Apply(visualizer);
        new EdgeTraversedEvent(4, 1).Apply(visualizer);
        new PathMarkedEvent([0, 1]).Apply(visualizer);

        Assert.Equal(["visit 3", "traverse 4 1", "path 0 1"], visualizer.Calls);
    }
}
