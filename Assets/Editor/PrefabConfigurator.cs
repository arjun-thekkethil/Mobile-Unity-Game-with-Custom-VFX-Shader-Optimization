using UnityEngine;
using UnityEditor;

namespace MobileSlotDemo.Editor
{
    /// <summary>
    /// Automates mobile-friendly prefab configuration: static batching hints,
    /// renderer settings, and LOD hints to reduce draw calls and overdraw.
    /// </summary>
    public class PrefabConfigurator : EditorWindow
    {
        private bool _setStaticBatching = true;
        private bool _disableShadowsOnSmall = true;
        private bool _setReceiveShadows = false;

        [MenuItem("MobileSlot/Tools/Prefab Configurator")]
        public static void ShowWindow()
        {
            var w = GetWindow<PrefabConfigurator>("Prefab Configurator");
            w.minSize = new Vector2(320, 160);
        }

        private void OnGUI()
        {
            GUILayout.Label("Mobile prefab configuration", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            _setStaticBatching = EditorGUILayout.Toggle("Enable static batching (where applicable)", _setStaticBatching);
            _disableShadowsOnSmall = EditorGUILayout.Toggle("Disable shadow cast on small renderers", _disableShadowsOnSmall);
            _setReceiveShadows = EditorGUILayout.Toggle("Disable receive shadows (mobile)", _setReceiveShadows);

            EditorGUILayout.Space(8);
            if (GUILayout.Button("Apply to Selected Prefabs / Objects"))
                ApplyToSelection();
        }

        private void ApplyToSelection()
        {
            var gos = Selection.gameObjects;
            if (gos.Length == 0)
            {
                Debug.LogWarning("No GameObjects selected.");
                return;
            }

            int count = 0;
            foreach (GameObject go in gos)
            {
                bool changed = false;

                if (_setStaticBatching)
                {
                    var flags = GameObjectUtility.GetStaticEditorFlags(go);
                    if ((flags & StaticEditorFlags.BatchingStatic) == 0)
                    {
                        GameObjectUtility.SetStaticEditorFlags(go, flags | StaticEditorFlags.BatchingStatic);
                        changed = true;
                    }
                }

                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                {
                    if (_disableShadowsOnSmall)
                    {
                        var bounds = r.bounds;
                        float size = bounds.size.magnitude;
                        if (size < 0.5f && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off)
                        {
                            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                            changed = true;
                        }
                    }
                    if (_setReceiveShadows && r.receiveShadows)
                    {
                        r.receiveShadows = false;
                        changed = true;
                    }
                }

                if (changed) count++;
            }

            Debug.Log($"Prefab config applied. Modified {count} object(s).");
        }
    }
}
