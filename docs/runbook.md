# Obsługa

1. Create > VFX > Artistic Effect Preset; wybierz efekt, jakość, seed, tint, rozmiar i długość cyklu.
2. Zaznacz preset. Tools > VFX > Generate Selected. Unity zapisze niezależne prefaby, scenę, oryginalną teksturę, materiał i kopię presetu w Assets/GeneratedVfx/GUID. Otwórz Showcase.unity. Kamera i światło są statyczne, tło neutralne. Domyślne efekty są uproszczone wizualnie, nie są symulacją zjawisk fizycznych.
3. Dopracuj własne materiały lub ustawienia ParticleSystem na kopiach prefabów. W Timeline można umieścić Control Track z ParticleSystem i ręcznie ustawić czas rozpoczęcia/końca klipu; synchronizacja z Recorderem wymaga testu. Błysk odtwarzany jednokrotnie, pozostałe efekty zapętlone; duration oznacza cykl emitera, nie czas życia każdej cząstki. 
4. Windows: `& $UnityExe -batchmode -quit -projectPath $ProjectPath -executeMethod MatPom.Vfx.Editor.VfxBuilder.GenerateFromCommandLine -logFile $LogPath`. Opcjonalnie `-vfxPreset Assets/...asset`. Bez parametru powstaje scena wszystkich efektów. Użyj edytora z grafiką i URP, ścieżka w logu. Nie uruchamiaj podczas Play Mode.

Kolejne próby nie nadpisują scen. Przerwany przebieg może zostawić niekompletny odrębny katalog. Odbiór: czysty import Unity, testy EditMode i test rzeczywistych materiałów, przezroczystości, prefabów, kamery i obrazu. NOT_RUN.
