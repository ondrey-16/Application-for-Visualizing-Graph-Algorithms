using System.Numerics;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Tests;

internal static class TestGraphs
{
    /// <summary>
    /// Ścieżka 0 – 1 – … – (n−1).
    /// </summary>
    public static GraphDefinition Path(int vertexCount, GraphKind kind = GraphKind.Undirected) => new("ścieżka", vertexCount,
        Enumerable.Range(1, vertexCount - 1).Select(v => new EdgeDefinition(v - 1, v)).ToArray(), kind);

    public static CanvasManager Canvas(GraphDefinition graph) =>
        new(graph, Enumerable.Repeat(new Vector2(0.5f, 0.5f), graph.VertexCount).ToArray());
}
