using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/R_Granny.c (Granny 2 Enhanced, IL2CPP x64).
public partial class R_Granny
{
		public R_Granny() { TimerFade = .2f; }
		// Granny's knocked-out body: darkened, then it fades away after TimerGone. Her bloody bat stays in her hand and is
		// dropped at "BatBloodyReposition" (under Granny-Stuff) when the body disappears or the player dies.
		private void Start()
		{
			StartCoroutine(TimerGo());
			Skin.material.color = GrannyDarken;
		}
		private void Update()
		{
			if (Fadin)
			{
				Skin.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
				Skin.material.color = SkinC;
				F1.material.color = FC;
				F2.material.color = FC;
				SkinC.a -= Time.deltaTime * TimerFade;
				FC.a -= Time.deltaTime * TimerFade;
			}
			SkinC.a = Mathf.Clamp01(SkinC.a);
			FC.a = Mathf.Clamp01(FC.a);
			if (BatBloodyLight == null) BatBloodyLight = GameObject.Find("BatBloodyRagdoll");
			else if (!PositionBat)
			{
				PositionBat = true;
				BatBloodyLight.transform.parent = Hand;
				BatBloodyLight.transform.position = PositionBatBloody.position;
				BatBloodyLight.transform.rotation = PositionBatBloody.rotation;
			}
			if (GrannyStuff == null) GrannyStuff = GameObject.Find("Granny-Stuff");
			if (PS == null) PS = GameObject.Find("PlayerManage");
			if (RepositionBatPos == null) RepositionBatPos = GameObject.Find("BatBloodyReposition");
			if (!PS.GetComponent<PlayerStatus>().Killed) return;
			DropBat();
		}
		private void DropBat()
		{
			BatBloodyLight.transform.parent = GrannyStuff.transform;
			BatBloodyLight.transform.position = RepositionBatPos.transform.position;
			BatBloodyLight.transform.rotation = RepositionBatPos.transform.rotation;
		}
		private IEnumerator TimerGo()
		{
			yield return new WaitForSeconds(TimerGone);
			TC.enabled = false;
			Fadin = true;
			Shader transparent = Shader.Find("Legacy Shaders/Transparent/Diffuse");
			Skin.material.shader = transparent;
			F1.material.shader = transparent;
			F2.material.shader = transparent;
			Skin.material.mainTexture = null;
			F1.material.mainTexture = null;
			F2.material.mainTexture = null;
			foreach (GameObject o in ObjectsDisable) o.SetActive(false);
			DropBat();
			yield return new WaitForSeconds(3f);
			Destroy(gameObject);
		}
}
