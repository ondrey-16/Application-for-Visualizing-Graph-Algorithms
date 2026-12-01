using System.Numerics;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests;

public class ViewPlannerTests
{
    private static Vector2[] Arrange(GraphDefinition graph) =>
        new ViewPlanner().ArrangeStressMajorization(GraphFactory.Create(graph));

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void TinyGraphs_AreHandled(int vertexCount)
    {
        var graph = new GraphDefinition("mały", vertexCount, [], GraphKind.Undirected);

        Assert.Equal(vertexCount, Arrange(graph).Length);
    }

    [Fact]
    public void AllExamples_FitInUnitSquare()
    {
        foreach (var graph in ExampleGraphs.All)
        {
            Assert.All(Arrange(graph), p =>
            {
                Assert.InRange(p.X, 0f, 1f);
                Assert.InRange(p.Y, 0f, 1f);
            });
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
    public void Layout_IsDeterministic()
    {
        var graph = ExampleGraphs.All[0];

        Assert.Equal(Arrange(graph), Arrange(graph));
    }
}
