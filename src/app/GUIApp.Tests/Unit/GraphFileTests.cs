using System.Globalization;
using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;

namespace GUIApp.Tests.Unit;

public class GraphFileTests
{
    private static IVisGraph Load(string content, GraphKind kind = GraphKind.Undirected) =>
        GraphFile.Load("plik", content, kind).Create();

    [Theory]
    [InlineData(GraphKind.Undirected, "0 1\n1 2", "Graph")]
    [InlineData(GraphKind.Undirected, "0 1 2\n1 2 3", "Graph<double>")]
    [InlineData(GraphKind.Directed, "0 1\n1 2", "DirectedGraph")]
    [InlineData(GraphKind.Directed, "0 1 2\n1 2 3", "DirectedGraph<double>")]
    [InlineData(GraphKind.FlowNetwork, "0 1 2\n1 2 3", "Network<double>")]
    [InlineData(GraphKind.CostNetwork, "0 1 2 5\n1 2 3 1", "CostNetwork<double, double>")]
    public void Load_ChoosesLibraryClassByKindAndColumns(GraphKind kind, string content, string expectedType)
    {
        var graph = Load(content, kind);

        Assert.Equal(expectedType, LibraryGraphs.TypeName(graph));
        Assert.Equal(3, graph.VertexCount);
    }

    [Fact]
    public void Load_SkipsCommentsAndBlankLines_AndNormalizesSpacing()
    {
        var graph = (VisGraph<Graph<double>, double>)Load("# graf\n\n0   1\t2.5\r\n  1 2 4  \n# koniec\n");

        Assert.Equal(2.5, graph.GetEdgeWeight(0, 1));
        Assert.Equal(4, graph.GetEdgeWeight(2, 1));
    }

    [Fact]
    public void Load_ReadsDecimalPoint_RegardlessOfSystemCulture()
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL");
        try
        {
            var graph = (VisGraph<Graph<double>, double>)Load("0 1 2.5");

            Assert.Equal(2.5, graph.GetEdgeWeight(0, 1));
            Assert.Equal("pl-PL", CultureInfo.CurrentCulture.Name); // kultura przywrócona
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void Source_CreatesNewIndependentGraphEachTime()
    {
        var source = GraphFile.Load("plik", "0 1 3", GraphKind.FlowNetwork);

        var first = (VisNetwork<Network<double>, double>)source.Create();
        first.FordFulkerson(0, 1);
        var second = (VisNetwork<Network<double>, double>)source.Create();

        Assert.NotSame(first, second);
        Assert.Equal(0, second.Graph.Flow.GetEdgeWeight(0, 1));
    }

    [Theory]
    [InlineData("", GraphKind.Undirected)]                   // pusty plik
    [InlineData("# tylko komentarz", GraphKind.Undirected)]
    [InlineData("0 x", GraphKind.Undirected)]                // nie liczba
    [InlineData("0 1 abc", GraphKind.Directed)]              // waga nie jest liczbą
    [InlineData("0 1 2\n1 2", GraphKind.Directed)]           // niespójna liczba kolumn
    [InlineData("0 1\n1 0", GraphKind.Undirected)]           // ta sama krawędź dwa razy
    [InlineData("0 1 2\n1 0 3", GraphKind.FlowNetwork)]      // krawędzie przeciwne w sieci
    [InlineData("0 1 -2", GraphKind.FlowNetwork)]            // ujemna przepustowość
    [InlineData("0 1 2", GraphKind.CostNetwork)]             // brak kosztu
    [InlineData("0 5000", GraphKind.Undirected)]             // za duży graf
    public void Load_InvalidData_IsReportedAsGraphFileException(string content, GraphKind kind)
    {
        var exception = Assert.Throws<GraphFileException>(() => GraphFile.Load("plik", content, kind));

        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
    }
}
