#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectTools
{
    public class RemoveNormalMapsTool : EditorWindow
    {
        private bool _includeProjectMaterials = true;
        private bool _includeOpenScenes = true;
        private bool _resetBumpScaleToOne = false;
        private Vector2 _scrollPos;
        private readonly List<string> _logs = new List<string>();

        private static readonly string[] CommonNormalPropertyNames =
        {
            "_BumpMap",
            "_NormalMap",
            "_DetailNormalMap",
            "_ParallaxMap" // excluded intentionally; kept here as reference
        };

        [MenuItem("Tools/Remove Normal Maps")]
        public static void ShowWindow()
        {
            var window = GetWindow<RemoveNormalMapsTool>("Remove Normal Maps");
            window.minSize = new Vector2(420, 320);
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Normal Map Remover", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Removes normal map textures from materials in Project files and/or currently open Scenes. " +
                "Project material edits are saved via AssetDatabase; open scene changes support Ctrl/Cmd+Z Undo.",
                MessageType.Info);

            EditorGUILayout.Space(4);
            _includeProjectMaterials = EditorGUILayout.ToggleLeft("Scan Project Material Assets (.mat)", _includeProjectMaterials);
            _includeOpenScenes = EditorGUILayout.ToggleLeft("Scan Open Scenes (All Renderers)", _includeOpenScenes);
            _resetBumpScaleToOne = EditorGUILayout.ToggleLeft("Reset _BumpScale to 1 when clearing _BumpMap", _resetBumpScaleToOne);

            EditorGUILayout.Space(8);

            GUI.enabled = _includeProjectMaterials || _includeOpenScenes;
            if (GUILayout.Button("Remove All Normal Maps", GUILayout.Height(32)))
            {
                ExecuteRemoval();
            }
            GUI.enabled = true;

            EditorGUILayout.Space(6);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Log ({_logs.Count})", EditorStyles.boldLabel);
            if (GUILayout.Button("Clear Log", GUILayout.Width(80)))
            {
                _logs.Clear();
            }
            EditorGUILayout.EndHorizontal();

            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos, GUILayout.ExpandHeight(true));
            foreach (string entry in _logs)
            {
                EditorGUILayout.LabelField(entry, EditorStyles.wordWrappedMiniLabel);
            }
            EditorGUILayout.EndScrollView();
        }

        private void ExecuteRemoval()
        {
            _logs.Clear();
            var processedMaterials = new HashSet<Material>();
            int clearedSlotsCount = 0;
            int modifiedMaterialsCount = 0;

            if (_includeProjectMaterials)
            {
                string[] guids = AssetDatabase.FindAssets("t:Material");
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (mat == null || processedMaterials.Contains(mat))
                        continue;

                    processedMaterials.Add(mat);
                    int clearedInMat = ClearNormalMapsFromMaterial(mat, $"Project: {path}");
                    if (clearedInMat > 0)
                    {
                        modifiedMaterialsCount++;
                        clearedSlotsCount += clearedInMat;
                        EditorUtility.SetDirty(mat);
                    }
                }
            }

            if (_includeOpenScenes)
            {
                for (int s = 0; s < SceneManager.sceneCount; s++)
                {
                    Scene scene = SceneManager.GetSceneAt(s);
                    if (!scene.isLoaded)
                        continue;

                    GameObject[] roots = scene.GetRootGameObjects();
                    foreach (GameObject root in roots)
                    {
                        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
                        foreach (Renderer renderer in renderers)
                        {
                            if (renderer == null)
                                continue;

                            Material[] sharedMats = renderer.sharedMaterials;
                            bool rendererChanged = false;

                            for (int i = 0; i < sharedMats.Length; i++)
                            {
                                Material mat = sharedMats[i];
                                if (mat == null)
                                    continue;

                                if (!processedMaterials.Contains(mat))
                                {
                                    processedMaterials.Add(mat);
                                    int clearedInMat = ClearNormalMapsFromMaterial(mat, $"Scene '{scene.name}' -> {GetHierarchyPath(renderer.transform)}");
                                    if (clearedInMat > 0)
                                    {
                                        modifiedMaterialsCount++;
                                        clearedSlotsCount += clearedInMat;
                                        EditorUtility.SetDirty(mat);
                                        rendererChanged = true;
                                    }
                                }
                            }

                            if (rendererChanged)
                            {
                                Undo.RecordObject(renderer, "Remove Normal Maps");
                            }
                        }
                    }
                }
            }

            if (_includeProjectMaterials && modifiedMaterialsCount > 0)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            string summary = $"Done. Modified {modifiedMaterialsCount} material(s), cleared {clearedSlotsCount} normal map slot(s).";
            _logs.Insert(0, summary);
            Debug.Log($"[RemoveNormalMapsTool] {summary}");
        }

        private int ClearNormalMapsFromMaterial(Material mat, string sourceContext)
        {
            Shader shader = mat.shader;
            if (shader == null)
                return 0;

            int cleared = 0;
            int propertyCount = ShaderUtil.GetPropertyCount(shader);

            Undo.RecordObject(mat, "Remove Normal Maps");

            for (int i = 0; i < propertyCount; i++)
            {
                if (ShaderUtil.GetPropertyType(shader, i) != ShaderUtil.ShaderPropertyType.TexEnv)
                    continue;

                string propName = ShaderUtil.GetPropertyName(shader, i);
                if (!IsNormalMapPropertyName(propName))
                    continue;

                Texture currentTex = mat.GetTexture(propName);
                if (currentTex != null)
                {
                    mat.SetTexture(propName, null);
                    cleared++;

                    if (_resetBumpScaleToOne && propName == "_BumpMap" && mat.HasProperty("_BumpScale"))
                    {
                        mat.SetFloat("_BumpScale", 1f);
                    }

                    _logs.Add($"Cleared '{propName}' (was '{currentTex.name}') on '{mat.name}' [{sourceContext}]");
                }
            }

            // Disable common normal map shader keywords when present
            if (cleared > 0)
            {
                mat.DisableKeyword("_NORMALMAP");
                mat.DisableKeyword("_BUMP");
            }

            return cleared;
        }

        private static bool IsNormalMapPropertyName(string propName)
        {
            if (string.IsNullOrEmpty(propName))
                return false;

            string lower = propName.ToLowerInvariant();
            if (lower.Contains("bump") || lower.Contains("normal"))
                return true;

            foreach (string known in CommonNormalPropertyNames)
            {
                if (propName == known && known != "_ParallaxMap")
                    return true;
            }

            return false;
        }

        private static string GetHierarchyPath(Transform current)
        {
            var parts = new List<string>();
            while (current != null)
            {
                parts.Add(current.name);
                current = current.parent;
            }
            parts.Reverse();
            return string.Join("/", parts);
        }
    }
}
#endif