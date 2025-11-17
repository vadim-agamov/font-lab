using UnityEngine.UIElements;

namespace UI
{
    public sealed class CreateNewPresetWindow : Window
    {
        public override string UxmlPath => "NewPresetPopup";

        public override void Initialize(VisualElement rootElement, WindowsManager windowsManager)
        {
            base.Initialize(rootElement, windowsManager);
            
            RootElement.Q<Button>("Cancel").RegisterCallback<ClickEvent>(_ => WindowsManager.DestroyWindow(this));
            // RootElement.Q<Button>("CreateButton").RegisterCallback<ClickEvent>(_ => RootElement.RemoveFromHierarchy());
        }
    }
}