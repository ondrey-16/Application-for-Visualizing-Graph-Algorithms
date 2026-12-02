using System.Numerics;

namespace GUIApp.Visualization;

/// <param name="Progress">Postęp przejścia od <paramref name="From"/> do <paramref name="To"/> (0..1).</param>
public readonly record struct VertexFrame(int Id, Vector2 Position, Mark From, Mark To, float Progress);

/// <param name="Progress">Postęp przejścia od <paramref name="From"/> do <paramref name="To"/> (0..1).</param>
public readonly record struct EdgeFrame(int Source, int Target, string? Label, Mark From, Mark To, float Progress);

/// <summary>
/// Niezmienna klatka rysunku. Powstaje w wątku UI i trafia do wątku renderującego, więc model rysunku
/// nie potrzebuje żadnych blokad.
/// </summary>
public sealed record CanvasFrame(IReadOnlyList<VertexFrame> Vertices, IReadOnlyList<EdgeFrame> Edges, bool Directed);
