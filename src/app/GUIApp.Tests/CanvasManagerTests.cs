using System.Numerics;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests;

public class CanvasManagerTests
{
    [Fact]
    public void VisitVertex_MakesVertexActive()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));

        canvas.VisitVertex(1);

        Assert.Equal(ElementState.Active, canvas.Vertices[1].State);
        Assert.Equal(ElementState.Idle, canvas.Vertices[0].State);
    }

    [Fact]
    public void NextEvent_DemotesPreviousActiveElementToVisited()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));

        canvas.VisitVertex(0);
        canvas.TraverseEdge(0, 1);

        Assert.Equal(ElementState.Visited, canvas.Vertices[0].State);
        Assert.Equal(ElementState.Active, canvas.Edges[0].State);
    }

    [Fact]
    public void TraverseEdge_InUndirectedGraph_ColorsFromTraversalStart()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));

        canvas.TraverseEdge(2, 1);

        Assert.Equal(2, canvas.Edges[1].Source);
        Assert.Equal(1, canvas.Edges[1].Target);
    }

    [Fact]
    public void TraverseEdge_AgainstDirection_IsIgnoredInDirectedGraph()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3, GraphKind.Directed));

        canvas.TraverseEdge(1, 0);

        Assert.All(canvas.Edges, e => Assert.Equal(ElementState.Idle, e.State));
    }

    [Fact]
    public void Restore_ReturnsToSnapshotState()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(3));
        var initial = canvas.Snapshot();
        canvas.VisitVertex(0);
        canvas.TraverseEdge(0, 1);

        canvas.Restore(initial);

        Assert.Equal(initial, canvas.Snapshot(), SnapshotComparer.Instance);
    }

    [Fact]
    public void Update_AnimatesTowardStateAndStops()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        canvas.VisitVertex(0);

        for (int frame = 0; frame < 120; frame++)
        {
            canvas.Update(1 / 60f);
        }

        Assert.Equal(1f, canvas.Vertices[0].Fill);
        Assert.Equal(1f, canvas.Vertices[0].Emphasis);
        Assert.False(canvas.Update(1 / 60f));
    }

    [Fact]
    public void MoveVertex_ClampsToVirtualSpace()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));

        canvas.MoveVertex(0, new Vector2(1.5f, -0.2f));

        Assert.Equal(new Vector2(1, 0), canvas.Vertices[0].Position);
    }

    [Fact]
    public void HitTest_FindsVertexWithinRadius()
    {
        var canvas = TestGraphs.Canvas(TestGraphs.Path(2));
        canvas.MoveVertex(1, new Vector2(0.9f, 0.9f));

        Assert.Equal(1, canvas.HitTest(new Vector2(0.91f, 0.9f), 0.02f));
        Assert.Equal(-1, canvas.HitTest(new Vector2(0.2f, 0.2f), 0.02f));
    }
}

/// <summary>
/// Porównanie snapshotów po zawartości tablic (rekord porównuje tablice po referencji).
/// </summary>
internal sealed class SnapshotComparer : IEqualityComparer<CanvasSnapshot>
{
    public static SnapshotComparer Instance { get; } = new();

    public bool Equals(CanvasSnapshot? a, CanvasSnapshot? b) =>
        a is not null && b is not null
        && a.Vertices.SequenceEqual(b.Vertices)
        && a.Edges.SequenceEqual(b.Edges)
        && a.EdgeSources.SequenceEqual(b.EdgeSources)
        && a.ActiveVertex == b.ActiveVertex
        && a.ActiveEdge == b.ActiveEdge;

    public int GetHashCode(CanvasSnapshot snapshot) => snapshot.Vertices.Length;
}
