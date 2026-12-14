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

// Ported from Annotated-Pseudocode/Escapes.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Escapes
{
		public void ElimBody()
		{
			Destroy(GameObject.Find("Shotgun(Clone)"));
			Destroy(GameObject.Find("GrannyRagdoll(Clone)"));
			Destroy(GameObject.Find("GranpaRagdoll(Clone)"));
		}
		// Common to every escape: stop the game, music and player control.
		private void BeginEscape(bool hidePlayer)
		{
			if (TouchControlsManager.Instance != null) TouchControlsManager.Instance.HideForEnding();
			PauseLogic.enabled = false;
			GrannyS.SetActive(false);
			GrandpaS.SetActive(false);
			BG.GrannyHunting = false;
			BG.HouseMusic.gameObject.SetActive(false);
			BG.MusicG.transform.parent = GameOverTurnOff;
			MobileFPS.GetComponent<CrouchHolder>().enabled = false;
			MobileFPS.GetComponent<FallingHolder>().enabled = false;
			MobileFPS fps = MobileFPS.GetComponent<MobileFPS>();
			fps.AbleToMove = false;
			fps.isAllowedToMove = false;
			Ray.enabled = false;
			Ray.ClearEscapePrompts();
			SpaceT.SetActive(false);
			HandHold.SetActive(false);
			UIElem.SetActive(false);
			Texts.SetActive(false);
		}
		private void FinishEscape()
		{
			BloodScreens.SetActive(false);
			PauseLogic.gameObject.transform.parent = UINew.transform;
			PS.TimerStopped = true;
		}
		// Achievements shared by every escape plus the escape's own (EX_/IM_ + route).
		private void Achievements(string route)
		{
			int diff = PlayerPrefs.GetInt("Diff");
			bool granny = PlayerPrefs.GetInt("Granny") == 1, grandpa = PlayerPrefs.GetInt("Grandpa") == 1;
			if (diff == 2)
			{
				if (granny || grandpa) PlayerPrefs.SetInt("HARD_ESC", 1);
				if (granny && grandpa) PlayerPrefs.SetInt("HARD_Both", 1);
			}
			if (diff == 3) PlayerPrefs.SetInt("EX_ESC", 1);
			if (diff == 3 && route != null) PlayerPrefs.SetInt("EX_" + route, 1);
			if (diff == 4 && route != null) PlayerPrefs.SetInt("IM_" + route, 1);
			if (diff == 3 && !DiedOnce) PlayerPrefs.SetInt("EX_NoDying", 1);
			if (diff == 4 && !DiedOnce) PlayerPrefs.SetInt("IM_NoDying", 1);
			if (diff == 4) PlayerPrefs.SetInt("IM_ESC", 1);
			if (diff == 4 && ERC.AllRoutesOpen) PlayerPrefs.SetInt("IM_AllRoutes", 1);
			if (diff == 4 && PlayerPrefs.GetInt("FlashL") == 1) PlayerPrefs.SetInt("IM_Seeds", 1);
			if (ERC.AllRoutesOpen) PlayerPrefs.SetInt("AllRoutes", 1);
			if (PlayerPrefs.GetInt("GrannyWP") == 1 && diff == 3) PlayerPrefs.SetInt("EX_Grenades", 1);
			if (diff == 3 && !UsedWPOnce) PlayerPrefs.SetInt("EX_NoKilling", 1);
			if (diff == 3 && !usedMaiden) PlayerPrefs.SetInt("EX_NoMaiden", 1);
		}
		// Granny/Grandpa stand at the end spot, frozen in their idle pose, for the ending camera.
		private void PlaceEnemy(GameObject enemy, Transform spot, bool granny)
		{
			if (granny) { GrannyS.SetActive(true); EC.GrannyKilled = false; }
			else { GrandpaS.SetActive(true); EC.GrandpaKilled = false; }
			enemy.SetActive(true);
			enemy.GetComponent<NavMeshAgent>().enabled = false;
			if (granny)
			{
				AI_Granny ai = enemy.GetComponent<AI_Granny>();
				ai.EnemyVision.enabled = false;
				ai.BC.enabled = false;
				ai.Anim.CrossFade(ai.Idle.name);
				ai.enabled = false;
			}
			else
			{
				AI_Grandpa ai = enemy.GetComponent<AI_Grandpa>();
				ai.EnemyVision.enabled = false;
				ai.BC.enabled = false;
				ai.Anim.CrossFade(ai.Idle.name);
				ai.enabled = false;
			}
			enemy.transform.position = spot.position;
			enemy.transform.rotation = spot.rotation;
		}
		// Coin rewards by difficulty and enemies (more with Slendrina on).
		public void EscapeCoinsEarn()
		{
			float coins = PlayerPrefs.GetFloat("Coins");
			bool granny = PlayerPrefs.GetInt("Granny") == 1, grandpa = PlayerPrefs.GetInt("Grandpa") == 1;
			bool slendrina = PlayerPrefs.GetInt("SlendrinaEnemy") == 1;
			float reward, bonus;
			switch (PlayerPrefs.GetInt("Diff"))
			{
				case 0: reward = granny || grandpa ? 2f : .2f; bonus = .5f; break;
				case 1: reward = granny || grandpa ? 3.5f : .4f; bonus = .75f; break;
				case 2: reward = granny && grandpa ? 5f : granny || grandpa ? 4.5f : .7f; bonus = 1f; break;
				case 3: reward = 7f; bonus = 1.5f; break;
				case 4: reward = 10f; bonus = 2f; break;
				default: return;
			}
			PlayerPrefs.SetFloat("Coins", coins + reward);
			if (slendrina) PlayerPrefs.SetFloat("Coins", coins + reward + bonus);
		}
		public void EscapeDoor()
		{
			BeginEscape(false);
			EscapeCoinsEarn();
			ScreenEffects.NormalSee = false;
			PauseLogic.gameObject.SetActive(false);
			Black.CrossFadeAlpha(1f, .1f, false);
			StartCoroutine(WaitDoor());
			ElimBody();
			FinishEscape();
			Achievements("DOOR");
		}
		public void EscapeBoat()
		{
			BeginEscape(true);
			EscapeCoinsEarn();
			MobileFPS.SetActive(false);
			PlayerInBoat.SetActive(true);
			MusicBoat.SetActive(true);
			ScreenEffects.NormalSee = false;
			PauseLogic.gameObject.SetActive(false);
			StartCoroutine(WaitBoat());
			ManualUI.SetActive(false);
			ElimBody();
			FinishEscape();
			Achievements("BOAT");
		}
		public void EscapeCart()
		{
			BeginEscape(true);
			EscapeCoinsEarn();
			MobileFPS.SetActive(false);
			cameraGoTowardsRoom.SetActive(true);
			MusicCart.SetActive(true);
			ScreenEffects.NormalSee = false;
			PauseLogic.gameObject.SetActive(false);
			Black.CrossFadeAlpha(0f, 1.2f, false);
			StartCoroutine(WaitCart());
			PlaceEnemy(Granny, PosGrannyEndCart, true);
			AI_Nos nos = Nos.GetComponent<AI_Nos>();
			Nos.SetActive(true);
			NosElement1.SetActive(false);
			NosElement2.SetActive(false);
			NosEyesClose.SetActive(true);
			nos.StopAllCoroutines();
			nos.Agent.enabled = false;
			nos.BC.enabled = false;
			nos.enabled = false;
			Nos.transform.SetPositionAndRotation(PosNosEndCart.position, PosNosEndCart.rotation);
			nos.Anim.Play("Nos_Dead");
			if (PlayerPrefs.GetInt("Grandpa") == 1) PlaceEnemy(Grandpa, PosGrandpaEndCart, false);
			ElimBody();
			FinishEscape();
			ManualUI.SetActive(false);
			Achievements("CART");
		}
		// The helicopter take-off: the player is already inside.
		public void InitiateHeli()
		{
			BeginEscape(true);
			MobileFPS.SetActive(false);
			ScreenEffects.NormalSee = false;
			PauseLogic.gameObject.SetActive(false);
			PauseLogic.gameObject.transform.parent = UINew.transform;
			PS.TimerStopped = true;
			ManualUI.SetActive(false);
		}
		public void EscapeHelicopter()
		{
			BeginEscape(true);
			EscapeCoinsEarn();
			MobileFPS.SetActive(false);
			ScreenEffects.NormalSee = false;
			PauseLogic.gameObject.SetActive(false);
			ManualUI.SetActive(false);
			PlaceEnemy(Granny, PosGrannyEndHeli, true);
			PlaceEnemy(Grandpa, PosGrandpaEndHeli, false);
			StartCoroutine(WaitHeli());
			ElimBody();
			PauseLogic.gameObject.transform.parent = UINew.transform;
			PS.TimerStopped = true;
			Achievements("HELI");
		}
		private IEnumerator WaitHeli()
		{
			yield return new WaitForSeconds(10.5f);
			Black.CrossFadeAlpha(1f, 1f, false);
			yield return new WaitForSeconds(1f);
			TheEndT.SetActive(true);
			yield return new WaitForSeconds(5f);
			TheEndT.SetActive(false);
			yield return new WaitForSeconds(2f);
			SceneManager.LoadScene("Menu");
		}
		private IEnumerator WaitBoat()
		{
			yield return new WaitForSeconds(1f);
			DrivingBoat.SetActive(true);
			BoatAnim.GetComponent<Animation>().Play("BoatGo");
			PlaceEnemy(Granny, PosGrannyEndBoat, true);
			yield return new WaitForSeconds(3.5f);
			PlaceEnemy(Grandpa, PosGrandpaEndBoat, false);
			CamEndBoat.SetActive(true);
			PlayerInBoat.SetActive(false);
			bool enemies = PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Granny") == 1;
			CamEndBoat.GetComponent<Animation>().Play(enemies ? "EndCamera" : "EndCameraPractice");
			yield return new WaitForSeconds(2.5f);
			Squid.Play("EndSpin");
			yield return new WaitForSeconds(3f);
			Black.CrossFadeAlpha(1f, 1f, false);
			yield return new WaitForSeconds(1.8f);
			TheEndT.SetActive(true);
			yield return new WaitForSeconds(3f);
			TheEndT.SetActive(false);
			yield return new WaitForSeconds(2f);
			SceneManager.LoadScene("Menu");
		}
		private IEnumerator WaitCart()
		{
			yield return new WaitForSeconds(8.5f);
			AI_Granny granny = Granny.GetComponent<AI_Granny>();
			granny.Anim.CrossFade("CartInitiate");
			yield return new WaitForSeconds(.7f);
			granny.Anim.Play("CartEnding");
			cameraGoTowardsRoom.SetActive(false);
			yield return new WaitForSeconds(3.5f);
			granny.Anim.CrossFade(granny.Idle.name);
			granny.enabled = false;
			Granny.transform.position = PosGrannyEndCart2.position;
			Granny.transform.rotation = PosGrannyEndCart2.rotation;
			cameraBahindGranny.SetActive(true);
			yield return new WaitForSeconds(6.5f);
			Black.CrossFadeAlpha(1f, 1f, false);
			yield return new WaitForSeconds(1.4f);
			LaughterGrannyCart.SetActive(true);
			yield return new WaitForSeconds(.5f);
			TheEndT.SetActive(true);
			yield return new WaitForSeconds(3f);
			TheEndT.SetActive(false);
			yield return new WaitForSeconds(2f);
			SceneManager.LoadScene("Menu");
		}
		private IEnumerator WaitDoor()
		{
			yield return new WaitForSeconds(5f);
			SceneManager.LoadScene("EndScene");
		}
		public void BlackFade()
		{
			Black.CrossFadeAlpha(1f, .5f, false);
		}
}
