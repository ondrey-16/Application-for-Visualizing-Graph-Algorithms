using System.Collections.ObjectModel;
using AVGA.GraphVisControlLibrary;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GUIApp.Algorithms;
using GUIApp.Models;
using GUIApp.Services;
using GUIApp.Visualization;

namespace GUIApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IFileDialogService _files;
    private readonly AlgorithmRunner _runner;
    private readonly ViewPlanner _planner = new();
    private GraphSource? _canvasSource;
    private IVisualGraph? _canvasGraph;
    private int _loadVersion;

    public MainViewModel(IFileDialogService files, AlgorithmRunner? runner = null)
    {
        _files = files;
        _runner = runner ?? new AlgorithmRunner(TimeSpan.FromSeconds(10));
        SelectedAlgorithm = Algorithms[0];
        SelectedGraph = Graphs[0];
    }

    public ObservableCollection<GraphSource> Graphs { get; } = new(ExampleGraphs.All);
    public IReadOnlyList<GraphKindOption> FileKinds => GraphKindOption.All;
    public IReadOnlyList<GraphAlgorithm> Algorithms => AlgorithmCatalog.All;
    public ObservableCollection<ParameterViewModel> Parameters { get; } = new();

    [ObservableProperty]
    public partial GraphSource? SelectedGraph { get; set; }

    [ObservableProperty]
    public partial GraphKindOption FileKind { get; set; } = GraphKindOption.All[0];

    [ObservableProperty]
    public partial GraphAlgorithm? SelectedAlgorithm { get; set; }

    [ObservableProperty]
    public partial CanvasManager? Canvas { get; set; }

    [ObservableProperty]
    public partial Playback? Playback { get; set; }

    [ObservableProperty]
    public partial AlgorithmRun? CurrentRun { get; set; }

    [ObservableProperty]
    public partial RunOutcome? Outcome { get; set; }

    [ObservableProperty]
    public partial string? Message { get; set; }

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial double Speed { get; set; } = 2;

    /// <summary>
    /// Bieżące przygotowywanie grafu (układ liczony w tle) - pozwala na nie poczekać, np. w testach.
    /// </summary>
    public Task Loading { get; private set; } = Task.CompletedTask;

    public bool IsRunning => CurrentRun is not null;

    public string GraphInfo => _canvasGraph is not IVisualGraph graph ? "" :
        $"{LibraryGraphs.TypeName(graph)}: {graph.VertexCount} wierzchołków, {graph.EdgeCount} krawędzi";

    public string OutcomeText => Outcome is null ? "" :
        $"{Outcome.Message}\nZarejestrowane kroki: {Outcome.Events.Count}" +
        (Outcome.Elapsed is TimeSpan elapsed ? $"\nCzas (bez wizualizacji): {elapsed.TotalMilliseconds:0.###} ms" : "");

    /// <summary>
    /// Ostatnia linia obrony: nieobsłużony wyjątek z wątku UI trafia tu zamiast zamykać aplikację (patrz App).
    /// </summary>
    public void ReportError(Exception exception)
    {
        Message = $"Nieoczekiwany błąd: {exception.Message}";
        IsBusy = false;
    }

    // ---------- odtwarzanie ----------

    public bool HasPlayback => Playback is not null;
    public bool IsPlaying => Playback?.IsPlaying ?? false;
    public int StepCount => Playback?.Count ?? 0;
    public string StepText => $"Krok {Position:0} / {StepCount}" + (IsRunning ? " …" : "");
    public string CurrentStepText => StepDescriber.Describe(Playback?.CurrentEvent);

    public double Position
    {
        get => Playback?.Position ?? 0;
        set => Playback?.SeekTo((int)Math.Round(value));
    }

    [RelayCommand]
    private void TogglePlay() => Playback?.Toggle();

    [RelayCommand]
    private void StepForward() => Playback?.Step(1);

    [RelayCommand]
    private void StepBack() => Playback?.Step(-1);

    [RelayCommand]
    private void GoToStart() => Playback?.JumpTo(0);

    [RelayCommand]
    private void GoToEnd() => Playback?.JumpTo(StepCount);

    // ---------- graf ----------

    [RelayCommand]
    private async Task OpenFile()
    {
        try
        {
            if (await _files.OpenGraphFileAsync() is not PickedFile file)
            {
                return;
            }
            var source = GraphFile.Load(file.Name, file.Content, FileKind.Kind);
            Graphs.Add(source);
            SelectedGraph = source;
        }
        catch (Exception e) when (e is GraphFileException or IOException or UnauthorizedAccessException)
        {
            Message = $"Nie wczytano pliku: {e.Message}";
        }
    }

    [RelayCommand]
    private async Task Relayout()
    {
        if (Canvas is CanvasManager canvas && _canvasGraph is IVisualGraph graph)
        {
            canvas.ApplyLayout(await Task.Run(() => _planner.ArrangeStressMajorization(graph)));
        }
    }

    partial void OnSelectedGraphChanged(GraphSource? value)
    {
        if (value is not null)
        {
            Loading = LoadAsync(value);
        }
    }

    /// <summary>
    /// Tworzy graf biblioteki i jego rysunek. Układ SMACOF liczy się w tle, a nowszy wybór unieważnia starszy.
    /// </summary>
    private async Task LoadAsync(GraphSource source)
    {
        int version = ++_loadVersion;
        IsBusy = true;
        try
        {
            var (graph, positions) = await Task.Run(() =>
            {
                var created = source.Create();
                return (created, _planner.ArrangeStressMajorization(created));
            });
            if (version != _loadVersion)
            {
                return;
            }

            _canvasSource = source;
            _canvasGraph = graph;
            Outcome = null;
            Message = null;
            Canvas = new CanvasManager(graph, positions);
        }
        catch (Exception e)
        {
            Message = $"Nie udało się przygotować grafu: {e.Message}";
        }
        finally
        {
            if (version == _loadVersion)
            {
                IsBusy = false;
            }
        }
    }

    // ---------- algorytm ----------

    partial void OnSelectedAlgorithmChanged(GraphAlgorithm? value) => ResetParameters();

    private void ResetParameters()
    {
        Parameters.Clear();
        if (SelectedAlgorithm is null || Canvas is null)
        {
            return;
        }
        int vertexCount = Canvas.Vertices.Count;
        foreach (var parameter in SelectedAlgorithm.Parameters)
        {
            Parameters.Add(new ParameterViewModel(parameter, parameter.DefaultValue(vertexCount), vertexCount - 1));
        }
    }

    /// <summary>
    /// Uruchamia algorytm i od razu odtwarza jego kroki - równolegle z działaniem algorytmu.
    /// </summary>
    [RelayCommand]
    private async Task Run()
    {
        if (IsRunning || IsBusy || Canvas is not CanvasManager canvas || _canvasSource is not GraphSource source
            || SelectedAlgorithm is not GraphAlgorithm algorithm)
        {
            return;
        }

        int vertexCount = canvas.Vertices.Count;
        if (Parameters.FirstOrDefault(p => !p.IsValid(vertexCount)) is ParameterViewModel invalid)
        {
            Message = $"{invalid.Label}: podaj numer wierzchołka 0–{vertexCount - 1}.";
            return;
        }

        Message = null;
        Outcome = null;
        var run = _runner.Start(algorithm, source, Parameters.ToDictionary(p => p.Parameter.Key, p => p.Vertex));
        CurrentRun = run;
        Playback = new Playback(canvas, run) { StepsPerSecond = Speed };
        Playback.Play();

        RunOutcome outcome = await run.Completion; // nie rzuca wyjątków - błąd algorytmu jest wynikiem
        if (CurrentRun == run)
        {
            CurrentRun = null;
            Outcome = outcome;
        }
    }

    [RelayCommand]
    private void Stop() => CurrentRun?.Cancel();

    // ---------- powiązania ----------

    partial void OnCanvasChanged(CanvasManager? value)
    {
        CurrentRun?.Cancel(); // przebieg dotyczył poprzedniego rysunku
        CurrentRun = null;
        Playback = null;
        ResetParameters();
        OnPropertyChanged(nameof(GraphInfo));
    }

    partial void OnPlaybackChanged(Playback? oldValue, Playback? newValue)
    {
        if (oldValue is not null)
        {
            oldValue.Changed -= RaisePlaybackChanged;
        }
        if (newValue is not null)
        {
            newValue.Changed += RaisePlaybackChanged;
        }
        RaisePlaybackChanged();
    }

    partial void OnCurrentRunChanged(AlgorithmRun? value)
    {
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(StepText));
    }

    partial void OnOutcomeChanged(RunOutcome? value) => OnPropertyChanged(nameof(OutcomeText));

    partial void OnSpeedChanged(double value)
    {
        if (Playback is not null)
        {
            Playback.StepsPerSecond = value;
        }
    }

    private void RaisePlaybackChanged()
    {
        OnPropertyChanged(nameof(HasPlayback));
        OnPropertyChanged(nameof(IsPlaying));
        OnPropertyChanged(nameof(StepCount));
        OnPropertyChanged(nameof(Position));
        OnPropertyChanged(nameof(StepText));
        OnPropertyChanged(nameof(CurrentStepText));
    }
}
