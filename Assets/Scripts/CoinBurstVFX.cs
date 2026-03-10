using UnityEngine;

namespace MobileSlotDemo
{
    /// <summary>
    /// Coin burst particle VFX tuned for mobile: limited max particles and emission
    /// to maintain stable 60 FPS. Use with object pooling to avoid allocations.
    /// </summary>
    public class CoinBurstVFX : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ParticleSystem burstParticles;

        [Header("Mobile tuning")]
        [SerializeField] private int maxParticles = 24;
        [SerializeField] private float burstDuration = 0.6f;
        [SerializeField] private bool autoReturnToPool;

        private ParticleSystem.MainModule _main;
        private ParticleSystem.EmissionModule _emission;

        private void Awake()
        {
            if (burstParticles == null)
                burstParticles = GetComponent<ParticleSystem>();

            if (burstParticles != null)
            {
                _main = burstParticles.main;
                _main.maxParticles = Mathf.Min(_main.maxParticles, maxParticles);
                _emission = burstParticles.emission;
            }
        }

        public void PlayAt(Vector3 worldPosition)
        {
            transform.position = worldPosition;
            if (burstParticles != null)
            {
                burstParticles.Clear(true);
                burstParticles.Play(true);
            }

            if (autoReturnToPool && burstDuration > 0f)
                Invoke(nameof(StopAndReturn), burstDuration);
        }

        private void StopAndReturn()
        {
            if (burstParticles != null)
                burstParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var pool = GetComponentInParent<VFXPool>();
            if (pool != null)
                pool.Return(this);
            else
                gameObject.SetActive(false);
        }

        public void Stop()
        {
            if (burstParticles != null)
                burstParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
