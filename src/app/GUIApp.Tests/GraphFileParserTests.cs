using AVGA.GraphVisControlLibrary;
using GUIApp.Models;

namespace GUIApp.Tests;

public class GraphFileParserTests
{
    [Fact]
    public void Parse_UnweightedEdges()
    {
        var graph = GraphFileParser.Parse("g", "0 1\n1 2\n", GraphKind.Undirected);

        Assert.Equal(3, graph.VertexCount);
        Assert.Equal([new EdgeDefinition(0, 1), new EdgeDefinition(1, 2)], graph.Edges);
        Assert.False(graph.IsWeighted);
    }

    [Fact]
    public void Parse_WeightsAndCosts_WithCommentsAndBlankLines()
    {
        var graph = GraphFileParser.Parse("g", "# komentarz\n0 1 2.5 3\n\n1 2 4 1\n", GraphKind.CostNetwork);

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
        var exception = Assert.Throws<GraphFormatException>(() => GraphFileParser.Parse("g", content, GraphKind.Undirected));

        Assert.Contains(expectedFragment, exception.Message);
    }
}

public class GraphFactoryTests
{
    private static GraphDefinition Graph(GraphKind kind, params EdgeDefinition[] edges) =>
        new("g", edges.Max(e => Math.Max(e.From, e.To)) + 1, edges, kind);

    [Theory]
    [InlineData(GraphKind.Undirected, false, "Graph")]
    [InlineData(GraphKind.Undirected, true, "Graph<double>")]
    [InlineData(GraphKind.Directed, false, "DirectedGraph")]
    [InlineData(GraphKind.Directed, true, "DirectedGraph<double>")]
    [InlineData(GraphKind.FlowNetwork, true, "Network<double>")]
    public void Create_ChoosesLibraryClassForKindAndData(GraphKind kind, bool weighted, string expectedType)
    {
        var graph = Graph(kind, new EdgeDefinition(0, 1, weighted ? 2 : null));

        Assert.Equal(expectedType, GraphFactory.TypeName(GraphFactory.Create(graph)));
    }

    [Fact]
    public void Create_CostNetwork()
    {
        var graph = Graph(GraphKind.CostNetwork, new EdgeDefinition(0, 1, 2, 5));

        var network = (CostNetwork<double, double>)GraphFactory.Create(graph);

        Assert.Equal((2.0, 5.0), network.GetEdgeWeight(0, 1));
    }

    [Fact]
    public void DuplicatedUndirectedEdge_IsRejected()
    {
        var graph = Graph(GraphKind.Undirected, new(0, 1), new(1, 0));

        Assert.Throws<GraphFormatException>(() => GraphFactory.Create(graph));
    }

    [Fact]
    public void AntiparallelEdgesInDirectedGraph_AreAllowed()
    {
        var graph = Graph(GraphKind.Directed, new(0, 1), new(1, 0));

        Assert.Equal(2, GraphFactory.Create(graph).EdgeCount);
    }

    [Theory]
    [InlineData(GraphKind.FlowNetwork, "0 1\n")]              // brak przepustowości
    [InlineData(GraphKind.FlowNetwork, "0 1 0\n")]            // przepustowość niedodatnia
    [InlineData(GraphKind.FlowNetwork, "0 1 2\n1 0 3\n")]     // krawędzie przeciwne
    [InlineData(GraphKind.CostNetwork, "0 1 2\n")]            // brak kosztu
    public void Network_RequirementsAreValidated(GraphKind kind, string content)
    {
        var graph = GraphFileParser.Parse("g", content, kind);

        Assert.Throws<GraphFormatException>(() => GraphFactory.Create(graph));
    }
}
