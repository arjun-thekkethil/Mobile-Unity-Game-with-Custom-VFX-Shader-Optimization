using UnityEngine;
using System.Collections;

namespace MobileSlotDemo
{
    /// <summary>
    /// Drives slot reel spin/stop and hooks into animation and VFX events.
    /// Part of the optimized prefab architecture for 3D slot assets.
    /// </summary>
    public class SlotReelController : MonoBehaviour
    {
        [Header("Reel Config")]
        [SerializeField] private Transform[] symbolTransforms;
        [SerializeField] private float spinDuration = 2f;
        [SerializeField] private float symbolSpacing = 1.5f;

        [Header("Animation")]
        [SerializeField] private Animator reelAnimator;
        [SerializeField] private string spinTrigger = "Spin";
        [SerializeField] private string stopTrigger = "Stop";

        [Header("VFX")]
        [SerializeField] private ParticleSystem spinTrailParticles;
        [SerializeField] private CoinBurstVFX coinBurstVFX;
        [SerializeField] private bool triggerCoinBurstOnStop = true;

        private bool _isSpinning;
        private float _spinTimer;

        public bool IsSpinning => _isSpinning;

        private void Awake()
        {
            if (reelAnimator == null)
                reelAnimator = GetComponent<Animator>();
        }

        public void Spin()
        {
            if (_isSpinning) return;
            _isSpinning = true;
            _spinTimer = 0f;

            if (reelAnimator != null && !string.IsNullOrEmpty(spinTrigger))
                reelAnimator.SetTrigger(spinTrigger);

            if (spinTrailParticles != null && !spinTrailParticles.isPlaying)
                spinTrailParticles.Play();

            StartCoroutine(SpinRoutine());
        }

        private IEnumerator SpinRoutine()
        {
            float elapsed = 0f;
            while (elapsed < spinDuration)
            {
                elapsed += Time.deltaTime;
                _spinTimer = elapsed;
                yield return null;
            }

            StopReel();
        }

        public void StopReel()
        {
            _isSpinning = false;

            if (reelAnimator != null && !string.IsNullOrEmpty(stopTrigger))
                reelAnimator.SetTrigger(stopTrigger);

            if (spinTrailParticles != null && spinTrailParticles.isPlaying)
                spinTrailParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            if (triggerCoinBurstOnStop && coinBurstVFX != null)
                coinBurstVFX.PlayAt(transform.position + Vector3.up * 0.5f);

            OnReelStopped?.Invoke();
        }

        public event System.Action OnReelStopped;

        /// <summary>Position symbols along the reel (called from editor or at runtime).</summary>
        public void LayoutSymbols()
        {
            if (symbolTransforms == null) return;
            for (int i = 0; i < symbolTransforms.Length; i++)
            {
                if (symbolTransforms[i] != null)
                    symbolTransforms[i].localPosition = new Vector3(0f, i * symbolSpacing, 0f);
            }
        }
    }
}
