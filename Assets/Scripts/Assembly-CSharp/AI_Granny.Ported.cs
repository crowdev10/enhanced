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

// Ported from Annotated-Pseudocode/AI_Granny.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class AI_Granny
{
		public AI_Granny()
		{
			DistanceJumpscare = 1.5f; Walk_Speed = 3f; Run_Speed = 5f; Walk_Anim = 1.1f; Run_Anim = 1.2f; TimerMaxShoot = 3f;
			TimerMaxNoise = .1f; TimerMaxNewNav = 5f; MaxSearch = 5f; DistanceFromNav = 2f; DistanceFromPlayer = 1.5f;
			DoorDistance = 4f; TimerMaxDoor = 2f; NoiseObjectTag = "noiseobject"; TrapPregnant = true;
			TimerMaxTrap = 2f; TimerAfterSearchTrapMax = 6f; MaxTraps = 5f; DistanceRayPL = 6f; MaxBedCaughtTimer = 2.5f;
		}
		private void Start()
		{
			switch (PlayerPrefs.GetInt("Diff"))
			{
				case 0: Run_Speed = 2.5f; Run_Anim = 1.25f; TimerMaxShoot = 2f; break;
				case 1: Run_Speed = 3.8f; Run_Anim = 1.9f; TimerMaxShoot = 1.5f; break;
				case 2: Run_Speed = 5f; Run_Anim = 2.5f; TimerMaxShoot = 1f; break;
				case 3: Run_Speed = 8.5f; Run_Anim = 4.25f; TimerMaxShoot = .6f; break;
				case 4: Run_Speed = 10.5f; Run_Anim = 5f; DistanceJumpscare = 3.5f; TimerMaxShoot = .2f; break;
			}
			// Grenades replace her bat.
			if (PlayerPrefs.GetInt("GrannyWP") == 1)
			{
				NormalWeapon.SetActive(false);
				EquippedWP = true;
				RGBat.enabled = false;
			}
		}
		// The exported ootii.dll has no working LookAtMotor; the restored BoneLookFallback turns the head instead.
		private void SetLookTarget(Transform target)
		{
			var look = BC.GetMotor<LookAtMotor>();
			if (look != null) look.TargetTransform = target;
			else BoneLookFallback.SetTarget(BC, target);
		}
		private const float Still = 1e-10f;
		private bool Stationary { get { return Agent.velocity.sqrMagnitude < Still; } }
		private void FixedUpdate()
		{
			// Up close with a clear line to the player: chase.
			RayCheckP.LookAt(Player.position);
			Vector3 rayDir = RayCheckP.TransformDirection(Vector3.forward);
			UnityEngine.Debug.DrawRay(RayCheckP.transform.position, rayDir * DistanceRayPL, Color.red);
			RaycastHit playerHit;
			PlayerTouchedRay = Physics.Raycast(RayCheckP.position, rayDir, out playerHit, DistanceRayPL, LayerExP) && playerHit.collider.CompareTag("Player");
			if (PlayerClose && PlayerTouchedRay && !IsChasing && !PlayerStatus.HidingFromHouseEnemy) ChaseAction();
			var falling = Player.GetComponent<FallingHolder>();
			if (!CaughtPlayer && !IsDying)
			{
				CheckDoors();
				traps = GameObject.FindGameObjectsWithTag("BearTrapActivated");
				SetLookTarget(PlayerHead.transform);
				// Noises pull her over.
				var noise = GameObject.FindGameObjectWithTag(NoiseObjectTag);
				if (noise && !IsChasing && !IsAngry && !IsDying)
				{
					IsFollowingSound = true;
					IsWalking = false;
					IsIdle = false;
					IsSearching = false;
					ResetCertainTimer();
					NoiseObj = noise;
				}
				// After a search she lays a bear trap.
				if (NeedsToBirthTrap)
				{
					TimerAfterSearchTrap += Time.deltaTime;
					if (TimerAfterSearchTrap >= TimerAfterSearchTrapMax) { PlacingTrap = true; NeedsToBirthTrap = false; TimerAfterSearchTrap = 0; }
				}
				else TimerAfterSearchTrap = 0;
				if (PlacingTrap)
				{
					TimerDropTrap += Time.deltaTime;
					if (TimerDropTrap >= TimerMaxTrap)
					{
						Instantiate(PlayerPrefs.GetInt("Textures") == 1 ? BearTrapNM : BearTrap, PointTrap.position, PointTrap.rotation);
						PlacingTrap = false;
						TimerDropTrap = 0;
					}
				}
				else TimerDropTrap = 0;
				if (IsAngry && !IsChasing) ChaseAction();
				FootstepS.volume = PlacingTrap || IsOpeningDoor ? FootstepS.volume - Time.deltaTime * 1.5f : 1f;
				// Grenade Granny throws grenades while she can see the player.
				if (EquippedWP && !Throwing && EnemyVision.Seeing && IsChasing && !falling.isLanding && !falling.isFalling && !PlayerStatus.HidingUnderThings)
				{
					TimerShoot += Time.deltaTime;
					if (TimerShoot >= TimerMaxShoot)
					{
						TimerShoot = 0;
						Throwing = true;
						StartCoroutine(GrenadeThrowing());
					}
				}
				UpdateState();
				UpdateAnimation();
				// Close enough: she grabs the player.
				if (Vector3.Distance(transform.position, Player.position) <= DistanceJumpscare && IsChasing && !Ally.CaughtPlayer && !Throwing
				    && !WJ.IsJumping && !falling.isLanding && !falling.isFalling && !PlayerStatus.HidingUnderThings && EnemyVision.Seeing
				    && !PlayerStatus.InBed1 && !PlayerStatus.InBed2 && !PlayerStatus.InBed3 && !PlayerStatus.InBed4 && !PlayerStatus.InBed5)
				{
					Agent.speed = 0;
					Agent.enabled = false;
					CaughtPlayer = true;
					PlayerStatus.GrannyCaughtYou();
					MurderNoiseObjs();
					BC.enabled = false;
					MusicBG.GrannyHunting = false;
					ScreenEffects.NormalSee = false;
					JumpscareHit.Play();
					if (PlayerPrefs.GetInt("Textures") == 1) JumpscareHitNM.Play();
					if (Ally.gameObject.activeSelf) Ally.StopAI();
					Anim.CrossFade(JumpscarePlayer.name);
					StartCoroutine(SmackTimer());
					AtDishes = false;
					AtPiano = false;
				}
			}
			if (CaughtPlayer) LookAtThings(BedTarget().gameObject, 15f);
			DishesDone.SetActive(AtDishes);
			PianoSing.SetActive(AtPiano);
		}
		private Transform BedTarget()
		{
			if (PlayerStatus.InBed1) return BedCam1;
			if (PlayerStatus.InBed2) return BedCam2;
			if (PlayerStatus.InBed3) return BedCam3;
			if (PlayerStatus.InBed4) return BedCam4;
			if (PlayerStatus.InBed5) return BedCam5;
			return Player;
		}
		// The door ray: closed doors open (Granny waits 2 s), locked ones are rattled (the security room door is forced
		// after three rattles), and the bedroom, backyard, washroom and locker doors open on their own rules.
		private void CheckDoors()
		{
			RaycastHit hit;
			Vector3 dir = OpenDoorRay.TransformDirection(Vector3.forward);
			UnityEngine.Debug.DrawRay(OpenDoorRay.transform.position, dir * DoorDistance, Color.yellow);
			if (!Physics.Raycast(OpenDoorRay.position, dir, out hit, DoorDistance, LayerEx))
			{
				TimerDoorOpening = 0;
				LockedDoorAttempts = 0;
				IsOpeningDoor = false;
				Agent.isStopped = false;
				return;
			}
			string name = hit.collider.gameObject.name;
			DoorLogic door = hit.collider.GetComponent<DoorLogic>();
			if (name != "DoorHouseSecurity" && door && door.Closed && !door.Locked)
			{
				IsOpeningDoor = true;
				TimerMaxDoor = 2f;
				LockedDoorAttempts = 0;
				TimerDoorOpening += Time.deltaTime;
				if (TimerDoorOpening >= TimerMaxDoor) { door.OpeningClosingAttempts(); TimerDoorOpening = 0; }
				return;
			}
			if (name != "DoorHouseSecurity" && door && door.Locked && !IsSearching)
			{
				TimerDoorOpening += Time.deltaTime;
				LockedDoorAttempts = 0;
				IsOpeningDoor = IsFollowingSound;
				Agent.isStopped = IsFollowingSound;
				if (!door.AnimatedObject.isPlaying) door.OpeningClosingAttempts();
				return;
			}
			if (name == "DoorHouseSecurity" && door && door.Locked)
			{
				IsOpeningDoor = true;
				TimerMaxDoor = 2f;
				TimerDoorOpening += Time.deltaTime;
				if (TimerDoorOpening > .8f && LockedDoorAttempts == 0) LockedDoorAttempts = 1;
				else if (TimerDoorOpening > 1.6f && LockedDoorAttempts == 1) LockedDoorAttempts = 2;
				else if (TimerDoorOpening > 2.4f && LockedDoorAttempts == 2) LockedDoorAttempts = 3;
				else if (TimerDoorOpening > 4.3f && LockedDoorAttempts == 3) { LockedDoorAttempts = 0; door.EnemyOpeningFromLockState(); return; }
				else return;
				door.OpeningClosingAttempts();
				return;
			}
			Animated animated = hit.collider.GetComponent<Animated>();
			bool open = false;
			float speed = 1f;
			if (animated)
			{
				if (name == "DoorBedroomAttach" && animated.Closed && !animated.Locked) open = true;
				else if (name == "BackyardDoorBaby" && animated.Closed) open = true;
				else if (name == "DoorsWashin" && animated.Closed && !animated.AnimatedObject.isPlaying) { open = true; speed = 2f; }
				else if (name == "HideLockerDoor" && animated.Closed && CanOpenClosets) open = true;
			}
			if (open)
			{
				IsOpeningDoor = true;
				TimerMaxDoor = 1f;
				LockedDoorAttempts = 0;
				TimerDoorOpening += Time.deltaTime * speed;
				Agent.isStopped = true;
				if (TimerDoorOpening < TimerMaxDoor) return;
				animated.OpeningClosingAttempts();
				TimerDoorOpening = 0;
				return;
			}
			Agent.isStopped = name == "HideLockerDoor" && animated && animated.Closed && IsChasing;
			IsOpeningDoor = false;
			TimerDoorOpening = 0;
		}
		private void UpdateState()
		{
			if (IsChasing && !CaughtPlayer)
			{
				ScreenEffects.NormalSee = true;
				CurrentTarget = PlayerSpot.transform.position;
				if (EnemyVision.IsChasing)
				{
					MusicBG.GrannyHunting = true;
					BC.enabled = !Throwing;
				}
				IsWalking = false;
				IsIdle = false;
				IsFollowingSound = false;
				Agent.SetDestination(PlayerStatus.HidingUnderThings ? PlayerPos : CurrentTarget);
				// Lost the player at the spot they hid: give up looking soon.
				if (UnSeenPlayer && !IsAngry && !EnemyVision.PlayerSpotted && Stationary && !IsOpeningDoor
				    && Vector3.Distance(transform.position, Agent.destination) <= (Agent.isStopped ? 5f : 2.5f))
					EnemyVision.TimerStopVision = 100f;
				if (!EnemyVision.PlayerSpotted && !IsAngry) TimerBedCaught = 0;
				else if (Stationary && Vector3.Distance(transform.position, Player.position) <= 2.5f
				         && (PlayerStatus.InBed1 || PlayerStatus.InBed2 || PlayerStatus.InBed3 || PlayerStatus.InBed4 || PlayerStatus.InBed5))
				{
					// Hiding under the bed doesn't work if she saw it.
					TimerBedCaught += Time.deltaTime;
					if (TimerBedCaught >= MaxBedCaughtTimer && !Ally.CaughtPlayer)
					{
						IsChasing = false;
						TimerBedCaught = 0;
						Agent.baseOffset = 0;
						BC.enabled = false;
						MusicBG.GrannyHunting = false;
						ScreenEffects.NormalSee = false;
						PlayerStatus.GrannyCaughtYouBed();
						JumpscareBed.Play();
						Anim.Play(UnderBed.name);
						CaughtPlayer = true;
						if (Ally.gameObject.activeSelf) Ally.StopAI();
					}
				}
				Agent.speed = !IsOpeningDoor && !Throwing ? Run_Speed : 0;
				MurderNoiseObjs();
				TimerNearNoise = 0;
				AtDishes = false;
				AtPiano = false;
			}
			else if (IsIdle && !IsAngry && !CaughtPlayer)
			{
				TimerChoosing += Time.deltaTime;
				Anim.CrossFade(Idle.name);
				if (TimerChoosing < TimerMaxNewNav) return;
				TimerChoosing = 0;
				ChooseWaypoint();
				AtDishes = false;
				AtPiano = false;
			}
			else if (IsSearching && !IsAngry && !CaughtPlayer)
			{
				Agent.speed = 0;
				if (Stationary)
				{
					SearchTimer += Time.deltaTime;
					TimerNearNoise = 0;
					Anim.CrossFade(Search.name);
					if (SearchTimer >= MaxSearch)
					{
						SearchTimer = 0;
						IsSearching = false;
						if (TrapPregnant && traps.Length < 5) NeedsToBirthTrap = true;
						Furni.CleanUp();
						SpeakEnemy();
						ChooseWaypoint();
					}
				}
				AtPiano = false;
				AtDishes = false;
			}
			else if (IsFollowingSound && !IsAngry && !CaughtPlayer)
			{
				IsWalking = false;
				if (NoiseObj != null) CurrentTarget = NoiseObj.transform.position;
				Agent.SetDestination(CurrentTarget);
				Agent.speed = IsOpeningDoor ? 0 : Run_Speed;
				if (Vector3.Distance(transform.position, Agent.destination) > DistanceFromNav) TimerNearNoise = 0;
				else
				{
					TimerNearNoise += Time.deltaTime;
					if (TimerNearNoise >= TimerMaxNoise)
					{
						IsFollowingSound = false;
						IsSearching = true;
						if (NoiseObj != null) MurderNoiseObjs();
						TimerNearNoise = 0;
					}
				}
				AtDishes = false;
				AtPiano = false;
			}
			else if (IsWalking)
			{
				if (IsFollowingSound || IsAngry) return;
				Agent.speed = !IsOpeningDoor && !PlacingTrap ? Walk_Speed : 0;
				Anim.CrossFade(WalkAnim.name);
				Anim[WalkAnim.name].speed = Walk_Anim;
				Agent.SetDestination(CurrentTarget);
				if (Vector3.Distance(transform.position, Agent.destination) > DistanceFromNav) return;
				// Her routines: dishes at Nav1, the piano at Nav7 (only with her bat).
				string nav = Waypoints[CurrentWaypoint].gameObject.name;
				if (nav == "Nav1")
				{
					IsWalking = false;
					TimerWashingDishes = 0;
					AtDishes = true;
					transform.position = SP_Dishes.position;
					transform.rotation = SP_Dishes.rotation;
				}
				else if (nav == "Nav7" && PlayerPrefs.GetInt("GrannyWP") == 0)
				{
					IsWalking = false;
					TimerPianoSing = 0;
					AtPiano = true;
					transform.position = SP_Piano.position;
					transform.rotation = SP_Piano.rotation;
				}
				else
				{
					IsWalking = false;
					IsIdle = true;
					AtDishes = false;
					AtPiano = false;
				}
			}
			else if (AtPiano && !IsChasing && !IsFollowingSound && !IsSearching)
			{
				// At the piano: she opens the lid once and plays for TimerMaxPiano seconds.
				Agent.speed = 0;
				Anim.CrossFade(PianoKeyPressing.name);
				if (PianoDoor.name == "PianoClosed")
				{
					PianoDoor.GetComponent<Animation>().Play("pianoOpen");
					PianoDoor.GetComponent<AudioSource>().Play();
					PianoDoor.name = "PianoOpened";
					PianoDoor.GetComponent<Collider>().enabled = false;
				}
				TimerPianoSing += Time.deltaTime;
				if (TimerMaxPiano <= TimerPianoSing) { TimerPianoSing = 0; AtPiano = false; ChooseWaypoint(); }
			}
			else if (AtDishes && !IsChasing && !IsFollowingSound && !IsSearching)
			{
				Agent.speed = 0;
				Anim.CrossFade(WashingDishes.name);
				TimerWashingDishes += Time.deltaTime;
				if (TimerWashingDishes < TimerMaxDishes) return;
				TimerWashingDishes = 0;
				AtDishes = false;
				ChooseWaypoint();
			}
			else if (AtPiano && !IsChasing && !IsFollowingSound && !IsSearching)
			{
				Agent.speed = 0;
				Anim.CrossFade(PianoKeyPressing.name);
				// The first time, she opens the upstairs piano.
				if (PianoDoor.name == "PianoSecondFloorOpenable")
				{
					PianoDoor.GetComponent<Animation>().Play("PianoOpen");
					PianoDoor.GetComponent<AudioSource>().Play();
					PianoDoor.name = "PianoOpened";
					PianoDoor.GetComponent<Interactive>().enabled = false;
				}
				TimerPianoSing += Time.deltaTime;
				if (TimerPianoSing < TimerMaxPiano) return;
				TimerPianoSing = 0;
				AtPiano = false;
				ChooseWaypoint();
			}
		}
		private void UpdateAnimation()
		{
			if (Stationary)
			{
				if (CaughtPlayer || AtDishes || AtPiano) return;
				if (!IsChasing)
				{
					if (!IsIdle && !IsWalking && !IsOpeningDoor && !IsFollowingSound && IsSearching) Anim.CrossFade(Search.name);
					else Anim.CrossFade(Idle.name);
					return;
				}
				if (!Throwing) Anim.CrossFade(Idle.name);
				else LookAtThings(Player.gameObject, 15f);
				if (!IsOpeningDoor && !Throwing) LookAtThings(BedTarget().gameObject, 15f);
				return;
			}
			if (IsWalking && !PlacingTrap)
			{
				Anim.CrossFade(WalkAnim.name);
				Anim[WalkAnim.name].speed = Walk_Anim;
			}
			else if (IsFollowingSound || IsSearching || (IsChasing && !Throwing))
			{
				Anim.CrossFade(WalkAnim.name);
				Anim[WalkAnim.name].speed = Run_Anim;
			}
			else if (IsChasing) LookAtThings(Player.gameObject, 15f);
		}
		// Hit by a taser dart: stunned for 2.5 seconds, then knocked out like any other death.
		public void ShootElectric()
		{
			MurderNoiseObjs();
			TimerNearNoise = 0;
			BC.enabled = false;
			MusicBG.GrannyHunting = false;
			IsChasing = false;
			IsSearching = false;
			ScreenEffects.NormalSee = false;
			CurrentTarget = transform.position;
			Agent.enabled = false;
			Throwing = false;
			IsDying = true;
			Anim.CrossFade(Stunned.name);
			StartCoroutine(StunProcess());
			AtDishes = false;
			AtPiano = false;
		}
		private IEnumerator StunProcess()
		{
			yield return new WaitForSeconds(2.5f);
			EC.GrannyDeath();
		}
		private void Halt()
		{
			MurderNoiseObjs();
			TimerNearNoise = 0;
			BC.enabled = false;
			MusicBG.GrannyHunting = false;
			IsChasing = false;
			IsSearching = false;
			Throwing = false;
			ScreenEffects.NormalSee = false;
			CurrentTarget = transform.position;
		}
		public void DeadDisable()
		{
			Halt();
			EnemyVision.IsChasing = false;
			Agent.enabled = false;
			AtDishes = false;
			AtPiano = false;
			IsDying = true;
		}
		public void StopAI()
		{
			Halt();
			Agent.enabled = false;
			Anim.CrossFade(Idle.name);
			EnemyVision.enabled = false;
			CaughtPlayer = true;
			IsDying = false;
			AtDishes = false;
			AtPiano = false;
		}
		public void ResetAIDecision()
		{
			MurderNoiseObjs();
			Agent.enabled = true;
			TimerNearNoise = 0;
			Anim.CrossFade(Idle.name);
			EnemyVision.enabled = true;
			CaughtPlayer = false;
			IsDying = false;
		}
		// Far from the player she throws a grenade at them; close up she drops it at her own feet.
		private IEnumerator GrenadeThrowing()
		{
			string clip = Vector3.Distance(transform.position, Player.position) <= 5.2f ? "ThrowGrenadeSelf" : "ThrowGrenade";
			Anim.CrossFade(clip);
			yield return new WaitForSeconds(Anim[clip].length / Anim[clip].speed);
			Throwing = false;
		}
		public void ChaseAction()
		{
			IsFollowingSound = false;
			IsChasing = true;
			TimerChoosing = 0;
			SearchTimer = 0;
			TimerBedCaught = 0;
			IsSearching = false;
		}
		public void StopChase()
		{
			MurderNoiseObjs();
			EnemyVision.IsChasing = false;
			TimerNearNoise = 0;
			BC.enabled = false;
			MusicBG.GrannyHunting = false;
			IsFollowingSound = false;
			IsChasing = false;
			IsSearching = true;
			ScreenEffects.NormalSee = false;
			CurrentTarget = transform.position;
		}
		public void LookAtThings(GameObject ThatThing, float RotateSpeed)
		{
			Vector3 to = ThatThing.transform.position - transform.position;
			to.y = 0;
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * RotateSpeed);
		}
		public void SpeakEnemy() { GrannyVoiceSource.PlayOneShot(VoiceLinesEnemy[UnityEngine.Random.Range(0, VoiceLinesEnemy.Length)]); }
		public void MurderNoiseObjs()
		{
			foreach (var noise in GameObject.FindGameObjectsWithTag(NoiseObjectTag)) if (noise != gameObject) Destroy(noise);
		}
		public void ResetCertainTimer() { TimerChoosing = 0; TimerBedCaught = 0; }
		public void ChooseWaypoint()
		{
			do WaypointNumb = UnityEngine.Random.Range(0, Waypoints.Count);
			while (WaypointNumb == CurrentWaypoint);
			CurrentWaypoint = WaypointNumb;
			Transform point = Waypoints[WaypointNumb];
			if (point == null) return;
			CurrentTarget = point.position;
			IsSearching = false;
			IsWalking = true;
			IsIdle = false;
		}
		// The bat lands 0.72 s into the grab.
		private IEnumerator SmackTimer()
		{
			yield return new WaitForSeconds(.72f);
			HitSound.Play();
			PlayerStatus.KnockDeath();
			yield return new WaitForSeconds(.3f);
		}
		private void OnTriggerStay(Collider other) { if (other.gameObject.tag == "Player") PlayerClose = true; }
		private void OnTriggerExit(Collider other) { if (other.gameObject.tag == "Player") PlayerClose = false; }
}
