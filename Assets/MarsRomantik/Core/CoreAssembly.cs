namespace MarsRomantik.Core
{
    /// <summary>
    /// Kural çekirdeğinin işaretçisi. Çekirdek saf C#'tır ve UnityEngine'e referans vermez
    /// (asmdef: noEngineReferences). Testler bu tip üzerinden çekirdek assembly'sini bulur.
    /// </summary>
    public static class CoreAssembly
    {
        public const string Name = "MarsRomantik.Core";
    }
}
