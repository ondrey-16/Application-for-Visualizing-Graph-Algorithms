# GUIApp – aplikacja wizualizacji algorytmów grafowych

Przepływ: **graf** (przykład lub plik .txt) → `GraphFactory` → graf biblioteki (`Graph`, `DirectedGraph`, wersje `<double>`,
`Network<double>`, `CostNetwork<double, double>`) → algorytm w tle zgłasza zdarzenia → `GraphEventRecorder`
→ co klatkę nowe kroki trafiają do `Timeline` → `Playback` → `CanvasManager` → `GraphRenderer` (SkiaSharp).
Wizualizacja biegnie **równolegle** z algorytmem; błąd, przekroczenie czasu lub przerwanie kończy przebieg komunikatem,
a zarejestrowane kroki zostają do odtworzenia.

| Folder | Odpowiedzialność |
|---|---|
| `Models/` | `GraphDefinition` + `GraphKind`, parser plików, przykłady, `GraphFactory` (jedyny styk z konstrukcją grafów biblioteki) |
| `Algorithms/` | adaptery algorytmów biblioteki (`IGraphAlgorithm`, `GraphAlgorithm<TGraph>`), `ResultPresenter` (pokazanie wyniku algorytmów bez kroków), `AlgorithmCatalog`, `AlgorithmRun` (wątek w tle, limit czasu, przerwanie, pomiar bez wizualizacji) |
| `Canvas/` | model rysunku: `Vertex`, `Edge`, `CanvasManager` (`IGraphVisualizer`), `ViewPlanner` (SMACOF), `Timeline` (snapshoty, rośnie na żywo), `Playback`, `VisualizationSession`, `IStepSource` |
| `Rendering/` | czyste rysowanie Skia: `GraphRenderer`, `Viewport` ([0,1]² → piksele), `VisualTheme` (kolory), `GraphDrawOperation` (most Avalonia ↔ Skia) |
| `Views/`, `ViewModels/`, `Services/` | GUI w MVVM; `GraphView` – pętla animacji i przeciąganie wierzchołków |

## Rozbudowa

- **Nowy algorytm:** klasa `IGraphAlgorithm` (lub `GraphAlgorithm<TGraph>` dla jednego typu grafu) + wpis w `AlgorithmCatalog`.
  Lista w GUI sama pokaże go tylko dla obsługiwanych typów grafów.
- **Wynik algorytmu bez kroków na rysunku:** `ResultPresenter` (ścieżka, cykl, przepływ) zgłasza zdarzenia przez `IVisualGraph`.
- **Nowe zdarzenie wizualizacji:** metoda w `IGraphVisualizer` i rekord `IGraphEvent` (biblioteka), metoda emitująca w `GraphBase`;
  kompilator wskaże `CanvasManager` (zmiana stanu) i `StepDescriber` (opis kroku). Nowy wygląd: `ElementState` / `VisualTheme`.
- **Nowy rodzaj grafu:** wartość w `GraphKind` + gałąź w `GraphFactory.Create`.
- **Kolory i proporcje:** `Rendering/VisualTheme.cs`. **Układ początkowy:** `Canvas/ViewPlanner.cs`.

Testy: `app/GUIApp.Tests` (jednostkowe rdzenia rysunku i odtwarzania na żywo, integracyjne z biblioteką).
