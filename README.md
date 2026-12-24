# MatPom VFX

Biblioteka UPM 0.1.0 do artystycznych efektów cząsteczkowych Unity 6.7. Autor: Mateusz Pomianek. Ogień ogniska, mgła, pył, świetliste iskierki, dekoracyjny błysk, deszcz i śnieg. Cztery limity Draft/LookDev/Film/Photo, ziarno, regulowane barwa, rozmiar i czas. Dwie proceduralne tekstury (miękka i chmurowa), materiały URP, osobne prefaby oraz scena pokazowa. Brak skryptów runtime, interakcji, kolizji i symulacji.

[Instalacja](docs/installation.md) · [Obsługa](docs/runbook.md) · [API](docs/contracts.md) · [Roadmapa](ROADMAP.md).

Walidacja: `python scripts/validate_repository.py --phase scaffold`, `python -m unittest discover -s tests -v`. Bazowy test konsumenta: 11/11 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Dowód](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111). Brak wydania.
