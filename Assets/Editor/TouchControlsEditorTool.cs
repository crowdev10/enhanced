#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TouchControlsEditorTool
{
	[MenuItem("Tools/G2E Restoration/Create Touch Controls UI in Scene")]
	public static void CreateInActiveScene()
	{
		var existing = Object.FindFirstObjectByType<TouchControlsManager>();
		if (existing != null)
		{
			Selection.activeGameObject = existing.gameObject;
			EditorGUIUtility.PingObject(existing.gameObject);
			Debug.Log("[TouchControlsEditorTool] TouchControlsManager already exists in the active scene.");
			return;
		}

		var root = new GameObject("TouchControlsManager");
		Undo.RegisterCreatedObjectUndo(root, "Create Touch Controls UI");
		var manager = root.AddComponent<TouchControlsManager>();
		manager.BuildTouchHUD(root.transform);

		EditorUtility.SetDirty(root);
		EditorSceneManager.MarkSceneDirty(root.scene);
		Selection.activeGameObject = manager.touchCanvas != null ? manager.touchCanvas.gameObject : root;
		Debug.Log("[TouchControlsEditorTool] Created TouchControlsManager & TouchControlsCanvas in scene. You can now move/resize/re-sprite any button in the Scene View.");
	}
}
#endif
