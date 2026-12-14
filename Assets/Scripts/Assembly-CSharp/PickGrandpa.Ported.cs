using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PickGrandpa.c (Granny 2 Enhanced, IL2CPP x64).
public partial class PickGrandpa
{
		// Grandpa picks a dropped shotgun back up (only when his weapon is enabled for this run).
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag != "shotgun") return;
			if (PlayerPrefs.GetInt(AI.WeaponSaveName) != 1) return;
			if (AI.IsDying) return;
			AI.Shotgun.SetActive(true);
			Destroy(other.gameObject);
		}
}
