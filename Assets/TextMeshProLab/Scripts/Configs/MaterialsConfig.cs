using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Configs
{
    [Serializable]
    public class ShaderItem
    {
        public string Shader;
        public VisualElement Drawer;
    }

    [CreateAssetMenu(menuName = "Create MaterialsConfig", fileName = "MaterialsConfig", order = 0)]
    public class MaterialsConfig : ScriptableObject
    {
        [SerializeField]
        private Material[] _materials;
        
        [SerializeField]
        private ShaderItem[] _shaderDrawers;
        
        public IReadOnlyList<Material> Materials => _materials;

        private void OnValidate()
        {
            _materials = 
                AssetDatabase.FindAssets("t:Material")
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Select(AssetDatabase.LoadAssetAtPath<Material>)
                    .Where(m => m.shader.name.Contains("TextMeshPro"))
                    .ToArray();
        }
    }
}