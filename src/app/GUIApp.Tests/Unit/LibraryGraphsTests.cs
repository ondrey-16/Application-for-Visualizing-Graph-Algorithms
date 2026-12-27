using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;

namespace GUIApp.Tests.Unit;

public class LibraryGraphsTests
{
    private readonly GraphFactory graphFactory = new GraphFactory();
    private readonly GraphFactory<double> weightedGraphFactory = new GraphFactory<double>();
    private readonly DirectedGraphFactory digraphFactory = new DirectedGraphFactory();
    private readonly DirectedGraphFactory<double> weightedDigraphFactory = new DirectedGraphFactory<double>();
    private readonly NetworkFactory<double> networkFactory = new NetworkFactory<double>();
    private readonly CostNetworkFactory<double, double> costNetworkFactory = new CostNetworkFactory<double, double>();

    [Fact]
    public void IsDirected_DependsOnLibraryClass()
    {
        Assert.False(LibraryGraphs.IsDirected(graphFactory.buildVisGraph(2)));
        Assert.False(LibraryGraphs.IsDirected(weightedGraphFactory.buildVisGraph(2)));
        Assert.True(LibraryGraphs.IsDirected(digraphFactory.buildVisGraph(2)));
        Assert.True(LibraryGraphs.IsDirected(weightedDigraphFactory.buildVisGraph(2)));
        Assert.True(LibraryGraphs.IsDirected(networkFactory.buildVisGraph(2)));
        Assert.True(LibraryGraphs.IsDirected(costNetworkFactory.buildVisGraph(2)));
    }

    [Fact]
    public void Edges_OfUndirectedGraph_AreListedOnce()
    {
        var graph = new Graph(3);
        graph.AddEdge(2, 0);
        graph.AddEdge(1, 2);

        Assert.Equal([(0, 2, null), (1, 2, null)], LibraryGraphs.Edges(graphFactory.buildVisGraph(graph)));
    }

    [Fact]
    public void Edges_OfDirectedGraph_KeepDirection()
    {
        var graph = new DirectedGraph(3);
        graph.AddEdge(2, 0);
        graph.AddEdge(0, 2);

        Assert.Equal([(0, 2, null), (2, 0, null)], LibraryGraphs.Edges(digraphFactory.buildVisGraph(graph)));
    }

    [Fact]
    public void Labels_ShowWeightCapacityAndCost()
    {
        var weighted = weightedGraphFactory.buildVisGraph(2);
        weighted.AddEdge(0, 1, 1.25);
        var network = costNetworkFactory.buildVisGraph(2);
        network.AddEdgeWithCost(0, 1, 4, 0.5);
        Assert.Equal("1.25", LibraryGraphs.Label(weighted, 0, 1));
        Assert.Equal("4 / 0.5", LibraryGraphs.Label(network, 0, 1));
        Assert.Null(LibraryGraphs.Label(graphFactory.buildVisGraph(1), 0, 1));
    }

    [Fact]
    public void TypeName_IsReadable()
    {
        Assert.Equal("Graph", LibraryGraphs.TypeName(graphFactory.buildVisGraph(1)));
        Assert.Equal("Network<double>", LibraryGraphs.TypeName(networkFactory.buildVisGraph(1)));
        Assert.Equal("CostNetwork<double, double>", LibraryGraphs.TypeName(costNetworkFactory.buildVisGraph(1)));
    }

    [Fact]
    public void Examples_CoverEveryLibraryGraphClass()
    {
        var types = ExampleGraphs.All.Select(source => LibraryGraphs.TypeName(source.Create())).ToHashSet();

        Assert.Superset(new HashSet<string> { "Graph", "Graph<double>", "DirectedGraph", "Network<double>", "CostNetwork<double, double>" }, types);
    }
}
