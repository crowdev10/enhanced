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

// Ported from Annotated-Pseudocode/AI_Baby.c (Granny 2 Enhanced, IL2CPP x64).
public partial class AI_Baby
{
		public AI_Baby() { lPointWay = -1; achievementName = "EX_Baby"; }
		private void Start()
		{
			transform.position = SpawnStart.position;
			transform.rotation = SpawnStart.rotation;
			Agent.enabled = true;
			Neutral = true;
			ChooseWaypoint();
			StartCoroutine(SFXOnTrack());
			Head.material.color = StartSlendrinaBody;
			Hair.material.color = StartSlendrinaHair;
		}
		private void FaceFlat(Vector3 target)
		{
			Vector3 to = target - transform.position; to.y = 0;
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * 10f);
		}
		// The baby in the backyard: wanders between its spots (and sometimes rings the bell, which calls Granny), chases
		// and bites the player inside its area, and runs to eat meat put on its plate (feeding it 20 times on Extreme
		// gives EX_Baby). Once killed, Slendrina's head appears over it.
		private void Update()
		{
			if (!Killed)
			{
				if (Agent.velocity == Vector3.zero)
				{
					if (!MeatExistent.activeSelf) { if (!IsBiting) Anim.CrossFade(Idle.name); }
					else
					{
						Anim.CrossFade(Eat.name);
						FaceFlat(MeatExistent.transform.position);
					}
					if (Chasing && !IsBiting)
					{
						Anim.CrossFade(Idle.name);
						FaceFlat(Player.transform.position);
					}
				}
				else if (!IsBiting) Anim.CrossFade(Walk.name);

				FallingHolder falling = Player.GetComponent<FallingHolder>();
				MobileFPS fps = Player.GetComponent<MobileFPS>();
				if (MeatExistent.activeSelf)
				{
					Agent.SetDestination(PlateRunPoint.position);
					Agent.speed = RunSpeed;
					Neutral = false;
					Chasing = false;
					Agent.isStopped = false;
					if (Vector3.Distance(transform.position, Agent.destination) <= DistanceStop && Agent.velocity == Vector3.zero && !Devouring)
					{
						Devouring = true;
						Eating.Play();
						StartCoroutine(EatingProcess());
						if (timesFed == 19f)
						{
							if (PlayerPrefs.GetInt("Diff") == 3) PlayerPrefs.SetInt("EX_Baby", 1);
							timesFed = 0;
						}
						else timesFed += 1f;
					}
				}
				else if (Neutral)
				{
					Agent.speed = WalkSpeed;
					Agent.isStopped = false;
					if (Vector3.Distance(transform.position, Agent.destination) > DistanceStop || Agent.velocity != Vector3.zero) TimerIdle = 0;
					else
					{
						TimerIdle += Time.deltaTime;
						if (WaypointNumb == 2 && Player.activeSelf && Vector3.Distance(transform.position, RingBell.position) <= 1.7f && !CalledGranny)
						{
							// The baby rings the bell: the clock noise calls Granny over.
							CalledGranny = true;
							CS.DisturbClock();
							TimerIdle = 0;
							if (!Killed)
							{
								Agent.SetDestination(OutsideHome.position);
								WaypointNumb = 3;
								lPointWay = 3;
							}
							TimerMaxIdle = 15f;
							StartCoroutine(RegainHunger());
						}
						if (TimerMaxIdle <= TimerIdle) { TimerIdle = 0; ChooseWaypoint(); }
					}
					if (BA.PlayerPresent && !falling.isLanding && fps.isAllowedToMove && !PS.Killed && !Chasing)
					{
						Neutral = false;
						Chasing = true;
						Aggro.Play();
					}
				}
				else if (Chasing)
				{
					if (falling.isLanding && !fps.isAllowedToMove && PS.Killed) { Chasing = false; ChooseWaypoint(); }
					WaypointNumb = 3;
					TimerIdle = 0;
					Agent.speed = RunSpeed;
					if (!BA.PlayerPresent)
					{
						TimerChase += Time.deltaTime;
						if (MaxTimerChase <= TimerChase) { TimerChase = 0; Neutral = true; Chasing = false; ChooseWaypoint(); }
					}
					else
					{
						TimerChase = 0;
						Agent.SetDestination(Player.transform.position);
					}
					float d = Vector3.Distance(transform.position, Player.transform.position);
					bool canReach = d <= 2.6f && !IsBiting && !falling.isLanding && fps.isAllowedToMove && !PS.Killed;
					if (canReach && !meatHand.activeSelf)
					{
						Chasing = false;
						IsBiting = true;
						Agent.isStopped = true;
						BitePlayer.Play();
						falling.HandleLanding(true);
						FS.TurnItOn();
						Anim.CrossFade(Attack.name, .3f);
						StartCoroutine(HurtPlayerProcess());
					}
					else if (canReach) Agent.isStopped = true;   // holding meat keeps it at bay
					else Agent.isStopped = false;
				}
			}
			else
			{
				Head.material.color = StartSlendrinaBody;
				Hair.material.color = StartSlendrinaHair;
				HeadSlendrina.transform.LookAt(Pl_Head.transform.position);
				if (!SlendrinaFades)
				{
					StartSlendrinaBody.a -= Time.deltaTime * FadingSpeed;
					StartSlendrinaHair.a -= Time.deltaTime * FadingSpeed;
				}
				else
				{
					if (StartSlendrinaBody.a <= .35f) StartSlendrinaBody.a += Time.deltaTime * FadingSpeed;
					if (StartSlendrinaHair.a <= .25f) StartSlendrinaHair.a += Time.deltaTime * FadingSpeed;
				}
				StartSlendrinaBody.a = Mathf.Clamp01(StartSlendrinaBody.a);
				StartSlendrinaHair.a = Mathf.Clamp01(StartSlendrinaHair.a);
			}
			if (!MeatExistent.activeSelf) { PuzzlePlate.enabled = true; PuzzlePlate.performedAction = false; }
			else PuzzlePlate.enabled = false;
			LoopBreath.volume = BGM.InCavern ? 0f : 1f;
		}
		public void UnaliveBaby(AnimationClip Clip)
		{
			Killed = true;
			Anim.CrossFade(Clip.name);
			if (Clip.name == DeadShot.name) BloodSplat.SetActive(true);
			// Killing the baby makes the other enemies permanently angry.
			if (EC.Granny.activeSelf && PlayerPrefs.GetInt("Granny") == 1) TH.AlwaysAngry1 = true;
			if (EC.Grandpa.activeSelf && PlayerPrefs.GetInt("Grandpa") == 1) TH.AlwaysAngry2 = true;
			Agent.isStopped = true;
			Agent.enabled = false;
			LoopBreath.Stop();
			Aggro.Stop();
			DieRoar.Play();
			Eating.Stop();
			BitePlayer.Stop();
			foreach (Collider c in CollidersBody) c.enabled = false;
			StartCoroutine(DeathTour());
			StartCoroutine(WipeOutSlendrina());
			if (EC.NosBat.activeSelf && EC.NosBat.GetComponent<AI_Nos>().enabled) TH.AlwaysAngryNos = true;
			E.UsedWPOnce = true;
		}
		private IEnumerator DeathTour()
		{
			yield return new WaitForSeconds(2f);
			HeadSlendrina.SetActive(true);
			SlendrinaFades = true;
			yield return new WaitForSeconds(20f);
			SlendrinaFades = false;
			yield return new WaitForSeconds(11f);
			HeadSlendrina.SetActive(false);
		}
		private IEnumerator EatingProcess()
		{
			yield return new WaitForSeconds(FinishMealTimer);
			if (Killed) yield break;
			MeatExistent.SetActive(false);
			Eating.Stop();
			Devouring = false;
			WaypointNumb = 0;
			Neutral = true;
			ChooseWaypoint();
		}
		private IEnumerator HurtPlayerProcess()
		{
			yield return new WaitForSeconds(1.5f);
			if (Killed) yield break;
			IsBiting = false;
			Neutral = true;
			Agent.isStopped = false;
			WaypointNumb = 0;
			ChooseWaypoint();
		}
		private IEnumerator RegainHunger()
		{
			yield return new WaitForSeconds(30f);
			CalledGranny = false;
		}
		private IEnumerator SFXOnTrack()
		{
			Aggro.Stop();
			DieRoar.Stop();
			BitePlayer.Stop();
			Eating.Stop();
			yield return new WaitForSeconds(.2f);
			Aggro.volume = 1f;
			DieRoar.volume = 1f;
			BitePlayer.volume = 1f;
			Eating.volume = 1f;
		}
		public void ChooseWaypointDirect()
		{
			if (Killed) return;
			Agent.SetDestination(OutsideHome.position);
			WaypointNumb = 3;
			lPointWay = 3;
		}
		// Picks a different spot than last time: the two far spots, outside its home, or (if the bell may be rung) the bell.
		public void ChooseWaypoint()
		{
			if (Killed) return;
			int pick;
			do { pick = UnityEngine.Random.Range(0, 4); WaypointNumb = pick; } while (pick == lPointWay);
			if (pick == 1)
			{
				Agent.SetDestination(DistantP2.position);
				WaypointNumb = 1; lPointWay = 1;
			}
			else if (pick == 3)
			{
				Agent.SetDestination(OutsideHome.position);
				lPointWay = WaypointNumb;
			}
			else if (pick == 2 && (Player.activeSelf || !CalledGranny) && UnityEngine.Random.Range(0, 3) == 1)
			{
				Agent.SetDestination(RingBell.position);
				WaypointNumb = 2; lPointWay = 2;
			}
			else
			{
				Agent.SetDestination(DistantP1.position);
				WaypointNumb = 0; lPointWay = 0;
			}
			TimerMaxIdle = 7f;
		}
		// The player opens the closed backyard door near the baby.
		public void BackyardDoor()
		{
			if (Killed) return;
			Animated door = BYDoor.GetComponent<Animated>();
			if (!door.Closed || door.AnimatedObject.isPlaying) return;
			door.OpeningClosingAttempts();
		}
		private IEnumerator WipeOutSlendrina()
		{
			if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
			{
				Slendrina.DisappearLogic();
				Slendrina.TimerTeleport = -50f;
			}
			yield return new WaitForSeconds(2f);
			Slendrina.gameObject.transform.parent.gameObject.SetActive(false);
		}
}
