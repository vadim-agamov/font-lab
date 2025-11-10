using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TextMeshProLab.Scripts.UI.Controls
{
    [UxmlElement]
    public partial class ColorControl : VisualElement
    {
        private Label _label;
        private TextField _hexField;
        private VisualElement _colorSwatch;
        private ColorPickerElement _colorPicker;
        private Color _value;

        [UxmlAttribute("label")]
        public string Label
        {
            get => _label.text;
            set => _label.text = value;
        }

        [UxmlAttribute("color")]
        public Color Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                _value = value;
                UpdateControls();
                OnValueChanged?.Invoke(_value);
            }
        }

        public event Action<Color> OnValueChanged;

        public ColorControl()
        {
            _value = Value;
            style.flexDirection = FlexDirection.Column;
            style.flexGrow = 0;

            SetupMain();
            SetupExpanded();
            UpdateControls();
        }

        private void SetupExpanded()
        {
            _colorPicker = new ColorPickerElement();
            _colorPicker.ColorChanged += newColor => Value = newColor;
            _colorPicker.style.display = DisplayStyle.None;
            Add(_colorPicker);
        }

        private void SetupMain()
        {
            var mainContainer = new VisualElement
            {
                name = "MainContainer",
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    justifyContent = Justify.SpaceBetween,
                    flexGrow = 1
                }
            };

            _label = new Label() { style = { flexGrow = 0 } };
            mainContainer.Add(_label);
            mainContainer.Add(new VisualElement { name = "Spacer", style = { flexGrow = 1 } });

            _hexField = new TextField()
            {
                style = { width = 100 }
            };
            _hexField.RegisterValueChangedCallback(OnHexChanged);
            mainContainer.Add(_hexField);

            _colorSwatch = new VisualElement
            {
                name = "ColorSwatch",
                style =
                {
                    flexGrow = 0,
                    flexShrink = 0,
                    width = 40,
                    height = 40,
                }
            };
            mainContainer.Add(_colorSwatch);

            mainContainer.RegisterCallback<PointerDownEvent>(ToggleColorPicker);
            Add(mainContainer);
        }

        private void ToggleColorPicker(PointerDownEvent evt) =>
            _colorPicker.style.display =
                _colorPicker.style.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None;

        private void OnHexChanged(ChangeEvent<string> evt)
        {
            if (ColorUtility.TryParseHtmlString(evt.newValue, out var color))
            {
                Value = color;
            }
        }

        private void UpdateControls()
        {
            _hexField.SetValueWithoutNotify("#" + ColorUtility.ToHtmlStringRGBA(_value));
            _colorSwatch.style.backgroundColor = _value;
            _colorPicker.SelectedColor = _value;
        }
    }
}