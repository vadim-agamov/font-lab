using System;
using UnityEngine.UIElements;

namespace TextMeshProLab.Scripts.UI.Controls
{
    [UxmlElement]
    public partial class RangeValueControl : VisualElement
    {
        private readonly Slider _slider;
        private readonly FloatField _floatField;
        private readonly Label _label;

        public event Action<float> OnValueChanged;

        [UxmlAttribute("label")]
        public string Label
        {
            get => _label.text;
            set => _label.text = value;
        }

        [UxmlAttribute("low-value")]
        public float LowValue
        {
            get => _slider.lowValue;
            set => _slider.lowValue = value;
        }

        [UxmlAttribute("high-value")]
        public float HighValue
        {
            get => _slider.highValue;
            set => _slider.highValue = value;
        }

        [UxmlAttribute("value")]
        public float Value
        {
            get => _slider.value;
            set => UpdateValue(value, false);
        }

        public RangeValueControl()
        {
            _label = new Label() { style = { flexGrow = 0} };
            _slider = new Slider() { style = { flexGrow = 1, flexShrink = 1} };
            _floatField = new FloatField() { style = { flexGrow = 0, flexShrink = 0, width = 60 } };
            
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.SpaceBetween;
            Add(_label);
            Add(_slider);
            Add(_floatField);

            _slider.RegisterValueChangedCallback(evt => UpdateValue(evt.newValue, true));
            _floatField.RegisterValueChangedCallback(evt => UpdateValue(evt.newValue, true));
        }

        private void UpdateValue(float value, bool notify)
        {
            var roundedValue = (float)Math.Round(value, 2);
            _slider.SetValueWithoutNotify(roundedValue);
            _floatField.SetValueWithoutNotify(roundedValue);
            OnValueChanged?.Invoke(roundedValue);
        }
    }
}
