using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using GUIApp.Rendering;
using GUIApp.Visualization;

namespace GUIApp.Views;

/// <summary>
/// Kontrolka rysunku grafu: pętla animacji (RequestAnimationFrame), przekazanie klatki do Skia
/// i przeciąganie wierzchołków. Odtwarzanie (<see cref="Playback"/>) jest opcjonalne.
/// </summary>
public sealed class GraphView : Control
{
    public static readonly StyledProperty<CanvasManager?> CanvasProperty =
        AvaloniaProperty.Register<GraphView, CanvasManager?>(nameof(Canvas));

    public static readonly StyledProperty<Playback?> PlaybackProperty =
        AvaloniaProperty.Register<GraphView, Playback?>(nameof(Playback));

    private static readonly Cursor HandCursor = new(StandardCursorType.Hand);
    private static readonly Cursor DragCursor = new(StandardCursorType.SizeAll);

    private readonly GraphRenderer _renderer = new(VisualTheme.Default);
    private TimeSpan? _lastFrame;
    private bool _isAttached;
    private bool _wasAnimating;
    private int _drawnVersion = -1;
    private int _draggedVertex = -1;

    static GraphView()
    {
        ClipToBoundsProperty.OverrideDefaultValue<GraphView>(true);
        AffectsRender<GraphView>(CanvasProperty);
    }

    public CanvasManager? Canvas
    {
        get => GetValue(CanvasProperty);
        set => SetValue(CanvasProperty, value);
    }

    public Playback? Playback
    {
        get => GetValue(PlaybackProperty);
        set => SetValue(PlaybackProperty, value);
    }

    private Viewport CurrentViewport => Viewport.Fit(Bounds.Width, Bounds.Height, Canvas?.Vertices.Count ?? 0);

    // ---------- rysowanie ----------

    public override void Render(DrawingContext context)
    {
        if (Canvas is null || Bounds.Width < 1 || Bounds.Height < 1)
        {
            return;
        }
        _drawnVersion = Canvas.Version;
        context.Custom(new GraphDrawOperation(new Rect(Bounds.Size), Canvas.CaptureFrame(), CurrentViewport, _renderer));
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
    /// Raz na klatkę ekranu (wątek UI): kroki odtwarzania, zegar rysunku, przerysowanie tylko gdy coś się zmienia.
    /// </summary>
    private void OnFrame(TimeSpan time)
    {
        if (!_isAttached)
        {
            return;
        }

        double dt = _lastFrame is TimeSpan last ? Math.Clamp((time - last).TotalSeconds, 0, 0.1) : 0;
        _lastFrame = time;
        try
        {
            Playback?.Tick(dt);
            if (Canvas is CanvasManager canvas)
            {
                canvas.Advance(dt);
                bool animating = canvas.IsAnimating;
                if (animating || _wasAnimating || canvas.Version != _drawnVersion)
                {
                    InvalidateVisual();
                }
                _wasAnimating = animating;
            }
        }
        finally
        {
            RequestFrame(); // pętla trwa nawet po błędzie w pojedynczej klatce
        }
    }

    // ---------- przeciąganie wierzchołków ----------

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (Canvas is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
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
        if (Canvas is null)
        {
            return;
        }

        Point point = e.GetPosition(this);
        if (_draggedVertex >= 0)
        {
            Canvas.MoveVertex(_draggedVertex, CurrentViewport.ToVirtual(point.X, point.Y));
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
        return Canvas!.HitTest(viewport.ToVirtual(point.X, point.Y), viewport.VirtualRadius * 1.2f);
    }
}
