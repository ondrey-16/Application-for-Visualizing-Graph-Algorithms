using CommunityToolkit.Mvvm.ComponentModel;
using GUIApp.Algorithms;

namespace GUIApp.ViewModels;

public partial class ParameterViewModel(VertexParameter parameter, int value, int maximum) : ViewModelBase
{
    public VertexParameter Parameter { get; } = parameter;
    public string Label => Parameter.Label;
    public decimal Maximum { get; } = maximum;

    [ObservableProperty]
    public partial decimal? Value { get; set; } = value;

    public int Vertex => (int)(Value ?? 0);

    public bool IsValid(int vertexCount) =>
        Value is decimal value && value >= 0 && value < vertexCount && value == decimal.Truncate(value);
}
