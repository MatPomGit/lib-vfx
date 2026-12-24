# Testy

CI: Python unittest, walidacja metadanych i dokumentacji. Unity EditMode: walidacja parametrów, limity, deterministyczna tekstura i Play On Awake=false i brak kolizji/triggerów/skryptów w siedmiu presetach. Test integracyjny EditMode sprawdza scenę, teksturę chmurową i siedem zapisanych prefabów bez automatycznego odtwarzania i kolizji. Dodaj com.matpom.vfx do testables manifestu odbiorcy i uruchom Test Runner w URP. Import i zapis bazowej sceny oraz prefabów potwierdzono w Linux. Odbiór Windows/GPU/Recorder i kontrola wizualna NOT_RUN; brak URP nie jest potwierdzeniem testu efektów.

Bazowy test konsumenta: 11/11 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Log CI Studio](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111).
