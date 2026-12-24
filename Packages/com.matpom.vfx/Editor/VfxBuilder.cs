using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace MatPom.Vfx.Editor
{
    // Purely visual authored particle effects, without interaction or runtime scripts.
    public static class VfxBuilder
    {
        public const string Output = "Assets/GeneratedVfx";

        public static int ParticleCap(VfxQuality quality) => quality switch
        {
            VfxQuality.Draft => 128, VfxQuality.LookDev => 512,
            VfxQuality.Film => 2048, VfxQuality.Photo => 4096,
            _ => throw new ArgumentOutOfRangeException(nameof(quality))
        };

        static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);

        public static void Validate(VfxPreset p)
        {
            if (!p || !Enum.IsDefined(typeof(VfxKind), p.kind) || !Enum.IsDefined(typeof(VfxQuality), p.quality) ||
                !Finite(p.size) || p.size < 0.1f || p.size > 4 ||
                !Finite(p.duration) || p.duration < 0.5f || p.duration > 30 ||
                new[] { p.tint.r, p.tint.g, p.tint.b, p.tint.a }.Any(x => !Finite(x) || x < 0 || x > 1))
                throw new ArgumentException("Invalid artistic effect parameters.");
        }

        // Original soft radial alpha texture; no external assets required.
        public static Texture2D CreateSoftTexture()
        {
            const int n = 64;
            var texture = new Texture2D(n, n, TextureFormat.RGBA32, false, true)
            { name = "Cinematic Soft Particle", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) * 2 / n - 1, dy = (y + 0.5f) * 2 / n - 1;
                float alpha = Mathf.Clamp01(1 - dx * dx - dy * dy);
                pixels[y * n + x] = new Color(1, 1, 1, alpha * alpha);
            }
            texture.SetPixels(pixels); texture.Apply(false);
            return texture;
        }

        // Soft multi-lobe alpha for decorative mist and dust, without downloaded sprites.
        static Texture2D CreateCloudTexture()
        {
            const int n = 64;
            var texture = new Texture2D(n, n, TextureFormat.RGBA32, false, true)
            { name = "Cinematic Cloud Particle", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color[n * n];
            var offsets = new[] { new Vector2(-.28f, -.10f), new Vector2(.20f, .18f), new Vector2(.10f, -.26f) };
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var point = new Vector2((x + .5f) * 2 / n - 1, (y + .5f) * 2 / n - 1);
                float body = 0;
                foreach (var offset in offsets)
                    body = Mathf.Max(body, Mathf.Clamp01(1f - (point - offset).sqrMagnitude / .55f));
                float edge = Mathf.Clamp01(1f - point.sqrMagnitude);
                pixels[y * n + x] = new Color(1, 1, 1, body * body * edge);
            }
            texture.SetPixels(pixels); texture.Apply(false);
            return texture;
        }

        static Material CreateParticleMaterial(Texture2D texture)
        {
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (!shader || !shader.isSupported)
                throw new InvalidOperationException("A graphics-capable URP project with Particles/Unlit is required.");
            var material = new Material(shader) { name = "Soft Visual Particle" };
            if (!material.HasProperty("_BaseMap") || !material.HasProperty("_Surface") ||
                !material.HasProperty("_SrcBlend") || !material.HasProperty("_DstBlend") ||
                !material.HasProperty("_ZWrite"))
            {
                UnityEngine.Object.DestroyImmediate(material);
                throw new InvalidOperationException("URP particle shader surface contract unavailable.");
            }
            material.SetTexture("_BaseMap", texture);
            material.SetFloat("_Surface", 1);
            material.SetFloat("_Blend", 0);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty("_SrcBlendAlpha")) material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            if (material.HasProperty("_DstBlendAlpha")) material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = (int)RenderQueue.Transparent;
            return material;
        }

        public static ParticleSystem CreateEffect(VfxPreset p, Material material)
        {
            Validate(p);
            if (!material) throw new ArgumentException("Assign a particle material.");
            var obj = new GameObject(p.kind.ToString());
            var ps = obj.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = p.duration;
            main.loop = p.kind != VfxKind.DecorativeFlash;
            main.playOnAwake = false;
            main.maxParticles = ParticleCap(p.quality);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.gravityModifier = 0;
            ps.useAutoRandomSeed = false;
            ps.randomSeed = p.seed == 0 ? 1u : unchecked((uint)p.seed);
            Color color = Color.white;
            float lifetime = 2, speed = 0.5f, size = 0.3f, rate = 24;
            switch (p.kind)
            {
                case VfxKind.Campfire: color = new Color(1, 0.4f, 0.12f, 0.85f); lifetime = 1; speed = 1.2f; size = 0.4f; rate = 60; break;
                case VfxKind.Mist: color = new Color(0.85f, 0.9f, 1, 0.15f); lifetime = 5; speed = 0.15f; size = 1.4f; rate = 10; break;
                case VfxKind.Dust: color = new Color(0.72f, 0.62f, 0.48f, 0.22f); lifetime = 4; speed = 0.2f; size = 0.6f; rate = 15; break;
                case VfxKind.GlowSparks: color = new Color(1, 0.7f, 0.2f, 0.9f); lifetime = 1; speed = 0.7f; size = 0.09f; rate = 35; break;
                case VfxKind.DecorativeFlash: color = new Color(1, 0.95f, 0.8f, 0.65f); lifetime = 0.5f; speed = 0; size = 1.2f; rate = 0; break;
                case VfxKind.Rain: color = new Color(0.6f, 0.75f, 1, 0.55f); lifetime = 2; speed = 3; size = 0.08f; rate = 120; break;
                case VfxKind.Snow: color = new Color(0.95f, 0.98f, 1, 0.85f); lifetime = 5; speed = 0.35f; size = 0.12f; rate = 35; break;
            }
            bool varied = p.kind != VfxKind.DecorativeFlash;
            main.startLifetime = varied ? new ParticleSystem.MinMaxCurve(lifetime * .85f, lifetime * 1.15f) : new ParticleSystem.MinMaxCurve(lifetime);
            main.startSpeed = varied ? new ParticleSystem.MinMaxCurve(speed * .8f, speed * 1.2f) : new ParticleSystem.MinMaxCurve(speed);
            main.startSize = varied ? new ParticleSystem.MinMaxCurve(p.size * size * .72f, p.size * size * 1.28f) : new ParticleSystem.MinMaxCurve(p.size * size);
            if (p.kind == VfxKind.Mist || p.kind == VfxKind.Dust)
                main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = color * p.tint;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12;
            shape.radius = 0.18f * p.size;
            shape.rotation = new Vector3(-90, 0, 0);
            if (p.kind == VfxKind.Mist || p.kind == VfxKind.Dust || p.kind == VfxKind.DecorativeFlash)
            {
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = p.kind == VfxKind.DecorativeFlash ? 0.05f : 0.5f;
            }
            if (p.kind == VfxKind.Rain || p.kind == VfxKind.Snow)
            {
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(3, 3, 0.1f);
                shape.rotation = new Vector3(90, 0, 0);
                shape.position = new Vector3(0, 3, 0);
            }
            var emission = ps.emission;
            float density = p.quality switch { VfxQuality.Draft => 0.35f, VfxQuality.LookDev => 0.7f, VfxQuality.Film => 1f, VfxQuality.Photo => 1.4f, _ => 1f };
            emission.rateOverTime = Mathf.Min(rate * density, main.maxParticles / (lifetime * (varied ? 1.15f : 1f)));
            if (p.kind == VfxKind.DecorativeFlash)
                emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Max(1, Mathf.RoundToInt(12 * density))) });
            var fade = ps.colorOverLifetime;
            var gradient = new Gradient();
            var colors = p.kind == VfxKind.Campfire
                ? new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(new Color(1,.7f,.5f), .55f),
                    new GradientColorKey(new Color(.65f,.2f,.12f), 1) }
                : new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) };
            gradient.SetKeys(colors,
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.15f), new GradientAlphaKey(0, 1) });
            fade.enabled = true;
            fade.color = gradient;
            var scale = ps.sizeOverLifetime;
            scale.enabled = true;
            var sizeCurve = p.kind == VfxKind.Mist || p.kind == VfxKind.Dust
                ? AnimationCurve.Linear(0, .6f, 1, 1.65f)
                : AnimationCurve.Linear(0, .65f, 1, 1.25f);
            scale.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            var collision = ps.collision; collision.enabled = false;
            var trigger = ps.trigger; trigger.enabled = false;
            var subEmitters = ps.subEmitters; subEmitters.enabled = false;
            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            if (p.kind == VfxKind.Rain)
            {
                renderer.renderMode = ParticleSystemRenderMode.Stretch;
                renderer.lengthScale = 4; renderer.velocityScale = 0.12f;
            }
            else renderer.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        [MenuItem("Tools/VFX/Generate Selected")]
        public static void GenerateSelected()
        {
            var preset = Selection.activeObject as VfxPreset;
            if (!preset) throw new ArgumentException("Select an Artistic Effect Preset.");
            Debug.Log("Generated VFX: " + Generate(preset));
        }

        public static void GenerateFromCommandLine()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-vfxPreset");
            if (i < 0)
            {
                Debug.Log("Generated VFX: " + GenerateDemo());
                return;
            }
            if (i + 1 >= args.Length || !args[i + 1].StartsWith("Assets/", StringComparison.Ordinal))
                throw new ArgumentException("Specify -vfxPreset Assets/...asset");
            Debug.Log("Generated VFX: " + Generate(AssetDatabase.LoadAssetAtPath<VfxPreset>(args[i + 1])));
        }

        [MenuItem("Tools/VFX/Generate Demo")]
        static void GenerateDemoMenu() => Debug.Log("Generated VFX: " + GenerateDemo());

        public static string GenerateDemo()
        {
            var defaults = Enum.GetValues(typeof(VfxKind)).Cast<VfxKind>().Select(kind =>
            {
                var p = ScriptableObject.CreateInstance<VfxPreset>(); p.kind = kind; return p;
            }).ToArray();
            try { return GenerateAll(defaults); }
            finally { foreach (var p in defaults) UnityEngine.Object.DestroyImmediate(p); }
        }

        public static string Generate(VfxPreset p) => GenerateAll(new[] { p });

        static string GenerateAll(VfxPreset[] presets)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Generate in Edit Mode.");
            foreach (var p in presets) Validate(p);
            var texture = CreateSoftTexture();
            var cloudTexture = CreateCloudTexture();
            Material material = null, cloudMaterial = null;
            try
            {
                material = CreateParticleMaterial(texture);
                cloudMaterial = CreateParticleMaterial(cloudTexture);
                if (!AssetDatabase.IsValidFolder(Output) &&
                    string.IsNullOrEmpty(AssetDatabase.CreateFolder("Assets", "GeneratedVfx")))
                    throw new IOException("Cannot create output root.");
                string name = Guid.NewGuid().ToString("N");
                if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(Output, name)))
                    throw new IOException("Cannot create output folder.");
                string folder = Output + "/" + name;
                AssetDatabase.CreateAsset(texture, folder + "/SoftTexture.asset");
                AssetDatabase.CreateAsset(material, folder + "/ParticleMaterial.mat");
                AssetDatabase.CreateAsset(cloudTexture, folder + "/CloudTexture.asset");
                AssetDatabase.CreateAsset(cloudMaterial, folder + "/CloudMaterial.mat");
                var original = SceneManager.GetActiveScene();
                var scene = default(Scene);
                string output = folder + "/Showcase.unity";
                try
                {
                    scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                    if (!SceneManager.SetActiveScene(scene))
                    {
                        if (!EditorSceneManager.SaveScene(scene, output))
                            throw new IOException("Cannot initialize output scene.");
                        if (scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
                        scene = EditorSceneManager.OpenScene(output, OpenSceneMode.Additive);
                        if (!SceneManager.SetActiveScene(scene))
                            throw new InvalidOperationException("Cannot activate output scene.");
                    }
                    for (int i = 0; i < presets.Length; i++)
                    {
                        var p = presets[i];
                        AssetDatabase.CreateAsset(UnityEngine.Object.Instantiate(p), folder + "/" + p.kind + "-Preset.asset");
                        var effect = CreateEffect(p, p.kind == VfxKind.Mist || p.kind == VfxKind.Dust ? cloudMaterial : material);
                        string path = folder + "/" + p.kind + ".prefab";
                        if (!PrefabUtility.SaveAsPrefabAsset(effect.gameObject, path))
                            throw new IOException("Cannot save particle prefab.");
                        UnityEngine.Object.DestroyImmediate(effect.gameObject);
                        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                        if (!instance) throw new IOException("Cannot instantiate generated prefab.");
                        instance.transform.position = new Vector3((i % 3 - 1) * 4, 0, (i / 3) * 4);
                        var previewParticle = instance.GetComponent<ParticleSystem>();
                        var previewMain = previewParticle.main;
                        previewMain.playOnAwake = true; // Showcase only; reusable prefab stays passive.
                        PrefabUtility.RecordPrefabInstancePropertyModifications(previewParticle);
                    }
                    var light = new GameObject("Showcase Light");
                    light.transform.rotation = Quaternion.Euler(40, -30, 0);
                    light.AddComponent<Light>().type = LightType.Directional;
                    var obj = new GameObject("Showcase Camera") { tag = "MainCamera" };
                    obj.transform.position = new Vector3(0, 8, -14);
                    obj.transform.LookAt(new Vector3(0, 1, 4));
                    var camera = obj.AddComponent<Camera>();
                    camera.clearFlags = CameraClearFlags.SolidColor;
                    camera.backgroundColor = new Color(0.06f, 0.07f, 0.09f);
                    if (!EditorSceneManager.SaveScene(scene, output)) throw new IOException("Cannot save showcase.");
                    return output;
                }
                finally
                {
                    try { if (original.IsValid() && original.isLoaded) SceneManager.SetActiveScene(original); }
                    finally { if (scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene, true); }
                }
            }
            finally
            {
                if (material && !AssetDatabase.Contains(material)) UnityEngine.Object.DestroyImmediate(material);
                if (texture && !AssetDatabase.Contains(texture)) UnityEngine.Object.DestroyImmediate(texture);
                if (cloudMaterial && !AssetDatabase.Contains(cloudMaterial)) UnityEngine.Object.DestroyImmediate(cloudMaterial);
                if (cloudTexture && !AssetDatabase.Contains(cloudTexture)) UnityEngine.Object.DestroyImmediate(cloudTexture);
            }
        }
    }
}
