using UnityEngine;
using UnityEngine.UI;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Toolbar binding for photo capture. Refreshes drawing list after save.
    /// </summary>
    public class DrawingPhotoCaptureToolbarUI : MonoBehaviour
    {
        [SerializeField] private Button _captureButton;
        [SerializeField] private DrawingPhotoCapturer _capturer;

        private void Start()
        {
            ResolveReferences();
            WireListeners();
        }

        private void OnDestroy()
        {
            if (_captureButton != null)
                _captureButton.onClick.RemoveListener(OnCaptureClicked);
        }

        private void ResolveReferences()
        {
            var toolbar = GameObject.Find("UI_Canvas")?.transform.Find("Toolbar");
            if (toolbar != null)
                DrawingViewerUiFactory.EnsureToolbarButtons(toolbar);

            if (_captureButton == null)
                _captureButton = toolbar?.Find("Btn_CapturePhoto")?.GetComponent<Button>();

            if (_capturer == null)
            {
                _capturer = FindObjectOfType<DrawingPhotoCapturer>();
                if (_capturer == null && DrawingViewerApp.Singleton != null)
                    _capturer = DrawingViewerApp.Singleton.GetComponent<DrawingPhotoCapturer>();
            }
        }

        private void WireListeners()
        {
            if (_captureButton == null)
                return;

            _captureButton.onClick.RemoveListener(OnCaptureClicked);
            _captureButton.onClick.AddListener(OnCaptureClicked);
        }

        private async void OnCaptureClicked()
        {
            if (_capturer == null)
                ResolveReferences();
            if (_capturer == null)
                return;

            var ui = FindObjectOfType<UIManager>();
            ui?.ShowMessage("正在拍照…", 1.5f);

            var result = await _capturer.CaptureAsync();
            if (!result.Success)
            {
                ui?.ShowMessage(result.ErrorMessage ?? "拍照失败", 3f);
                Debug.LogWarning($"[DrawingPhotoCaptureToolbarUI] Capture failed: {result.ErrorMessage}");
                return;
            }

            DrawingViewerApp.Singleton?.RefreshDocuments();
            ui?.ShowMessage("拍照已保存，可在文件列表中打开", 3f);
        }
    }
}
