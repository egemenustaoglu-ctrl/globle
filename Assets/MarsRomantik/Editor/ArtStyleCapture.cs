using MarsRomantik.Game.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Beş sade sanat stili denemesi (Ege, 2026-11-24: "5 ekran görüntüsü, her biri farklı sade bir sanat stili").
    /// Oyunun kendi motoruyla aynı oyun anı ve dolu gezegen, her stil için başka palet ve karo kalınlığıyla çekilir:
    /// QA-Captures/Sanat/&lt;stil&gt;-oyun.png ve -gezegen.png. Oyunun varsayılanını değiştirmez.
    /// Komut satırı: <c>-executeMethod MarsRomantik.EditorTools.ArtStyleCapture.RunAfterSetup</c>
    /// </summary>
    public static class ArtStyleCapture
    {
        private const string Folder = "Sanat";

        private sealed class Style
        {
            public string Name;
            public int Background, Paper, Ink, Circle, Triangle, Square, Plus, Planet, Grid, Muted, Accent;
            public float Thickness = 0.25f;
            public float Gap = 0.05f;
            public StylePrototype.SymbolMode Symbols = StylePrototype.SymbolMode.None;
        }

        private static readonly Style[] Styles =
        {
            // 1 Kâğıt kesik (Matisse): bembeyaz zemin, canlı düz renkler, karolar kâğıt gibi ince, açık gri küre.
            new Style
            {
                Name = "1-kagit-kesik", Background = 0xFFFFFF, Paper = 0xFBF8F1, Ink = 0x1E1E1E, Circle = 0x1F5FBF,
                Triangle = 0xF2C230, Square = 0xE0412F, Plus = 0x2E9E6A, Planet = 0xDAD5CC, Grid = 0xC4BDB0,
                Muted = 0xE6E1D8, Accent = 0xC9301F, Thickness = 0.06f, Gap = 0.07f,
            },
            // 2 Gece: koyu lacivert zemin ve küre, yumuşak parlak renkler, koyu arayüz panelleri.
            new Style
            {
                Name = "2-gece", Background = 0x14161F, Paper = 0xE9E4D8, Ink = 0x1B1E29, Circle = 0x5FA8F5,
                Triangle = 0xF5CF5F, Square = 0xF27A6B, Plus = 0x6BD49B, Planet = 0x252A3A, Grid = 0x343B51,
                Muted = 0x2C3142, Accent = 0xF27A6B,
            },
            // 3 Pastel: lavanta beyazı zemin, şeker renkleri, yumuşak mor küre, kalın karolar.
            new Style
            {
                Name = "3-pastel", Background = 0xF4F0F7, Paper = 0xFFFFFF, Ink = 0x4A4560, Circle = 0x8FB8E8,
                Triangle = 0xF6D78B, Square = 0xF2A7A0, Plus = 0xA8D8B9, Planet = 0xBDB6DA, Grid = 0xA59DCB,
                Muted = 0xE2DCEB, Accent = 0xE58A82, Thickness = 0.32f,
            },
            // 4 İsviçre: gri tonlar ve tek kırmızı vurgu; tipler tonla ve tek sembolle ayrılır.
            new Style
            {
                Name = "4-isvicre", Background = 0xEDEDED, Paper = 0xFFFFFF, Ink = 0x111111, Circle = 0x3A3A3A,
                Triangle = 0x9A9A9A, Square = 0xE2231A, Plus = 0x6A6A6A, Planet = 0xC9C9C9, Grid = 0xB0B0B0,
                Muted = 0xD6D6D6, Accent = 0xE2231A, Symbols = StylePrototype.SymbolMode.PerRun,
            },
            // 5 Toprak (Mars): kum zemin, pas rengi küre, toprak tonları.
            new Style
            {
                Name = "5-toprak", Background = 0xE9DCCB, Paper = 0xF4ECE0, Ink = 0x2E1F1A, Circle = 0x3E6E8E,
                Triangle = 0xD9A441, Square = 0xB5523B, Plus = 0x6E8B5A, Planet = 0x7A3E2B, Grid = 0x92553F,
                Muted = 0xD8C7B1, Accent = 0x9C3F2B, Thickness = 0.3f,
            },
        };

        public static void RunAfterSetup()
        {
            bool ok = MainSceneSetup.Build();
            try
            {
                ok = ok && Run();
            }
            finally
            {
                BauhausPalette.Restore();
                StylePrototype.Reset();
            }
            if (!ok)
            {
                EditorApplication.Exit(1);
            }
        }

        public static bool Run()
        {
            var basePalette = AssetDatabase.LoadAssetAtPath<TilePalette>(MainSceneSetup.PalettePath);
            var baseMaterial = AssetDatabase.LoadAssetAtPath<Material>(MainSceneSetup.MaterialPath);
            if (basePalette == null || baseMaterial == null)
            {
                Debug.LogError("Sanat stili: palet ya da malzeme yok.");
                return false;
            }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(QaCapture.OutputFolder, Folder));
            basePalette = AssetDatabase.LoadAssetAtPath<TilePalette>(MainSceneSetup.PalettePath);
            baseMaterial = AssetDatabase.LoadAssetAtPath<Material>(MainSceneSetup.MaterialPath);

            var cameraObject = new GameObject("Sanat kamerası");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.allowHDR = false;
            camera.allowMSAA = true;
            var uiCameraObject = new GameObject("Sanat arayüz kamerası");
            var uiCamera = uiCameraObject.AddComponent<Camera>();
            uiCamera.orthographic = true;
            uiCamera.cullingMask = 1 << Game.Play.HudView.UiLayer;
            uiCamera.clearFlags = CameraClearFlags.SolidColor;
            uiCamera.nearClipPlane = 0.1f;
            uiCamera.farClipPlane = 200f;
            uiCameraObject.transform.position = new Vector3(0f, -500f, -100f);

            foreach (Style style in Styles)
            {
                Use(style);
                var material = new Material(baseMaterial);
                BauhausPalette.Apply(material);
                TilePalette palette = Object.Instantiate(basePalette);
                var serialized = new SerializedObject(palette);
                serialized.FindProperty("thickness").floatValue = style.Thickness;
                serialized.FindProperty("gap").floatValue = style.Gap;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                camera.backgroundColor = BauhausPalette.Background;
                uiCamera.backgroundColor = BauhausPalette.Background;

                StylePrototypeCapture.CapturePlanet(camera, palette, material, style.Name, Folder);
                StylePrototypeCapture.CaptureGame(camera, uiCamera, material, palette, style.Name, Folder);

                Object.DestroyImmediate(palette);
                Object.DestroyImmediate(material);
            }
            Object.DestroyImmediate(uiCameraObject);
            Object.DestroyImmediate(cameraObject);
            Debug.Log("Sanat stilleri kaydedildi: " + System.IO.Path.GetFullPath(System.IO.Path.Combine(QaCapture.OutputFolder, Folder)));
            return true;
        }

        private static void Use(Style s)
        {
            BauhausPalette.Background = BauhausPalette.Hex(s.Background);
            BauhausPalette.Paper = BauhausPalette.Hex(s.Paper);
            BauhausPalette.Ink = BauhausPalette.Hex(s.Ink);
            BauhausPalette.Circle = BauhausPalette.Hex(s.Circle);
            BauhausPalette.Triangle = BauhausPalette.Hex(s.Triangle);
            BauhausPalette.Square = BauhausPalette.Hex(s.Square);
            BauhausPalette.Plus = BauhausPalette.Hex(s.Plus);
            BauhausPalette.Planet = BauhausPalette.Hex(s.Planet);
            BauhausPalette.Grid = BauhausPalette.Hex(s.Grid);
            BauhausPalette.Muted = BauhausPalette.Hex(s.Muted);
            BauhausPalette.Accent = BauhausPalette.Hex(s.Accent);
            StylePrototype.Reset();
            StylePrototype.Symbols = s.Symbols;
        }
    }
}
