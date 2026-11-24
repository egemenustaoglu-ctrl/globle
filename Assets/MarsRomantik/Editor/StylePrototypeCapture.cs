using System;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Game.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Sadeleştirme prototiplerinin görüntüleri (Ege, 2026-11-24: "5 farklı minimalist çalışma, aralarından seçicem").
    /// Her yön için aynı oyun anı (görevli oyun, varsayılan yakınlık) ve dolu 216 hücrelik gezegen çekilir:
    /// QA-Captures/Stil/&lt;yön&gt;-oyun.png ve -gezegen.png. Komut satırı:
    /// <c>-executeMethod MarsRomantik.EditorTools.StylePrototypeCapture.RunAfterSetup</c>
    /// </summary>
    public static class StylePrototypeCapture
    {
        private const string Folder = "Stil";

        private static readonly (string name, Action apply)[] Variants =
        {
            ("0-klasik", () => { }),
            ("1-renk-alanlari", () =>
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.None;
                StylePrototype.Dividers = false;
                StylePrototype.ScoreOnly = true;
                StylePrototype.LeanButtons = true;
            }),
            ("2-tek-isaret", () =>
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.PerRun;
                StylePrototype.Dividers = false;
                StylePrototype.ScoreOnly = true;
                StylePrototype.LeanButtons = true;
            }),
            ("3-kagit-ve-isaret", () =>
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.PerRun;
                StylePrototype.ColorFields = false;
                StylePrototype.ScoreOnly = true;
                StylePrototype.LeanButtons = true;
            }),
            ("4-sessiz-arayuz", () =>
            {
                StylePrototype.ScoreOnly = true;
                StylePrototype.HideQuestPanel = true;
                StylePrototype.LeanButtons = true;
                StylePrototype.BadgeIconOnly = true;
            }),
            ("5-en-sade", () =>
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.None;
                StylePrototype.Dividers = false;
                StylePrototype.ScoreOnly = true;
                StylePrototype.HideQuestPanel = true;
                StylePrototype.LeanButtons = true;
                StylePrototype.BadgeIconOnly = true;
            }),
        };

        // Pastel temaya sembol (Ege, 2026-11-24: "sembolleri de istiyorum, 3 örnek"): bugünkü görünümden başlar.
        private static readonly (string name, Action apply)[] SymbolVariants =
        {
            ("1-koyu-isaret", () =>
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.PerRun;
                StylePrototype.SymbolColor = StylePrototype.SymbolInk.Ink;
            }),
            ("2-beyaz-isaret", () =>
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.PerRun;
                StylePrototype.SymbolColor = StylePrototype.SymbolInk.Paper;
            }),
            ("3-beyaz-karo-renkli-isaret", () =>
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.PerRun;
                StylePrototype.ColorFields = false;
            }),
        };

        /// <summary>Sembol örnekleri: QA-Captures/Sembol.</summary>
        public static void RunSymbolsAfterSetup()
        {
            bool ok = MainSceneSetup.Build();
            try
            {
                ok = ok && Run(SymbolVariants, false, "Sembol");
            }
            finally
            {
                StylePrototype.Reset();
            }
            if (!ok)
            {
                EditorApplication.Exit(1);
            }
        }

        public static void RunAfterSetup()
        {
            bool ok = MainSceneSetup.Build();
            try
            {
                ok = ok && Run(Variants, true, Folder);
            }
            finally
            {
                StylePrototype.Reset();
            }
            if (!ok)
            {
                EditorApplication.Exit(1);
            }
        }

        public static bool Run((string name, Action apply)[] variants, bool fromClassic, string folder)
        {
            var palette = AssetDatabase.LoadAssetAtPath<TilePalette>(MainSceneSetup.PalettePath);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MainSceneSetup.MaterialPath);
            if (palette == null || material == null)
            {
                Debug.LogError("Stil prototipi: palet ya da malzeme yok.");
                return false;
            }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(QaCapture.OutputFolder, folder));
            palette = AssetDatabase.LoadAssetAtPath<TilePalette>(MainSceneSetup.PalettePath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MainSceneSetup.MaterialPath);

            var cameraObject = new GameObject("Stil kamerası");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = BauhausPalette.Background;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.allowHDR = false;
            camera.allowMSAA = true;

            var uiCameraObject = new GameObject("Stil arayüz kamerası");
            var uiCamera = uiCameraObject.AddComponent<Camera>();
            uiCamera.orthographic = true;
            uiCamera.cullingMask = 1 << Game.Play.HudView.UiLayer;
            uiCamera.clearFlags = CameraClearFlags.SolidColor;
            uiCamera.backgroundColor = BauhausPalette.Background;
            uiCamera.nearClipPlane = 0.1f;
            uiCamera.farClipPlane = 200f;
            uiCameraObject.transform.position = new Vector3(0f, -500f, -100f);

            foreach ((string name, Action apply) in variants)
            {
                if (fromClassic)
                {
                    StylePrototype.UseClassic(); // her yön 2026-11-24 öncesi görünümden başlar
                }
                else
                {
                    StylePrototype.Reset();
                }
                apply();
                CapturePlanet(camera, palette, material, name, folder);
                CaptureGame(camera, uiCamera, material, palette, name, folder);
            }

            Object.DestroyImmediate(uiCameraObject);
            Object.DestroyImmediate(cameraObject);
            Debug.Log("Stil prototipleri kaydedildi: " + System.IO.Path.GetFullPath(System.IO.Path.Combine(QaCapture.OutputFolder, folder)));
            return true;
        }

        // Dolu 216 hücrelik gezegen, arayüzsüz.
        internal static void CapturePlanet(Camera camera, TilePalette palette, Material material, string name, string folder = Folder)
        {
            var mapObject = new GameObject("Stil gezegen");
            var view = mapObject.AddComponent<MapView>();
            view.Configure(palette, material, 1f);
            CellMap planetMap = Game.Play.PlacementController.BuildDemoMap(Core.Play.GameConfig.Default.WithPlanet(3, 400),
                Game.Play.PlacementController.DefaultSeed, Planet.CellCountFor(3) - 8);
            view.Rebuild(planetMap);
            var grid = mapObject.AddComponent<Game.Play.PlanetGridView>();
            grid.Refresh(planetMap);
            var stars = mapObject.AddComponent<Game.Play.StarfieldView>();
            stars.Show(material);
            QaCapture.Face(camera, view, planetMap.StartCell);
            QaCapture.Capture(camera, Game.Play.CameraMath.PlanetFrameSize(view.PlanetRadius, 16f / 9f), folder + "/" + name + "-gezegen");
            grid.ReleaseResources();
            view.ReleaseResources();
            Object.DestroyImmediate(mapObject);
        }

        // Görevli oyun anı (QA 13-gorevler ile aynı): 14 hamle, varsayılan yakınlık, arayüzle.
        internal static void CaptureGame(Camera camera, Camera uiCamera, Material material, TilePalette palette, string name, string folder = Folder)
        {
            var playObject = new GameObject("Stil oyun");
            playObject.AddComponent<MapView>().Configure(palette, material, 1f);
            var playController = playObject.AddComponent<Game.Play.PlacementController>();
            playController.Configure(camera, null, Game.Play.PlacementController.DefaultSeed);
            var questDeck = new Core.Play.TileDeck(Game.Play.PlacementController.DefaultSeed, Core.Play.GameConfig.Default);
            playController.Begin(questDeck, Core.Play.GameConfig.DefaultFreeSends, Core.Play.GameConfig.DefaultEnergyPercent,
                new Core.Play.QuestRules(Game.Play.PlacementController.DefaultSeed, chancePercent: 100, decayPercent: 100));
            var hudObject = new GameObject("Stil arayüz");
            hudObject.transform.position = new Vector3(0f, -500f, 0f);
            var hud = hudObject.AddComponent<Game.Play.HudView>();
            hud.Configure(playController, null, material);
            hud.Bind();
            Core.Play.PlacementSession session = playController.Session;
            for (int move = 0; move < 14 && session.HasHand; move++)
            {
                foreach (CellCoord cell in session.Map.GetFrontierSorted())
                {
                    if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                    {
                        break;
                    }
                }
            }
            playController.MapView.Rebuild(session.Map);
            hud.Bind();
            QaCapture.Face(camera, playController.MapView, session.Map.StartCell);
            QaCapture.CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.6f, hud, folder + "/" + name + "-oyun");
            hud.Unbind();
            hud.ReleaseResources();
            playController.ReleaseResources();
            Object.DestroyImmediate(hudObject);
            Object.DestroyImmediate(playObject);
        }
    }
}
