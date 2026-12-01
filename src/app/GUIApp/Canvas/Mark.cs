namespace GUIApp.Visualization;

/// <summary>
/// Oznaczenia elementu rysunku - jego stan logiczny, ustawiany przez zdarzenia i zapisywany w snapshotach.
/// Element może mieć kilka oznaczeń naraz; wygląd wybiera motyw według priorytetu.
/// </summary>
/// <remarks>
/// Nowa obserwowana rzecz = nowa flaga + metoda ustawiająca ją w <see cref="CanvasManager"/> + styl w <c>VisualTheme</c>.
/// </remarks>
[Flags]
public enum Mark : byte
{
    None = 0,

    /// <summary>Wierzchołek odwiedzony; krawędź, którą algorytm odkrył nowy wierzchołek (krawędź drzewa przeszukiwania).</summary>
    Visited = 1,

    /// <summary>Krawędź sprawdzona, ale prowadząca do wierzchołka odwiedzonego wcześniej.</summary>
    Examined = 2,

    /// <summary>Element zaznaczonej ścieżki.</summary>
    Path = 4,

    /// <summary>Element bieżącego kroku.</summary>
    Current = 8,
}
