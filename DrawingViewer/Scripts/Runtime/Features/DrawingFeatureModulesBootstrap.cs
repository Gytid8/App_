using UnityEngine;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Auto-wires opacity / photo feature modules onto DrawingViewerApp at runtime.
    /// Avoids editing MainScene for teammate merges.
    /// </summary>
    public static class DrawingFeatureModulesBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureFeatureModules()
        {
            var app = Object.FindObjectOfType<DrawingViewerApp>();
            if (app == null)
                return;

            EnsureComponent<DrawingPanelOpacityService>(app.gameObject);
            EnsureComponent<DrawingPhotoCapturer>(app.gameObject);
            EnsureComponent<DrawingOpacityToolbarUI>(app.gameObject);
            EnsureComponent<DrawingPhotoCaptureToolbarUI>(app.gameObject);
        }

        private static void EnsureComponent<T>(GameObject go) where T : Component
        {
            if (go.GetComponent<T>() == null)
                go.AddComponent<T>();
        }
    }
}
