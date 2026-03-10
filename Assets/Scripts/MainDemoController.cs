using UnityEngine;
using UnityEngine.UI;

namespace MobileSlotDemo
{
    /// <summary>
    /// Entry point for the slot demo: wires Spin button to reels and VFX pool.
    /// Use with Unity Profiler to validate 60 FPS and reduced frame drops.
    /// </summary>
    public class MainDemoController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Button spinButton;

        [Header("Reels")]
        [SerializeField] private SlotReelController[] reels;

        [Header("VFX")]
        [SerializeField] private VFXPool coinBurstPool;

        [Header("Optional")]
        [SerializeField] private PerformanceMonitor performanceMonitor;

        private void Awake()
        {
            if (spinButton != null)
                spinButton.onClick.AddListener(OnSpinClicked);
        }

        private void OnSpinClicked()
        {
            if (reels == null) return;
            foreach (var reel in reels)
            {
                if (reel != null)
                    reel.Spin();
            }

            // Optional: play a pooled coin burst at center
            if (coinBurstPool != null)
            {
                var vfx = coinBurstPool.Get();
                if (vfx != null)
                    vfx.PlayAt(transform.position + Vector3.up * 1.5f);
            }
        }
    }
}
