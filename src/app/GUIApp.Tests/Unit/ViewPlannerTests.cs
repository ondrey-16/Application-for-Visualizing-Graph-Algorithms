using System.Numerics;
using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests.Unit;

public class ViewPlannerTests
{
    private static Vector2[] Arrange(IVisGraph graph) => new ViewPlanner().ArrangeStressMajorization(graph);

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void TinyGraphs_AreHandled(int vertexCount)
    {
        Assert.Equal(vertexCount, Arrange(new VisGraph<Graph>(new Graph(vertexCount))).Length);
    }

    [Fact]
    public void SingleVertex_IsCentered()
    {
        Assert.Equal(new Vector2(0.5f, 0.5f), Arrange(new VisGraph<Graph>(new Graph(1)))[0]);
    }

    [Fact]
    public void AllExamples_FitInUnitSquare_AndUseIt()
    {
        foreach (var source in ExampleGraphs.All)
        {
            var positions = Arrange(source.Create());

            Assert.All(positions, p =>
            {
                Assert.InRange(p.X, 0f, 1f);
                Assert.InRange(p.Y, 0f, 1f);
            });
            float extent = Math.Max(positions.Max(p => p.X) - positions.Min(p => p.X), positions.Max(p => p.Y) - positions.Min(p => p.Y));
            Assert.InRange(extent, 0.85f, 0.91f); // największy wymiar wypełnia kwadrat bez marginesów
        }
    }

    [Fact]
    public void Path_DistancesFollowGraphDistances()
    {
        var positions = Arrange(TestGraphs.Path(6));

        float neighbours = Vector2.Distance(positions[0], positions[1]);
        float ends = Vector2.Distance(positions[0], positions[5]);

        Assert.True(ends > 4 * neighbours);
    }

    [Fact]
    public void EdgeDirection_DoesNotChangeLayout()
    {
        Assert.Equal(Arrange(TestGraphs.Path(5)), Arrange(TestGraphs.DirectedPath(5)));
    }

    [Fact]
    public void DisconnectedVertices_DoNotOverlap()
    {
        var positions = Arrange(new VisGraph<Graph>(new Graph(4)));

        for (int i = 0; i < positions.Length; i++)
        {
            for (int j = i + 1; j < positions.Length; j++)
            {
                Assert.True(Vector2.Distance(positions[i], positions[j]) > 0.1f);
            }
        }
    }

    [Fact]
    public void Layout_IsDeterministic()
    {
        var source = ExampleGraphs.All[0];

        Assert.Equal(Arrange(source.Create()), Arrange(source.Create()));
    }
}
