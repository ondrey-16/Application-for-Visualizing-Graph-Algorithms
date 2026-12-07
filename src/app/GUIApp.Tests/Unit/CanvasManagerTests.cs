using System.Numerics;
using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;
using GUIApp.Visualization;

namespace GUIApp.Tests.Unit;

public class CanvasManagerTests
{
    [Fact]
    public void FromLibraryGraph_UndirectedEdgesAppearOnce()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(4));

        Assert.Equal(4, canvas.Vertices.Count);
        Assert.Equal([(0, 1), (1, 2), (2, 3)], canvas.Edges.Select(e => (e.From, e.To)));
        Assert.False(canvas.Directed);
    }

    [Fact]
    public void FromWeightedLibraryGraph_EdgesHaveLabels()
    {
        var graph = new VisGraph<DirectedGraph<double>, double>(new DirectedGraph<double>(2));
        graph.AddEdge(0, 1, 2.5);

        var canvas = TestGraphs.Canvas(graph);

        Assert.True(canvas.Directed);
        Assert.Equal("2.5", canvas.Edges[0].Label);
    }

    [Fact]
    public void VisitVertex_MarksVisitedAndCurrent()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));

        canvas.VisitVertex(1);

        Assert.Equal(Mark.Visited | Mark.Current, canvas.Vertices[1].Marks);
        Assert.Equal(Mark.None, canvas.Vertices[0].Marks);
    }

    [Fact]
    public void EachEvent_MovesCurrentMarkToItsElement()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));

        canvas.VisitVertex(0);
        canvas.TraverseEdge(0, 1);

        Assert.Equal(Mark.Visited, canvas.Vertices[0].Marks);
        Assert.True(canvas.Edges[0].Marks.HasFlag(Mark.Current));
    }

    [Fact]
    public void TraverseEdge_TowardUnvisitedVertex_IsSearchTreeEdge()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        canvas.VisitVertex(0);

        canvas.TraverseEdge(0, 1);

        Assert.Equal(Mark.Visited | Mark.Current, canvas.Edges[0].Marks);
    }

    [Fact]
    public void TraverseEdge_TowardVisitedVertex_IsOnlyExamined()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        canvas.VisitVertex(1);

        canvas.TraverseEdge(0, 1);

        Assert.Equal(Mark.Examined | Mark.Current, canvas.Edges[0].Marks);
    }

    [Fact]
    public void TreeEdge_ExaminedBackwards_StaysTreeEdge()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        canvas.VisitVertex(0);
        canvas.TraverseEdge(0, 1);
        canvas.VisitVertex(1);

        canvas.TraverseEdge(1, 0);

        Assert.True(canvas.Edges[0].Marks.HasFlag(Mark.Visited));
        Assert.Equal(1, canvas.Edges[0].Source);
    }

    [Fact]
    public void TraverseEdge_InUndirectedGraph_ColorsFromTraversalStart()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));

        canvas.TraverseEdge(2, 1);

        Assert.Equal(2, canvas.Edges[1].Source);
        Assert.Equal(1, canvas.Edges[1].Target);
    }

    [Theory]
    [InlineData(1, 0)]   // pod prąd w grafie skierowanym
    [InlineData(0, 2)]   // brak krawędzi
    [InlineData(5, 6)]   // poza grafem
    public void TraverseEdge_NotInGraph_IsIgnored(int u, int v)
    {
        var canvas = TestGraphs.Canvas(TestGraphs.DirectedPath(3));

        canvas.TraverseEdge(u, v);

        Assert.All(canvas.Edges, e => Assert.Equal(Mark.None, e.Marks));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void VisitVertex_OutOfRange_IsIgnored(int v)
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));

        canvas.VisitVertex(v);

        Assert.All(canvas.Vertices, vertex => Assert.Equal(Mark.None, vertex.Marks));
    }

    [Fact]
    public void MarkPath_MarksVerticesAndEdgesInPathDirection()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(4));

        canvas.MarkPath([3, 2, 1]);

        Assert.Equal([false, true, true, true], canvas.Vertices.Select(v => v.Marks.HasFlag(Mark.Path)));
        Assert.Equal([false, true, true], canvas.Edges.Select(e => e.Marks.HasFlag(Mark.Path)));
        Assert.Equal(3, canvas.Edges[2].Source);
    }

    [Fact]
    public void MarkPath_ReplacesPreviousPath_AndEmptyPathClearsIt()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(4));

        canvas.MarkPath([0, 1]);
        canvas.MarkPath([2, 3]);
        Assert.Equal([false, false, true, true], canvas.Vertices.Select(v => v.Marks.HasFlag(Mark.Path)));

        canvas.MarkPath([]);
        Assert.All(canvas.Vertices.Concat<CanvasElement>(canvas.Edges), e => Assert.False(e.Marks.HasFlag(Mark.Path)));
    }

    [Fact]
    public void MarkPath_KeepsSearchMarks()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        canvas.VisitVertex(0);

        canvas.MarkPath([0, 1]);

        Assert.Equal(Mark.Visited | Mark.Path, canvas.Vertices[0].Marks);
    }

    [Fact]
    public void Restore_ReturnsToSnapshot_AndKeepsTrackingCurrentAndPath()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        canvas.VisitVertex(0);
        canvas.MarkPath([0, 1]);
        canvas.VisitVertex(2);
        var snapshot = canvas.Snapshot();
        canvas.MarkPath([]);
        canvas.VisitVertex(1);

        canvas.Restore(snapshot);
        Assert.Equal(snapshot, canvas.Snapshot(), SnapshotComparer.Instance);

        canvas.VisitVertex(1);   // Current musi zniknąć z wierzchołka przywróconego ze snapshotu
        canvas.MarkPath([]);     // tak samo ścieżka
        Assert.Equal(Mark.Visited, canvas.Vertices[2].Marks);
        Assert.Equal(Mark.Visited, canvas.Vertices[0].Marks);
    }

    [Fact]
    public void AnimateFrom_StartsTransitionsOnlyForChangedElements()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        var before = canvas.Snapshot();
        int version = canvas.Version;

        canvas.VisitVertex(1);
        canvas.AnimateFrom(before);

        Assert.True(canvas.IsAnimating);
        Assert.True(canvas.Version > version);
        Assert.Equal(Mark.None, canvas.Vertices[1].PreviousMarks);
        Assert.Equal(canvas.Time, canvas.Vertices[1].ChangedAt);
        Assert.Equal(double.NegativeInfinity, canvas.Vertices[0].ChangedAt);
    }

    [Fact]
    public void AnimateFrom_WithoutChanges_DoesNothing()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        int version = canvas.Version;

        canvas.AnimateFrom(canvas.Snapshot());

        Assert.False(canvas.IsAnimating);
        Assert.Equal(version, canvas.Version);
    }

    [Fact]
    public void CaptureFrame_ReportsTransitionProgress()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        canvas.TransitionSeconds = 0.2;
        var before = canvas.Snapshot();
        canvas.VisitVertex(0);
        canvas.AnimateFrom(before);

        Assert.Equal(0f, canvas.CaptureFrame().Vertices[0].Progress);
        canvas.Advance(0.1);
        Assert.Equal(0.5f, canvas.CaptureFrame().Vertices[0].Progress, 3);
        canvas.Advance(0.2);
        Assert.Equal(1f, canvas.CaptureFrame().Vertices[0].Progress);
        Assert.False(canvas.IsAnimating);
    }

    [Fact]
    public void CaptureFrame_IsIndependentOfLaterChanges()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        var frame = canvas.CaptureFrame();

        canvas.VisitVertex(0);
        canvas.MoveVertex(0, Vector2.One);

        Assert.Equal(Mark.None, frame.Vertices[0].To);
        Assert.NotEqual(Vector2.One, frame.Vertices[0].Position);
    }

    [Fact]
    public void MoveVertex_ClampsToVirtualSpace_AndRequestsRedraw()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        int version = canvas.Version;

        canvas.MoveVertex(0, new Vector2(1.5f, -0.2f));

        Assert.Equal(new Vector2(1, 0), canvas.Vertices[0].Position);
        Assert.True(canvas.Version > version);
    }

    [Fact]
    public void HitTest_FindsVertexWithinRadius()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        canvas.MoveVertex(1, new Vector2(0.9f, 0.9f));

        Assert.Equal(1, canvas.HitTest(new Vector2(0.91f, 0.9f), 0.02f));
        Assert.Equal(-1, canvas.HitTest(new Vector2(0.2f, 0.2f), 0.02f));
    }

    [Fact]
    public void CreateIdleCopy_HasSameStructureWithoutMarks()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.DirectedPath(3));
        canvas.VisitVertex(0);

        var copy = canvas.CreateIdleCopy();

        Assert.Equal(canvas.Positions(), copy.Positions());
        Assert.Equal(canvas.Edges.Select(e => (e.From, e.To)), copy.Edges.Select(e => (e.From, e.To)));
        Assert.True(copy.Directed);
        Assert.All(copy.Vertices, v => Assert.Equal(Mark.None, v.Marks));
    }
}
