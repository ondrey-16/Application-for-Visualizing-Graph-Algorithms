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
    private readonly ViewPlanner _planner = new();
    private readonly AlgorithmRunner _runner = new(TimeSpan.FromSeconds(10));
    private GraphKindOption _selectedKind = GraphKindOption.Of(GraphKind.Undirected);
    private IVisualGraph? _libraryGraph;
    private int _sessionVersion;

    public MainViewModel(IFileDialogService files)
    {
        _files = files;
        SelectedGraph = Graphs[0];
    }

    public ObservableCollection<GraphDefinition> Graphs { get; } = new(ExampleGraphs.All);
    public IReadOnlyList<GraphKindOption> Kinds => GraphKindOption.All;
    public ObservableCollection<IGraphAlgorithm> AvailableAlgorithms { get; } = new();
    public ObservableCollection<ParameterViewModel> Parameters { get; } = new();

    [ObservableProperty]
    public partial GraphDefinition? SelectedGraph { get; set; }

    [ObservableProperty]
    public partial IGraphAlgorithm? SelectedAlgorithm { get; set; }

    [ObservableProperty]
    public partial VisualizationSession? Session { get; set; }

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
    /// Rodzaj grafu (klasa biblioteki). Zmiana przebudowuje rysunek, zachowując położenia wierzchołków.
    /// </summary>
    public GraphKindOption SelectedKind
    {
        get => _selectedKind;
        set
        {
            if (value is not null && SetProperty(ref _selectedKind, value))
            {
                _ = BuildSessionAsync();
            }
        }
    }

    public bool IsRunning => CurrentRun is not null;

    public string GraphInfo => Session?.Canvas.Graph is not GraphDefinition graph || _libraryGraph is null ? "" :
        $"{GraphFactory.TypeName(_libraryGraph)}: {graph.VertexCount} wierzchołków, {graph.Edges.Count} krawędzi";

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

    // ---------- odtwarzanie (stan pochodny od sesji) ----------

    public bool HasPlayback => Session?.Playback is not null;
    public bool IsPlaying => Session?.Playback?.IsPlaying ?? false;
    public int StepCount => Session?.Playback?.Count ?? 0;
    public string StepText => $"Krok {Position:0} / {StepCount}" + (IsRunning ? " …" : "");
    public string CurrentStepText => StepDescriber.Describe(Session?.Playback?.CurrentEvent);

    public double Position
    {
        get => Session?.Playback?.Position ?? 0;
        set => Session?.Playback?.SeekTo((int)Math.Round(value));
    }

    [RelayCommand]
    private void TogglePlay() => Session?.Playback?.Toggle();

    [RelayCommand]
    private void StepForward() => Session?.Playback?.Step(1);

    [RelayCommand]
    private void StepBack() => Session?.Playback?.Step(-1);

    [RelayCommand]
    private void GoToStart() => Session?.Playback?.JumpTo(0);

    [RelayCommand]
    private void GoToEnd() => Session?.Playback?.JumpTo(StepCount);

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
            var graph = GraphFileParser.Parse(file.Name, file.Content, SelectedKind.Kind);
            GraphFactory.Create(graph); // walidacja zgodności danych z rodzajem grafu
            Graphs.Add(graph);
            SelectedGraph = graph;
        }
        catch (Exception e) when (e is GraphFormatException or IOException or UnauthorizedAccessException)
        {
            Message = $"Nie wczytano pliku: {e.Message}";
        }
    }

    [RelayCommand]
    private async Task Relayout()
    {
        if (Session is VisualizationSession session && _libraryGraph is IVisualGraph graph)
        {
            session.Canvas.ApplyLayout(await Task.Run(() => _planner.ArrangeStressMajorization(graph)));
        }
    }

    partial void OnSelectedGraphChanged(GraphDefinition? value)
    {
        if (value is not null)
        {
            SetProperty(ref _selectedKind, GraphKindOption.Of(value.Kind), nameof(SelectedKind));
            _ = BuildSessionAsync();
        }
    }

    /// <summary>
    /// Tworzy rysunek bieżącego grafu. Układ SMACOF liczy się w tle, a nowszy wybór unieważnia starszy.
    /// Dla tej samej struktury (zmiana rodzaju grafu) zachowuje obecne położenia.
    /// </summary>
    private async Task BuildSessionAsync()
    {
        if (SelectedGraph is null)
        {
            return;
        }

        var definition = SelectedGraph with { Kind = SelectedKind.Kind };
        int version = ++_sessionVersion;
        IsBusy = true;
        try
        {
            var graph = GraphFactory.Create(definition);
            var positions = Session is VisualizationSession old && ReferenceEquals(old.Canvas.Graph.Edges, definition.Edges)
                ? old.Canvas.Positions()
                : await Task.Run(() => _planner.ArrangeStressMajorization(graph));
            if (version != _sessionVersion)
            {
                return;
            }

            _libraryGraph = graph;
            Outcome = null;
            Message = null;
            Session = new VisualizationSession(new CanvasManager(definition, positions)) { StepsPerSecond = Speed };
            UpdateAvailableAlgorithms(graph);
        }
        catch (GraphFormatException e)
        {
            Message = e.Message;
            SetProperty(ref _selectedKind, GraphKindOption.Of(Session?.Canvas.Graph.Kind ?? GraphKind.Undirected), nameof(SelectedKind));
        }
        catch (Exception e)
        {
            ReportError(e);
        }
        finally
        {
            if (version == _sessionVersion)
            {
                IsBusy = false;
            }
        }
    }

    // ---------- algorytm ----------

    private void UpdateAvailableAlgorithms(IVisualGraph graph)
    {
        var previous = SelectedAlgorithm;
        AvailableAlgorithms.Clear();
        foreach (var algorithm in AlgorithmCatalog.All.Where(a => a.Supports(graph)))
        {
            AvailableAlgorithms.Add(algorithm);
        }
        SelectedAlgorithm = previous is not null && AvailableAlgorithms.Contains(previous) ? previous : AvailableAlgorithms.FirstOrDefault();
        ResetParameters();
    }

    partial void OnSelectedAlgorithmChanged(IGraphAlgorithm? value) => ResetParameters();

    private void ResetParameters()
    {
        Parameters.Clear();
        if (SelectedAlgorithm is null || Session is null)
        {
            return;
        }
        int vertexCount = Session.Canvas.Graph.VertexCount;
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
        if (IsRunning || Session is not VisualizationSession session || SelectedAlgorithm is not IGraphAlgorithm algorithm)
        {
            return;
        }

        int vertexCount = session.Canvas.Graph.VertexCount;
        if (InvalidParameter(vertexCount) is ParameterViewModel invalid)
        {
            Message = $"{invalid.Label}: podaj numer wierzchołka 0–{vertexCount - 1}.";
            return;
        }

        Message = null;
        Outcome = null;
        var arguments = Parameters.ToDictionary(p => p.Parameter.Key, p => (int)p.Value!.Value);
        var run = _runner.Start(algorithm, session.Canvas.Graph, arguments);
        CurrentRun = run;
        session.Start(run);

        RunOutcome outcome = await run.Completion; // nie rzuca wyjątków - błąd algorytmu jest wynikiem
        if (CurrentRun == run)
        {
            CurrentRun = null;
            Outcome = outcome;
        }
    }

    [RelayCommand]
    private void Stop() => CurrentRun?.Cancel();

    private ParameterViewModel? InvalidParameter(int vertexCount) =>
        Parameters.FirstOrDefault(p => p.Value is not decimal value
            || value < 0 || value >= vertexCount || value != decimal.Truncate(value));

    // ---------- powiązania ----------

    partial void OnSessionChanged(VisualizationSession? oldValue, VisualizationSession? newValue)
    {
        if (oldValue is not null)
        {
            oldValue.Changed -= RaisePlaybackChanged;
        }
        if (newValue is not null)
        {
            newValue.Changed += RaisePlaybackChanged;
        }
        CurrentRun?.Cancel(); // przebieg dotyczył poprzedniego rysunku
        CurrentRun = null;
        OnPropertyChanged(nameof(GraphInfo));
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
        if (Session is not null)
        {
            Session.StepsPerSecond = value;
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
