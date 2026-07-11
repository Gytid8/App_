using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Captures the current main camera view to a JPEG under persistent Drawings/.
    /// </summary>
    public class DrawingPhotoCapturer : MonoBehaviour, IDrawingPhotoCapturer
    {
        [SerializeField] private int _jpegQuality = 90;
        [SerializeField] private int _maxWidth = 1920;

        public bool IsCapturing { get; private set; }

        public async Task<DrawingPhotoCaptureResult> CaptureAsync()
        {
            if (IsCapturing)
                return DrawingPhotoCaptureResult.Fail("正在拍照，请稍候");

            IsCapturing = true;
            try
            {
                var camera = ResolveCamera();
                if (camera == null)
                    return DrawingPhotoCaptureResult.Fail("未找到主相机");

                // Wait one frame so UI / XR pose settle.
                await Task.Yield();

                Texture2D frame = CaptureCameraFrame(camera, _maxWidth);
                if (frame == null)
                    return DrawingPhotoCaptureResult.Fail("截帧失败");

                byte[] jpeg = frame.EncodeToJPG(Mathf.Clamp(_jpegQuality, 40, 100));
                UnityEngine.Object.Destroy(frame);

                string path = DrawingPhotoStorage.SaveJpeg(jpeg);
                return DrawingPhotoCaptureResult.Ok(path);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DrawingPhotoCapturer] {ex.Message}");
                return DrawingPhotoCaptureResult.Fail(ex.Message);
            }
            finally
            {
                IsCapturing = false;
            }
        }

        private static Camera ResolveCamera()
        {
            return AppBootstrapper.Singleton?.MainCamera ?? DrawingViewerCamera.MainCamera ?? Camera.main;
        }

        private static Texture2D CaptureCameraFrame(Camera camera, int maxWidth)
        {
            int width = Mathf.Max(16, camera.pixelWidth);
            int height = Mathf.Max(16, camera.pixelHeight);

            if (maxWidth > 0 && width > maxWidth)
            {
                float scale = (float)maxWidth / width;
                width = maxWidth;
                height = Mathf.Max(16, Mathf.RoundToInt(height * scale));
            }

            var rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
            var previous = camera.targetTexture;
            var previousActive = RenderTexture.active;

            try
            {
                camera.targetTexture = rt;
                camera.Render();
                RenderTexture.active = rt;

                var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply(false, false);
                return tex;
            }
            finally
            {
                camera.targetTexture = previous;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(rt);
            }
        }
    }
}
