#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace ToriStudio.SaveFiles
{
    /// <summary>
    /// WebGL のメモリ上のファイルシステムを IndexedDB へ書き戻す（しないとページを閉じたときに消えることがある）。
    /// 本体は Plugins/WebGL/FileSystemSync.jslib。ほかのプラットフォームでは何もしない。
    /// </summary>
    internal static class WebGLFileSync
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void SyncFileSystemToIndexedDb();
#endif

        public static void Flush()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            SyncFileSystemToIndexedDb();
#endif
        }
    }
}
