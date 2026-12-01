using GUIApp.Models;

namespace GUIApp.Tests;

public class GraphFileParserTests
{
    [Fact]
    public void Parse_UnweightedEdges()
    {
        var graph = GraphFileParser.Parse("g", "0 1\n1 2\n", directed: false);

        Assert.Equal(3, graph.VertexCount);
        Assert.Equal([new EdgeDefinition(0, 1), new EdgeDefinition(1, 2)], graph.Edges);
        Assert.False(graph.IsWeighted);
    }

    [Fact]
    public void Parse_WeightsAndCosts_WithCommentsAndBlankLines()
    {
        var graph = GraphFileParser.Parse("g", "# komentarz\n0 1 2.5 3\n\n1 2 4 1\n", directed: true);

        Assert.Equal(new EdgeDefinition(0, 1, 2.5, 3), graph.Edges[0]);
        Assert.True(graph.IsWeighted);
        Assert.True(graph.Directed);
    }

    [Theory]
    [InlineData("0\n", "Wiersz 1")]
    [InlineData("0 1 2\n1 2\n", "Wiersz 2")]
    [InlineData("0 x\n", "Wiersz 1")]
    [InlineData("0 1 abc\n", "Wiersz 1")]
    [InlineData("2 2\n", "Wiersz 1")]
    [InlineData("# tylko komentarz\n", "żadnej krawędzi")]
    public void Parse_InvalidContent_ReportsProblem(string content, string expectedFragment)
    {
        var exception = Assert.Throws<GraphFormatException>(() => GraphFileParser.Parse("g", content, directed: false));

        Assert.Contains(expectedFragment, exception.Message);
    }

    [Fact]
    public void GraphFactory_DuplicatedUndirectedEdge_IsRejected()
    {
        var graph = GraphFileParser.Parse("g", "0 1\n1 0\n", directed: false);

        Assert.Throws<GraphFormatException>(() => GraphFactory.Create(graph));
    }

    [Fact]
    public void GraphFactory_AntiparallelEdgesInDirectedGraph_AreAllowed()
    {
        var graph = GraphFileParser.Parse("g", "0 1\n1 0\n", directed: true);

        Assert.Equal(2, GraphFactory.Create(graph).EdgeCount);
    }
}
