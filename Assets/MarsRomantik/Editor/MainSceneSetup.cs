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
        public const string ShaderName = "MarsRomantik/VertexColorUnlit";

        // Kamera yukarıdan bakar ama dik değil: tam dik bakışta karonun kalınlığı ve şekiller görünmez.
        private const float CameraPitch = 55f;
        private const float CameraDistance = 30f;
        private const float CameraOrthographicSize = 4.6f;
        private static readonly Color BackgroundColor = new Color(0.16f, 0.09f, 0.07f);

        [MenuItem("MarsRomantik/Main sahnesini kur")]
        public static void CreateMainScene()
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

            EnsureFolder("Assets/MarsRomantik", "Data");
            EnsureFolder("Assets/MarsRomantik", "Scenes");

            if (LoadOrCreateMaterial() == null)
            {
                return;
            }
            LoadOrCreatePalette();
            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Yeni sahne açılırken bellekteki nesneler boşaltılabilir; varlıklar diskten yeniden alınır.
            var palette = AssetDatabase.LoadAssetAtPath<TilePalette>(PalettePath);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (palette == null || material == null)
            {
                Debug.LogError("Palet ya da malzeme yüklenemedi: " + PalettePath + ", " + MaterialPath);
                return;
            }
            Camera camera = CreateCamera();
            CreateMap(palette, material, camera);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError("Main sahnesi kaydedilemedi: " + ScenePath);
                return;
            }

            AddToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Main sahnesi kuruldu: " + ScenePath);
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
            camera.backgroundColor = BackgroundColor;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            cameraObject.AddComponent<AudioListener>();

            Transform cameraTransform = cameraObject.transform;
            cameraTransform.rotation = Quaternion.Euler(CameraPitch, 0f, 0f);
            cameraTransform.position = -cameraTransform.forward * CameraDistance;

            cameraObject.AddComponent<CameraController>();
            return camera;
        }

        private static void CreateMap(TilePalette palette, Material material, Camera camera)
        {
            var mapObject = new GameObject("Map");
            var mapView = mapObject.AddComponent<MapView>();
            mapView.Configure(palette, material, 1f);

            var highlight = mapObject.AddComponent<FrontierHighlightView>();
            var placement = mapObject.AddComponent<PlacementController>();
            placement.Configure(camera, highlight, PlacementController.DefaultSeed);

            EditorUtility.SetDirty(mapView);
            EditorUtility.SetDirty(placement);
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
