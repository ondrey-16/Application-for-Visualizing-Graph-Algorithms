using AVGA.GraphLibrary;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;

namespace GUIApp.Tests.Unit;

public class LibraryGraphsTests
{
    [Fact]
    public void IsDirected_DependsOnLibraryClass()
    {
        Assert.False(LibraryGraphs.IsDirected(new VisGraph<Graph>(new Graph(2))));
        Assert.False(LibraryGraphs.IsDirected(new VisGraph<Graph<double>, double>(new Graph<double>(2))));
        Assert.True(LibraryGraphs.IsDirected(new VisGraph<DirectedGraph>(new DirectedGraph(2))));
        Assert.True(LibraryGraphs.IsDirected(new VisGraph<DirectedGraph<double>, double>(new DirectedGraph<double>(2))));
        Assert.True(LibraryGraphs.IsDirected(new VisNetwork<Network<double>, double>(new Network<double>(2))));
        Assert.True(LibraryGraphs.IsDirected(new VisCostNetwork<double, double>(new CostNetwork<double, double>(2))));
    }

    [Fact]
    public void Edges_OfUndirectedGraph_AreListedOnce()
    {
        var graph = new Graph(3);
        graph.AddEdge(2, 0);
        graph.AddEdge(1, 2);

        Assert.Equal([(0, 2, null), (1, 2, null)], LibraryGraphs.Edges(new VisGraph<Graph>(graph)));
    }

    [Fact]
    public void Edges_OfDirectedGraph_KeepDirection()
    {
        var graph = new DirectedGraph(3);
        graph.AddEdge(2, 0);
        graph.AddEdge(0, 2);

        Assert.Equal([(0, 2, null), (2, 0, null)], LibraryGraphs.Edges(new VisGraph<DirectedGraph>(graph)));
    }

    [Fact]
    public void Labels_ShowWeightCapacityAndCost()
    {
        var weighted = new VisGraph<Graph<double>, double>(new Graph<double>(2));
        weighted.AddEdge(0, 1, 1.25);
        var network = new VisCostNetwork<double, double>(new CostNetwork<double, double>(2));
        network.AddEdgeWithCost(0, 1, 4, 0.5);
        Assert.Equal("1.25", LibraryGraphs.Label(weighted, 0, 1));
        Assert.Equal("4 / 0.5", LibraryGraphs.Label(network, 0, 1));
        Assert.Null(LibraryGraphs.Label(new VisGraph<Graph>(new Graph(2)), 0, 1));
    }

    [Fact]
    public void TypeName_IsReadable()
    {
        Assert.Equal("Graph", LibraryGraphs.TypeName(new VisGraph<Graph>(new Graph(1))));
        Assert.Equal("Network<double>", LibraryGraphs.TypeName(new VisNetwork<Network<double>, double>(new Network<double>(1))));
        Assert.Equal("CostNetwork<double, double>", LibraryGraphs.TypeName(new VisCostNetwork<double, double>(new CostNetwork<double, double>(1))));
    }

    [Fact]
    public void Examples_CoverEveryLibraryGraphClass()
    {
        var types = ExampleGraphs.All.Select(source => LibraryGraphs.TypeName(source.Create())).ToHashSet();

        Assert.Superset(new HashSet<string> { "Graph", "Graph<double>", "DirectedGraph", "Network<double>", "CostNetwork<double, double>" }, types);
    }
}
