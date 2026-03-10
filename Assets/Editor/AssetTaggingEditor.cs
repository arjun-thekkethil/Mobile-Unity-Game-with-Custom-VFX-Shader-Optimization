using UnityEngine;
using UnityEditor;

namespace MobileSlotDemo.Editor
{
    /// <summary>
    /// Lightweight editor utility to automate tagging and layer assignment
    /// for slot and VFX assets. Reduces manual setup for new art drops.
    /// </summary>
    public class AssetTaggingEditor : EditorWindow
    {
        private const string SlotTag = "SlotSymbol";
        private const string VFXTag = "VFX";
        private const string SlotLayerName = "Slot";
        private const string VFXLayerName = "VFX";

        private bool _tagSlot = true;
        private bool _tagVFX = true;
        private bool _setLayers = true;
        private int _slotLayer = 0;
        private int _vfxLayer = 0;

        [MenuItem("MobileSlot/Tools/Asset Tagging & Layers")]
        public static void ShowWindow()
        {
            var w = GetWindow<AssetTaggingEditor>("Asset Tagging");
            w.minSize = new Vector2(320, 200);
        }

        private void OnEnable()
        {
            _slotLayer = LayerMask.NameToLayer(SlotLayerName);
            _vfxLayer = LayerMask.NameToLayer(VFXLayerName);
            if (_slotLayer < 0) _slotLayer = 0;
            if (_vfxLayer < 0) _vfxLayer = 0;
        }

        private void OnGUI()
        {
            GUILayout.Label("Bulk Tag & Layer Assignment", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            _tagSlot = EditorGUILayout.Toggle("Apply Slot tag to selection", _tagSlot);
            _tagVFX = EditorGUILayout.Toggle("Apply VFX tag to selection", _tagVFX);
            _setLayers = EditorGUILayout.Toggle("Set layers by tag", _setLayers);

            _slotLayer = EditorGUILayout.LayerField("Slot layer", _slotLayer);
            _vfxLayer = EditorGUILayout.LayerField("VFX layer", _vfxLayer);

            EditorGUILayout.Space(8);
            if (GUILayout.Button("Ensure Tags & Layers Exist"))
                EnsureTagsAndLayers();

            EditorGUILayout.Space(4);
            if (GUILayout.Button("Apply to Selected GameObjects"))
                ApplyToSelection();
        }

        private void EnsureTagsAndLayers()
        {
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tags = tagManager.FindProperty("tags");

            AddTagIfMissing(tags, SlotTag);
            AddTagIfMissing(tags, VFXTag);
            tagManager.ApplyModifiedProperties();

            EnsureLayer(SlotLayerName);
            EnsureLayer(VFXLayerName);

            Debug.Log("Tags and layers verified.");
        }

        private void AddTagIfMissing(SerializedProperty tags, string tag)
        {
            for (int i = 0; i < tags.arraySize; i++)
                if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                    return;
            int idx = tags.arraySize;
            tags.InsertArrayElementAtIndex(idx);
            tags.GetArrayElementAtIndex(idx).stringValue = tag;
        }

        private void EnsureLayer(string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer >= 0) return;
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            for (int i = 8; i < layers.arraySize; i++)
            {
                var el = layers.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(el.stringValue))
                {
                    el.stringValue = layerName;
                    tagManager.ApplyModifiedProperties();
                    return;
                }
            }
        }

        private void ApplyToSelection()
        {
            var gos = Selection.gameObjects;
            if (gos.Length == 0)
            {
                Debug.LogWarning("No GameObjects selected.");
                return;
            }

            int slotLayer = LayerMask.NameToLayer(SlotLayerName);
            int vfxLayer = LayerMask.NameToLayer(VFXLayerName);

            foreach (GameObject go in gos)
            {
                if (_tagSlot && go.GetComponent<SlotSymbol>() != null)
                {
                    go.tag = SlotTag;
                    if (_setLayers && slotLayer >= 0)
                        go.layer = slotLayer;
                }
                if (_tagVFX && (go.GetComponent<CoinBurstVFX>() != null || go.GetComponent<ParticleSystem>() != null))
                {
                    go.tag = VFXTag;
                    if (_setLayers && vfxLayer >= 0)
                        go.layer = vfxLayer;
                }
            }

            Debug.Log($"Applied to {gos.Length} object(s).");
        }
    }
}
