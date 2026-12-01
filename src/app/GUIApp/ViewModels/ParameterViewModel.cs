using CommunityToolkit.Mvvm.ComponentModel;
using GUIApp.Algorithms;

namespace GUIApp.ViewModels;

public partial class ParameterViewModel(AlgorithmParameter parameter, int value, int maximum) : ViewModelBase
{
    public AlgorithmParameter Parameter { get; } = parameter;
    public string Label => Parameter.Label;
    public decimal Maximum { get; } = maximum;

    [ObservableProperty]
    public partial decimal? Value { get; set; } = value;
}
