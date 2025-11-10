using System;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace TextMeshProLab.Scripts.UI.Controls
{
    public class ColorWheelElement : VisualElement
    {
        private Texture2D _colorWheelTexture;
        private readonly VisualElement _marker;

        public event Action<Color> ColorChanged;

        private Color _currentColor;

        public void SetColor(Color color)
        {
            _currentColor = color;
            UpdateMarkerPosition();
        }

        public ColorWheelElement()
        {
            RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            RegisterCallback<MouseDownEvent>(OnMouseDown);
            RegisterCallback<MouseMoveEvent>(OnMouseMove);
            RegisterCallback<MouseUpEvent>(OnMouseUp);

            _marker = new VisualElement
            {
                style =
                {
                    width = 10,
                    height = 10,
                    borderBottomColor = Color.black,
                    borderLeftColor = Color.black,
                    borderRightColor = Color.black,
                    borderTopColor = Color.black,
                    borderBottomWidth = 1,
                    borderLeftWidth = 1,
                    borderRightWidth = 1,
                    borderTopWidth = 1,
                    position = Position.Absolute,
                    backgroundColor = Color.white
                }
            };
            Add(_marker);
        }

        private bool _isDragging = false;

        private void OnMouseDown(MouseDownEvent evt)
        {
            if (evt.button == (int)MouseButton.LeftMouse)
            {
                _isDragging = true;
                UpdateSelectedColorFromMouse(evt.localMousePosition);
            }
        }

        private void OnMouseMove(MouseMoveEvent evt)
        {
            if (_isDragging)
            {
                UpdateSelectedColorFromMouse(evt.localMousePosition);
            }
        }

        private void OnMouseUp(MouseUpEvent evt)
        {
            if (evt.button == (int)MouseButton.LeftMouse)
            {
                _isDragging = false;
            }
        }

        private void UpdateSelectedColorFromMouse(Vector2 localPos)
        {
            if (_colorWheelTexture == null)
            {
                Debug.LogWarning($"[{nameof(ColorWheelElement)}] Color wheel texture is not generated yet.");
                return;
            }

            var x = Mathf.FloorToInt(localPos.x);
            var y = Mathf.FloorToInt(localPos.y);

            if (x >= 0 && x < _colorWheelTexture.width &&
                y >= 0 && y < _colorWheelTexture.height)
            {
                var pickedColor = style.backgroundImage.value.texture.GetPixel(x, _colorWheelTexture.height - 1 - y);
                if (pickedColor.a > 0) // Only pick if not transparent
                {
                    var newColor = pickedColor;
                    newColor.a = _currentColor.a; // preserve alpha
                    _currentColor = newColor;
                    ColorChanged?.Invoke(_currentColor);
                    UpdateMarkerPosition();
                }
            }
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            if (evt.newRect.width > 0 && evt.newRect.height > 0 )
            {
                GenerateColorWheelTexture((int)evt.newRect.width, (int)evt.newRect.height);
                style.backgroundImage = new StyleBackground(_colorWheelTexture);
                UpdateMarkerPosition(); // Update marker position after texture regeneration
            }
        }

        private void GenerateColorWheelTexture(int width, int height)
        {
            if (_colorWheelTexture != null) {
                Object.DestroyImmediate(_colorWheelTexture);
            }

            _colorWheelTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            _colorWheelTexture.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[width * height];
            Vector2 center = new Vector2(width / 2f, height / 2f);
            float maxRadius = Mathf.Min(width, height) / 2f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 currentPos = new Vector2(x, y);
                    Vector2 offset = currentPos - center;
                    float distance = offset.magnitude;

                    if (distance <= maxRadius)
                    {
                        float hue = (Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg + 360) % 360 / 360f;
                        float saturation = distance / maxRadius;
                        pixels[y * width + x] = Color.HSVToRGB(hue, saturation, 1f);
                    }
                    else
                    {
                        pixels[y * width + x] = Color.clear; // Outside the circle
                    }
                }
            }

            _colorWheelTexture.SetPixels(pixels);
            _colorWheelTexture.Apply();
        }

        private void UpdateMarkerPosition()
        {
            if (_colorWheelTexture == null || resolvedStyle.width == 0 || resolvedStyle.height == 0)
            {
                return;
            }

            Color.RGBToHSV(_currentColor, out var hue, out var saturation, out _);

            float hueAngle = hue * 360f;

            Vector2 center = new Vector2(resolvedStyle.width / 2f, resolvedStyle.height / 2f);
            float maxRadius = Mathf.Min(resolvedStyle.width, resolvedStyle.height) / 2f;

            float angleRad = hueAngle * Mathf.Deg2Rad;
            float radius = saturation * maxRadius;

            float x = center.x + radius * Mathf.Cos(angleRad);
            float y = center.y - radius * Mathf.Sin(angleRad);

            _marker.style.left = x - _marker.resolvedStyle.width / 2f;
            _marker.style.top = y - _marker.resolvedStyle.height / 2f;
            _marker.style.backgroundColor = _currentColor;
        }
    }
}