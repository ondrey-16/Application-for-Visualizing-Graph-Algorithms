# GUIApp – aplikacja wizualizacji algorytmów grafowych

Aplikacja jest cienką warstwą nad `GraphVisControlLibrary`: grafy to klasy biblioteki, pliki czytają konstruktory
biblioteki, algorytmy to algorytmy biblioteki, a kroki to jej zdarzenia (`IGraphEvent`) zbierane przez `GraphEventRecorder`.

```
GraphSource ──Create()──► graf biblioteki (IVisualGraph) ──► algorytm w tle (AlgorithmRun)
                                   │                                  │ zdarzenia
                                   ▼                                  ▼
                          ViewPlanner (SMACOF)               Playback ◄── Timeline (snapshoty)
                                   │                                  │ Apply(IGraphVisualizer)
                                   └──────────► CanvasManager ◄───────┘
                                                (Vertex, Edge: oznaczenia Mark)
                                                      │ CaptureFrame()
                                                      ▼
                                       GraphView → GraphRenderer (SkiaSharp) + VisualTheme
```

| Folder | Odpowiedzialność |
|---|---|
| `Models/` | `GraphSource` (przepis na graf biblioteki), `GraphFile` (wczytanie konstruktorami biblioteki), `ExampleGraphs`, `LibraryGraphs` (jedyne miejsce rozróżniające klasy grafów) |
| `Algorithms/` | `GraphAlgorithm` (rekord: nazwa, parametry, wywołanie), `AlgorithmCatalog`, `LibrarySearch`, `AlgorithmRun` (wątek w tle, limit czasu, przerwanie, pomiar bez wizualizacji) |
| `Canvas/` | model rysunku: `Vertex`, `Edge` (tylko stan), `CanvasManager` (`IGraphVisualizer`), `Timeline`, `Playback`, `ViewPlanner`, `StepDescriber` |
| `Rendering/` | `VisualTheme` (oznaczenie → styl), `GraphRenderer`, `Viewport`, `GraphDrawOperation` (most Avalonia ↔ Skia) |
| `Views/`, `ViewModels/`, `Services/` | GUI w MVVM; ViewModel nie zależy od Avalonii (testowalny) |

## Rozbudowa

- **Nowe zdarzenie / obserwowana rzecz** (np. kolejka, odległości):
  1. biblioteka: metoda w `IGraphVisualizer`, rekord `IGraphEvent` z `Apply`, metoda emitująca w `GraphBase` (+ `IVisualGraph`);
  2. aplikacja: kompilator wskaże `CanvasManager` (ustawienie oznaczenia, np. nowa flaga w `Mark`) i `StepDescriber` (opis);
  3. wygląd: kolor i gałąź w `VisualTheme.VertexStyle` / `EdgeStyle` (kolejność gałęzi = priorytet).
- **Nowy algorytm** (z biblioteki, gdy zgłasza zdarzenia): wpis w `AlgorithmCatalog`.
- **Nowy rodzaj grafu z pliku:** wartość w `GraphKind` + gałąź w `GraphFile.Create`.

## Testy (`app/GUIApp.Tests`)

| Folder | Co sprawdza |
|---|---|
| `Unit/` | rysunek i oznaczenia, oś czasu (zgodność przewijania z odtworzeniem od początku), odtwarzanie na żywo, SMACOF, pliki, motyw |
| `Integration/` | algorytmy biblioteki → zdarzenia → rysunek (drzewa BFS/DFS, ścieżka, błędy, limity, przerwanie), pełny przepływ plik → rysunek |
| `Presentation/` | `MainViewModel` z atrapą wyboru pliku |
| `Rendering/` | rysowanie na rastrze Skia w pamięci (kolory w punktach rysunku) |
| `Architecture/` | podział na warstwy: biblioteka bez GUI, logika aplikacji bez Avalonii i Skia |
