using System.Linq;
using Configs;
using TextMeshProLab.Scripts.UI.Controls;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;


namespace UI
{
    public class MainScreen : MonoBehaviour
    {
        [SerializeField] 
        private TMP_Text _text;

        [SerializeField] 
        private UIDocument _mainUi;
        
        [SerializeField]
        private MaterialsConfig  _materialsConfig;
        
        private RangeValueControl _fontSize;
        private RangeValueControl _fontCharacterSpacing;
        private TextField _textInput;
        private DropdownField _materialsDropdown;
        private DropdownField _fontsDropdown;
        private readonly ShaderCustomEditor _shaderCustomEditor = new ShaderCustomEditor();

        private void Start()
        {
            _fontSize = _mainUi.rootVisualElement.Q<RangeValueControl>("FontSize");
            _fontCharacterSpacing = _mainUi.rootVisualElement.Q<RangeValueControl>("FontCharacterSpacing");
            _textInput = _mainUi.rootVisualElement.Q<TextField>("TextInput");
            _materialsDropdown =  _mainUi.rootVisualElement.Q<DropdownField>("MaterialsDropdown");
            _fontsDropdown =  _mainUi.rootVisualElement.Q<DropdownField>("FontsDropdown");

            var startSize = _text.fontSize;
            _fontSize.Value = startSize;
            _fontSize.OnValueChanged += s => _text.fontSize = s;

            _fontCharacterSpacing.Value = _text.characterSpacing;
            _fontCharacterSpacing.OnValueChanged += s => _text.characterSpacing = s;
            
            _textInput.value = _text.text;
            _textInput.RegisterValueChangedCallback(evt => _text.text = evt.newValue);

            _fontsDropdown.choices = _materialsConfig.FontItems.Select(x => x.Font.name).ToList();
            _fontsDropdown.value = _fontsDropdown.choices.First();
            _fontsDropdown.RegisterValueChangedCallback(evt =>
            {
                _text.font = _materialsConfig.FontItems.Single(x => x.Font.name == evt.newValue).Font;
                ReloadPresets();
            });
            
            ReloadPresets();
            ReloadShaderEditor();
        }

        private void ReloadPresets()
        {
            _materialsDropdown.UnregisterValueChangedCallback(OnPresetChanged);
            _materialsDropdown.choices = _materialsConfig.FontItems.Single(x => x.Font.name == _fontsDropdown.value).Materials.Select(x => x.name).ToList();
            _materialsDropdown.value = _materialsDropdown.choices.First();
            _materialsDropdown.RegisterValueChangedCallback(OnPresetChanged);
        }

        private void OnPresetChanged(ChangeEvent<string> evt)
        {
            Debug.Log($"{evt.newValue} -- {_fontsDropdown.value}");
            _text.fontMaterial = _materialsConfig.FontItems
                .Single(x => x.Font.name == _fontsDropdown.value)
                .Materials
                .Single(m => m.name == evt.newValue);
            ReloadShaderEditor();
        }

        private void ReloadShaderEditor()
        {
            var container = _mainUi.rootVisualElement.Q<VisualElement>("MaterialParameters");
            foreach (var child in container.Children().ToList())
            {
                child.RemoveFromHierarchy();
            }
            _shaderCustomEditor.AddCustomEditor(container, _text.fontMaterial);
        }
    }
}
