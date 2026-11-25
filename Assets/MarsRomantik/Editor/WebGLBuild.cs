using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Tarayıcı (WebGL) çıktısı (Ege'nin isteği, 2026-11-19). Menü: MarsRomantik → WebGL çıktısı al. Çıktı proje kökünde
    /// <c>Builds/WebGL</c> klasörüne gider (git'e girmez). Komut satırından:
    /// <c>Unity -batchmode -projectPath ... -executeMethod MarsRomantik.EditorTools.WebGLBuild.RunAfterSetup -quit</c>
    /// <para>
    /// Sıkıştırma Gzip ve "decompression fallback" açık: sunucu Content-Encoding başlığı vermese de (itch.io, GitHub
    /// Pages, basit yerel sunucu) oyun açılır. Dosyayı çift tıklayıp (file://) açmak çalışmaz; bir sunucudan açılmalı.
    /// </para>
    /// </summary>
    public static class WebGLBuild
    {
        public const string OutputFolder = "Builds/WebGL";

        [MenuItem("MarsRomantik/WebGL çıktısı al")]
        public static void RunFromMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("WebGL çıktısı", "Play modundan çıkın.", "Tamam");
                return;
            }
            if (Run())
            {
                EditorUtility.RevealInFinder(Path.Combine(OutputFolder, "index.html"));
            }
        }

        /// <summary>Komut satırı için: önce Main sahnesini kurar, sonra çıktıyı alır; hata olursa çıkış kodu 1.</summary>
        public static void RunAfterSetup()
        {
            if (!MainSceneSetup.Build() || !Run())
            {
                EditorApplication.Exit(1);
            }
        }

        /// <summary>WebGL ayarlarını uygular ve yalnızca Main sahnesini derler.</summary>
        public static bool Run()
        {
            ApplySettings();
            var options = new BuildPlayerOptions
            {
                scenes = new[] { MainSceneSetup.ScenePath },
                locationPathName = OutputFolder,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("WebGL çıktısı alınamadı: " + summary.result + ", " + summary.totalErrors + " hata.");
                return false;
            }
            Debug.Log("WebGL çıktısı hazır: " + Path.GetFullPath(OutputFolder) + " (" + (summary.totalSize / (1024 * 1024)) + " MB, "
                + summary.totalTime.TotalSeconds.ToString("0") + " sn)");
            return true;
        }

        /// <summary>Tarayıcı ayarları: her sunucuda açılan sıkıştırma, pencereyi dolduran tuval.</summary>
        public static void ApplySettings()
        {
            PlayerSettings.productName = "Globle"; // görünen ad (Ege, 2026-11-19); proje içi adlar MarsRomantik kalır
            // Assets/WebGLTemplates/MarsRomantik: tuval pencereyi doldurur (Unity'nin varsayılanı sabit 960x600 kutu).
            PlayerSettings.WebGL.template = "PROJECT:MarsRomantik";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            // Veri önbelleği kapalı (2026-11-25, yükleme takılması): IndexedDB'ye bağımlılığı azaltır; itch zaten tarayıcı
            // önbelleğiyle sunar. Ayrıca yeni sürüm yüklenince eski önbellekteki verinin yeni kodla karışma riski kalkar.
            PlayerSettings.WebGL.dataCaching = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.runInBackground = false; // sekme arkadayken müzik ve döngü dursun
            // Unity açılış ekranı oyunun zemininde (pastel, 2026-11-24): lavanta zemin, koyu logo.
            PlayerSettings.SplashScreen.backgroundColor = Game.View.BauhausPalette.Background;
            PlayerSettings.SplashScreen.unityLogoStyle = PlayerSettings.SplashScreen.UnityLogoStyle.DarkOnLight;
            // Uygulama ikonu (2026-11-22, pastel 2026-11-24): lavanta zeminde dört karo simgesi (daire, üçgen, kare, artı).
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon != null)
            {
                PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            }
            else
            {
                Debug.LogWarning("Uygulama ikonu bulunamadı: " + IconPath);
            }
        }

        public const string IconPath = "Assets/MarsRomantik/Branding/globle_icon.png";
    }
}
