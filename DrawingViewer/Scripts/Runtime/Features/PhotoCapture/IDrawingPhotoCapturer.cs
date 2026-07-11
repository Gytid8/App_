using System.Threading.Tasks;

namespace Unity.XR.XREAL.DrawingViewer
{
    public readonly struct DrawingPhotoCaptureResult
    {
        public bool Success { get; }
        public string SavedPath { get; }
        public string ErrorMessage { get; }

        public DrawingPhotoCaptureResult(bool success, string savedPath, string errorMessage)
        {
            Success = success;
            SavedPath = savedPath;
            ErrorMessage = errorMessage;
        }

        public static DrawingPhotoCaptureResult Ok(string path) =>
            new DrawingPhotoCaptureResult(true, path, null);

        public static DrawingPhotoCaptureResult Fail(string error) =>
            new DrawingPhotoCaptureResult(false, null, error);
    }

    /// <summary>
    /// Captures a still frame from the AR / editor camera.
    /// </summary>
    public interface IDrawingPhotoCapturer
    {
        bool IsCapturing { get; }
        Task<DrawingPhotoCaptureResult> CaptureAsync();
    }
}
