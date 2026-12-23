using UnityEngine;

namespace MatPom.Vfx.Editor
{
    public enum VfxKind { Campfire, Mist, Dust, GlowSparks, DecorativeFlash, Rain, Snow }
    public enum VfxQuality { Draft, LookDev, Film, Photo }

    [CreateAssetMenu(menuName = "VFX/Artistic Effect Preset")]
    public sealed class VfxPreset : ScriptableObject
    {
        public VfxKind kind;
        public VfxQuality quality = VfxQuality.Film;
        public int seed = 42;
        public Color tint = Color.white;
        [Range(0.1f, 4)] public float size = 1;
        [Range(0.5f, 30)] public float duration = 6;
    }
}
