using System.Collections.Generic;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Main sahnesini, karo paletini ve karo malzemesini kurar (menü: MarsRomantik → Main sahnesini kur).
    /// Tekrar çalıştırılabilir: sahne yeniden yazılır, palet ve malzeme varsa korunur.
    /// </summary>
    public static class MainSceneSetup
    {
        public const string ScenePath = "Assets/MarsRomantik/Scenes/Main.unity";
        public const string PalettePath = "Assets/MarsRomantik/Data/TilePalette.asset";
        public const string MaterialPath = "Assets/MarsRomantik/Data/TileMaterial.mat";
        public const string ConfigPath = "Assets/MarsRomantik/Data/GameConfig.asset";
        public const string ShaderName = "MarsRomantik/OneBit";

        // Kamera yukarıdan bakar ama dik değil: tam dik bakışta karonun kalınlığı ve semboller görünmez.
        public const float CameraPitch = 55f;
        private const float CameraDistance = 30f;
        public const float CameraOrthographicSize = 4f;

        [MenuItem("MarsRomantik/Main sahnesini kur")]
        public static void CreateMainSceneFromMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Main sahnesi oyun çalışırken kurulamaz; önce Play modundan çıkın.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }
            if (System.IO.File.Exists(ScenePath) && !EditorUtility.DisplayDialog(
                    "Main sahnesi yeniden kurulsun mu?",
                    "Main sahnesi zaten var. Yeniden kurulursa sahneye elle eklenen her şey silinir.",
                    "Yeniden kur", "Vazgeç"))
            {
                return;
            }
            Build();
        }

        /// <summary>Sahneyi soru sormadan kurar (menü ve komut satırı için). Başarılıysa true döner.</summary>
        public static bool Build()
        {
            EnsureFolder("Assets/MarsRomantik", "Data");
            EnsureFolder("Assets/MarsRomantik", "Scenes");

            if (LoadOrCreateMaterial() == null)
            {
                return false;
            }
            LoadOrCreatePalette();
            LoadOrCreateConfig();
            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Yeni sahne açılırken bellekteki nesneler boşaltılabilir; varlıklar diskten yeniden alınır.
            var palette = AssetDatabase.LoadAssetAtPath<TilePalette>(PalettePath);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            var config = AssetDatabase.LoadAssetAtPath<GameConfigAsset>(ConfigPath);
            if (palette == null || material == null || config == null)
            {
                Debug.LogError("Palet, malzeme ya da oyun ayarları yüklenemedi: " + PalettePath + ", " + MaterialPath
                    + ", " + ConfigPath);
                return false;
            }
            Camera camera = CreateCamera();
            PixelDisplay display = CreateDisplay(camera);
            camera.GetComponent<CameraController>().SetDisplay(display);
            PlacementController placement = CreateMap(palette, material, camera, display, config);
            camera.cullingMask &= ~(1 << HudView.UiLayer); // arayüzü yalnızca arayüz kamerası çizer
            var hudObject = new GameObject("Arayüz") { layer = HudView.UiLayer };
            var hud = hudObject.AddComponent<HudView>();
            hud.Configure(placement, display, material);
            hud.SetStartInMainMenu(true); // oyun ana menüyle açılır

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError("Main sahnesi kaydedilemedi: " + ScenePath);
                return false;
            }

            AddToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Main sahnesi kuruldu: " + ScenePath);
            return true;
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static TilePalette LoadOrCreatePalette()
        {
            var palette = AssetDatabase.LoadAssetAtPath<TilePalette>(PalettePath);
            if (palette == null)
            {
                palette = ScriptableObject.CreateInstance<TilePalette>();
                palette.SetOrganicJitter(0.15f); // organik altıgen (Organik-Altigen-Arastirma.md)
                palette.SetOrganicBend(0.06f);   // kıvrımlı kenarlar (Organik-3)
                AssetDatabase.CreateAsset(palette, PalettePath);
            }
            return palette;
        }

        private static Material LoadOrCreateMaterial()
        {
            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogError("Shader bulunamadı: " + ShaderName);
                return null;
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader) { name = "TileMaterial" };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
                EditorUtility.SetDirty(material);
            }
            return material;
        }

        private static Camera CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = CameraOrthographicSize;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black; // 1-bit: zemin mürekkep
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            cameraObject.AddComponent<AudioListener>();

            Transform cameraTransform = cameraObject.transform;
            cameraTransform.rotation = Quaternion.Euler(CameraPitch, 0f, 0f);
            cameraTransform.position = -cameraTransform.forward * CameraDistance;

            cameraObject.AddComponent<CameraController>();
            return camera;
        }

        private static PixelDisplay CreateDisplay(Camera camera)
        {
            var displayObject = new GameObject("Piksel ekran");
            var display = displayObject.AddComponent<PixelDisplay>();
            display.Configure(camera, PixelDisplay.DefaultWidth, PixelDisplay.DefaultHeight);
            EditorUtility.SetDirty(display);
            return display;
        }

        private static GameConfigAsset LoadOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfigAsset>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<GameConfigAsset>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }
            return config;
        }

        private static PlacementController CreateMap(TilePalette palette, Material material, Camera camera, PixelDisplay display,
            GameConfigAsset config)
        {
            var mapObject = new GameObject("Map");
            var mapView = mapObject.AddComponent<MapView>();
            mapView.Configure(palette, material, 1f);

            var highlight = mapObject.AddComponent<FrontierHighlightView>();
            mapObject.AddComponent<EdgeGlowView>();

            var placement = mapObject.AddComponent<PlacementController>();
            placement.Configure(camera, highlight, PlacementController.DefaultSeed);
            placement.SetDisplay(display);
            placement.SetConfig(config);

            EditorUtility.SetDirty(mapView);
            EditorUtility.SetDirty(placement);
            return placement;
        }

        private static void AddToBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == scenePath))
            {
                return; // Zaten listede; sırasına dokunulmaz.
            }
            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
