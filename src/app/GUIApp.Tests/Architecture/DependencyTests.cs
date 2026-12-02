using System.Reflection;
using AVGA.GraphVisControlLibrary;
using GUIApp.Visualization;

namespace GUIApp.Tests.Architecture;

/// <summary>
/// Pilnują podziału na warstwy z dokumentacji: biblioteka nie zna GUI, a logika aplikacji nie zna Avalonii ani Skia.
/// </summary>
public class DependencyTests
{
    private static readonly string[] UiAssemblies = ["Avalonia", "SkiaSharp", "HarfBuzzSharp"];

    [Fact]
    public void VisualizationLibrary_DoesNotDependOnUserInterface()
    {
        var references = typeof(IVisualGraph).Assembly.GetReferencedAssemblies().Select(a => a.Name!);

        Assert.DoesNotContain(references, name => UiAssemblies.Any(name.StartsWith) || name.StartsWith("GUIApp"));
    }

    [Theory]
    [InlineData("GUIApp.Models")]
    [InlineData("GUIApp.Algorithms")]
    [InlineData("GUIApp.Visualization")]
    [InlineData("GUIApp.ViewModels")]
    public void ApplicationLogic_DoesNotUseUserInterfaceTypes(string ns)
    {
        var types = typeof(CanvasManager).Assembly.GetTypes().Where(t => t.Namespace == ns).ToList();
        Assert.NotEmpty(types);

        var offending = types
            .SelectMany(type => UsedTypes(type).Select(used => (type, used)))
            .Where(pair => UiAssemblies.Any(pair.used.Assembly.GetName().Name!.StartsWith))
            .Select(pair => $"{pair.type.Name} → {pair.used.FullName}")
            .Distinct();

        Assert.Empty(offending);
    }

    /// <summary>
    /// Typy użyte w sygnaturach i polach typu (z argumentami generycznymi).
    /// </summary>
    private static IEnumerable<Type> UsedTypes(Type type)
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            | BindingFlags.Static | BindingFlags.DeclaredOnly;

        var direct = new[] { type.BaseType }.Concat(type.GetInterfaces())
            .Concat(type.GetFields(all).Select(f => f.FieldType))
            .Concat(type.GetProperties(all).Select(p => p.PropertyType))
            .Concat(type.GetMethods(all).SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType)))
            .Concat(type.GetConstructors(all).SelectMany(c => c.GetParameters().Select(p => p.ParameterType)));

        return direct.OfType<Type>().SelectMany(Expand);
    }

    private static IEnumerable<Type> Expand(Type type) =>
        type.HasElementType ? Expand(type.GetElementType()!)
        : type.IsGenericType ? type.GetGenericArguments().SelectMany(Expand).Prepend(type)
        : [type];
}
