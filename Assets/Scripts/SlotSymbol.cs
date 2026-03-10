using UnityEngine;

namespace MobileSlotDemo
{
    /// <summary>
    /// Per-symbol behavior for slot prefabs. Supports simple animation and pooling.
    /// Designed for batched rendering and minimal overdraw.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class SlotSymbol : MonoBehaviour
    {
        [SerializeField] private int symbolId;
        [SerializeField] private Animator animator;
        [SerializeField] private string highlightTrigger = "Highlight";

        private Renderer _renderer;
        private MaterialPropertyBlock _propertyBlock;

        public int SymbolId => symbolId;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            if (animator == null)
                animator = GetComponent<Animator>();
            _propertyBlock = new MaterialPropertyBlock();
        }

        /// <summary>Use MaterialPropertyBlock to vary color without breaking batching.</summary>
        public void SetTint(Color color)
        {
            if (_renderer == null) return;
            _renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor("_Color", color);
            _renderer.SetPropertyBlock(_propertyBlock);
        }

        public void PlayHighlight()
        {
            if (animator != null && !string.IsNullOrEmpty(highlightTrigger))
                animator.SetTrigger(highlightTrigger);
        }

        public void SetSymbolId(int id)
        {
            symbolId = id;
        }
    }
}
