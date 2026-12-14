using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/DebugShit.c (Granny 2 Enhanced, IL2CPP x64).
public partial class DebugShit
{
		private void Start()
		{
			DebugByTag();
		}
		public void DebugByTag()
		{
			if (string.IsNullOrEmpty(targetTag)) { Debug.LogWarning("Target tag is empty!"); return; }
			if (!IsTagValid(targetTag)) { Debug.LogError("Tag '" + targetTag + "' does not exist!"); return; }
			GameObject[] found = GameObject.FindGameObjectsWithTag(targetTag);
			Debug.Log(string.Format("Found {0} objects with tag '{1}'", found.Length, targetTag));
			foreach (GameObject go in found) Debug.Log("[TAG DEBUG] " + go.name);
		}
		private bool IsTagValid(string tag)
		{
			try { GameObject.FindGameObjectsWithTag(tag); return true; }
			catch { return false; }
		}
}
