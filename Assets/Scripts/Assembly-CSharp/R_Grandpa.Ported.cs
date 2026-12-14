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

// Ported from Annotated-Pseudocode/R_Grandpa.c (Granny 2 Enhanced, IL2CPP x64).
public partial class R_Grandpa
{
		public R_Grandpa() { TimerFade = 0.2f; }
		// Grandpa's knocked-out body: holds his weapon (cane, or the shotgun if he still has it) and the security key.
		private void Start()
		{
			EC = GameObject.Find("EnemyController");
			var controller = EC.GetComponent<EnemyController>();
			if (PlayerPrefs.GetInt("GrandpaWP") == 0) Cane.SetActive(true);
			else if (PlayerPrefs.GetInt("GrandpaWP") == 1 && controller.ShotgunGrandpa.activeSelf) Shotgun.SetActive(true);
			if (!controller.SecurityKeyTaken) SecurityKeyNeck.SetActive(true);
			StartCoroutine(TimerGo());
			if (Electrocuted)
			{
				Shock.SetActive(true);
				AnimHead.Play("GrandpaSleepShock");
			}
			Skin.material.color = GrandpaDarken;
		}
		private void Update()
		{
			if (Fadin)
			{
				Skin.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
				Skin.material.color = SkinC;
				SkinC.a -= Time.deltaTime * TimerFade;
			}
			SkinC.a = Mathf.Clamp01(SkinC.a);
		}
		private IEnumerator TimerGo()
		{
			yield return new WaitForSeconds(TimerGone);
			TC.enabled = false;
			Fadin = true;
			Skin.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
			Skin.material.mainTexture = null;
			foreach (GameObject o in ObjectsDisable)
			{
				if (o == null) break;
				o.SetActive(false);
				if (Shotgun != null) Destroy(Shotgun);
			}
			yield return new WaitForSeconds(3f);
			Destroy(gameObject);
		}
}
