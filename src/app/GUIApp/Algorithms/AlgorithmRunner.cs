using System.Diagnostics;
using AVGA.GraphVisControlLibrary;
using GUIApp.Models;

namespace GUIApp.Algorithms;

public enum RunStatus
{
    Completed,
    TimedOut,
    Failed,
}

/// <param name="Elapsed">Czas działania bez narzutu wizualizacji (tylko dla zakończonego przebiegu).</param>
public sealed record RunOutcome(RunStatus Status, string Message, IReadOnlyList<IGraphEvent> Events, TimeSpan? Elapsed);

/// <summary>
/// Uruchamia algorytm w tle z limitem czasu i rejestruje jego zdarzenia.
/// Niezależnie od zakończenia (sukces, błąd, przekroczenie czasu) zwraca kroki zarejestrowane do tej chwili.
/// </summary>
public sealed class AlgorithmRunner(TimeSpan timeout, int maxEvents = 200_000)
{
    public async Task<RunOutcome> RunAsync(
        IGraphAlgorithm algorithm, GraphDefinition definition, IReadOnlyDictionary<string, int> arguments)
    {
        using var cancellation = new CancellationTokenSource(timeout);
        var graph = GraphFactory.Create(definition);
        // Bez "using": po przekroczeniu czasu rejestrator musi zostać podpięty,
        // żeby najbliższe zdarzenie przerwało algorytm działający jeszcze w tle.
        var recorder = new GraphEventRecorder(graph, maxEvents, cancellation.Token);

        try
        {
            string message = await Task.Run(() => algorithm.Run(graph, arguments)).WaitAsync(timeout);
            TimeSpan elapsed = await MeasureAsync(algorithm, definition, arguments);
            return new RunOutcome(RunStatus.Completed, message, recorder.Events, elapsed);
        }
        catch (Exception e) when (e is TimeoutException or OperationCanceledException)
        {
            await cancellation.CancelAsync();
            return new RunOutcome(RunStatus.TimedOut,
                $"Przekroczono limit czasu ({timeout.TotalSeconds:0.#} s).", recorder.Events, null);
        }
        catch (Exception e)
        {
            return new RunOutcome(RunStatus.Failed, $"Błąd: {e.Message}", recorder.Events, null);
        }
    }

    /// <summary>
    /// Mierzy osobny przebieg z wyłączonymi zdarzeniami (<see cref="GraphBase{T}.Stop"/>), czyli bez narzutu wizualizacji.
    /// </summary>
    private async Task<TimeSpan> MeasureAsync(
        IGraphAlgorithm algorithm, GraphDefinition definition, IReadOnlyDictionary<string, int> arguments)
    {
        var graph = GraphFactory.Create(definition);
        graph.Stop();

        return await Task.Run(() =>
        {
            var stopwatch = Stopwatch.StartNew();
            algorithm.Run(graph, arguments);
            return stopwatch.Elapsed;
        }).WaitAsync(timeout);
    }
}
