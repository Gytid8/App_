using UnityEngine;
using UnityEngine.UI;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Toolbar bindings for panel opacity. Independent from DrawingToolbarUI.
    /// </summary>
    public class DrawingOpacityToolbarUI : MonoBehaviour
    {
        [SerializeField] private Button _opacityDownButton;
        [SerializeField] private Button _opacityUpButton;
        [SerializeField] private DrawingPanelOpacityService _opacityService;

        private void Start()
        {
            ResolveReferences();
            WireListeners();
        }

        private void OnDestroy()
        {
            if (_opacityDownButton != null)
                _opacityDownButton.onClick.RemoveListener(OnOpacityDown);
            if (_opacityUpButton != null)
                _opacityUpButton.onClick.RemoveListener(OnOpacityUp);
        }

        private void ResolveReferences()
        {
            var toolbar = GameObject.Find("UI_Canvas")?.transform.Find("Toolbar");
            if (toolbar != null)
                DrawingViewerUiFactory.EnsureToolbarButtons(toolbar);

            if (_opacityDownButton == null)
                _opacityDownButton = toolbar?.Find("Btn_PanelOpacityDown")?.GetComponent<Button>();
            if (_opacityUpButton == null)
                _opacityUpButton = toolbar?.Find("Btn_PanelOpacityUp")?.GetComponent<Button>();

            if (_opacityService == null)
            {
                _opacityService = FindObjectOfType<DrawingPanelOpacityService>();
                if (_opacityService == null && DrawingViewerApp.Singleton != null)
                    _opacityService = DrawingViewerApp.Singleton.GetComponent<DrawingPanelOpacityService>();
            }
        }

        private void WireListeners()
        {
            if (_opacityDownButton != null)
            {
                _opacityDownButton.onClick.RemoveListener(OnOpacityDown);
                _opacityDownButton.onClick.AddListener(OnOpacityDown);
            }

            if (_opacityUpButton != null)
            {
                _opacityUpButton.onClick.RemoveListener(OnOpacityUp);
                _opacityUpButton.onClick.AddListener(OnOpacityUp);
            }
        }

        private void OnOpacityDown()
        {
            if (_opacityService == null)
                ResolveReferences();
            _opacityService?.AdjustOpacity(-(_opacityService?.Step ?? 0.15f));
        }

        private void OnOpacityUp()
        {
            if (_opacityService == null)
                ResolveReferences();
            _opacityService?.AdjustOpacity(_opacityService?.Step ?? 0.15f);
        }
    }
}
