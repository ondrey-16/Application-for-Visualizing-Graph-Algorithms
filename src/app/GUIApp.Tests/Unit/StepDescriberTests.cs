using AVGA.GraphVisControlLibrary;
using GUIApp.Visualization;

namespace GUIApp.Tests.Unit;

public class StepDescriberTests
{
    public static TheoryData<IGraphEvent?, string> Cases => new()
    {
        { null, "Stan początkowy" },
        { new VertexVisitedEvent(3), "Odwiedzono wierzchołek 3" },
        { new EdgeTraversedEvent(1, 2), "Przejście krawędzią 1 → 2" },
        { new PathMarkedEvent([0, 4, 2]), "Ścieżka: 0 → 4 → 2" },
        { new PathMarkedEvent([]), "Usunięto zaznaczenie ścieżki" },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Describe_GivesTextForEveryEvent(IGraphEvent? graphEvent, string expected)
    {
        Assert.Equal(expected, StepDescriber.Describe(graphEvent));
    }
}
