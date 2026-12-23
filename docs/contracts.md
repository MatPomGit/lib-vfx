# Kontrakty

VfxPreset: kind Campfire/Mist/Dust/GlowSparks/DecorativeFlash/Rain/Snow, quality Draft/LookDev/Film/Photo, seed, tint RGBA [0,1], size [0.1,4], duration [0.5,30] s cyklu emitera. Poszczególne cząstki mają artystycznie ustalony czas życia. ParticleCap daje limit jednoczesnych cząstek na efekt: 128/512/2048/4096. Stałe ziarno ogranicza zmienność projektu, nie gwarantuje identycznych pikseli między GPU.

Validate odrzuca błędne wartości. CreateSoftTexture tworzy oryginalną teksturę 64×64 RGBA. CreateEffect(preset,material) tworzy wyłącznie pasywny ParticleSystem. Generate(preset) w Edit Mode tworzy odrębny katalog i zwraca ścieżkę sceny. GenerateSelected używa zaznaczonego presetu, GenerateFromCommandLine opcjonalnego argumentu -vfxPreset; bez parametru generuje neutralny pokaz wszystkich siedmiu efektów. Brak zmiany źródłowych materiałów i scen. Wymaga dostępnego shader URP Particles/Unlit; w razie braku odmawia generowania.
