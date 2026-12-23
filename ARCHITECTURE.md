# Architektura

Jeden moduł Editor w pakiecie Packages/com.matpom.vfx. VfxPreset przechowuje wygląd i jakość. VfxBuilder tworzy dwie oryginalne tekstury, transparentne materiały URP, pasywny prefab ParticleSystem i scenę pokazową w nowym katalogu. GenerateDemo generuje siedem prefabów i scenę. Zapisuje kopie presetów. Brak runtime, modeli, fizyki, mechanizmów reagowania na zdarzenia i pobierania danych. Testy EditMode w pakiecie. [API](docs/contracts.md) · [przepływ](docs/architecture/data-flow.md) · [testy](docs/testing.md).
