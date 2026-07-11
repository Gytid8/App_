using System;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Controls drawing panel material opacity without touching layout/UI state machines.
    /// </summary>
    public interface IDrawingPanelOpacityService
    {
        float CurrentOpacity { get; }
        float Step { get; }

        void SetOpacity(float alpha01);
        void SetOpacityForAllPanels(float alpha01);
        void AdjustOpacity(float delta);

        event Action<float> OnOpacityChanged;
    }
}
