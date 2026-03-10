using UnityEngine;

namespace MobileSlotDemo
{
    /// <summary>
    /// Lightweight glow trail behind moving elements. Uses a single quad/sheet
    /// and limited segments for mobile performance (reduced overdraw).
    /// </summary>
    public class GlowTrailVFX : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private Transform followTarget;
        [SerializeField] private int maxSegments = 12;
        [SerializeField] private float segmentLifetime = 0.4f;
        [SerializeField] private float minDistance = 0.15f;

        [Header("Visual")]
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private ParticleSystem trailParticles;

        private Vector3 _lastPosition;
        private bool _active;

        private void Awake()
        {
            if (followTarget == null)
                followTarget = transform;
            if (lineRenderer != null)
                lineRenderer.positionCount = 0;
        }

        private void OnEnable()
        {
            _lastPosition = followTarget.position;
            _active = true;
            if (trailParticles != null)
                trailParticles.Play(true);
        }

        private void OnDisable()
        {
            _active = false;
            if (trailParticles != null)
                trailParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void LateUpdate()
        {
            if (!_active || followTarget == null) return;

            Vector3 current = followTarget.position;
            if (Vector3.SqrMagnitude(current - _lastPosition) < minDistance * minDistance)
                return;

            _lastPosition = current;

            if (trailParticles != null && trailParticles.isPlaying)
            {
                var emit = trailParticles.emission;
                emit.enabled = true;
            }
        }

        public void SetTarget(Transform target)
        {
            followTarget = target;
            _lastPosition = target != null ? target.position : Vector3.zero;
        }
    }
}
