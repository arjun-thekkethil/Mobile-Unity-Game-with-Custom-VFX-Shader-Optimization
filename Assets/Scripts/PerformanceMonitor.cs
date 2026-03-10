using UnityEngine;

namespace MobileSlotDemo
{
    /// <summary>
    /// Lightweight runtime FPS/memory display for validating optimizations.
    /// Use with Unity Profiler to correlate frame drops and memory usage.
    /// </summary>
    public class PerformanceMonitor : MonoBehaviour
    {
        [SerializeField] private bool showOnScreen = true;
        [SerializeField] private KeyCode toggleKey = KeyCode.F3;

        private float _fps;
        private float _deltaTime;
        private int _frameCount;
        private float _accumulator;
        private GUIStyle _style;
        private bool _visible = true;

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
                _visible = !_visible;

            _frameCount++;
            _deltaTime += Time.unscaledDeltaTime;
            if (_deltaTime >= 0.5f)
            {
                _fps = _frameCount / _deltaTime;
                _frameCount = 0;
                _deltaTime = 0f;
            }
        }

        private void OnGUI()
        {
            if (!showOnScreen || !_visible) return;

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 18,
                    normal = { textColor = Color.green }
                };
            }

            long mem = System.GC.GetTotalMemory(false) / (1024 * 1024);
            GUI.Label(new Rect(10, 10, 320, 60),
                $"FPS: {_fps:F0}\nMemory: {mem} MB\n(Use Profiler for full analysis)",
                _style);
        }
    }
}
