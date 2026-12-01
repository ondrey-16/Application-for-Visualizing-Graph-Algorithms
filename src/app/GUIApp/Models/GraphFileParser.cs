using System.Globalization;

namespace GUIApp.Models;

public sealed class GraphFormatException(string message) : Exception(message);

/// <summary>
/// Format pliku: jedna krawędź w wierszu - "from to" (graf nieważony), "from to weight" (graf ważony, sieć przepływowa)
/// albo "from to weight cost" (sieć z kosztami). Wierzchołki to liczby 0..n−1, liczby rzeczywiste zapisujemy z kropką.
/// Puste wiersze i komentarze (#) są pomijane. Zgodność danych z rodzajem grafu sprawdza <see cref="GraphFactory"/>.
/// </summary>
/// <remarks>
/// Parser jest po stronie aplikacji, aby niezależnie od kultury systemu czytać "2.5", wskazywać numer błędnego
/// wiersza i z jednego przebiegu rozpoznać, czy graf jest ważony.
/// </remarks>
public static class GraphFileParser
{
    public const int MaxVertices = 2000;

    public static GraphDefinition Parse(string name, string content, GraphKind kind)
    {
        var edges = new List<EdgeDefinition>();
        int? columns = null;
        string[] lines = content.Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            int number = i + 1;
            string[] tokens = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length is < 2 or > 4)
            {
                throw new GraphFormatException($"Wiersz {number}: oczekiwano 2–4 wartości, jest {tokens.Length}.");
            }
            if (columns is not null && tokens.Length != columns)
            {
                throw new GraphFormatException($"Wiersz {number}: niespójna liczba kolumn ({tokens.Length} zamiast {columns}).");
            }
            columns = tokens.Length;

            var edge = new EdgeDefinition(
                ParseVertex(tokens[0], number),
                ParseVertex(tokens[1], number),
                tokens.Length > 2 ? ParseNumber(tokens[2], number) : null,
                tokens.Length > 3 ? ParseNumber(tokens[3], number) : null);

            if (edge.From == edge.To)
            {
                throw new GraphFormatException($"Wiersz {number}: pętle własne nie są obsługiwane.");
            }
            edges.Add(edge);
        }

        if (edges.Count == 0)
        {
            throw new GraphFormatException("Plik nie zawiera żadnej krawędzi.");
        }

        int vertexCount = edges.Max(e => Math.Max(e.From, e.To)) + 1;
        if (vertexCount > MaxVertices)
        {
            throw new GraphFormatException($"Graf ma {vertexCount} wierzchołków, limit to {MaxVertices}.");
        }

        return new GraphDefinition(name, vertexCount, edges, kind);
    }

    private static int ParseVertex(string token, int line)
    {
        if (int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out int value))
        {
            return value;
        }
        throw new GraphFormatException($"Wiersz {line}: \"{token}\" nie jest numerem wierzchołka.");
    }

    private static double ParseNumber(string token, int line)
    {
        if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && double.IsFinite(value))
        {
            return value;
        }
        throw new GraphFormatException($"Wiersz {line}: \"{token}\" nie jest liczbą.");
    }
}
