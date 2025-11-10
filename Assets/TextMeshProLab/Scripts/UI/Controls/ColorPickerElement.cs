using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TextMeshProLab.Scripts.UI.Controls
{
    public class ColorPickerElement : VisualElement
    {
        private readonly ColorWheelElement _colorWheelElement;
        private readonly RangeValueControl _redSlider;
        private readonly RangeValueControl _greenSlider;
        private readonly RangeValueControl _blueSlider;
        private readonly RangeValueControl _alphaSlider;

        private Color _selectedColor;

        public event Action<Color> ColorChanged;

        public ColorPickerElement()
        {
            style.flexDirection = FlexDirection.Row;
            style.justifyContent = Justify.SpaceBetween;
            
            _colorWheelElement = new ColorWheelElement
            {
                style =
                {
                    flexGrow = 1,
                    marginBottom = 10
                }
            };
            _colorWheelElement.ColorChanged += OnColorWheelColorChanged;
            Add(_colorWheelElement);

            var sliders = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Column,
                    flexGrow = 1
                }
            };
            Add(sliders);

            _redSlider = new RangeValueControl
            {
                Label = "R",
                LowValue = 0,
                HighValue = 1,
                Value = 0
            };
            _redSlider.OnValueChanged += OnRedSliderChanged;
            sliders.Add(_redSlider);

            _greenSlider = new RangeValueControl
            {
                Label = "G",
                LowValue = 0,
                HighValue = 1,
                Value = 0
            };
            _greenSlider.OnValueChanged += OnGreenSliderChanged;
            sliders.Add(_greenSlider);

            _blueSlider = new RangeValueControl
            {
                Label = "B",
                LowValue = 0,
                HighValue = 1,
                Value = 0
            };
            _blueSlider.OnValueChanged += OnBlueSliderChanged;
            sliders.Add(_blueSlider);

            _alphaSlider = new RangeValueControl()
            {
                Label = "A",
                LowValue = 0,
                HighValue = 1,
                Value = 0
            };
            _alphaSlider.OnValueChanged += OnAlphaSliderChanged;
            sliders.Add(_alphaSlider);

            // Set initial color
            SelectedColor = Color.red;
            _colorWheelElement.SetColor(_selectedColor);
        }
        public Color SelectedColor
        {
            get => _selectedColor;
            set
            {
                if (_selectedColor == value)
                {
                    return;
                }
                
                _selectedColor = value;
                _colorWheelElement.SetColor(value);
                UpdateSlidersFromColor(_selectedColor);
                ColorChanged?.Invoke(_selectedColor);
            }
        }

        private void OnColorWheelColorChanged(Color newColor) => SelectedColor = newColor;

        private void OnRedSliderChanged(float newRed)
        {
            SelectedColor = new Color(newRed, SelectedColor.g, SelectedColor.b, SelectedColor.a);
        }

        private void OnGreenSliderChanged(float newGreen)
        {
            SelectedColor = new Color(SelectedColor.r, newGreen, SelectedColor.b, SelectedColor.a);
        }

        private void OnBlueSliderChanged(float newBlue)
        {
            SelectedColor = new Color(SelectedColor.r, SelectedColor.g, newBlue, SelectedColor.a);
        }
        
        private void OnAlphaSliderChanged(float alpha)
        {
            SelectedColor = new Color(SelectedColor.r, SelectedColor.g, SelectedColor.b, alpha);
        }

        private void UpdateSlidersFromColor(Color color)
        {
            _redSlider.Value = color.r;
            _greenSlider.Value = color.g;
            _blueSlider.Value = color.b;
            _alphaSlider.Value = color.a;
        }
    }
}
