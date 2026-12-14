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
using com.ootii.Actors.BoneControllers;

// Ported from Annotated-Pseudocode/AI_Nos.c (Granny 2 Enhanced, IL2CPP x64).
public partial class AI_Nos
{
		public AI_Nos()
		{
			Walk_Speed = 3f; Run_Speed = 5f; Walk_Anim = 1.1f; Run_Anim = 1.2f; TimerMaxNewNav = 5f; DistanceFromNav = 2f;
			DistanceFromNoisy = 3f; distanceCatchPlayer = 2f; MaxSearch = 5f; LongRangeMaxTimer = 4f;
		}
		private void Start()
		{
			Agent.enabled = true;
			// Flight speed, wing-beat speed and how long the scream beam takes to knock the player down, by difficulty.
			switch (PlayerPrefs.GetInt("Diff"))
			{
				case 0: Run_Speed = 3.5f; Run_Anim = 1.75f; NA.timerSlowMax = 2.5f; break;
				case 1: Run_Speed = 5.4f; Run_Anim = 2.1f; NA.timerSlowMax = 2f; break;
				case 2: Run_Speed = 6f; Run_Anim = 2.4f; NA.timerSlowMax = 1.5f; break;
				case 3: Run_Speed = 9.2f; Run_Anim = 2.8f; NA.timerSlowMax = 1f; break;
				case 4: Run_Speed = 11f; Run_Anim = 3.5f; NA.timerSlowMax = .5f; break;
			}
			int run = UnityEngine.Random.Range(0, 2);
			if (run == 0) CurrentTarget = Run1.position;
			else if (run == 1) CurrentTarget = Run2.position;
			RunningToPoint = true;
			Eyes.enabled = true;
			breathingAudio.volume = 1f;
		}
		// The exported ootii.dll has no working LookAtMotor; the restored BoneLookFallback turns the head instead.
		private void SetLookTarget(Transform target)
		{
			var look = BC.GetMotor<com.ootii.Actors.BoneControllers.LookAtMotor>();
			if (look != null) look.TargetTransform = target;
			else BoneLookFallback.SetTarget(BC, target);
		}
		private bool Stationary { get { return Agent.velocity == Vector3.zero; } }
		private float nextNoiseScanTime;
		private void FlyAnim(float speed)
		{
			Anim.CrossFade(Fly.name);
			Anim[Fly.name].speed = speed;
		}
		// The Nos, the bat creature of the cavern. It sleeps at its first waypoint, flies its waypoints, follows its noise
		// objects, chases the player it sees (screaming a slowing beam at long range) and knocks them down when it catches them.
		private void Update()
		{
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			if (PlayerClose && !IsHit && !IsKilling && !Eyes.PlayerStatus.HidingFromMom && !IsSleeping)
			{
				if (!IsChasing) ChaseAction();
				else if (Eyes.Seeing) CaughtPlayer();
			}
			SetLookTarget(PlayerHead);
			if (NoiseObjectPresence == null && Time.time >= nextNoiseScanTime)
			{
				NoiseObjectPresence = GameObject.FindGameObjectWithTag("noiseobject_nos");
				nextNoiseScanTime = Time.time + .1f;
			}
			GameObject noise = NoiseObjectPresence;
			bool longRangeCheck = true;
			if (noise && !IsChasing && !IsAngry)
			{
				if (!IsHit)
				{
					if (!IsKilling && !IsSleeping)
					{
						if (!IsFollowingSound && !alertedAudio.isPlaying) alertedAudio.Play();
						IsFollowingSound = true; IsSearching = false;
						IsWalking = false; IsIdle = false;
						RunningToPoint = false;
						SearchTimer = 0;
						TimerChoosing = 0;
						NoiseObjectPresence = noise;
					}
				}
				else longRangeCheck = false;
			}
			if (longRangeCheck && !IsHit && !LongRangeAttacking && Eyes.Seeing && IsChasing && !falling.isLanding && !falling.isFalling && !PS.HidingUnderThings)
			{
				LongRangeTimer += Time.deltaTime;
				if (LongRangeMaxTimer <= LongRangeTimer)
				{
					LongRangeTimer = 0;
					LongRangeAttacking = true;
					StartCoroutine(LongAttacking());
					Anim.CrossFade(Scream.name);
				}
			}

			if (!PlayerCaught)
			{
				if (IsHit)
				{
					BC.enabled = false;
					Agent.speed = 0;
					ScreenEffects.NormalSee = false;
					TimerChoosing = 0;
					IsSleeping = false;
				}
				else if (IsAngry)
				{
					IsFollowingSound = false; IsSearching = false;
					IsSleeping = false;
					ChaseAction();
					if (IsChasing)
					{
						BC.enabled = true;
						if (Eyes.ScreamSee.activeSelf) BG.OtherHunting = true;
						ScreenEffects.NormalSee = true;
						TimerChoosing = 0;
						if (Stationary)
						{
							if (!LongRangeAttacking) Anim.CrossFade(Idle.name);
							if (!Eyes.ScreamSee.activeSelf && !Eyes.PlayerStatus.HidingFromMom)
							{
								Vector3 to = Player.position - transform.position;
								transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * 15f);
							}
						}
						else if (!LongRangeAttacking) FlyAnim(Run_Anim);
						Agent.speed = LongRangeAttacking ? 0f : Run_Speed;
						Agent.SetDestination(Player.position);
					}
				}
				else if (IsChasing)
				{
					IsFollowingSound = false; IsSearching = false;
					IsSleeping = false;
					if (Eyes.ScreamSee.activeSelf)
					{
						BC.enabled = true;
						BG.OtherHunting = BG.InCavern;
					}
					ScreenEffects.NormalSee = true;
					TimerChoosing = 0;
					if (Stationary)
					{
						if (!LongRangeAttacking) Anim.CrossFade(Idle.name);
						LookAtThings(Player.gameObject, 10f);
					}
					else if (!LongRangeAttacking) FlyAnim(Run_Anim);
					Agent.speed = LongRangeAttacking ? 0f : Run_Speed;
					if (!Eyes.PlayerStatus.HidingFromMom) Agent.SetDestination(Player.position);
					MurderNoiseObjs();
				}
				else if (IsSearching)
				{
					Agent.speed = 0;
					IsSleeping = false;
					if (Stationary)
					{
						SearchTimer += Time.deltaTime;
						Anim.CrossFade(Idle.name);
						if (MaxSearch <= SearchTimer)
						{
							SearchTimer = 0;
							IsSearching = false;
							laughAudio.Play();
							ChooseWaypoint();
						}
						LookAtThings(transform.gameObject, 10f);
					}
				}
				else if (IsFollowingSound)
				{
					IsWalking = false; IsIdle = false;
					IsSearching = false; IsSleeping = false;
					RunningToPoint = false;
					if (NoiseObjectPresence != null) CurrentTarget = NoiseObjectPresence.transform.position;
					Agent.SetDestination(CurrentTarget);
					FlyAnim(Run_Anim);
					Agent.speed = Run_Speed;
					if (Vector3.Distance(transform.position, Agent.destination) <= DistanceFromNoisy)
					{
						IsFollowingSound = false; IsSearching = true;
						if (NoiseObjectPresence != null) MurderNoiseObjs();
					}
				}
				else if (IsIdle)
				{
					TimerChoosing += Time.deltaTime;
					if (CurrentWaypoint == 0)
					{
						// Its first waypoint is the sleeping spot: it sleeps, wakes up at 15 s and moves on at 16.5 s.
						IsSleeping = true;
						if (TimerChoosing >= 15f)
						{
							Anim.CrossFade(WakeUp.name);
							wakeUpAudio.Play();
							IsSleeping = false;
							MurderNoiseObjs();
						}
						else if (IsSleeping) Anim.CrossFade(Sleep.name);
						if (TimerChoosing >= 16.5f) { TimerChoosing = 0; ChooseWaypoint(); }
					}
					else
					{
						IsSleeping = false;
						Anim.CrossFade(Idle.name);
						if (TimerMaxNewNav <= TimerChoosing) { TimerChoosing = 0; ChooseWaypoint(); }
					}
				}
				else if (RunningToPoint)
				{
					Agent.speed = 20f;
					IsSleeping = false;
					Anim.Play(Fly.name);
					Anim[Fly.name].speed = 3.5f;
					Agent.SetDestination(CurrentTarget);
					if (Vector3.Distance(transform.position, CurrentTarget) <= DistanceFromNav) { RunningToPoint = false; IsIdle = true; }
				}
				else if (IsWalking)
				{
					Agent.speed = Walk_Speed;
					IsSleeping = false;
					FlyAnim(Walk_Anim);
					Agent.SetDestination(CurrentTarget);
					if (Vector3.Distance(transform.position, CurrentTarget) <= DistanceFromNav) { IsWalking = false; IsIdle = true; }
				}
			}

			float d = Vector3.Distance(transform.position, Player.position);
			if (d <= distanceCatchPlayer && IsChasing && !PlayerCaught && !PS.Killed && !LongRangeAttacking && !falling.isLanding && !falling.isFalling
				&& !PS.HidingUnderThings && Eyes.Seeing && !IsHit)
			{
				Agent.speed = 0;
				Agent.enabled = false;
				PlayerCaught = true;
				PS.NosCaughtYou();
				MurderNoiseObjs();
				BC.enabled = false;
				BG.OtherHunting = false;
				ScreenEffects.NormalSee = false;
				IsSleeping = false;
				AI_Granny granny = PS.Granny.GetComponent<AI_Granny>();
				if (granny) granny.StopAI();
				AI_Grandpa grandpa = PS.Grandpa.GetComponent<AI_Grandpa>();
				if (grandpa) grandpa.StopAI();
				Anim.CrossFade(Attack.name);
				StartCoroutine(SmackTimer());
			}
			if (PlayerCaught)
			{
				Vector3 to = Player.position - transform.position;
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * 15f);
				if (PS.Killed) Anim.CrossFade(Idle.name);
			}
			// Its sounds are only heard inside the cavern; sleeping swaps the breathing for snoring.
			float volume = BG.InCavern ? 1f : 0f;
			breathingAudio.volume = volume;
			sleepingAudio.volume = volume;
			screamingAudio.volume = volume;
			laughAudio.volume = volume;
			hurtAudio.volume = volume;
			wakeUpAudio.volume = volume;
			alertedAudio.volume = volume;
			sleepingAudio.gameObject.SetActive(IsSleeping);
			breathingAudio.gameObject.SetActive(!IsSleeping);
			Agent.stoppingDistance = .3f;
		}
		public void CaughtPlayer()
		{
			BC.enabled = true;
			BG.HouseMusic.gameObject.SetActive(false);
			BG.OtherHunting = false;
			Eyes.ScreamSee.GetComponent<AudioSource>().Stop();
			IsKilling = true;
			PlayerClose = false;
			StartCoroutine(ResetEntireThing());
		}
		private IEnumerator SmackTimer()
		{
			yield return new WaitForSeconds(.4f);
			HitSound.Play();
			PS.KnockDeath();
			yield return new WaitForSeconds(.3f);
			yield return new WaitForSeconds(8f);
			Agent.enabled = true;
			PlayerCaught = false;
			ChooseWaypoint();
		}
		private IEnumerator ResetEntireThing()
		{
			yield return new WaitForSeconds(19f);
			IsKilling = false;
			IsChasing = false;
			BC.enabled = false;
			ScreenEffects.NormalSee = false;
			BG.OtherHunting = false;
			Eyes.IsChasing = false;
			Eyes.ScreamSee.SetActive(false);
			ChooseWaypoint();
			IsWalking = true; IsIdle = false;
			RunningToPoint = false;
			IsSearching = false;
		}
		// Shot or tasered: it is stunned for its hurt animation.
		public void HitNos()
		{
			if (IsKilling || PlayerCaught || IsHit) return;
			IsChasing = false; IsWalking = false; IsIdle = false; IsHit = true;
			IsSearching = false; IsSleeping = false;
			IsFollowingSound = false;
			screamingAudio.Stop();
			aggroAudio.Stop();
			LongRangeAttacking = false;
			Eyes.ScreamSee.GetComponent<AudioSource>().Stop();
			hurtAudio.Play();
			RunningToPoint = false;
			Anim.CrossFade(Hurt.name);
			StopAllCoroutines();
			StartCoroutine(NosHit());
		}
		private IEnumerator NosHit()
		{
			yield return new WaitForSeconds(Anim[Hurt.name].length);
			IsHit = false;
			if (BG.InCavern)
			{
				if (!PlayerClose) { ChaseAction(); yield break; }
				if (!IsKilling && BG.InCavern && !Eyes.PlayerStatus.HidingFromMom) CaughtPlayer();
				yield break;
			}
			IsChasing = false;
			BC.enabled = false;
			ScreenEffects.NormalSee = false;
			BG.OtherHunting = false;
			Eyes.IsChasing = false;
			Eyes.ScreamSee.SetActive(false);
			ChooseWaypoint();
		}
		public void ChaseAction()
		{
			if (IsHit || IsKilling) return;
			IsChasing = true; IsWalking = false;
			IsIdle = false;
			RunningToPoint = false;
			Agent.SetDestination(Player.position);
		}
		public void StopChase()
		{
			if (IsKilling) return;
			IsChasing = false;
			BC.enabled = false;
			ScreenEffects.NormalSee = false;
			BG.OtherHunting = false;
			Eyes.IsChasing = false;
			Eyes.ScreamSee.SetActive(false);
			ChooseWaypoint();
			IsWalking = true; IsIdle = false;
			RunningToPoint = false;
		}
		public void LookAtThings(GameObject ThatThing, float RotateSpeed)
		{
			Vector3 to = ThatThing.transform.position - transform.position;
			to.y = 0;
			if (to == Vector3.zero) return;
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * RotateSpeed);
		}
		public void ChooseWaypoint()
		{
			int pick;
			do { pick = UnityEngine.Random.Range(0, Waypoints.Count); WaypointNumb = pick; } while (pick == CurrentWaypoint);
			CurrentWaypoint = pick;
			CurrentTarget = Waypoints[pick].position;
			IsWalking = true; IsIdle = false;
		}
		public void MurderNoiseObjs()
		{
			foreach (GameObject noise in GameObject.FindGameObjectsWithTag("noiseobject_nos"))
				if (noise != gameObject) Destroy(noise);
		}
		public void ResetCertainTimer()
		{
			SearchTimer = 0;
			TimerChoosing = 0;
		}
		private IEnumerator LongAttacking()
		{
			AnimationState scream = Anim[Scream.name];
			yield return new WaitForSeconds(scream.length / scream.speed);
			LongRangeAttacking = false;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerClose = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerClose = false;
		}
}
