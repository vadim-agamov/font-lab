using System;
using System.Collections.Generic;
using TextMeshProLab.Scripts.UI.Controls;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using RangeValueControl = TextMeshProLab.Scripts.UI.Controls.RangeValueControl;

namespace UI
{
    public class ShaderCustomEditor
    {
        private readonly Dictionary<string, Action<VisualElement, Material>> _editors = new()
        {
            { "TextMeshPro/Distance Field", (element, material) => CustomEditor(element, material, "DistanceField") },
        };


        public void AddCustomEditor(VisualElement container, Material material)
        {
            if (_editors.TryGetValue(material.shader.name, out var editor))
            {
                editor(container, material);
            }
            else
            {
                AddShaderPropertyControls(container, material);
            }
        }
        
        private void AddShaderPropertyControls(VisualElement container, Material material)
        {
            // var sideBar = _mainUi.rootVisualElement.Q<VisualElement>("SideBar");
            // var material = _text.fontMaterial;
            var shader = material.shader;

            // var box = new GroupBox { text = "Material Properties" };
            // sideBar.Add(box);
            //
            // var materialLabel = new Label($"Material: {material.name}");
            // box.Add(materialLabel);
            //
            // var shaderLabel = new Label($"Shader: {shader.name}");
            // box.Add(shaderLabel);


            for (var i = 0; i < shader.GetPropertyCount(); i++)
            {
                var propertyName = shader.GetPropertyName(i);
                var propertyType = shader.GetPropertyType(i);
                Debug.Log($"{propertyName} - {propertyType}");

                if (propertyType == ShaderPropertyType.Range)
                {
                    AddSliderControl(container, material, propertyName, -1, 1);
                }
                // else if (propertyType == ShaderPropertyType.Float)
                // {
                //     AddFloatFieldControl(box, material, propertyName);
                // }
                // else if (propertyType == ShaderPropertyType.Color)
                // {
                //     AddColorControl(box, material, propertyName);
                // }
            }
        }

        private void AddFloatFieldControl(VisualElement container, Material material, string propertyName)
        {
            if (!material.HasProperty(propertyName)) return;

            var floatField = new FloatField(propertyName.Replace("_", ""));
            floatField.value = material.GetFloat(propertyName);
            floatField.RegisterValueChangedCallback(evt =>
            {
                material.SetFloat(propertyName, evt.newValue);
            });
            container.Add(floatField);
        }
        
        // private void AddColorControl(VisualElement container, Material material, string propertyName)
        // {
        //     if (!material.HasProperty(propertyName)) return;
        //
        //     var colorField = new ColorControl();
        //     colorField.Label = propertyName.Replace("_", "");
        //     colorField.value = material.GetColor(propertyName);
        //     colorField.OnValueChanged += (newColor) => material.SetColor(propertyName, newColor);
        //     container.Add(colorField);
        // }
        
        private void AddSliderControl(VisualElement container, Material material, string propertyName, float min, float max)
        {
            if (!material.HasProperty(propertyName)) return;

            var rangeValueControl = new RangeValueControl
            {
                Label = propertyName.Replace("_", ""),
                LowValue = min,
                HighValue = max,
                Value = material.GetFloat(propertyName)
            };

            rangeValueControl.OnValueChanged += newValue => material.SetFloat(propertyName, newValue);
            
            container.Add(rangeValueControl);
        }

        private static void CustomEditor(VisualElement container, Material material, string uxmlPath)
        {
            var visualTree = new VisualElement();
            Resources.Load<VisualTreeAsset>(uxmlPath).CloneTree(visualTree);
            visualTree.style.flexGrow = 1;
            visualTree.style.flexShrink = 0;
            visualTree.style.flexDirection = FlexDirection.Row;
            visualTree.style.flexWrap = Wrap.Wrap;
            
            container.Add(visualTree);
            
            var shader = material.shader;
            
            for (var i = 0; i < shader.GetPropertyCount(); i++)
            {
                var propertyName = shader.GetPropertyName(i);
                var propertyType = shader.GetPropertyType(i);
                Debug.Log($"{propertyName} - {propertyType}");

                switch (propertyType)
                {
                    case ShaderPropertyType.Range:
                    {
                        var rangeValueControl = visualTree.Q<RangeValueControl>(propertyName);
                        if (rangeValueControl != null)
                        {
                            rangeValueControl.OnValueChanged += (newValue) => material.SetFloat(propertyName, newValue);
                            rangeValueControl.Label = propertyName;
                            rangeValueControl.LowValue = -1;
                            rangeValueControl.HighValue = 1;
                            rangeValueControl.Value = material.GetFloat(propertyName);
                        }

                        break;
                    }
                    case ShaderPropertyType.Color:
                    {
                        var colorControl = visualTree.Q<ColorControl>(propertyName);
                        if (colorControl != null)
                        {
                            colorControl.Label = propertyName;
                            colorControl.Value = material.GetColor(propertyName);
                            colorControl.OnValueChanged += (newValue) => material.SetColor(propertyName, newValue);
                        }

                        break;
                    }
                }
            }
        }
    }
}