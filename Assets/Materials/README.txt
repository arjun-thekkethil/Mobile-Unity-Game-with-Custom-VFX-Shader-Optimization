Create materials using:
- Shader "MobileSlot/MobileUnlit" for slot symbols (batching-friendly).
- Shader "MobileSlot/MobileGlow" for trails and highlights (single pass, low overdraw).
Assign the same material to multiple renderers where possible to reduce draw calls.
