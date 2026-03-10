# Mobile Unity Slot Demo – VFX, Shaders & Performance

A **mobile-optimized Unity demo** showcasing 3D slot-style assets, particle VFX, custom HLSL shaders, and performance work suitable for portfolio review (e.g. Scopely).

## Highlights

- **Prefab architecture** – Modular slot reels and symbols with animation pipelines.
- **Particle VFX** – Coin bursts and glow trails tuned for mobile (low overdraw, limited particles).
- **Custom HLSL shaders** – Mobile-friendly unlit/emissive shaders; reduced overdraw and draw calls for stable 60 FPS.
- **Performance** – Object pooling, batching-friendly setup, and patterns validated with the Unity Profiler (target: ~30% fewer frame drops).
- **Editor tooling** – Scripts to automate asset configuration, tagging, and prefab setup.

## Requirements

- **Unity 2021.3 LTS** or **2022.3 LTS** (recommended).
- Build target: **Android** or **iOS** (tested for mobile).

## Project Structure

```
Assets/
├── Scenes/              # Main demo scene
├── Prefabs/             # Slot reels, symbols, VFX prefabs
├── Scripts/             # Runtime: slot logic, VFX, pooling, performance
├── Shaders/             # Custom HLSL (mobile-optimized)
├── Materials/           # Materials using custom shaders
├── VFX/                 # Particle systems (coin burst, glow trail)
├── Editor/              # Asset tagging, prefab config automation
└── Animations/          # Animation clips / controllers (optional)
```

## Quick Start

1. **Clone and open** the repo in Unity 2021.3+ (or 2022.3 LTS).
2. Open **Assets/Scenes/MainSlotDemo.unity**.
3. **Setup (first time):**
   - Select the **Demo** GameObject in the Hierarchy.
   - Add Component → **MobileSlotDemo > Main Demo Controller**.
   - Create a UI Button: Right-click Canvas (create one if needed) → UI → Button. Assign it to the Main Demo Controller’s **Spin Button** field.
   - Optionally create empty GameObjects, add **Slot Reel Controller** to each, and assign the **Reels** array. Add a **VFX Pool** and assign a Coin Burst prefab to see pooled VFX.
4. Enter **Play** mode – use the **Spin** button to trigger reels and VFX.
5. **Profiler:** **Window > Analysis > Profiler** to verify CPU/GPU and memory; target stable 60 FPS and reduced frame drops.

## Key Components

### Slot System
- **SlotReelController** – Drives reel spin and stop; hooks into animation/particle events.
- **SlotSymbol** – Per-symbol prefab; supports simple animation and pooling.

### VFX (Mobile-Tuned)
- **CoinBurstVFX** – Burst of coins on win; max particles and emission tuned for 60 FPS.
- **GlowTrailVFX** – Trail behind moving elements; uses a single sheet and limited segments.

### Shaders (HLSL)
- **MobileUnlit.shader** – Simple unlit shader, few instructions, good for batching.
- **MobileGlow.shader** – Emissive glow with soft falloff; used for trails and highlights.

### Editor Scripts
- **AssetTaggingEditor** – Bulk tag and layer assignment for slot/VFX assets.
- **PrefabConfigurator** – Applies mobile-friendly settings to prefabs (colliders, renderers, LOD hints).

## Performance Notes

- **Draw calls**: Shared materials and static batching where possible.
- **Overdraw**: Unlit/emissive shaders avoid unnecessary passes; particles use alpha cutout/card approach.
- **Memory**: Object pools for coins and trail segments; profiler used to validate allocations and CPU spikes.

## License

Portfolio / demo use. No warranty.
