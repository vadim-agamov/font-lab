using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    [Serializable]
    public abstract class Property
    {
        [SerializeField]
        public string Name;
    }
        
    [Serializable]
    public sealed class FloatProperty : Property
    {
        [SerializeField]
        public float Value;
    }
        
    [Serializable]
    public sealed class ColorProperty : Property
    {
        [SerializeField]
        public Color Value;
    }
        
                
    [Serializable]
    public sealed class IntProperty : Property
    {
        [SerializeField]
        public int Value;
    }
    
    [Serializable]
    public class TextData
    {
        [SerializeReference] 
        public List<Property> MaterialProperties = new();
            
        [SerializeReference] 
        public List<Property> MainProperties = new();
            
        [SerializeField]
        public string FontAssetName;
    }
}