using UnityEditor;

namespace TextMeshProLab.Scripts.Editor.Build
{
    public static class BuildBase 
    {
        public static string[] GetScenes()
        {
            var scenes = new []
            {
                "Assets/TextMeshProLab/Scenes/TextMeshProFontLab.unity"
            };

            return scenes;
        }
        
        public static void IncrementBuildNumber()
        {
            var buildNumber = PlayerSettings.bundleVersion.Split('.');
            buildNumber[^1] = (int.Parse(buildNumber[^1]) + 1).ToString();
            PlayerSettings.bundleVersion = string.Join(".", buildNumber);
        }
   }
}

