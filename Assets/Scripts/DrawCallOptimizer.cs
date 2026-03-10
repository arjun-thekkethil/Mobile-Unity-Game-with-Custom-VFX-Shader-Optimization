using UnityEngine;

namespace MobileSlotDemo
{
    /// <summary>
    /// Runtime helper to log batch count and encourage shared materials
    /// for reduced draw calls (use with Unity Profiler / Frame Debugger).
    /// </summary>
    public class DrawCallOptimizer : MonoBehaviour
    {
        [SerializeField] private bool logOnEnable;
        [SerializeField] private float logInterval = 5f;

        private float _timer;

        private void OnEnable()
        {
            if (logOnEnable)
                LogBatchHint();
        }

        private void Update()
        {
            if (logInterval <= 0f) return;
            _timer += Time.deltaTime;
            if (_timer >= logInterval)
            {
                _timer = 0f;
                LogBatchHint();
            }
        }

        private void LogBatchHint()
        {
#if UNITY_EDITOR
            int batches = UnityEditor.UnityStats.drawCalls;
            int setPassCalls = UnityEditor.UnityStats.setPassCalls;
            Debug.Log($"[DrawCallOptimizer] Draw calls: {batches}, SetPass: {setPassCalls}. Use Frame Debugger for overdraw.");
#endif
        }
    }
}
