using AVGA.GraphVisControlLibrary;

namespace GUIApp.Models;

/// <summary>
/// Graf do wyboru w aplikacji: nazwa i przepis na świeży graf biblioteki. Każdy przebieg algorytmu dostaje
/// nową instancję, bo algorytmy mogą zmieniać graf (np. przepływ w sieci), a zdarzenia nasłuchuje tylko jeden rejestrator.
/// </summary>
public sealed record GraphSource(string Name, Func<IVisualGraph> Create)
{
    public override string ToString() => Name;
}
