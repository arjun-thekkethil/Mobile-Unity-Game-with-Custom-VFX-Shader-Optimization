Prefab architecture:
- Slot reel: parent with SlotReelController; children with SlotSymbol (and optional Animator).
- Coin burst: root with CoinBurstVFX + ParticleSystem (max particles ~24 for mobile).
- Glow trail: root with GlowTrailVFX; assign a ParticleSystem or LineRenderer.
Use MobileSlot > Tools > Prefab Configurator on selected prefabs for mobile-friendly settings.
