using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using GUIApp.Rendering;
using GUIApp.Visualization;

namespace GUIApp.Views;

/// <summary>
/// Kontrolka wyświetlająca sesję wizualizacji. Odpowiada za pętlę animacji (RequestAnimationFrame),
/// przekazanie rysowania do Skia oraz przeciąganie wierzchołków.
/// </summary>
public sealed class GraphView : Control
{
    public static readonly StyledProperty<VisualizationSession?> SessionProperty =
        AvaloniaProperty.Register<GraphView, VisualizationSession?>(nameof(Session));

    private static readonly Cursor HandCursor = new(StandardCursorType.Hand);
    private static readonly Cursor DragCursor = new(StandardCursorType.SizeAll);

    private readonly GraphRenderer _renderer = new(VisualTheme.Default);
    private TimeSpan? _lastFrame;
    private bool _isAttached;
    private int _draggedVertex = -1;

    static GraphView()
    {
        ClipToBoundsProperty.OverrideDefaultValue<GraphView>(true);
    }

    public VisualizationSession? Session
    {
        get => GetValue(SessionProperty);
        set => SetValue(SessionProperty, value);
    }

    private Viewport CurrentViewport => Viewport.Fit(Bounds.Width, Bounds.Height, Session?.Canvas.Vertices.Count ?? 0);

    // ---------- rysowanie ----------

    public override void Render(DrawingContext context)
    {
        if (Session is null || Bounds.Width < 1 || Bounds.Height < 1)
        {
            return;
        }
        context.Custom(new GraphDrawOperation(new Rect(Bounds.Size), Session.Canvas, CurrentViewport, _renderer));
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SessionProperty)
        {
            InvalidateVisual();
        }
    }

    // ---------- pętla animacji ----------

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        _lastFrame = null;
        RequestFrame();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        base.OnDetachedFromVisualTree(e);
    }

    private void RequestFrame() => TopLevel.GetTopLevel(this)?.RequestAnimationFrame(OnFrame);

    /// <summary>
    /// Wywoływane raz na klatkę ekranu w wątku UI. Przerysowujemy tylko wtedy, gdy coś się zmieniło.
    /// </summary>
    private void OnFrame(TimeSpan time)
    {
        if (!_isAttached)
        {
            return;
        }

        float dt = _lastFrame is TimeSpan last ? (float)(time - last).TotalSeconds : 0f;
        _lastFrame = time;

        try
        {
            if (Session?.Tick(Math.Clamp(dt, 0f, 0.1f)) == true)
            {
                InvalidateVisual();
            }
        }
        finally
        {
            RequestFrame(); // pętla animacji trwa nawet po błędzie w pojedynczej klatce
        }
    }

    // ---------- przeciąganie wierzchołków ----------

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (Session is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _draggedVertex = HitTest(e.GetPosition(this));
        if (_draggedVertex >= 0)
        {
            e.Pointer.Capture(this);
            Cursor = DragCursor;
            e.Handled = true;
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (Session is null)
        {
            return;
        }

        Point point = e.GetPosition(this);
        if (_draggedVertex >= 0)
        {
            Session.Canvas.MoveVertex(_draggedVertex, CurrentViewport.ToVirtual(point.X, point.Y));
        }
        else
        {
            Cursor = HitTest(point) >= 0 ? HandCursor : Cursor.Default;
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_draggedVertex >= 0)
        {
            _draggedVertex = -1;
            e.Pointer.Capture(null);
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _draggedVertex = -1;
    }

    private int HitTest(Point point)
    {
        Viewport viewport = CurrentViewport;
        return Session!.Canvas.HitTest(viewport.ToVirtual(point.X, point.Y), viewport.VirtualRadius * 1.2f);
    }
}
