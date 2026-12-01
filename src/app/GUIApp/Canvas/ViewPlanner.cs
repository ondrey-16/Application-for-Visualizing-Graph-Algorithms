using System.Numerics;
using IGraphMethods = AVGA.GraphVisControlLibrary.IGraphMethods; // bez całej przestrzeni: biblioteka ma własne Queue<T>

namespace GUIApp.Visualization;

/// <summary>
/// Wyznacza początkowe położenia wierzchołków w przestrzeni wirtualnej [0,1]².
/// </summary>
/// <param name="maxIterations">Maksymalna liczba iteracji majoryzacji.</param>
/// <param name="tolerance">Względny spadek stresu, poniżej którego kończymy.</param>
/// <param name="margin">Margines od brzegów przestrzeni wirtualnej.</param>
public class ViewPlanner(int maxIterations = 300, double tolerance = 1e-5, double margin = 0.05)
{
    /// <summary>
    /// Układ metodą stress majorization (SMACOF, wariant lokalny Gansnera–Korena–Northa).
    /// Minimalizuje stress = Σ w_ij (‖x_i − x_j‖ − d_ij)², gdzie d_ij to odległość grafowa, a w_ij = d_ij⁻².
    /// Każda iteracja to transformata Guttmana liczona dla kolejnych wierzchołków - stress nie rośnie.
    /// </summary>
    /// <param name="graph">Dowolny graf biblioteki; kierunek krawędzi jest pomijany.</param>
    public Vector2[] ArrangeStressMajorization(IGraphMethods graph)
    {
        int n = graph.VertexCount;
        if (n == 0)
        {
            return [];
        }
        if (n == 1)
        {
            return [new Vector2(0.5f, 0.5f)];
        }

        double[,] distance = GraphDistances(graph);
        (double[] x, double[] y) = CircleStart(distance);
        double stress = Stress(x, y, distance);

        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            for (int i = 0; i < n; i++)
            {
                double sumX = 0;
                double sumY = 0;
                double sumW = 0;
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        continue;
                    }
                    double d = distance[i, j];
                    double w = 1 / (d * d);
                    double dx = x[i] - x[j];
                    double dy = y[i] - y[j];
                    double norm = Math.Max(Math.Sqrt(dx * dx + dy * dy), 1e-9);
                    sumX += w * (x[j] + d * dx / norm);
                    sumY += w * (y[j] + d * dy / norm);
                    sumW += w;
                }
                x[i] = sumX / sumW;
                y[i] = sumY / sumW;
            }

            double next = Stress(x, y, distance);
            if ((stress - next) / stress < tolerance)
            {
                break;
            }
            stress = next;
        }

        return Normalize(x, y);
    }

    /// <summary>
    /// Odległości grafowe (BFS z każdego wierzchołka, bez kierunku). Pary rozłączne dostają (największa odległość + 1).
    /// </summary>
    private static double[,] GraphDistances(IGraphMethods graph)
    {
        int n = graph.VertexCount;
        var neighbours = Enumerable.Range(0, n).Select(_ => new List<int>()).ToArray();
        for (int v = 0; v < n; v++)
        {
            foreach (int u in graph.GetNeighbours(v))
            {
                neighbours[v].Add(u);
                neighbours[u].Add(v);
            }
        }

        var distance = new double[n, n];
        var hops = new int[n];
        var queue = new Queue<int>();
        int longest = 1;

        for (int source = 0; source < n; source++)
        {
            Array.Fill(hops, -1);
            hops[source] = 0;
            queue.Enqueue(source);
            while (queue.TryDequeue(out int v))
            {
                foreach (int u in neighbours[v])
                {
                    if (hops[u] < 0)
                    {
                        hops[u] = hops[v] + 1;
                        queue.Enqueue(u);
                    }
                }
            }
            for (int target = 0; target < n; target++)
            {
                distance[source, target] = hops[target];
                longest = Math.Max(longest, hops[target]);
            }
        }

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i != j && distance[i, j] < 0)
                {
                    distance[i, j] = longest + 1;
                }
            }
        }
        return distance;
    }

    /// <summary>
    /// Deterministyczny start na okręgu o średnicy zbliżonej do średnicy grafu.
    /// </summary>
    private static (double[] X, double[] Y) CircleStart(double[,] distance)
    {
        int n = distance.GetLength(0);
        double radius = distance.Cast<double>().Max() / 2;
        var x = new double[n];
        var y = new double[n];
        for (int i = 0; i < n; i++)
        {
            double angle = 2 * Math.PI * i / n;
            x[i] = radius * Math.Cos(angle);
            y[i] = radius * Math.Sin(angle);
        }
        return (x, y);
    }

    private static double Stress(double[] x, double[] y, double[,] distance)
    {
        double stress = 0;
        for (int i = 0; i < x.Length; i++)
        {
            for (int j = i + 1; j < x.Length; j++)
            {
                double d = distance[i, j];
                double diff = Math.Sqrt((x[i] - x[j]) * (x[i] - x[j]) + (y[i] - y[j]) * (y[i] - y[j])) - d;
                stress += diff * diff / (d * d);
            }
        }
        return Math.Max(stress, 1e-12);
    }

    /// <summary>
    /// Skaluje jednolicie (zachowując proporcje) i centruje w [margin, 1 − margin]².
    /// </summary>
    private Vector2[] Normalize(double[] x, double[] y)
    {
        double minX = x.Min();
        double minY = y.Min();
        double extent = Math.Max(Math.Max(x.Max() - minX, y.Max() - minY), 1e-9);
        double scale = (1 - 2 * margin) / extent;
        double centerX = (minX + x.Max()) / 2;
        double centerY = (minY + y.Max()) / 2;

        return x.Select((_, i) => new Vector2(
            (float)(0.5 + (x[i] - centerX) * scale),
            (float)(0.5 + (y[i] - centerY) * scale))).ToArray();
    }
}
