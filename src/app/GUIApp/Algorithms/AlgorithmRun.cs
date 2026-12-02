using System.Diagnostics;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;
using GUIApp.Visualization;

namespace GUIApp.Algorithms;

public enum RunStatus
{
    Completed,
    Failed,
    TimedOut,
    Cancelled,
}

/// <param name="Elapsed">Czas działania bez narzutu wizualizacji (tylko dla zakończonego przebiegu).</param>
public sealed record RunOutcome(RunStatus Status, string Message, IReadOnlyList<IGraphEvent> Events, TimeSpan? Elapsed);

/// <summary>
/// Ustawienia uruchamiania algorytmów: limit czasu i limit liczby kroków.
/// </summary>
public sealed class AlgorithmRunner(TimeSpan timeout, int maxEvents = 200_000)
{
    public AlgorithmRun Start(GraphAlgorithm algorithm, GraphSource graph, IReadOnlyDictionary<string, int> arguments) =>
        new(algorithm, graph, arguments, timeout, maxEvents);
}

/// <summary>
/// Przebieg algorytmu w tle. Kroki są dostępne od razu, w trakcie działania (<see cref="IStepSource"/>),
/// więc wizualizacja biegnie równolegle z algorytmem. <see cref="Completion"/> nigdy nie kończy się wyjątkiem:
/// błąd algorytmu, przekroczenie czasu i przerwanie stają się wynikiem, a zarejestrowane kroki zostają.
/// </summary>
public sealed class AlgorithmRun : IStepSource
{
    private readonly CancellationTokenSource _cancellation;
    private readonly GraphEventRecorder? _recorder;
    private volatile bool _cancelledByUser;

    internal AlgorithmRun(GraphAlgorithm algorithm, GraphSource source,
        IReadOnlyDictionary<string, int> arguments, TimeSpan timeout, int maxEvents)
    {
        _cancellation = new CancellationTokenSource(timeout);
        try
        {
            var graph = source.Create();
            _recorder = new GraphEventRecorder(graph, maxEvents, _cancellation.Token);
            Completion = RunAsync(algorithm, graph, source, arguments, timeout);
        }
        catch (Exception e)
        {
            Completion = Task.FromResult(new RunOutcome(RunStatus.Failed, $"Błąd: {e.Message}", [], null));
        }
    }

    public Task<RunOutcome> Completion { get; }

    public bool IsComplete => Completion.IsCompleted;

    public IReadOnlyList<IGraphEvent> EventsFrom(int index) => _recorder?.GetEvents(index) ?? [];

    /// <summary>
    /// Przerywa algorytm przy jego najbliższym zgłoszonym kroku.
    /// </summary>
    public void Cancel()
    {
        _cancelledByUser = true;
        _cancellation.Cancel();
    }

    /// <remarks>
    /// Po anulowaniu nie czekamy na wątek algorytmu: rejestrator zostaje podpięty i najbliższe zgłoszone zdarzenie
    /// przerwie algorytm wyjątkiem, który nie wychodzi poza ten przebieg.
    /// </remarks>
    private async Task<RunOutcome> RunAsync(GraphAlgorithm algorithm, IVisualGraph graph, GraphSource source,
        IReadOnlyDictionary<string, int> arguments, TimeSpan timeout)
    {
        try
        {
            string message = await Task.Run(() => algorithm.Run(graph, arguments)).WaitAsync(_cancellation.Token);
            TimeSpan elapsed = await MeasureAsync(algorithm, source, arguments, timeout);
            return Outcome(RunStatus.Completed, message, elapsed);
        }
        catch (OperationCanceledException) when (_cancelledByUser)
        {
            return Outcome(RunStatus.Cancelled, "Przerwano na żądanie.");
        }
        catch (Exception e) when (e is OperationCanceledException or TimeoutException)
        {
            return Outcome(RunStatus.TimedOut, $"Przekroczono limit czasu ({timeout.TotalSeconds:0.#} s).");
        }
        catch (Exception e)
        {
            return Outcome(RunStatus.Failed, $"Błąd: {e.Message}");
        }
    }

    private RunOutcome Outcome(RunStatus status, string message, TimeSpan? elapsed = null) =>
        new(status, message, _recorder!.Events, elapsed);

    /// <summary>
    /// Mierzy osobny przebieg z wyłączonymi zdarzeniami (<see cref="IVisualGraph.Stop"/>), czyli bez narzutu wizualizacji.
    /// </summary>
    private static async Task<TimeSpan> MeasureAsync(GraphAlgorithm algorithm, GraphSource source,
        IReadOnlyDictionary<string, int> arguments, TimeSpan timeout)
    {
        var graph = source.Create();
        graph.Stop();

        return await Task.Run(() =>
        {
            var stopwatch = Stopwatch.StartNew();
            algorithm.Run(graph, arguments);
            return stopwatch.Elapsed;
        }).WaitAsync(timeout);
    }
}
