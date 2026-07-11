using System;
using UnityEngine;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Applies opacity to active / all drawing page displays.
    /// Mount on DrawingViewerApp (or auto-added by DrawingFeatureModulesBootstrap).
    /// </summary>
    public class DrawingPanelOpacityService : MonoBehaviour, IDrawingPanelOpacityService
    {
        [SerializeField, Range(0.05f, 1f)] private float _currentOpacity = 1f;
        [SerializeField, Range(0.05f, 0.5f)] private float _step = 0.15f;
        [SerializeField] private bool _applyToAllPanels = true;

        public float CurrentOpacity => _currentOpacity;
        public float Step => _step;

        public event Action<float> OnOpacityChanged;

        public void SetOpacity(float alpha01)
        {
            _currentOpacity = Mathf.Clamp(alpha01, 0.05f, 1f);

            if (_applyToAllPanels)
                SetOpacityForAllPanels(_currentOpacity);
            else
                ApplyToActivePanel(_currentOpacity);

            OnOpacityChanged?.Invoke(_currentOpacity);
        }

        public void SetOpacityForAllPanels(float alpha01)
        {
            _currentOpacity = Mathf.Clamp(alpha01, 0.05f, 1f);
            var displays = FindObjectsOfType<DrawingPageDisplay>(true);
            for (int i = 0; i < displays.Length; i++)
            {
                if (displays[i] != null)
                    displays[i].SetOpacity(_currentOpacity);
            }

            OnOpacityChanged?.Invoke(_currentOpacity);
        }

        public void AdjustOpacity(float delta)
        {
            SetOpacity(_currentOpacity + delta);
        }

        private void ApplyToActivePanel(float alpha01)
        {
            var canvas = DrawingViewerApp.Singleton != null
                ? DrawingViewerApp.Singleton.GetComponent<DrawingCanvasManager>()
                : FindObjectOfType<DrawingCanvasManager>();

            var panel = canvas != null ? canvas.ActivePanel : null;
            panel?.PageDisplay?.SetOpacity(alpha01);
        }
    }
}
