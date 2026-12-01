using GUIApp.Rendering;
using GUIApp.Visualization;
using SkiaSharp;

namespace GUIApp.Tests.Unit;

public class VisualThemeTests
{
    private static readonly VisualTheme Theme = VisualTheme.Default;

    [Fact]
    public void CurrentStep_WinsOverEverything()
    {
        Assert.Equal(Theme.Current, Theme.VertexStyle(Mark.Visited | Mark.Path | Mark.Current).Color);
        Assert.Equal(Theme.Current, Theme.EdgeStyle(Mark.Examined | Mark.Path | Mark.Current).Color);
    }

    [Fact]
    public void Path_WinsOverSearchMarks()
    {
        Assert.Equal(Theme.Path, Theme.VertexStyle(Mark.Visited | Mark.Path).Color);
        Assert.Equal(Theme.Path, Theme.EdgeStyle(Mark.Visited | Mark.Examined | Mark.Path).Color);
    }

    [Fact]
    public void TreeEdge_IsMoreVisibleThanExaminedEdge()
    {
        var tree = Theme.EdgeStyle(Mark.Visited | Mark.Examined);
        var examined = Theme.EdgeStyle(Mark.Examined);

        Assert.Equal(Theme.Visited, tree.Color);
        Assert.True(tree.Size > examined.Size);
    }

    [Fact]
    public void HighlightedElements_AreBiggerThanIdle()
    {
        Assert.True(Theme.VertexStyle(Mark.Current).Size > Theme.VertexStyle(Mark.None).Size);
        Assert.True(Theme.EdgeStyle(Mark.Path).Size > Theme.EdgeStyle(Mark.None).Size);
    }

    [Fact]
    public void Mix_InterpolatesColorSizeAndGlow()
    {
        var a = new ElementStyle(new SKColor(0, 0, 0), 1, 0);
        var b = new ElementStyle(new SKColor(200, 100, 50), 3, 1);

        Assert.Equal(a, ElementStyle.Mix(a, b, 0));
        Assert.Equal(b, ElementStyle.Mix(a, b, 1));
        Assert.Equal(new ElementStyle(new SKColor(100, 50, 25), 2, 0.5f), ElementStyle.Mix(a, b, 0.5f));
    }
}
