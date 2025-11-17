using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
    public abstract class Window 
    {
        public VisualElement RootElement { get; private set; }
        protected WindowsManager WindowsManager { get; private set;}
        public abstract string UxmlPath { get; }

        public virtual void Initialize(VisualElement rootElement, WindowsManager windowsManager)
        {
            RootElement = rootElement;
            WindowsManager = windowsManager;
        }
    }

    public class WindowsManager : MonoBehaviour
    {
        [SerializeField]
        private UIDocument _document;

        private VisualElement _veil;
        
        private readonly List<Window> _windows = new List<Window>();

        private void Start()
        {
            _veil = _document.rootVisualElement.Q<VisualElement>("Veil");
            _veil.style.display = DisplayStyle.None;
            _veil.RegisterCallback<ClickEvent>(OnClickOut);
        }

        public T Create<T>() where T : Window, new()
        {
            var window = new T();

            var visualTree = Resources.Load<VisualTreeAsset>(window.UxmlPath);
            var createdVisualElement = visualTree.Instantiate().Children().First();
            _veil.Add(createdVisualElement);
           
            window.Initialize(createdVisualElement, this);
            
            _windows.Add(window);
            
            _veil.style.display = _windows.Any() ?  DisplayStyle.Flex : DisplayStyle.None;
            Debug.Log(_windows.Count);
            
            return window;
        }

        // public void DestroyWindow<T>(T window) where T : Window, new()
        // {
        //     window.RootElement.RemoveFromHierarchy();
        //     _windows.Remove(window);
        //     _veil.style.display = _windows.Any() ?  DisplayStyle.Flex : DisplayStyle.None;
        //     Debug.Log(_windows.Count);
        // }
        
        public void DestroyWindow(Window window) 
        {
            window.RootElement.RemoveFromHierarchy();
            _windows.Remove(window);
            _veil.style.display = _windows.Any() ?  DisplayStyle.Flex : DisplayStyle.None;
        }

        private void OnClickOut(ClickEvent _) => DestroyWindow(_windows.First());
    }
}