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

// Ported from Annotated-Pseudocode/Days.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Days
{
		// Difficulty features and locks, fog, nightmare textures and the skybox, then the first day starts.
		private void Start()
		{
			StartCoroutine(StartDays());
			foreach (GameObject go in DeactivatedOnStart) go.SetActive(false);
			int diff = PlayerPrefs.GetInt("Diff");
			bool extraLocks = PlayerPrefs.GetInt("EL") == 1;
			if (extraLocks)
			{
				ExtremeLock.SetActive(true);
				HardLock.SetActive(true);
				SpecialKey.SetActive(true);
			}
			else
			{
				ExtremeFeature.SetActive(false);
				ImpossibleFeature.SetActive(false);
				ExtremeLock.SetActive(false);
				HardLock.SetActive(false);
			}
			switch (diff)
			{
				case 0:
					NormalFeature.SetActive(false);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(false);
					break;
				case 1:
					if (!extraLocks) NormalFeature.SetActive(true);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(false);
					break;
				case 2:
					HardLock.SetActive(true);
					if (!extraLocks) NormalFeature.SetActive(true);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(false);
					break;
				case 3:
					NormalFeature.SetActive(false);
					ExtremeFeature.SetActive(true);
					ImpossibleFeature.SetActive(false);
					ExtremeLock.SetActive(true);
					HardLock.SetActive(true);
					SpecialKey.SetActive(true);
					RenderSettings.fog = true;
					RenderSettings.fogEndDistance = 13.5f;
					break;
				case 4:
					NormalFeature.SetActive(false);
					ExtremeFeature.SetActive(false);
					ImpossibleFeature.SetActive(true);
					ExtremeLock.SetActive(true);
					HardLock.SetActive(true);
					SpecialKey.SetActive(true);
					// Impossible: no falling-object traps, the second electric cable, thick fog, less ammo.
					foreach (TriggerFall fall in FallingObjectsImpossibleDisable) Destroy(fall);
					foreach (GameObject cable in ElectricCableSecond) cable.SetActive(true);
					RenderSettings.fog = true;
					RenderSettings.fogEndDistance = 7.4f;
					foreach (GameObject ammo in AmmoDisableImpossible) ammo.SetActive(false);
					break;
			}
			if (diff != 3 && diff != 4)
			{
				if (PlayerPrefs.GetInt("Dark") == 1)
				{
					RenderSettings.fog = true;
					RenderSettings.fogEndDistance = 13.5f;
					RenderSettings.skybox = null;
				}
				else RenderSettings.fog = false;
			}
			bool nightmare = PlayerPrefs.GetInt("Textures") == 1;
			Material skybox = null;
			if (nightmare)
			{
				IGSource.clip = BGNM;
				HuntSource.clip = HuntDefaultNM;
				WaterSewer.sharedMaterial = WaterSewerNM;
				WaterBY.sharedMaterial = WaterBYNM;
				NMLeaks.SetActive(true);
				NMSpiders.SetActive(true);
				foreach (ParticleSystem p in ElectricStuffDoor) p.startColor = new Color(1f, 0f, 0f, 1f);
				foreach (Light l in ElectricStuffDoorLights) l.color = new Color(1f, 0f, 0f, 1f);
				if (diff != 3 && diff != 4 && diff != 5 && PlayerPrefs.GetInt("Dark") != 1 && PlayerPrefs.GetInt("FlashLightIsOn") != 1) skybox = NM;
			}
			else if (diff != 3 && diff != 4 && diff != 5 && PlayerPrefs.GetInt("Dark") != 1 && PlayerPrefs.GetInt("FlashLightIsOn") != 1) skybox = Normal;
			RenderSettings.skybox = skybox;
			if (PlayerPrefs.GetInt("Grandpa") == 0) SecurityKey.SetActive(true);
		}
		// The day title fades in while BeganDay; B fast-forwards the wake-up while the player is still in bed.
		private void Update()
		{
			ValueFade = Mathf.Clamp01(ValueFade + (BeganDay ? 2f : -2f) * Time.deltaTime);
			foreach (Image text in new[] { Text_Day1, Text_Day2, Text_Day3, Text_Day4, Text_Day5Final })
			{
				Color c = text.color;
				text.color = new Color(c.r, c.g, c.b, ValueFade);
			}
			// Keyboard B disabled for Touch Controls; SleepSkipButton calls SkipBedWait().
		}
		public void SkipBedWait()
		{
			if (PlayerBedAnim != null && PlayerBedAnim.transform.parent.gameObject.activeSelf && !Paused.IsPaused)
				Time.timeScale = 15f;
		}
		// After a game over: the next day, or the final game over after day 5 (6 with the extra day).
		public void StartNew()
		{
			Player.GetComponent<MobileFPS>().SpeedFade = 1.5f;
			if (CurrentDay != (ExtraDay ? 6f : 5f))
			{
				CurrentDay += 1f;
				StartCoroutine(StartDays());
			}
			else GOvers.GameOverCall();
			LadderUIDisable.SetActive(false);
			RRay.LadderHit = false;
		}
		// Each new day the house is reset and the player wakes up in bed again.
		private void ResetForNewDay()
		{
			foreach (GameObject cam in BCams) cam.SetActive(false);
			UIElements.SetActive(false);
			EC.SpawnCheck.Floor2 = false;
			EC.SpawnCheck.Floor1 = true;
			EC.GrannyKilled = false;
			KillRagdolls();
			EC.GrannyGoneText.gameObject.SetActive(false);
			EC.GrandpaGoneText.gameObject.SetActive(false);
			DoorsClose();
			Furni.CleanUp();
			NoiseObjectsKilled();
			RemoveRay.Trapped = false;
			CamFOVReset();
			ScreenEffects.Hurt = false;
			ScreenEffects.Blood = 0;
			EC.EnemyRearrange();
			BGManager.InHouse = true;
			BGManager.InOutside = false;
			BGManager.InAttic = false;
			BGManager.InCavern = false;
			BGManager.InCellar = false;
			BGManager.HouseMusic.gameObject.SetActive(true);
			GroundC.transform.localPosition = Vector3.zero;
			ShakeCam.transform.localPosition = Vector3.zero;
			ShakeCam.GetComponent<ShakeReset>().ResetLogic();
			Player.transform.position = PositionPlayerBack.position;
			Player.transform.eulerAngles = PositionPlayerBack.eulerAngles;
			CharacterController controller = Player.GetComponent<CharacterController>();
			controller.center = Vector3.zero;
			controller.height = 2.45f;
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			crouch.IsCrouched = false;
			crouch.Disabled = false;
			crouch.isCrouching = false;
			crouch.Starter = true;
			MobileFPS fps = Player.GetComponent<MobileFPS>();
			fps.InWeb = false;
			fps.ResetRotation();
			fps.isAllowedToMove = true;
			fps.IsCrouched = false;
			fps.AbleToMove = true;
			fps.CamK = true;
			ScreenEffects.BloodScreenHit.gameObject.SetActive(false);
			PlayerBedAnim.transform.parent.gameObject.SetActive(true);
		}
		// Wake-up: the day title, the bed animation and fade-in, then control and the enemies.
		private void WakeUp(Image dayText)
		{
			OutSource.gameObject.SetActive(true);
			dayText.gameObject.SetActive(false);
			PlayerBedAnim.transform.parent.gameObject.SetActive(false);
			BedNoise.SetActive(false);
			Player.SetActive(true);
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			if (crouch != null) crouch.ResetToStanding();
			UIElements.SetActive(true);
			PauseManager.SetActive(true);
		}
		private void SpawnEnemies()
		{
			DisableCaught();
			if (PlayerPrefs.GetInt("Granny") == 1) EC.SpawnGranny();
			if (PlayerPrefs.GetInt("Grandpa") == 1) EC.SpawnGrandpa();
			if (PlayerPrefs.GetInt("GrandpaWP") == 1) EC.ShotgunGrandpa.SetActive(true);
			Time.timeScale = 1f;
			EC.SlendrinaSpawn();
		}
		private IEnumerator InBed(Image dayText, string bedAnim, float wakeAfter)
		{
			AudioHold.PlayOneShot(DayTextPopup);
			dayText.gameObject.SetActive(true);
			BeganDay = true;
			yield return new WaitForSeconds(2f);
			BeganDay = false;
			BedNoise.SetActive(true);
			IGSource.gameObject.SetActive(true);
			PlayerBedAnim.GetComponent<Animation>().CrossFade(bedAnim);
			BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
			yield return new WaitForSeconds(wakeAfter);
		}
		public IEnumerator StartDays()
		{
			yield return new WaitForSeconds(2f);
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			if (CurrentDay == 0f) CurrentDay = 1f;
			if (CurrentDay == 1f)
			{
				yield return new WaitForSeconds(3f);
				NMStuff2.SetActive(false);
				yield return InBed(Text_Day1, "PlayerInBed", 11.2f);
				WakeUp(Text_Day1);
				DisableCaught();
				// Extreme and Impossible always have both Granny and Grandpa.
				int diff = PlayerPrefs.GetInt("Diff");
				if (diff == 3 || diff == 4)
				{
					PlayerPrefs.SetInt("Granny", 1);
					PlayerPrefs.SetInt("Grandpa", 1);
					EC.SpawnGrandpa();
					EC.SpawnGranny();
				}
				else
				{
					if (PlayerPrefs.GetInt("Granny") == 1) { EC.SpawnGranny(); PlayerPrefs.SetInt("Granny", 1); }
					if (PlayerPrefs.GetInt("Grandpa") == 1) { EC.SpawnGrandpa(); PlayerPrefs.SetInt("Grandpa", 1); }
				}
				if (PlayerPrefs.GetInt("GrandpaWP") == 1) EC.ShotgunGrandpa.SetActive(true);
				Time.timeScale = 1f;
				EC.SlendrinaSpawn();
				yield break;
			}
			ResetForNewDay();
			yield return new WaitForSeconds(3f);
			if (CurrentDay == 2f)
			{
				yield return InBed(Text_Day2, "PlayerInBed2", 11.3f);
				WakeUp(Text_Day2);
				Texts.SetActive(true);
				// Day 2 reminds the player of the goal.
				RayPick.T_NeedShit.SetActive(true);
				RayPick.T_NeedShit.GetComponent<TextManager>().Add();
				RayPick.T_NeedShit.GetComponent<TMP_Text>().text = "I have to leave this house";
				SpawnEnemies();
			}
			else if (CurrentDay == 3f)
			{
				yield return InBed(Text_Day3, "PlayerInBed2", 11.3f);
				WakeUp(Text_Day3);
				Texts.SetActive(true);
				SpawnEnemies();
			}
			else if (CurrentDay == 4f)
			{
				BedBlood.SetActive(true);
				Day4Blood.SetActive(true);
				yield return InBed(Text_Day4, "PlayerInBed3", 11f);
				WakeUp(Text_Day4);
				Texts.SetActive(true);
				SpawnEnemies();
			}
			else if (CurrentDay == 5f || CurrentDay == 6f)
			{
				AudioHold.PlayOneShot(DayTextPopup);
				if (!ExtraDay) Text_Day5Final.gameObject.SetActive(true);
				BeganDay = true;
				yield return new WaitForSeconds(2f);
				BeganDay = false;
				BedNoise.SetActive(true);
				PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed3");
				BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
				yield return new WaitForSeconds(11f);
				WakeUp(Text_Day5Final);
				Texts.SetActive(true);
				SpawnEnemies();
			}
		}
		public void DoorsClose()
		{
			foreach (Animated a in AnimatedOnes) if (!a.Closed && !a.Locked) a.CloseAction();
			foreach (DoorLogic d in Doors) if (!d.Closed && !d.Locked) d.CloseAction();
		}
		public void NoiseObjectsKilled()
		{
			foreach (string tag in new[] { "noiseobject", "noiseobject_grandpa", "BearTrapActivated" })
				foreach (GameObject go in GameObject.FindGameObjectsWithTag(tag)) Destroy(go);
		}
		public void KillRagdolls()
		{
			if (PlayerPrefs.GetInt("GrandpaWP") == 1)
				foreach (GameObject gun in GameObject.FindGameObjectsWithTag("shotgun")) Destroy(gun);
			GameObject granny = GameObject.Find("GrannyRagdoll(Clone)");
			if (granny != null) Destroy(granny);
			GameObject grandpa = GameObject.Find("GranpaRagdoll(Clone)");
			if (grandpa != null) Destroy(grandpa);
		}
		public void DisableCaught()
		{
			EC.Granny.GetComponent<AI_Granny>().CaughtPlayer = false;
			EC.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer = false;
		}
		private void CamFOVReset()
		{
			int fov = PlayerPrefs.GetInt("FOV");
			if (fov >= 0 && fov <= 7) CamN.GetComponent<Camera>().fieldOfView = 60f + 5f * fov;
		}
}
