namespace AVGA.GraphVisControlLibrary;

/// <summary>
/// Records events emitted by a graph while an algorithm runs. Playback (stepping, seeking, animation)
/// belongs to the visualization front-end, which receives the recorded <see cref="Events"/>.
/// </summary>
/// <example>
/// <code>
/// var graph = new Graph&lt;double&gt;(4);
/// graph.AddEdge(0, 1, 1.0);
/// using var recorder = new GraphEventRecorder(graph);
/// graph.BFS().SearchFrom(0).ToList();     // own algorithms call graph.VisitVertex / graph.TraverseEdge
/// IReadOnlyList&lt;IGraphEvent&gt; steps = recorder.Events;
/// </code>
/// </example>
/// <remarks>
/// Thread-safe: an algorithm may run on a worker thread while events are read elsewhere.
/// The recorder can also stop a running algorithm: after cancellation is requested or the event limit is exceeded,
/// the next reported event throws inside the algorithm.
/// </remarks>
public sealed class GraphEventRecorder : IDisposable
{
    private readonly IGraphWithEvent _graph;
    private readonly List<IGraphEvent> _events = new();
    private readonly Lock _lock = new();
    private readonly int _maxEvents;
    private readonly CancellationToken _cancellation;

    /// <param name="graph">Observed graph.</param>
    /// <param name="maxEvents">Maximum number of recorded events.</param>
    /// <param name="cancellation">Token stopping the algorithm at its next event.</param>
    public GraphEventRecorder(IGraphWithEvent graph, int maxEvents = int.MaxValue, CancellationToken cancellation = default)
    {
        _graph = graph;
        _maxEvents = maxEvents;
        _cancellation = cancellation;
        _graph.GraphEvent += OnGraphEvent;
    }

    /// <summary>
    /// Number of events recorded so far.
    /// </summary>
    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _events.Count;
            }
        }
    }

    /// <summary>
    /// A copy of events recorded so far, in emission order.
    /// </summary>
    public IReadOnlyList<IGraphEvent> Events
    {
        get
        {
            lock (_lock)
            {
                return _events.ToArray();
            }
        }
    }

    /// <summary>
    /// A copy of events recorded from the given index on - lets a visualization consume events while the algorithm runs.
    /// </summary>
    /// <param name="from">Index of the first event to return.</param>
    public IReadOnlyList<IGraphEvent> GetEvents(int from)
    {
        lock (_lock)
        {
            int start = Math.Clamp(from, 0, _events.Count);
            return _events.GetRange(start, _events.Count - start);
        }
    }

    /// <summary>
    /// Stops observing the graph.
    /// </summary>
    public void Dispose()
    {
        _graph.GraphEvent -= OnGraphEvent;
    }

    private void OnGraphEvent(object? sender, IGraphEvent graphEvent)
    {
        _cancellation.ThrowIfCancellationRequested();

        lock (_lock)
        {
            if (_events.Count >= _maxEvents)
            {
                throw new InvalidOperationException($"The limit of {_maxEvents} recorded events has been exceeded.");
            }

            _events.Add(graphEvent);
        }
    }
}
