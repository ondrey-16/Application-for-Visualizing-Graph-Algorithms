using System.Globalization;
using System.Text;
using AVGA.GraphVisControlLibrary;

namespace GUIApp.Models;

public sealed class GraphFileException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// Wczytywanie grafu z pliku tekstowego konstruktorami biblioteki (<c>Graph(Stream)</c>, <c>Network(Stream)</c>, …),
/// które czytają i sprawdzają dane. Aplikacja tylko porządkuje tekst: pomija puste wiersze i komentarze (#)
/// oraz ujednolica odstępy. Format wiersza: "from to", "from to weight" albo "from to capacity cost".
/// </summary>
public static class GraphFile
{
    public const int MaxVertices = 2000;

    /// <exception cref="GraphFileException">Gdy biblioteka odrzuci dane albo graf jest zbyt duży.</exception>
    public static GraphSource Load(string name, string content, GraphKind kind)
    {
        string data = Normalize(content);
        if (data.Length == 0)
        {
            throw new GraphFileException("Plik nie zawiera żadnej krawędzi.");
        }

        bool weighted = data.Split('\n')[0].Split(' ').Length > 2; // "from to" = graf nieważony
        var source = new GraphSource(name, () => Create(data, kind, weighted));

        IVisualGraph graph;
        try
        {
            graph = source.Create();
        }
        catch (Exception e)
        {
            throw new GraphFileException(e.Message, e);
        }
        if (graph.VertexCount > MaxVertices)
        {
            throw new GraphFileException($"Graf ma {graph.VertexCount} wierzchołków, limit to {MaxVertices}.");
        }
        return source;
    }

    private static IVisualGraph Create(string data, GraphKind kind, bool weighted)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(data));
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // biblioteka czyta liczby według bieżącej kultury
        try
        {
            return (kind, weighted) switch
            {
                (GraphKind.Undirected, false) => new Graph(stream),
                (GraphKind.Undirected, true) => new Graph<double>(stream),
                (GraphKind.Directed, false) => new DirectedGraph(stream),
                (GraphKind.Directed, true) => new DirectedGraph<double>(stream),
                (GraphKind.FlowNetwork, _) => new Network<double>(stream),
                (GraphKind.CostNetwork, _) => new CostNetwork<double, double>(stream),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
            };
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    private static string Normalize(string content) => string.Join('\n', content
        .Split('\n')
        .Select(line => line.Trim())
        .Where(line => line.Length > 0 && !line.StartsWith('#'))
        .Select(line => string.Join(' ', line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))));
}
