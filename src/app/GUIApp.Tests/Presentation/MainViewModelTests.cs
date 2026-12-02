using GUIApp.Algorithms;
using GUIApp.Models;
using GUIApp.Services;
using GUIApp.Tests.Integration;
using GUIApp.ViewModels;
using GUIApp.Visualization;

namespace GUIApp.Tests.Presentation;

/// <summary>
/// Logika okna bez Avalonii: ViewModel z atrapą wyboru pliku.
/// </summary>
public class MainViewModelTests
{
    private sealed class FakeFiles(PickedFile? file) : IFileDialogService
    {
        public Task<PickedFile?> OpenGraphFileAsync() => Task.FromResult(file);
    }

    private static async Task<MainViewModel> CreateAsync(PickedFile? file = null)
    {
        var viewModel = new MainViewModel(new FakeFiles(file), new AlgorithmRunner(TimeSpan.FromSeconds(5)));
        await viewModel.Loading;
        return viewModel;
    }

    private static async Task SelectAsync(MainViewModel viewModel, string graphName)
    {
        viewModel.SelectedGraph = viewModel.Graphs.Single(g => g.Name == graphName);
        await viewModel.Loading;
    }

    [Fact]
    public async Task Startup_LoadsFirstExample_WithParametersOfFirstAlgorithm()
    {
        var viewModel = await CreateAsync();

        Assert.NotNull(viewModel.Canvas);
        Assert.Equal(9, viewModel.Canvas!.Vertices.Count);
        Assert.StartsWith("Graph<double>: 9 wierzchołków, 14 krawędzi", viewModel.GraphInfo);
        Assert.Equal(["Wierzchołek startowy"], viewModel.Parameters.Select(p => p.Label));
        Assert.False(viewModel.IsBusy);
        Assert.False(viewModel.HasPlayback);
    }

    [Fact]
    public async Task SelectingAlgorithm_ResetsParametersWithDefaults()
    {
        var viewModel = await CreateAsync();

        viewModel.SelectedAlgorithm = AlgorithmCatalog.PathSearch;

        Assert.Equal([0m, 8m], viewModel.Parameters.Select(p => p.Value));
        Assert.All(viewModel.Parameters, p => Assert.Equal(8m, p.Maximum));
    }

    [Fact]
    public async Task Run_PlaysAlgorithmAndReportsOutcome()
    {
        var viewModel = await CreateAsync();

        await viewModel.RunCommand.ExecuteAsync(null);

        Assert.Equal(RunStatus.Completed, viewModel.Outcome!.Status);
        Assert.False(viewModel.IsRunning);
        Assert.True(viewModel.HasPlayback);
        Assert.True(viewModel.IsPlaying);
        viewModel.Playback!.Tick(0); // widok pobiera kroki w każdej klatce
        Assert.Equal(viewModel.Outcome.Events.Count, viewModel.StepCount);
        Assert.Contains("Zarejestrowane kroki", viewModel.OutcomeText);
    }

    [Fact]
    public async Task PlaybackCommands_MovePositionAndDescribeStep()
    {
        var viewModel = await CreateAsync();
        await viewModel.RunCommand.ExecuteAsync(null);
        viewModel.Playback!.Tick(0);

        viewModel.GoToEndCommand.Execute(null);
        Assert.Equal(viewModel.StepCount, viewModel.Position);
        Assert.False(viewModel.IsPlaying);

        viewModel.GoToStartCommand.Execute(null);
        viewModel.StepForwardCommand.Execute(null);
        Assert.Equal(1, viewModel.Position);
        Assert.Equal("Odwiedzono wierzchołek 0", viewModel.CurrentStepText);

        viewModel.Position = 3;
        Assert.Equal("Krok 3 / " + viewModel.StepCount, viewModel.StepText);
    }

    [Fact]
    public async Task PlaybackChanges_AreNotifiedToView()
    {
        var viewModel = await CreateAsync();
        await viewModel.RunCommand.ExecuteAsync(null);
        var changed = new List<string?>();
        viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        viewModel.Playback!.Tick(0);
        viewModel.StepForwardCommand.Execute(null);

        Assert.Contains(nameof(MainViewModel.StepCount), changed);
        Assert.Contains(nameof(MainViewModel.Position), changed);
        Assert.Contains(nameof(MainViewModel.CurrentStepText), changed);
    }

    [Fact]
    public async Task Run_WithInvalidParameter_ShowsMessageAndDoesNotRun()
    {
        var viewModel = await CreateAsync();
        viewModel.Parameters[0].Value = 42;

        await viewModel.RunCommand.ExecuteAsync(null);

        Assert.Contains("0–8", viewModel.Message);
        Assert.Null(viewModel.Outcome);
        Assert.False(viewModel.HasPlayback);
    }

    [Fact]
    public async Task Stop_CancelsRunningAlgorithm()
    {
        var viewModel = await CreateAsync();
        viewModel.SelectedAlgorithm = AlgorithmIntegrationTests.EndlessAlgorithm();

        var running = viewModel.RunCommand.ExecuteAsync(null);
        Assert.True(viewModel.IsRunning);
        viewModel.StopCommand.Execute(null);
        await running;

        Assert.Equal(RunStatus.Cancelled, viewModel.Outcome!.Status);
        Assert.False(viewModel.IsRunning);
    }

    [Fact]
    public async Task SelectingAnotherGraph_ClearsRunAndRebuildsCanvas()
    {
        var viewModel = await CreateAsync();
        await viewModel.RunCommand.ExecuteAsync(null);

        await SelectAsync(viewModel, "Graf skierowany (DAG)");

        Assert.Null(viewModel.Outcome);
        Assert.False(viewModel.HasPlayback);
        Assert.True(viewModel.Canvas!.Directed);
        Assert.Equal(8, viewModel.Canvas.Vertices.Count);
        Assert.Equal(7m, viewModel.Parameters.Single().Maximum);
    }

    [Fact]
    public async Task OpenFile_AddsSelectsAndLoadsGraphOfChosenKind()
    {
        var viewModel = await CreateAsync(new PickedFile("mój graf", "0 1 2\n1 2 3\n"));
        viewModel.FileKind = GraphKindOption.All.Single(k => k.Kind == GraphKind.Directed);

        await viewModel.OpenFileCommand.ExecuteAsync(null);
        await viewModel.Loading;

        Assert.Equal("mój graf", viewModel.SelectedGraph!.Name);
        Assert.Contains(viewModel.SelectedGraph, viewModel.Graphs);
        Assert.StartsWith("DirectedGraph<double>: 3 wierzchołków", viewModel.GraphInfo);
        Assert.Equal(["2", "3"], viewModel.Canvas!.Edges.Select(e => e.Label));
    }

    [Fact]
    public async Task OpenFile_WithInvalidContent_ShowsMessageAndKeepsGraphs()
    {
        var viewModel = await CreateAsync(new PickedFile("zły", "0 x\n"));
        int count = viewModel.Graphs.Count;

        await viewModel.OpenFileCommand.ExecuteAsync(null);

        Assert.StartsWith("Nie wczytano pliku", viewModel.Message);
        Assert.Equal(count, viewModel.Graphs.Count);
    }

    [Fact]
    public async Task OpenFile_Cancelled_ChangesNothing()
    {
        var viewModel = await CreateAsync(file: null);
        var selected = viewModel.SelectedGraph;

        await viewModel.OpenFileCommand.ExecuteAsync(null);

        Assert.Same(selected, viewModel.SelectedGraph);
        Assert.Null(viewModel.Message);
    }

    [Fact]
    public async Task Speed_ChangesTempoOfCurrentPlayback()
    {
        var viewModel = await CreateAsync();
        await viewModel.RunCommand.ExecuteAsync(null);

        viewModel.Speed = 10;

        Assert.Equal(10, viewModel.Playback!.StepsPerSecond);
    }

    [Fact]
    public async Task Relayout_KeepsVerticesInsideCanvas()
    {
        var viewModel = await CreateAsync();
        viewModel.Canvas!.MoveVertex(0, System.Numerics.Vector2.Zero);

        await viewModel.RelayoutCommand.ExecuteAsync(null);

        Assert.All(viewModel.Canvas.Vertices, v => Assert.InRange(v.Position.X, 0.04f, 0.96f));
    }

    [Fact]
    public async Task ReportError_ShowsMessage()
    {
        var viewModel = await CreateAsync();

        viewModel.ReportError(new InvalidOperationException("coś poszło źle"));

        Assert.Equal("Nieoczekiwany błąd: coś poszło źle", viewModel.Message);
    }
}
