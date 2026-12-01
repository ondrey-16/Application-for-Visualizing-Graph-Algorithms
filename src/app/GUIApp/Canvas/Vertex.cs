using System.Numerics;

namespace GUIApp.Visualization;

/// <summary>
/// Wierzchołek na rysunku.
/// </summary>
public sealed class Vertex(int id, Vector2 position) : CanvasElement
{
    public int Id { get; } = id;

    /// <summary>
    /// Pozycja w przestrzeni wirtualnej [0,1]², niezależna od rozmiaru widoku.
    /// </summary>
    public Vector2 Position { get; internal set; } = position;
}
