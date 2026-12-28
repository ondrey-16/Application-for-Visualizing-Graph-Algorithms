namespace AVGA.GraphLibrary;

/// <summary>
/// Representation of unweighted graphs operating on adjacency dictionary.
/// </summary>
public class DictionaryRepresentation : IUnweightedGraphMethods, ICloneable
{
    /// <summary>
    /// An adjacency structure.
    /// </summary>
    private readonly Dictionary<int, List<int>> _adjacencyDictionary;
    /// <summary>
    /// An array of counts of vertices incoming degrees.
    /// </summary>
    private readonly List<int> _inDegrees;
    /// <summary>
    /// An array of counts of vertices outgoing degrees.
    /// </summary>
    private readonly List<int> _outDegrees;
    public int VertexCount { get; }
    public int EdgeCount { get; private set; }
    /// <summary>
    /// A representation of graph as an adjacency structure.
    /// </summary>
    public Dictionary<int, List<int>> Representation { get => _adjacencyDictionary; }

    /// <summary>
    /// Constructs an object with representation of graphs reserved for V vertices.
    /// </summary>
    /// <param name="V">Count of vertices.</param>
    public DictionaryRepresentation(int V)
    {
        VertexCount = V;
        _inDegrees = Enumerable.Repeat(0, V).ToList();
        _outDegrees = Enumerable.Repeat(0, V).ToList();
        EdgeCount = 0;
        _adjacencyDictionary = Enumerable
            .Range(0, V)
            .Select(e => (e, new List<int>()))
            .ToDictionary();
    }
    /// <summary>
    /// Constructs an object with representation of graphs compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream.</param>
    /// <exception cref="InvalidDataCountException">Thrown when in read data line there is an invalid count of balid variables.</exception>
    /// <exception cref="InvalidReadTypeException">Thrown when a variable cannot be parsed from read stream.</exception>
    public DictionaryRepresentation(Stream s)
    {
        _inDegrees = new();
        _outDegrees = new();
        _adjacencyDictionary = new();

        string? line;

        using StreamReader sr = new(s);

        while ((line = sr.ReadLine()) is not null)
        {
            var separated = line.Split().ToList();
            if (separated.Count != 2)
            {
                throw new InvalidDataCountException(separated.Count, 2);
            }
            if (!int.TryParse(separated[0], out int u))
            {
                throw new InvalidReadTypeException(separated[0]);
            }
            if (!int.TryParse(separated[1], out int v))
            {
                throw new InvalidReadTypeException(separated[1]);
            }

            int maxL = Math.Max(u, v);

            if (maxL >= VertexCount)
            {
                for (int i = VertexCount; i <= maxL; i++)
                {
                    _adjacencyDictionary.Add(i, new List<int>());
                    _inDegrees.Add(0);
                    _outDegrees.Add(0);
                }

                VertexCount = maxL + 1;
            }

            if (HasEdge(u, v))
            {
                continue;
            }

            _adjacencyDictionary[u].Add(v);
            _inDegrees[v]++;
            _outDegrees[u]++;
            EdgeCount++;
        }
    }
    /// <summary>
    /// Adds the edge to graph's representation if doesn't exist.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <returns>If edge added successfully.</returns>
    public bool AddEdge(int u, int v)
    {
        if (EdgeValidator.CheckIfValid(u, v, VertexCount)
            && !_adjacencyDictionary[u].Contains(v))
        {
            _adjacencyDictionary[u].Add(v);
            EdgeCount++;
            _inDegrees[v]++;
            _outDegrees[u]++;

            return true;
        }

        return false;
    }
    public bool RemoveEdge(int u, int v)
    {
        if (EdgeValidator.CheckIfValid(u, v, VertexCount)
            && _adjacencyDictionary[u].Remove(v))
        {
            EdgeCount--;
            _inDegrees[v]--;
            _outDegrees[u]--;

            return true;
        }

        return false;
    }
    public int GetInDegree(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _inDegrees[v];
    }
    public int GetOutDegree(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _outDegrees[v];
    }
    public IEnumerable<int> GetNeighbours(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _adjacencyDictionary[v];
    }
    public bool HasEdge(int u, int v)
    {
        if (EdgeValidator.CheckIfValid(u, v, VertexCount))
        {
            return _adjacencyDictionary[u].Any(e => e == v);
        }

        return false;
    }
    public object Clone()
    {
        DictionaryRepresentation cloned = new(VertexCount);

        foreach (var (i, vertices) in _adjacencyDictionary)
        {
            cloned._adjacencyDictionary[i] = new List<int>(vertices.Count);
            foreach (var vertex in vertices)
            {
                cloned._adjacencyDictionary[i].Add(vertex);
            }
        }

        cloned.EdgeCount = EdgeCount;
        
        for (int i = 0; i < VertexCount; i++)
        {
            cloned._inDegrees[i] = _inDegrees[i];
            cloned._outDegrees[i] = _outDegrees[i];
        }

        return cloned;
    }

    /// <summary>
    /// Returns outgoing edges of vertex.
    /// </summary>
    /// <param name="v">Vertex</param>
    /// <returns>Collection of neighbours of the vertex.</returns>
    public IEnumerable<Edge> GetOutEdges(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _adjacencyDictionary[v].Select(e => new Edge(v, e));
    }
}


/// <summary>
/// Representation of weighted graphs operating on adjacency dictionary.
/// </summary>
/// <typeparam name="T">Type of edges weights.</typeparam>
public class DictionaryRepresentation<T> : IWeightedGraphMethods<T>, ICloneable
{
    /// <summary>
    /// An adjacency structure.
    /// </summary>
    private readonly Dictionary<int, List<(int vertex, T weight)>> _adjacencyDictionary;
    /// <summary>
    /// An array of counts of vertices incoming degrees.
    /// </summary>
    private readonly List<int> _inDegrees;
    /// <summary>
    /// An array of counts of vertices outgoing degrees.
    /// </summary>
    private readonly List<int> _outDegrees;
    public int VertexCount { get; }
    public int EdgeCount { get; private set; }
    /// <summary>
    /// A representation of graph as an adjacency structure.
    /// </summary>
    public Dictionary<int, List<(int, T)>> Representation { get => _adjacencyDictionary; }

    /// <summary>
    /// Constructs an object with representation of weighted graphs reserved for V vertices.
    /// </summary>
    /// <param name="V">Count of vertices.</param>
    public DictionaryRepresentation(int V)
    {
        VertexCount = V;
        _inDegrees = Enumerable.Repeat(0, V).ToList();
        _outDegrees = Enumerable.Repeat(0, V).ToList();
        EdgeCount = 0;
        _adjacencyDictionary = Enumerable
            .Range(0, V)
            .Select(e => (e, new List<(int, T)>()))
            .ToDictionary();
    }
    /// <summary>
    /// Constructs an object with representation of weighted graphs compatible with data read from stream.
    /// </summary>
    /// <param name="s">Graph data stream.</param>
    /// <exception cref="InvalidDataCountException">Thrown when in read data line there is an invalid count of balid variables.</exception>
    /// <exception cref="InvalidReadTypeException">Thrown when a variable cannot be parsed from read stream.</exception>
    /// <exception cref="DuplicatedEdgeException">Thrown when an edge appears while reading more than one time.</exception>
    public DictionaryRepresentation(Stream s, Func<List<string>, T> weightReader)
    {
        _inDegrees = new();
        _outDegrees = new();
        _adjacencyDictionary = new();

        string? line;

        using StreamReader sr = new(s);

        while ((line = sr.ReadLine()) is not null)
        {
            var separated = line.Split().ToList();
            if (separated.Count < 3)
            {
                throw new InvalidDataCountException(separated.Count, 3);
            }
            if (!int.TryParse(separated[0], out int u))
            {
                throw new InvalidReadTypeException(separated[0]);
            }
            if (!int.TryParse(separated[1], out int v))
            {
                throw new InvalidReadTypeException(separated[1]);
            }

            int maxL = Math.Max(u, v);

            if (maxL >= VertexCount)
            {
                for (int i = VertexCount; i <= maxL; i++)
                {
                    _adjacencyDictionary.Add(i, new List<(int, T)>());
                    _inDegrees.Add(0);
                    _outDegrees.Add(0);
                }

                VertexCount = maxL + 1;
            }

            if (HasEdge(u, v))
            {
                throw new DuplicatedEdgeException(u, v);
            }

            List<string> weightParts = new();
            for (int i = 2; i < separated.Count; i++)
            {
                weightParts.Add(separated[i]);
            }

            T readW = weightReader(weightParts);
            _adjacencyDictionary[u].Add((v, readW));
            _inDegrees[v]++;
            _outDegrees[u]++;
            EdgeCount++;
        }
    }

    /// <summary>
    /// Adds the edge to graph's representation if doesn't exist.
    /// </summary>
    /// <param name="u">Start of the edge.</param>
    /// <param name="v">End of the edge.</param>
    /// <param name="w">Weight of the edge.</param>
    /// <returns>If edge added successfully.</returns>
    public bool AddEdge(int u, int v, T w)
    {
        if (EdgeValidator.CheckIfValid(u, v, VertexCount)
            && !_adjacencyDictionary[u].Any(e => e.vertex == v))
        {
            _adjacencyDictionary[u].Add((v, w));
            EdgeCount++;
            _inDegrees[v]++;
            _outDegrees[u]++;

            return true;
        }

        return false;
    }
    public bool RemoveEdge(int u, int v)
    {
        if (EdgeValidator.CheckIfValid(u, v, VertexCount)
            && _adjacencyDictionary[u].Any(e => e.vertex == v))
        {
            _adjacencyDictionary[u].Remove(_adjacencyDictionary[u].First(e => e.vertex == v));
            EdgeCount--;
            _inDegrees[v]--;
            _outDegrees[u]--;

            return true;
        }

        return false;
    }
    public int GetInDegree(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _inDegrees[v];
    }
    public int GetOutDegree(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _outDegrees[v];
    }
    public IEnumerable<int> GetNeighbours(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _adjacencyDictionary[v].Select(e => e.vertex);
    }
    public T GetEdgeWeight(int u, int v)
    {
        EdgeValidator.IsValid(u, v, VertexCount);

        if (_adjacencyDictionary[u].Any(e => e.vertex == v))
        {
            return _adjacencyDictionary[u].FirstOrDefault(e => e.vertex == v).weight;
        }

        throw new NonExistingEdgeException(u, v);
    }
    public void SetEdgeWeight(int u, int v, T w)
    {
        EdgeValidator.IsValid(u, v, VertexCount);

        for (int i = 0; i < _adjacencyDictionary[u].Count; i++)
        {
            if (_adjacencyDictionary[u][i].vertex == v)
            {
                _adjacencyDictionary[u][i] = (v, w);
                return;
            }
        }

        throw new NonExistingEdgeException(u, v);
    }
    public bool HasEdge(int u, int v)
    {
        if (EdgeValidator.CheckIfValid(u, v, VertexCount))
        {
            return _adjacencyDictionary[u].Any(e => e.vertex == v);
        }

        return false;
    }
    public object Clone()
    {
        DictionaryRepresentation<T> cloned = new(VertexCount);

        foreach (var (i, edges) in _adjacencyDictionary)
        {
            cloned._adjacencyDictionary[i] = new List<(int vertex, T weight)>(edges.Count);
            foreach (var edge in edges)
            {
                cloned._adjacencyDictionary[i].Add(edge);
            }
        }

        cloned.EdgeCount = EdgeCount;
        
        for (int i = 0; i < VertexCount; i++)
        {
            cloned._inDegrees[i] = _inDegrees[i];
            cloned._outDegrees[i] = _outDegrees[i];
        }

        return cloned;
    }

    /// <summary>
    /// Returns outgoing edges of vertex.
    /// </summary>
    /// <param name="v">Vertex</param>
    /// <returns>Collection of neighbours of the vertex.</returns>
    public IEnumerable<Edge<T>> GetOutEdges(int v)
    {
        VertexValidator.IsValid(v, VertexCount);
        return _adjacencyDictionary[v].Select(e => new Edge<T>(v, e.vertex, e.weight));
    }
}
