using System.IO;
using UnityEditor;
using UnityEngine;

namespace TextMeshProLab.Scripts.Editor.Build
{
    public static class BuildWebGl
    {
        [MenuItem("Game/Build/WebGl/Build")]
        public static void Build()
        {
            BuildBase.IncrementBuildNumber();
            PlayerSettings.WebGL.template = "PROJECT:Minimal";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

            var path = Application.dataPath.Replace("/Assets", $"/Builds/WebGl");
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }

            Directory.CreateDirectory(path);

            if (string.IsNullOrEmpty(path))
            {
                return;
            }
            
            BuildPipeline.BuildPlayer(BuildBase.GetScenes(), path, BuildTarget.WebGL, BuildOptions.CleanBuildCache);
        }
    }
}