using System.Collections.Generic;
using UnityEngine;

namespace MobileSlotDemo
{
    /// <summary>
    /// Simple object pool for VFX to reduce allocations and CPU spikes
    /// (Profiler-friendly: fewer GC and frame drops).
    /// </summary>
    public class VFXPool : MonoBehaviour
    {
        [SerializeField] private CoinBurstVFX prefab;
        [SerializeField] private int initialSize = 4;
        [SerializeField] private int maxSize = 12;

        private readonly Queue<CoinBurstVFX> _pool = new Queue<CoinBurstVFX>();

        private void Awake()
        {
            if (prefab == null) return;
            for (int i = 0; i < initialSize; i++)
                CreateInstance();
        }

        private CoinBurstVFX CreateInstance()
        {
            var instance = Instantiate(prefab, transform);
            instance.gameObject.SetActive(false);
            var burst = instance.GetComponent<CoinBurstVFX>();
            if (burst != null)
            {
                var poolable = instance.GetComponent<PooledCoinBurst>();
                if (poolable == null)
                    poolable = instance.gameObject.AddComponent<PooledCoinBurst>();
                poolable.Pool = this;
            }
            _pool.Enqueue(instance);
            return instance;
        }

        public CoinBurstVFX Get()
        {
            CoinBurstVFX vfx = null;
            if (_pool.Count > 0)
                vfx = _pool.Dequeue();
            else if (transform.childCount < maxSize)
            {
                CreateInstance();
                vfx = _pool.Dequeue();
            }

            if (vfx != null)
            {
                vfx.gameObject.SetActive(true);
                var pb = vfx.GetComponent<PooledCoinBurst>();
                if (pb != null) pb.Pool = this;
            }
            return vfx;
        }

        public void Return(CoinBurstVFX vfx)
        {
            if (vfx == null) return;
            vfx.Stop();
            vfx.gameObject.SetActive(false);
            vfx.transform.SetParent(transform);
            if (_pool.Count < maxSize)
                _pool.Enqueue(vfx);
            else
                Destroy(vfx.gameObject);
        }
    }

    public class PooledCoinBurst : MonoBehaviour
    {
        public VFXPool Pool { get; set; }
    }
}
