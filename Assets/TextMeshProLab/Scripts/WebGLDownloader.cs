using System.Runtime.InteropServices;

public static class WebGLDownloader
{
    [DllImport("__Internal")]
    private static extern void DownloadFile(string filename, byte[] data, int dataLength);

    public static void Download(string filename, byte[] data)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        DownloadFile(filename, data, data.Length);
#endif
    }
}
