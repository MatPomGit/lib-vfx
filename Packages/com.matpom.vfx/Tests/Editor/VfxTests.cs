using NUnit.Framework;
using UnityEngine;
using UnityEditor;

namespace MatPom.Vfx.Editor.Tests
{
    public sealed class VfxTests
    {
        [Test]
        public void QualityCapsIncrease()
        {
            Assert.AreEqual(128, VfxBuilder.ParticleCap(VfxQuality.Draft));
            Assert.Less(VfxBuilder.ParticleCap(VfxQuality.Draft), VfxBuilder.ParticleCap(VfxQuality.LookDev));
            Assert.Less(VfxBuilder.ParticleCap(VfxQuality.LookDev), VfxBuilder.ParticleCap(VfxQuality.Film));
            Assert.Less(VfxBuilder.ParticleCap(VfxQuality.Film), VfxBuilder.ParticleCap(VfxQuality.Photo));
        }

        [Test]
        public void TextureIsSoftAndDeterministic()
        {
            var a = VfxBuilder.CreateSoftTexture(); var b = VfxBuilder.CreateSoftTexture();
            try
            {
                Assert.Less(a.GetPixel(0, 0).a, 0.1f);
                Assert.Greater(a.GetPixel(32, 32).a, 0.9f);
                CollectionAssert.AreEqual(a.GetPixels32(), b.GetPixels32());
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
        }

        [Test]
        public void InvalidPresetIsRejected()
        {
            var p = ScriptableObject.CreateInstance<VfxPreset>();
            try { p.duration = float.NaN; Assert.Throws<System.ArgumentException>(() => VfxBuilder.Validate(p)); }
            finally { Object.DestroyImmediate(p); }
        }

        [Test]
        public void DemoProducesPassiveReusablePrefabs()
        {
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (!shader || !shader.isSupported) Assert.Ignore("Graphics-capable URP required.");
            var original = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            string temporaryScene = "Assets/VfxTest-" + System.Guid.NewGuid().ToString("N") + ".unity";
            bool temporarySave = string.IsNullOrEmpty(original.path);
            string folder = null;
            try
            {
                if (temporarySave)
                {
                    Assert.IsTrue(Application.isBatchMode, "Save the active scene before running this test interactively.");
                    Assert.IsTrue(UnityEditor.SceneManagement.EditorSceneManager.SaveScene(original, temporaryScene));
                }
                string scene = VfxBuilder.GenerateDemo();
                folder = scene.Substring(0, scene.LastIndexOf('/'));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(scene));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/CloudTexture.asset"));
                foreach (VfxKind kind in System.Enum.GetValues(typeof(VfxKind)))
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + kind + ".prefab");
                    Assert.IsNotNull(prefab);
                    var ps = prefab.GetComponent<ParticleSystem>();
                    Assert.IsFalse(ps.main.playOnAwake);
                    Assert.IsFalse(ps.collision.enabled);
                }
            }
            finally
            {
                if (folder != null) AssetDatabase.DeleteAsset(folder);
                if (temporarySave && AssetDatabase.LoadAssetAtPath<SceneAsset>(temporaryScene))
                {
                    UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                        UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
                        UnityEditor.SceneManagement.NewSceneMode.Single);
                    AssetDatabase.DeleteAsset(temporaryScene);
                }
            }
        }

        [TestCase(VfxKind.Campfire)]
        [TestCase(VfxKind.Mist)]
        [TestCase(VfxKind.Dust)]
        [TestCase(VfxKind.GlowSparks)]
        [TestCase(VfxKind.DecorativeFlash)]
        [TestCase(VfxKind.Rain)]
        [TestCase(VfxKind.Snow)]
        public void PresetsUseOnlyPassiveParticles(VfxKind kind)
        {
            var p = ScriptableObject.CreateInstance<VfxPreset>();
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (!shader) { Object.DestroyImmediate(p); Assert.Ignore("URP required."); }
            var material = new Material(shader);
            ParticleSystem effect = null;
            try
            {
                p.kind = kind;
                effect = VfxBuilder.CreateEffect(p, material);
                Assert.IsFalse(effect.useAutoRandomSeed);
                Assert.IsFalse(effect.main.playOnAwake);
                Assert.LessOrEqual(effect.main.maxParticles, VfxBuilder.ParticleCap(p.quality));
                Assert.IsFalse(effect.collision.enabled); Assert.IsFalse(effect.trigger.enabled);
                Assert.IsFalse(effect.subEmitters.enabled);
                Assert.IsEmpty(effect.GetComponents<MonoBehaviour>());
            }
            finally
            {
                if (effect) Object.DestroyImmediate(effect.gameObject);
                Object.DestroyImmediate(material); Object.DestroyImmediate(p);
            }
        }
    }
}
