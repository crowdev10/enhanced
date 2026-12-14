using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/NoisyNosSurface.c (Granny 2 Enhanced, IL2CPP x64).
public partial class NoisyNosSurface
{
		private void OnCollisionEnter(Collision c)
		{
			if (c.gameObject.layer != LayerMask.NameToLayer("Item")) return;
			if (c.gameObject.tag == "concrete") return;
			if (c.gameObject.tag != "shotgun" && c.gameObject.tag != "ammo") c.gameObject.tag = "concrete";
			if (!nosHimself.activeSelf || !BG.InCavern) return;
			if (nosHimself.GetComponent<AI_Nos>().IsSleeping) return;
			Instantiate(noisyObjNos, c.transform.position, Quaternion.identity);
		}
}
