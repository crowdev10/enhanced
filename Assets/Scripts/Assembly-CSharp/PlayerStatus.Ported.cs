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

// Ported from Annotated-Pseudocode/PlayerStatus.c (Granny 2 Enhanced, IL2CPP x64).
public partial class PlayerStatus
{
		public PlayerStatus() { LookSpeed = 15f; MaxFOV = 50f; SpeedFOVFade = 4f; }
		private void LookToward(GameObject target, bool setFinal)
		{
			if (PlayerCam.fieldOfView > MaxFOV) PlayerCam.fieldOfView -= Time.deltaTime * SpeedFOVFade;
			Vector3 direction = target.transform.position - CameraPivot.transform.position;
			CameraPivot.transform.rotation = Quaternion.Slerp(CameraPivot.transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 20f);
			if (setFinal) FinalLookDirection = direction.normalized;
		}
		private void Update()
		{
			// Caught: the camera is pulled toward the enemy's face (and zooms in a little).
			if (LookAtGrandpa) LookToward(GrandpaPLook, false);
			if (LookAtGranny) LookToward(GrannyPLook, true);
			if (LookAtNos) LookToward(NosPLook, true);
			// The run timer counts while the player is up (not in the wake-up bed).
			if (!BedAwakenBody.activeSelf && !TimerStopped)
			{
				TimerCurrentRun += Time.deltaTime;
				int minutes = Mathf.FloorToInt(TimerCurrentRun / 60f);
				int seconds = Mathf.FloorToInt(TimerCurrentRun % 60f);
				int milliseconds = Mathf.FloorToInt(TimerCurrentRun * 1000f % 1000f);
				TimerText.text = string.Format("{0:00}:{1:00}.{2:000}", minutes, seconds, milliseconds);
			}
			else if (TimerStopped) TimerText.color = Color.red;
			// L toggles the run timer.
			if (PlayerPrefs.GetInt("GameTimer") == 0 && TimerUI.activeSelf) TimerUI.SetActive(false);
			if (!TimerUI.activeSelf && PlayerPrefs.GetInt("GameTimer") == 1) TimerUI.SetActive(true);
			// Keyboard L disabled for Touch Controls.
		}
		public void PlayerGettingStopped()
		{
			IsJumpscared = true;
			MobileFPS fps = Player.GetComponent<MobileFPS>();
			fps.isAllowedToMove = false;
			fps.AbleToMove = false;
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			if (crouch.IsCrouched) crouch.CrouchStopJumpscare();
			if (crouch.isCrouching) crouch.CrouchStopJumpscare();
			crouch.Disabled = true;
		}
		public void DamageFeet()
		{
			AudioSource.PlayClipAtPoint(SoundHurt, Player.transform.position);
			ScreenEffects.BloodScreenHit.gameObject.SetActive(true);
		}
		public void DamageSpider()
		{
			ScreenEffects.BloodBitenScreen.gameObject.SetActive(true);
		}
		private void CalmEnemies()
		{
			TH.AlwaysAngry1 = false;
			TH.AlwaysAngry2 = false;
			TH.AlwaysAngryNos = false;
			EC.GrannyKilled = false;
			EC.GrandpaKilled = false;
			EC.GrandpaBed.SetActive(false);
		}
		private void ClearBeds(bool nearOnly)
		{
			foreach (BedHide bed in new[] { BedHide1, BedHide2, BedHide3, BedHide4, BedHide5 })
			{
				if (!nearOnly) bed.InBed = false;
				bed.NearBed = false;
			}
			InBed1 = false;
			InBed5 = false;
		}
		private void ResetHiding()
		{
			CUnh1.Hid = false;
			CUnh2.Hid = false;
			CUnh3.Hid = false;
			EyesGranny.PlayerSpotted = false;
			EyesGrandpa.PlayerSpotted = false;
		}
		private void StopEnemies()
		{
			if (PlayerPrefs.GetInt("Granny") == 1) Granny.GetComponent<AI_Granny>().StopAI();
			if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) Grandpa.GetComponent<AI_Grandpa>().StopAI();
		}
		// Dragged under by the squid: the screen fades and the day restarts.
		public void SquidDeath()
		{
			if (Killed) return;
			Killed = true;
			E1.SetActive(false);
			E2.SetActive(false);
			PickRay.DeathAction();
			UIMain.SetActive(false);
			TextUI.SetActive(false);
			CalmEnemies();
			HidingFromMom = false;
			StartCoroutine(SquidDeathCount());
			ScreenEffects.NormalSee = true;
			PlayerGettingStopped();
			MobileFPS fps = Player.GetComponent<MobileFPS>();
			fps.CanFade = true;
			fps.SpeedFade = 20f;
			Escapedo.DiedOnce = true;
			if (PlayerPrefs.GetInt("FlashLightIsOn") == 1) FLM.DisableFlashlightStatus();
		}
		private IEnumerator SquidDeathCount()
		{
			yield return new WaitForSeconds(3.4f);
			BlackScreen.CrossFadeAlpha(1f, .3f, false);
			yield return new WaitForSeconds(4.5f);
			Player.SetActive(false);
			Player.GetComponent<MobileFPS>().CanFade = false;
			IsJumpscared = false;
			Days.StartNew();
			Killed = false;
			ScreenEffects.NormalSee = false;
			HidingFromMom = false;
			HidingFromHouseEnemy = false;
			ResetHiding();
			yield return new WaitForSeconds(2f);
		}
		public void GrannyCaughtYou()
		{
			if (Killed) return;
			EC.GrannyKilled = false;
			EC.GrandpaBed.SetActive(false);
			EC.GrandpaKilled = false;
			PlayerGettingStopped();
			LookAtGranny = true;
			IsJumpscared = true;
			LT.ForcedStopClimbing();
		}
		public void GrannyCaughtYouBed()
		{
			if (Killed) return;
			StartCoroutine(DeathCountBed(1.6f));
			EC.GrandpaBed.SetActive(false);
			EC.GrannyKilled = false;
			EC.GrandpaKilled = false;
			LookAtGranny = true;
			IsJumpscared = true;
			Escapedo.DiedOnce = true;
		}
		public void GrandpaCaughtYou()
		{
			if (Killed) return;
			PlayerGettingStopped();
			EC.GrandpaBed.SetActive(false);
			EC.GrannyKilled = false;
			EC.GrandpaKilled = false;
			LookAtGrandpa = true;
			IsJumpscared = true;
			LT.ForcedStopClimbing();
		}
		public void GrandpaCaughtYouBed()
		{
			if (Killed) return;
			StartCoroutine(DeathCountBed(2.1f));
			EC.GrandpaBed.SetActive(false);
			EC.GrannyKilled = false;
			EC.GrandpaKilled = false;
			LookAtGrandpa = true;
			IsJumpscared = true;
			Escapedo.DiedOnce = true;
		}
		public void NosCaughtYou()
		{
			if (Killed) return;
			PlayerGettingStopped();
			EC.GrandpaBed.SetActive(false);
			EC.GrannyKilled = false;
			EC.GrandpaKilled = false;
			LookAtNos = true;
			IsJumpscared = true;
		}
		// Knocked out (by the Nos): the player ragdolls and the day restarts.
		public void KnockDeath()
		{
			if (Killed) return;
			E1.SetActive(false);
			E2.SetActive(false);
			EC.GrannyKilled = false;
			EC.GrandpaKilled = false;
			Killed = true;
			PickRay.DeathAction();
			Player.SetActive(false);
			UIMain.SetActive(false);
			TextUI.SetActive(false);
			ScreenEffects.BloodScreenHit.gameObject.SetActive(true);
			Instantiate(RagdollPlayer, SpawnRagdollPos2.position, SpawnRagdollPos2.rotation);
			StartCoroutine(DeathCount());
			ScreenEffects.NormalSee = false;
			ClearBeds(false);
			HidingFromMom = false;
			CalmEnemies();
			StopEnemies();
			Escapedo.DiedOnce = true;
			if (PlayerPrefs.GetInt("FlashLightIsOn") == 1) FLM.DisableFlashlightStatus();
			if (CanBloodSpatter) Instantiate(BloodSpatterHit, CameraPivot.transform.position, BloodSpatterHit.transform.rotation);
			LT.ForcedStopClimbing();
		}
		// Killed (shot, fell, electrocuted...): the player ragdolls and the day restarts.
		public void NormalDeath(bool electric)
		{
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			if (falling.isFalling || falling.isLanding || Killed) return;
			E1.SetActive(false);
			E2.SetActive(false);
			Killed = true;
			PickRay.DeathAction();
			Player.SetActive(false);
			UIMain.SetActive(false);
			TextUI.SetActive(false);
			ScreenEffects.BloodScreenHit.gameObject.SetActive(true);
			GameObject ragdoll = Instantiate(RagdollPlayer, SpawnRagdollPos.position, SpawnRagdollPos.rotation);
			StartCoroutine(DeathCount());
			ScreenEffects.NormalSee = false;
			ClearBeds(false);
			HidingFromMom = false;
			CalmEnemies();
			StopEnemies();
			Escapedo.DiedOnce = true;
			if (electric) ragdoll.GetComponent<DeathRagdoll>().ElectricDeath = true;
			if (PlayerPrefs.GetInt("FlashLightIsOn") == 1) FLM.DisableFlashlightStatus();
			LT.ForcedStopClimbing();
		}
		public void SpawnRagdoll()
		{
			Vector3 forward = CameraPivot.transform.forward;
			forward.y = 0;
			if (forward.sqrMagnitude < .0001f) { forward = Player.transform.forward; forward.y = 0; }
			Instantiate(RagdollPlayer, SpawnRagdollPos2.position, Quaternion.LookRotation(forward));
		}
		private void AfterDeath()
		{
			LookAtGranny = false;
			LookAtNos = false;
			HidingFromMom = false;
			IsJumpscared = false;
			Days.StartNew();
			Killed = false;
			ScreenEffects.NormalSee = false;
			ResetHiding();
		}
		private IEnumerator DeathCount()
		{
			yield return new WaitForSeconds(3.5f);
			BlackScreen.CrossFadeAlpha(1f, 1f, false);
			yield return new WaitForSeconds(1.5f);
			ClearBeds(true);
			AfterDeath();
		}
		// Caught while hiding in a bed.
		private IEnumerator DeathCountBed(float Timer)
		{
			IsJumpscared = true;
			yield return new WaitForSeconds(Timer);
			BlackScreen.CrossFadeAlpha(1f, .2f, false);
			yield return new WaitForSeconds(2f);
			Player.SetActive(true);
			PickRay.DeathAction();
			yield return new WaitForSeconds(.01f);
			Player.SetActive(false);
			yield return new WaitForSeconds(2f);
			foreach (BedHide bed in new[] { BedHide1, BedHide2, BedHide3, BedHide4, BedHide5 }) bed.DisableDeath();
			ClearBeds(false);
			AfterDeath();
			if (PlayerPrefs.GetInt("FlashLightIsOn") == 1) FLM.DisableFlashlightStatus();
		}
}
