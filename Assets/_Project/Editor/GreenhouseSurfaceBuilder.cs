using UnityEditor;
using UnityEngine;

namespace VrGame.Editor
{
    internal static class GreenhouseSurfaceBuilder
    {
        private const int Resolution = 64;
        private const string VisualRoot = "Assets/_Project/Visuals";
        private const string SurfaceRoot = VisualRoot + "/Surfaces";

        private enum Surface
        {
            Wood,
            Clay,
            Stone,
            Soil
        }

        internal static void Apply()
        {
            if (!AssetDatabase.IsValidFolder(SurfaceRoot))
                AssetDatabase.CreateFolder(VisualRoot, "Surfaces");

            Assign(Surface.Wood, .28f, "Wood", "LightWood", "GreenhouseRailWood", "GreenhousePlantBox");
            Assign(Surface.Clay, .19f, "Terracotta", "GreenhouseClay");
            Assign(Surface.Stone, .14f, "GreenhousePaver", "GreenhousePaverWarm", "GreenhousePlaster");
            Assign(Surface.Soil, .09f, "Soil", "GreenhouseSoil");
        }

        private static void Assign(Surface surface, float smoothness, params string[] materials)
        {
            var texture = CreateTexture(surface);
            foreach (var name in materials)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>($"{VisualRoot}/Materials/{name}.mat");
                if (material == null)
                    continue;

                material.SetTexture("_BaseMap", texture);
                material.SetFloat("_Smoothness", smoothness);
                EditorUtility.SetDirty(material);
            }
        }

        private static Texture2D CreateTexture(Surface surface)
        {
            var path = $"{SurfaceRoot}/{surface}.asset";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var isNew = texture == null;
            if (isNew)
            {
                texture = new Texture2D(Resolution, Resolution, TextureFormat.RGBA32, true)
                {
                    name = $"{surface} surface",
                    wrapMode = TextureWrapMode.Repeat,
                    filterMode = FilterMode.Trilinear,
                    anisoLevel = 2
                };
            }

            var pixels = new Color32[Resolution * Resolution];
            for (var y = 0; y < Resolution; y++)
            for (var x = 0; x < Resolution; x++)
            {
                var u = (float)x / Resolution;
                var v = (float)y / Resolution;
                var broad = Noise(u, v, 4, 4);
                var speckle = Noise(u, v, 32, 32);
                var value = surface switch
                {
                    Surface.Wood => WoodGrain(u, v, speckle),
                    Surface.Clay => .81f + .11f * broad + .07f * speckle,
                    Surface.Stone => .72f + .18f * broad + .1f * speckle,
                    _ => .54f + .22f * broad + .24f * speckle
                };
                var gray = (byte)Mathf.RoundToInt(Mathf.Clamp01(value) * 255f);
                pixels[y * Resolution + x] = new Color32(gray, gray, gray, 255);
            }

            texture.SetPixels32(pixels);
            texture.Apply(true);
            if (isNew)
                AssetDatabase.CreateAsset(texture, path);
            else
                EditorUtility.SetDirty(texture);
            return texture;
        }

        private static float WoodGrain(float u, float v, float speckle)
        {
            var grain = Noise(u, v, 3, 21);
            var warp = Noise(u, v, 2, 4);
            var ridge = Mathf.Sin(2f * Mathf.PI * (v * 14f + warp * 1.4f));
            var hairline = Mathf.Pow(.5f + .5f * ridge, 7f);
            return .79f + .16f * grain + .05f * speckle - .17f * hairline;
        }

        private static float Noise(float u, float v, int width, int height)
        {
            var x = u * width;
            var y = v * height;
            var ix = Mathf.FloorToInt(x);
            var iy = Mathf.FloorToInt(y);
            var tx = Mathf.SmoothStep(0f, 1f, x - ix);
            var ty = Mathf.SmoothStep(0f, 1f, y - iy);
            var a = Hash(ix, iy);
            var b = Hash((ix + 1) % width, iy);
            var c = Hash(ix, (iy + 1) % height);
            var d = Hash((ix + 1) % width, (iy + 1) % height);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
        }

        private static float Hash(int x, int y)
        {
            var hash = unchecked((uint)(x * 374761393 + y * 668265263 + 1442695041));
            hash = unchecked((hash ^ (hash >> 13)) * 1274126177u);
            return (hash & 0xFFFFu) / 65535f;
        }
    }
}
