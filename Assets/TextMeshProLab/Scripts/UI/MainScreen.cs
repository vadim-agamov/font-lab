using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using Slider = UnityEngine.UIElements.Slider;


namespace UI
{
    public class MainScreen : MonoBehaviour
    {
        [SerializeField] 
        private TMP_Text _text;

        [SerializeField] 
        private UIDocument _mainUi;
        
        private Slider _sizeSlider;
        private FloatField _sizeValueField;
        private readonly ShaderCustomEditor _shaderCustomEditor = new ShaderCustomEditor();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            // _sizeSlider = _mainUi.rootVisualElement.Q<Slider>("Size");
            // _sizeValueField = _mainUi.rootVisualElement.Q<FloatField>("SizeValue");

            // var startSize = _text.fontSize;
            // _sizeSlider.value = startSize;
            // _sizeValueField.value = startSize;

            // _sizeSlider.RegisterValueChangedCallback(evt => OnSizeChanged(evt.newValue));
            // _sizeValueField.RegisterValueChangedCallback(evt => OnSizeChanged(evt.newValue));

            var container = _mainUi.rootVisualElement.Q<VisualElement>("ShaderParameters").Q<VisualElement>("unity-content-container");
            _shaderCustomEditor.AddCustomEditor(container, _text.fontMaterial);
        }

        private void OnSizeChanged(float newSize)
        {
            _text.fontSize = newSize;
            _sizeSlider.SetValueWithoutNotify(newSize);
            _sizeValueField.SetValueWithoutNotify(newSize);
        }
        

    }
}
