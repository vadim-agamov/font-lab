using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace UI
{
    public static class TextMeshProExtensions
    {
        public static TextData ToTextData(this TMP_Text text)
        {
            var data = new TextData { FontAssetName = text.font.name };
                
            var shader = text.fontMaterial.shader;
            var material = text.fontMaterial;
            for (var i = 0; i < shader.GetPropertyCount(); i++)
            {
                var propertyName = shader.GetPropertyName(i);
                var propertyType = shader.GetPropertyType(i);
                switch (propertyType)
                {
                    case ShaderPropertyType.Color:
                        data.MaterialProperties.Add(new ColorProperty { Name = propertyName, Value = material.GetColor(propertyName)});
                        break;
                    case ShaderPropertyType.Float:
                    case ShaderPropertyType.Range:
                        data.MaterialProperties.Add(new FloatProperty { Name = propertyName, Value = material.GetFloat(propertyName) });
                        break;
                    case ShaderPropertyType.Int:
                        data.MaterialProperties.Add(new IntProperty { Name = propertyName, Value = material.GetInt(propertyName) });
                        break;
                }
            }
            
            data.MainProperties.Add(new FloatProperty { Name = nameof(TMP_Text.fontSize), Value = text.fontSize });
            data.MainProperties.Add(new FloatProperty { Name = nameof(TMP_Text.characterSpacing), Value = text.characterSpacing });

            return data;
        }

        public static void FromTextData(this TMP_Text text, TextData textData)
        {
            var material = text.fontMaterial;
            foreach (var property in textData.MaterialProperties)
            {
                if (property is FloatProperty floatProperty)
                {
                    material.SetFloat(floatProperty.Name, floatProperty.Value);
                }
                else if (property is ColorProperty colorProperty)
                {
                    material.SetColor(colorProperty.Name, colorProperty.Value);
                }
                else if (property is IntProperty intProperty)
                {
                    material.SetInt(intProperty.Name, intProperty.Value);
                }
            }

            foreach (var property in textData.MainProperties)
            {
                if (property is FloatProperty floatProperty)
                {
                    switch (floatProperty.Name)
                    {
                        case nameof(TMP_Text.fontSize):
                            text.fontSize = floatProperty.Value;
                            break;
                        case nameof(TMP_Text.characterSpacing):
                            text.characterSpacing = floatProperty.Value;
                            break;
                    }
                }
            }
        }

        public static string Serialize(this TMP_Text text) => JsonUtility.ToJson(text.ToTextData());
        public static void Deserialize(this TMP_Text text, string data) => text.FromTextData(JsonUtility.FromJson<TextData>(data));
    }
}