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

// Ported from Annotated-Pseudocode/Gameovers.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Gameovers
{
		public Gameovers() { Speed = 2f; Speed2 = 1.5f; }
		// Black overlay fades out while Fadin, otherwise fades in.
		private void Update()
		{
			if (!AbleBlack) return;
			Black.color = BlackColor;
			float a = BlackColor.a + (Fadin ? -Time.deltaTime * Speed : Time.deltaTime * Speed2);
			BlackColor.a = Mathf.Clamp01(a);
		}
		public void GameOverCall()
		{
			if (TouchControlsManager.Instance != null) TouchControlsManager.Instance.HideForEnding();
			foreach (string name in new[] { "GrannyFreezeDoll(Clone)", "GrandpaFreezeDoll(Clone)", "Shotgun(Clone)", "GrannyRagdoll(Clone)", "GranpaRagdoll(Clone)" })
			{
				GameObject leftover = GameObject.Find(name);
				if (leftover != null) Destroy(leftover);
			}
			GrannyThere.SetActive(false);
			Granpa.SetActive(false);
			OldB.SetActive(false);
			Black.gameObject.SetActive(true);
			BG.transform.parent = GameOverBox.transform;
			AbleBlack = true;
			StartCoroutine(GameOverStart());
			RenderSettings.fog = false;
			MainUIElem.SetActive(false);
			HeliManualUI.SetActive(false);
		}
		public void EndProcess()
		{
			if (TouchControlsManager.Instance != null) TouchControlsManager.Instance.HideForEnding();
			StartCoroutine(EndOver());
		}
		internal IEnumerator EndOver()
		{
			yield return new WaitForSeconds(2f);
			TextEnd.SetActive(true);
			yield return new WaitForSeconds(4f);
			Image image = TextEnd.GetComponent<Image>();
			if (image == null) yield break;
			image.CrossFadeAlpha(0, 1.5f, false);
			yield return new WaitForSeconds(3.5f);
			SceneManager.LoadScene("Menu");
		}
		private void PlaceGranny(string anim, Transform pos)
		{
			GrannyThere.SetActive(true);
			AI_Granny granny = GrannyThere.GetComponent<AI_Granny>();
			granny.EnemyVision.enabled = false;
			granny.Agent.enabled = false;
			granny.enabled = false;
			granny.Anim.Play(granny.Idle.name);
			granny.Anim.Play(anim);
			GrannyThere.transform.position = pos.position;
			GrannyThere.transform.rotation = pos.rotation;
			Oldteeth.SetActive(false);
			Creepyteeth.SetActive(true);
		}
		private void PlaceGrandpa(string anim, Transform pos)
		{
			Granpa.SetActive(true);
			AI_Grandpa grandpa = Granpa.GetComponent<AI_Grandpa>();
			grandpa.EnemyVision.enabled = false;
			grandpa.Agent.enabled = false;
			grandpa.Anim.Play(anim);
			grandpa.enabled = false;
			if (PlayerPrefs.GetInt("GrandpaWP") == 0) grandpa.Cane.SetActive(true);
			else if (PlayerPrefs.GetInt("GrandpaWP") == 1) grandpa.Shotgun.SetActive(true);
			Granpa.transform.position = pos.position;
			Granpa.transform.rotation = pos.rotation;
		}
		// The game-over scenes rotate: iron maiden, boat (squid), backyard (skipped once the baby is dead), front door.
		private IEnumerator GameOverStart()
		{
			yield return new WaitForSeconds(0);
			int which = PlayerPrefs.GetInt("GameOverWhich");
			if (which == 2 && AIBaby.Killed) which = 3;
			GrannyStuff.SetActive(true);
			GrandpaStuff.SetActive(true);
			switch (which)
			{
				case 0:
					Scene1.SetActive(true);
					PlaceGranny("MaidenEnding", PosGrannyEnd_Maiden);
					PlayerPrefs.SetInt("GameOverWhich", 1);
					PlaceGrandpa("MaidenEnding", PosGrandpaEnd_Maiden);
					break;
				case 1:
					Scene2.SetActive(true);
					PlaceGranny("BoatEnding", PosGrannyEnd_Squid);
					PlayerPrefs.SetInt("GameOverWhich", 2);
					PlaceGrandpa("BoatEnding", PosGrandpaEnd_Squid);
					break;
				case 2:
					Scene3.SetActive(true);
					AIBaby.enabled = false;
					AIBaby.Agent.enabled = false;
					AIBaby.Anim.CrossFade(AIBaby.Idle.name);
					PlaceGranny("BYEnding", PosGrannyEnd_BY);
					PlayerPrefs.SetInt("GameOverWhich", 3);
					PlaceGrandpa("Grandpa_Idle", PosGrandpaEnd_BY);
					break;
				case 3:
					Scene4.SetActive(true);
					PlaceGranny("DoorEnding", PosGrannyEnd_Door);
					GrannyThere.GetComponent<AI_Granny>().NormalWeapon.SetActive(true);
					PlayerPrefs.SetInt("GameOverWhich", 0);
					break;
			}
			GameObject leftover = GameObject.Find("P_R_D(Clone)");
			if (leftover != null) Destroy(leftover);
		}
}
