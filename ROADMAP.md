# ROADMAP

Plan pierwszego stabilnego wydania, 2026-12-24. Stan źródła: UPM 0.1.0, Unity 6000.7.1f1. Pasywne efekty artystyczne: ognisko, mgła, pył, iskry, dekoracyjny błysk, deszcz i śnieg. Wyłącznie wygląd w przygotowanych scenach.

Potwierdzono 11/11 testów EditMode w konsumenckim CI Studio na Linux/llvmpipe; wskazany pin 8ebb104 ma identyczne drzewo jak sprawdzony main. Odbiór Windows/GPU nie jest potwierdzony. Nie oznacza to wydania.

Kryteria realizuj w kolejności; zadania w Issues, wydania w Milestones. Oznacz [x] wyłącznie po potwierdzeniu i podaj dowód. Postęp: `python scripts/roadmap_progress.py`. [Wspólny plan Studio](https://github.com/MatPomGit/unity-studio/blob/main/ROADMAP.md). Bez duplikowania API ani zbędnych zależności.

## M0 Koncepcja

- [x] M0.1 Cel, odbiorca i granice pakietu opisane w README i architekturze. | evidence: https://github.com/MatPomGit/lib-vfx/commit/f9ea4c7343b77c0a0259dbcba1f1e477b8935b59
- [ ] M0.2 MVP: siedem gotowych prefabów, preview i użycie na wcześniej opracowanej osi czasu, bez dodatkowych zachowań runtime.

## M1 Architektura

- [x] M1.1 Bramki statyczne scaffold, budżety dokumentacji i regresje Pythona ukończone na bazowym SHA. | evidence: https://github.com/MatPomGit/lib-vfx/actions/runs/51561811536
- [ ] M1.2 Zachowaj VfxPreset/VfxBuilder, ziarna, limity cząstek i istniejące shadery URP; bez nowego systemu fizyki.

## M2 MVP

- [ ] M2.1 Otwórz Showcase.unity w Windows; sprawdź siedem efektów i możliwość użycia prefabu w Studio.
- [ ] M2.2 Zweryfikuj reset efektu przy ponowieniu klipu, brak niezapisanych zmian prefabu oraz czytelne ostrzeżenia nieprawidłowych ustawień.

## M3 Implementacja

- [x] M3.1 Bazowy zestaw 11 testów Unity EditMode przechodzi w konsumenckim CI na Linux/llvmpipe. | evidence: https://github.com/MatPomGit/unity-studio/actions/runs/51492852111
- [ ] M3.2 Ulepsz czytelność filmowej mgły, pyłu, opadów, ognia dekoracyjnego i iskier: tekstury, rozmiar, barwa, zanikanie i ograniczenia profilu.
- [ ] M3.3 Połącz prosty podgląd z istniejącą Timeline i ustal zakres powtarzalności ziarna; testy wariantów jakości i materiałów.

## M4 Walidacja

- [ ] M4.1 Przeprowadź wizualną próbę efektów w neutralnej scenie nocnej i dziennej; brak ostrych granic, migotania, błędnych materiałów i klatek poza kolejką.
- [ ] M4.2 Zmierz koszt przezroczystości, pamięć i czas kadru na GPU; ogranicz Draft, zachowując wygląd Film. Nie deklaruj identycznych pikseli między GPU.
- [ ] M4.3 Sprawdź zależności, licencje i pochodzenie zasobów. Zachowaj dane prywatne lokalnie.

## M5 Użyteczność

- [ ] M5.1 Jedno gotowe menu i paleta siedmiu efektów. Użytkownik wskazuje miejsce, czas i parametry wyglądu; nie wymaga kodowania.
- [ ] M5.2 Sprawdź import własnych/licencjonowanych tekstur wyłącznie lokalnie, wraz z prawami, rozdzielczością i ustawieniami alfa.

## M6 Stabilizacja

- [ ] M6.1 Sprawdź stabilność publicznego API, SemVer, migrację danych i kompatybilność przypiętego konsumenta; bez zmian historycznych snapshotów.
- [ ] M6.2 Zamknij rzeczywiste regresje, przeprowadź niezależny review i potwierdź dokładny HEAD.

## M7 Wydanie stabilne

- [ ] M7.1 Po osobnej autoryzacji przygotuj wersję stabilną z identyfikowalnym artefaktem i sumą kontrolną.
- [ ] M7.2 Czysta instalacja pakietu i odbiór docelowej sceny Studio po przypięciu nowej wersji przechodzą.

## Kierunek po MVP

Ewentualne VFX Graph, wolumetryczna mgła i dodatkowe shadery tylko po udokumentowanym zysku jakościowym względem ParticleSystem oraz poprawnej obsłudze Recorder/URP.

Publikacja tylko po odbiorze M6, prawach do dystrybucji i zgodzie właściciela.
