using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace MobileSlotDemo.Editor
{
    /// <summary>
    /// Run these tests from Unity: MobileSlot > Run Tests.
    /// Validates scripts, shaders, and scene setup.
    /// </summary>
    public static class MobileSlotDemoTests
    {
        [MenuItem("MobileSlot/Run Tests")]
        public static void RunAllTests()
        {
            int passed = 0;
            int failed = 0;

            Run("Scripts exist", TestScriptsExist, ref passed, ref failed);
            Run("Shaders compile", TestShadersCompile, ref passed, ref failed);
            Run("Main scene loadable", TestMainSceneLoadable, ref passed, ref failed);
            Run("Editor tools open", TestEditorToolsOpen, ref passed, ref failed);

            string result = failed == 0
                ? $"<color=green>All {passed} tests passed.</color>"
                : $"<color=red>{failed} failed</color>, {passed} passed.";
            Debug.Log($"[MobileSlotDemo] {result}");
            if (failed > 0)
                Debug.LogError($"[MobileSlotDemo] {failed} test(s) failed. See above.");
        }

        private static void Run(string name, System.Func<bool> test, ref int passed, ref int failed)
        {
            try
            {
                if (test())
                {
                    passed++;
                    Debug.Log($"[MobileSlotDemo] PASS: {name}");
                }
                else
                {
                    failed++;
                    Debug.LogWarning($"[MobileSlotDemo] FAIL: {name}");
                }
            }
            catch (System.Exception e)
            {
                failed++;
                Debug.LogError($"[MobileSlotDemo] FAIL: {name} - {e.Message}");
            }
        }

        private static bool TestScriptsExist()
        {
            var types = new[]
            {
                "MobileSlotDemo.SlotReelController",
                "MobileSlotDemo.SlotSymbol",
                "MobileSlotDemo.CoinBurstVFX",
                "MobileSlotDemo.GlowTrailVFX",
                "MobileSlotDemo.VFXPool",
                "MobileSlotDemo.MainDemoController",
                "MobileSlotDemo.PerformanceMonitor",
            };
            foreach (string name in types)
            {
                if (System.Type.GetType(name + ", Assembly-CSharp") == null)
                    return false;
            }
            return true;
        }

        private static bool TestShadersCompile()
        {
            var guids = AssetDatabase.FindAssets("t:Shader MobileUnlit");
            if (guids.Length == 0) return false;
            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (shader == null) return false;
            return shader.isSupported;
        }

        private static bool TestMainSceneLoadable()
        {
            var guids = AssetDatabase.FindAssets("MainSlotDemo t:Scene");
            if (guids.Length == 0) return false;
            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            return scene.IsValid() && scene.isLoaded;
        }

        private static bool TestEditorToolsOpen()
        {
            var window = EditorWindow.GetWindow<AssetTaggingEditor>(false, null, false);
            if (window == null) return false;
            window.Close();
            return true;
        }
    }
}
