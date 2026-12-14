using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EnemyController.c (Granny 2 Enhanced, IL2CPP x64).
public partial class EnemyController
{
		public EnemyController() { MaxTimerRecoverGranny = 60f; MaxTimerRecoverGrandpa = 60f; MaxBedSleep = 30f; }
		private void Start()
		{
			int diff = PlayerPrefs.GetInt("Diff");
			if (PlayerPrefs.GetInt("Granny") == 0 && diff != 3 && diff != 4)
			{
				GrannyStuff.SetActive(false);
				if (PlayerPrefs.GetInt("Grandpa") == 0) GrandpaStuff.SetActive(false);
			}
			Grandpa.SetActive(false);
			Granny.SetActive(false);
			NosBat.SetActive(false);
			NosBat.transform.position = PositionSpawnNos.position;
			NosBat.transform.rotation = PositionSpawnNos.rotation;
			if (PlayerPrefs.GetInt("GrandpaWP") == 0) CanePBed.SetActive(true);
		}
		// Knocked-out enemies come back after their recovery time; a napping Grandpa wakes up after MaxBedSleep.
		private void Update()
		{
			if (!GrannyKilled) TimerGrannyRecover = 0;
			else
			{
				TimerGrannyRecover += Time.deltaTime;
				if (MaxTimerRecoverGranny <= TimerGrannyRecover) { TimerGrannyRecover = 0; GrannyKilled = false; SpawnGranny(); }
			}
			if (!GrandpaKilled) TimerGrandpaRecover = 0;
			else
			{
				TimerGrandpaRecover += Time.deltaTime;
				if (MaxTimerRecoverGrandpa <= TimerGrandpaRecover) { TimerGrandpaRecover = 0; GrandpaKilled = false; SpawnGrandpa(); }
			}
			if (!GrandpaBed.activeSelf) TimerInBed = 0;
			else
			{
				TimerInBed += Time.deltaTime;
				if (MaxBedSleep <= TimerInBed)
				{
					GrandpaBed.SetActive(false);
					MurderNoise2();
					Grandpa.SetActive(true);
					Grandpa.GetComponent<AI_Grandpa>().ChooseWaypoint();
				}
				if (TimerInBed >= 22.5f && !ClockSignalWakeUp.isPlaying) ClockSignalWakeUp.Play();
			}
			ShotgunGrandpaBed.SetActive(ShotgunGrandpa.activeSelf);
			// Taking the security key from sleeping Grandpa.
			if (SecurityKeyHand.activeSelf && !SecurityKeyTaken)
			{
				SecurityKeyTaken = true;
				GrandpaSecKey.SetActive(false);
				GrandpaSecKeyBed.SetActive(false);
			}
		}
		private static readonly float[] NormalRecover = { 120f, 60f, 30f, 15f, 7.5f };
		private static readonly float[] StrongRecover = { 150f, 90f, 60f, 30f, 15f };
		private static readonly string[] NormalGone = { "2 minutes", "1 minute", "30 seconds ", "15 seconds ", "7.5 seconds " };
		private static readonly string[] StrongGone = { "2 minutes and 30 seconds", "1 minute and 30 seconds", "1 minute ", "30 seconds ", "15 seconds " };
		private static readonly float[] BodyTime = { 60f, 30f, 15f, 7.5f, 3.75f };
		private static readonly float[] StrongBodyTime = { 60f, 30f, 30f, 15f, 7.5f };
		private static void DropDarts(GameObject enemy)
		{
			foreach (Transform t in enemy.GetComponentsInChildren<Transform>(true))
			{
				StunArrow dart = t.GetComponent<StunArrow>();
				if (dart != null) dart.InitiateDrop();
			}
		}
		private void ShowGone(TMP_Text text, string message)
		{
			text.text = message;
			text.GetComponent<TextManager>().Add();
			text.gameObject.SetActive(true);
		}
		// Granny knocked out: ragdoll, recovery time and "gone for" text by difficulty (stronger hits keep her away longer).
		private void KillGranny(bool strong)
		{
			int diff = PlayerPrefs.GetInt("Diff");
			Instantiate(N1, RagdollPSGranny.position, RagdollPSGranny.rotation);
			GrannyKilled = true;
			GameObject body = Instantiate(RagdollGranny, RagdollPSGranny.position, RagdollPSGranny.rotation);
			TH.AlwaysAngry1 = false;
			if (strong) DropDarts(Granny);
			AI_Granny ai = Granny.GetComponent<AI_Granny>();
			ai.DeadDisable();
			Granny.SetActive(false);
			if (diff >= 0 && diff <= 4)
			{
				MaxTimerRecoverGranny = (strong ? StrongRecover : NormalRecover)[diff];
				ShowGone(GrannyGoneText, "Granny is now gone for " + (strong ? StrongGone : NormalGone)[diff]);
				body.GetComponent<R_Granny>().TimerGone = (strong ? StrongBodyTime : BodyTime)[diff];
			}
			ai.AtDishes = false;
			ai.DishesDone.SetActive(false);
			ai.AtPiano = false;
			ai.PianoSing.SetActive(false);
			ES.UsedWPOnce = true;
		}
		private void KillGrandpa(bool strong, bool inBed, bool electric)
		{
			int diff = PlayerPrefs.GetInt("Diff");
			Instantiate(N2, RagdollPSGrandpa.position, RagdollPSGrandpa.rotation);
			GrandpaKilled = true;
			Transform spot = inBed ? RagdollPSGrandpaBed : RagdollPSGrandpa;
			GameObject body = Instantiate(RagdollGrandpa, spot.position, spot.rotation);
			if (electric) body.GetComponent<R_Grandpa>().Electrocuted = true;
			TH.AlwaysAngry2 = false;
			if (inBed) GrandpaBed.SetActive(false);
			if (strong) DropDarts(Grandpa);
			AI_Grandpa ai = Grandpa.GetComponent<AI_Grandpa>();
			ai.DeadDisable();
			Grandpa.SetActive(false);
			if (diff >= 0 && diff <= 4)
			{
				MaxTimerRecoverGrandpa = (strong ? StrongRecover : NormalRecover)[diff];
				ShowGone(GrandpaGoneText, "Grandpa is now gone for " + (strong ? StrongGone : NormalGone)[diff]);
				body.GetComponent<R_Grandpa>().TimerGone = (strong ? StrongBodyTime : BodyTime)[diff];
			}
			ai.AtCams = false;
			ai.AtRadio = false;
			ES.UsedWPOnce = true;
		}
		public void GrannyDeath() { KillGranny(false); }
		public void GrannyDeathS() { KillGranny(true); }
		public void GrandpaDeath() { KillGrandpa(false, false, false); }
		public void GrandpaDeathS() { KillGrandpa(true, false, false); }
		public void GrandpaDeathBedElectro() { KillGrandpa(false, true, true); }
		public void GrandpaDeathSBed() { KillGrandpa(true, true, false); }
		public void MurderNoise1()
		{
			foreach (GameObject noise in GameObject.FindGameObjectsWithTag("noiseobject")) if (noise != gameObject) Destroy(noise);
		}
		public void MurderNoise2()
		{
			foreach (GameObject noise in GameObject.FindGameObjectsWithTag("noiseobject_grandpa")) if (noise != gameObject) Destroy(noise);
		}
		// A new day: both enemies are put away at Granny's first spot.
		public void EnemyRearrange()
		{
			foreach (GameObject enemy in new[] { Granny, Grandpa })
			{
				NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
				agent.enabled = false;
				agent.baseOffset = -.15f;
				enemy.transform.position = Pos1Granny.position;
				enemy.SetActive(false);
			}
		}
		// Spawns near the player's floor (HE_Spawn): floor 1 at spots 1-2, floor 2 at spots 3-4, otherwise anywhere.
		private Transform SpawnSpot(Transform p1, Transform p2, Transform p3, Transform p4, int anyCount)
		{
			if (SpawnCheck.Floor1) return UnityEngine.Random.Range(1, 3) == 1 ? p1 : p2;
			if (SpawnCheck.Floor2) return UnityEngine.Random.Range(1, 3) == 1 ? p3 : p4;
			switch (UnityEngine.Random.Range(1, anyCount))
			{
				case 1: return p3;
				case 2: return p4;
				case 3: return p1;
				default: return p2;
			}
		}
		public void SpawnGranny()
		{
			AI_Granny ai = Granny.GetComponent<AI_Granny>();
			ai.IsWalking = false;
			ai.IsIdle = false;
			ai.NeedsToBirthTrap = false;
			ai.IsSearching = false;
			ai.IsChasing = false;
			ai.UnSeenPlayer = false;
			ai.IsFollowingSound = false;
			ai.IsDying = false;
			ai.ResetCertainTimer();
			ai.PlayerClose = false;
			Granny.GetComponent<NavMeshAgent>().enabled = false;
			ai.Anim.Play(ai.Idle.name);
			Granny.SetActive(true);
			MurderNoise1();
			Granny.transform.position = SpawnSpot(Pos1Granny, Pos2Granny, Pos3Granny, Pos4Granny, 5).position;
			GrannyKilled = false;
			TimerGrannyRecover = 0;
			EF1.InWater = false;
			ai.EnemyVision.IsChasing = false;
			Granny.GetComponent<NavMeshAgent>().enabled = true;
			ai.EnemyVision.enabled = true;
			ai.CaughtPlayer = false;
			ai.ChooseWaypoint();
			ai.Anim.GetComponent<EnemyFootstep>().CurrentGround = 1f;
			ai.AtDishes = false;
			ai.AtPiano = false;
		}
		public void SpawnGrandpa()
		{
			AI_Grandpa ai = Grandpa.GetComponent<AI_Grandpa>();
			ai.IsWalking = false;
			ai.IsIdle = false;
			ai.NeedsToBirthTrap = false;
			ai.IsSearching = false;
			ai.IsChasing = false;
			ai.UnSeenPlayer = false;
			ai.IsFollowingSound = false;
			ai.IsDying = false;
			ai.ResetCertainTimer();
			ai.PlayerClose = false;
			Grandpa.GetComponent<NavMeshAgent>().enabled = false;
			ai.Anim.Play(ai.Idle.name);
			Grandpa.SetActive(true);
			MurderNoise2();
			Grandpa.transform.position = SpawnSpot(Pos1Grandpa, Pos2Grandpa, Pos3Grandpa, Pos4Grandpa, 4).position;
			GrandpaKilled = false;
			TimerGrandpaRecover = 0;
			ai.EnemyVision.IsChasing = false;
			Grandpa.GetComponent<NavMeshAgent>().enabled = true;
			ai.EnemyVision.enabled = true;
			ai.CaughtPlayer = false;
			EF2.InWater = false;
			ai.ChooseWaypoint();
			ai.Anim.GetComponent<EnemyFootstep>().CurrentGround = 1f;
			ai.AtCams = false;
			ai.AtRadio = false;
		}
		// Grandpa naps in one of the bedrooms or on the couch, his shotgun next to him.
		public void GrandpaySleep(int SpotChoosen)
		{
			Grandpa.SetActive(false);
			Transform bed, gun;
			switch (SpotChoosen)
			{
				case 1: bed = Bedroom1Spot; gun = ShotgunBedSpot_1; break;
				case 2: bed = Bedroom2Spot; gun = ShotgunBedSpot_2; break;
				case 3: bed = Bedroom3Spot; gun = ShotgunBedSpot_3; break;
				case 4: bed = CouchSpot; gun = ShotgunCouchSpot; break;
				default: GrandpaBed.SetActive(true); return;
			}
			GrandpaBed.transform.position = bed.position;
			GrandpaBed.transform.rotation = bed.rotation;
			ShotgunGrandpaBed.transform.position = gun.position;
			ShotgunGrandpaBed.transform.rotation = gun.rotation;
			GrandpaBed.SetActive(true);
		}
		public void SlendrinaSpawn()
		{
			if (PlayerPrefs.GetInt("SlendrinaEnemy") != 1) return;
			Slendrina.SetActive(true);
			Slendrina.transform.position = SlendrinaStartPos.position;
			Slendrina.GetComponent<AI_Slendrina>().EnemySpawn();
		}
}
