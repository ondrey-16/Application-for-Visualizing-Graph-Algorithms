using System.Collections.ObjectModel;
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
    private int _sessionVersion;
    private bool _isDirected;

    public MainViewModel(IFileDialogService files)
    {
        _files = files;
        SelectedAlgorithm = Algorithms[0];
        SelectedGraph = Graphs[0];
    }

    public ObservableCollection<GraphDefinition> Graphs { get; } = new(ExampleGraphs.All);
    public IReadOnlyList<IGraphAlgorithm> Algorithms { get; } = AlgorithmCatalog.All;
    public ObservableCollection<ParameterViewModel> Parameters { get; } = new();

    [ObservableProperty]
    public partial GraphDefinition? SelectedGraph { get; set; }

    [ObservableProperty]
    public partial IGraphAlgorithm? SelectedAlgorithm { get; set; }

    [ObservableProperty]
    public partial VisualizationSession? Session { get; set; }

    [ObservableProperty]
    public partial RunOutcome? Outcome { get; set; }

    [ObservableProperty]
    public partial string? Message { get; set; }

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial double Speed { get; set; } = 2;

    /// <summary>
    /// Przełącznik "graf skierowany" - przebudowuje rysunek, zachowując położenia wierzchołków.
    /// </summary>
    public bool IsDirected
    {
        get => _isDirected;
        set
        {
            if (SetProperty(ref _isDirected, value))
            {
                _ = BuildSessionAsync();
            }
        }
    }

    public string GraphInfo => Session?.Canvas.Graph is not GraphDefinition graph ? "" :
        $"{graph.VertexCount} wierzchołków, {graph.Edges.Count} krawędzi" +
        (graph.IsWeighted ? ", ważony" : "") + (graph.Directed ? ", skierowany" : "");

    public string OutcomeText => Outcome is null ? "" :
        $"{Outcome.Message}\nZarejestrowane kroki: {Outcome.Events.Count}" +
        (Outcome.Elapsed is TimeSpan elapsed ? $"\nCzas (bez wizualizacji): {elapsed.TotalMilliseconds:0.###} ms" : "");

    // ---------- odtwarzanie (stan pochodny od sesji) ----------

    public bool HasPlayback => Session?.Playback is not null;
    public bool IsPlaying => Session?.Playback?.IsPlaying ?? false;
    public int StepCount => Session?.Playback?.Count ?? 0;
    public string StepText => $"Krok {Position:0} / {StepCount}";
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
            var graph = GraphFileParser.Parse(file.Name, file.Content, IsDirected);
            GraphFactory.Create(graph); // walidacja struktury przez bibliotekę (np. powtórzone krawędzie)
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
        if (Session is not VisualizationSession session)
        {
            return;
        }
        var graph = GraphFactory.Create(session.Canvas.Graph);
        session.Canvas.ApplyLayout(await Task.Run(() => _planner.ArrangeStressMajorization(graph)));
    }

    partial void OnSelectedGraphChanged(GraphDefinition? value)
    {
        if (value is null)
        {
            return;
        }
        SetProperty(ref _isDirected, value.Directed, nameof(IsDirected));
        ResetParameters();
        _ = BuildSessionAsync();
    }

    /// <summary>
    /// Tworzy rysunek bieżącego grafu. Układ SMACOF liczy się w tle, a nowszy wybór unieważnia starszy.
    /// Dla tej samej struktury (zmiana kierunkowości) zachowuje obecne położenia.
    /// </summary>
    private async Task BuildSessionAsync()
    {
        if (SelectedGraph is null)
        {
            return;
        }

        var definition = SelectedGraph with { Directed = IsDirected };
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

            Outcome = null;
            Message = null;
            Session = new VisualizationSession(new CanvasManager(definition, positions)) { StepsPerSecond = Speed };
        }
        catch (GraphFormatException e)
        {
            Message = e.Message;
            SetProperty(ref _isDirected, Session?.Canvas.Graph.Directed ?? definition.Directed, nameof(IsDirected));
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

    partial void OnSelectedAlgorithmChanged(IGraphAlgorithm? value) => ResetParameters();

    private void ResetParameters()
    {
        Parameters.Clear();
        if (SelectedAlgorithm is null || SelectedGraph is null)
        {
            return;
        }
        int vertexCount = SelectedGraph.VertexCount;
        foreach (var parameter in SelectedAlgorithm.Parameters)
        {
            Parameters.Add(new ParameterViewModel(parameter, parameter.DefaultValue(vertexCount), vertexCount - 1));
        }
    }

    [RelayCommand]
    private async Task Run()
    {
        if (Session is not VisualizationSession session || SelectedAlgorithm is not IGraphAlgorithm algorithm)
        {
            return;
        }

        var graph = session.Canvas.Graph;
        if (InvalidParameter(graph.VertexCount) is ParameterViewModel invalid)
        {
            Message = $"{invalid.Label}: podaj numer wierzchołka 0–{graph.VertexCount - 1}.";
            return;
        }

        IsBusy = true;
        Message = null;
        var arguments = Parameters.ToDictionary(p => p.Parameter.Key, p => (int)p.Value!.Value);
        var outcome = await _runner.RunAsync(algorithm, graph, arguments);
        IsBusy = false;

        if (Session == session) // w międzyczasie mógł zostać wybrany inny graf
        {
            Outcome = outcome;
            session.Load(outcome.Events);
        }
    }

    private ParameterViewModel? InvalidParameter(int vertexCount) =>
        Parameters.FirstOrDefault(p => p.Value is not decimal value
            || value < 0 || value >= vertexCount || value != decimal.Truncate(value));

    // ---------- powiązanie z sesją ----------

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
        OnPropertyChanged(nameof(GraphInfo));
        RaisePlaybackChanged();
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
