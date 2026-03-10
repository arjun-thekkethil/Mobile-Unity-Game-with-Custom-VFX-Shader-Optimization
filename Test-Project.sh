#!/usr/bin/env bash
# Run this from the project root (MobileSlotDemo) to verify structure and references.
# For full tests (compile, scene, shaders), open the project in Unity and use: MobileSlot > Run Tests

set -e
ROOT="$(cd "$(dirname "$0")" && pwd)"
cd "$ROOT"
FAILED=0
PASSED=0

pass() { echo "  PASS: $1"; ((PASSED++)) || true; }
fail() { echo "  FAIL: $1"; ((FAILED++)) || true; }

echo "=== MobileSlotDemo project checks ==="
echo ""

# Required folders
for dir in Assets Assets/Scripts Assets/Shaders Assets/Editor Assets/Scenes Assets/Materials Assets/Prefabs Assets/VFX ProjectSettings Packages; do
  if [[ -d "$dir" ]]; then pass "Directory: $dir"; else fail "Missing: $dir"; fi
done

# Required scripts
for script in SlotReelController SlotSymbol CoinBurstVFX GlowTrailVFX VFXPool MainDemoController PerformanceMonitor DrawCallOptimizer; do
  if grep -ql "class $script" Assets/Scripts/*.cs 2>/dev/null; then pass "Script: $script"; else fail "Missing or misnamed: $script"; fi
done

# Namespace
if grep -q "namespace MobileSlotDemo" Assets/Scripts/*.cs 2>/dev/null; then pass "Runtime namespace MobileSlotDemo"; else fail "Runtime namespace"; fi
if grep -q "namespace MobileSlotDemo.Editor" Assets/Editor/*.cs 2>/dev/null; then pass "Editor namespace"; else fail "Editor namespace"; fi

# Shaders
for shader in MobileUnlit MobileGlow; do
  if [[ -f "Assets/Shaders/${shader}.shader" ]] && grep -q "Shader \"MobileSlot" "Assets/Shaders/${shader}.shader"; then
    pass "Shader: $shader"
  else
    fail "Shader: $shader"
  fi
done

# Scene
if [[ -f "Assets/Scenes/MainSlotDemo.unity" ]] && grep -q "%YAML 1.1" "Assets/Scenes/MainSlotDemo.unity"; then
  pass "Scene: MainSlotDemo.unity"
else
  fail "Scene: MainSlotDemo.unity"
fi

# Editor tools
if grep -q "Asset Tagging" Assets/Editor/AssetTaggingEditor.cs 2>/dev/null; then pass "Editor: AssetTaggingEditor"; else fail "Editor: AssetTaggingEditor"; fi
if grep -q "Prefab Configurator" Assets/Editor/PrefabConfigurator.cs 2>/dev/null; then pass "Editor: PrefabConfigurator"; else fail "Editor: PrefabConfigurator"; fi

# README
if [[ -f "README.md" ]] && grep -q "Mobile Unity" README.md; then pass "README.md"; else fail "README.md"; fi

echo ""
echo "--- Result: $PASSED passed, $FAILED failed ---"
if [[ $FAILED -gt 0 ]]; then exit 1; fi
echo "Project structure OK. Open in Unity and use MobileSlot > Run Tests for full validation."
exit 0
