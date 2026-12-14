using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ButtonShootableAttic.c (Granny 2 Enhanced, IL2CPP x64).
public partial class ButtonShootableAttic
{
		private void OnCollisionEnter(Collision other)
		{
			if (other.gameObject.name != "ShootTaser(Clone)") return;
			OpenGrid();
		}
		public void OpenGrid()
		{
			if (DidIt) return;
			DidIt = true;
			Grid.Play("GallerVindOpen");
		}
}
