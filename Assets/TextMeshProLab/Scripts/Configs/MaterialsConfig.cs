using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Configs
{
    [Serializable]
    public class FontItem
    {
        public TMP_FontAsset Font;
        public Material[] Materials;
    }

    [CreateAssetMenu(menuName = "Create MaterialsConfig", fileName = "MaterialsConfig", order = 0)]
    public class MaterialsConfig : ScriptableObject
    {
        [SerializeField]
        private FontItem[] _fontItems;

        // public IReadOnlyList<Material> Materials => _materials;
        
        public IReadOnlyList<FontItem> FontItems => _fontItems;

        private void OnValidate()
        {
            _fontItems = AssetDatabase.FindAssets("t:TMP_FontAsset")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>)
                .Select(fontAsset => new FontItem { Font = fontAsset, Materials = GetCompatibleMaterials(fontAsset) })
                .ToArray();

            // _materials = 
            //     AssetDatabase.FindAssets("t:Material")
            //         .Select(AssetDatabase.GUIDToAssetPath)
            //         .Select(AssetDatabase.LoadAssetAtPath<Material>)
            //         .Where(m => m != null && m.shader != null)
            //         .Where(m => !m.shader.name.Contains("Fallback"))
            //         .Where(m => m.shader.name.Contains("TextMeshPro"))
            //         .GroupBy(m => m.name)
            //         .Select(g => g.First())
            //         .ToArray();
        }

        private static Material[] GetCompatibleMaterials(TMP_FontAsset font)
        {
            if (font == null)
            {
                Debug.LogWarning("TMP_FontAsset is null — cannot find compatible materials.");
                return new Material[0];
            }

            var compatibleMaterials = new List<Material>();

            // 1️⃣ Add the font’s main material (always valid)
            if (font.material != null)
            {
                compatibleMaterials.Add(font.material);
            }

            // 2️⃣ Add any embedded materials (variants stored within the same asset file)
            var fontPath = AssetDatabase.GetAssetPath(font);
            if (!string.IsNullOrEmpty(fontPath))
            {
                var subAssets = AssetDatabase.LoadAllAssetsAtPath(fontPath);
                foreach (var subAsset in subAssets)
                {
                    if (subAsset is Material mat)
                    {
                        // Ensure it's a TMP shader material
                        if (mat.shader != null && mat.shader.name.StartsWith("TextMeshPro"))
                        {
                            compatibleMaterials.Add(mat);
                        }
                    }
                }
            }

            // 3️⃣ (Optional) Search the project for other TMP materials sharing the same atlas
            var allMaterialGuids = AssetDatabase.FindAssets("t:Material");
            foreach (var guid in allMaterialGuids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null || mat.shader == null)
                {
                    continue;
                }

                // Check if it's a TMP shader and uses the same atlas texture
                if (mat.shader.name.StartsWith("TextMeshPro") &&
                    mat.GetTexture("_MainTex") == font.atlasTexture)
                {
                    compatibleMaterials.Add(mat);
                }
            }

            return compatibleMaterials
                .Distinct() // Remove duplicates
                .ToArray();
        }
    }
}