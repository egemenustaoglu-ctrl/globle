using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Metni panoya yazar (paylaşılabilir sonuç, 2026-12-07). Tarayıcıda (WebGL) Unity'nin panosu tarayıcıya ulaşmaz:
    /// <c>Plugins/WebGL/GlobleClipboard.jslib</c> kullanılır. Editörde ve masaüstünde Unity'nin panosu.
    /// </summary>
    public static class Clipboard
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern int GlobleCopyText(string text);
#endif

        /// <summary>Son kopyalanan metin (testler ve QA için).</summary>
        public static string Last { get; private set; } = string.Empty;

        /// <summary>Metni panoya yazar.</summary>
        public static void Copy(string text)
        {
            Last = text ?? string.Empty;
#if UNITY_WEBGL && !UNITY_EDITOR
            GlobleCopyText(Last);
#else
            GUIUtility.systemCopyBuffer = Last;
#endif
        }
    }
}
