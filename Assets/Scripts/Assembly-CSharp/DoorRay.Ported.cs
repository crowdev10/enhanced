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

// Ported from Annotated-Pseudocode/DoorRay.c (Granny 2 Enhanced, IL2CPP x64).
public partial class DoorRay
{
		public DoorRay() { RaycastDis = 5f; }
		private void Start()
		{
			TouchControlsManager.BindClick(Ring, () =>
			{
				FallingHolder falling = Player != null ? Player.GetComponent<FallingHolder>() : null;
				if (Ring != null && Ring.activeSelf && !Paused.IsPaused && (falling == null || !falling.isFalling) && !WJ.IsJumping && !PlayerStatus.IsJumpscared)
					buttonClicked = true;
			});
		}
		// Shows the interact ring; returns true when the player pressed interact this frame (consumes the press).
		private bool ShowRing()
		{
			PickRay.T_HighlightItem.SetActive(false);
			Ring.SetActive(true);
			if (!buttonClicked) return false;
			buttonClicked = false;
			return true;
		}
		// The interact ray for doors, drawers, windows and the house's interactive objects.
		private void Update()
		{
			if (Paused.IsPaused) return;
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			// Keyboard interact disabled for Touch Controls.
			Vector3 forward = transform.TransformDirection(Vector3.forward);
			UnityEngine.Debug.DrawRay(transform.position, forward * RaycastDis, Color.green);
			RaycastHit hit;
			if (!Physics.Raycast(transform.position, forward, out hit, RaycastDis) || falling.isFalling || falling.isLanding || WJ.IsJumping || PlayerStatus.IsJumpscared)
			{
				Ring.SetActive(false);
				return;
			}
			GameObject target = hit.collider.gameObject;
			DoorLogic door = target.GetComponent<DoorLogic>();
			if (door && !door.AnimatedObject.isPlaying && target.name != "DoorHouseSecurity")
			{
				if (!ShowRing()) return;
				door.OpeningClosingAttempts();
				Ring.SetActive(false);
				return;
			}
			Animated animated = target.GetComponent<Animated>();
			if (animated && !animated.AnimatedObject.isPlaying)
			{
				if (!ShowRing()) return;
				animated.OpeningClosingAttempts();
				Ring.SetActive(false);
				return;
			}
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			Animation targetAnim = target.GetComponent<Animation>();
			bool windowFree = target.name == "WindowOpen" && JWT.PlayerNear && (targetAnim == null || !targetAnim.isPlaying)
				&& !crouch.Anim.isPlaying && !crouch.IsCrouched;
			if (windowFree && !BG.InOutside)
			{
				if (!ShowRing()) return;
				WJ.JumpOutside();
				Ring.SetActive(false);
				return;
			}
			if (windowFree && BG.InOutside)
			{
				if (!ShowRing()) return;
				WJ.JumpInside();
				Ring.SetActive(false);
				return;
			}
			if (target.name == "FlashLightOnGround")
			{
				if (!ShowRing()) return;
				Ring.SetActive(false);
				Audio.PlayOneShot(PickFlashlight);
				target.SetActive(false);
				FLM.InHandFlashLight.SetActive(true);
				return;
			}
			if (target.name == "PlayColliderPiano")
			{
				// The piano is loud: Granny comes.
				if (!ShowRing()) return;
				hit.collider.GetComponent<AudioSource>().Play();
				Instantiate(NoiseGranny, PianoNoiseSpawn.position, Quaternion.identity);
				return;
			}
			if (target.name == "CamButtonPress" && !S.Running)
			{
				if (!ShowRing()) return;
				hit.collider.GetComponent<AudioSource>().Play();
				S.StartTheProcess();
				return;
			}
			if (target.name == "ScreenChangeInteract" && !S.EndProcessing && S.Running && !hit.collider.GetComponent<AudioSource>().isPlaying)
			{
				if (!ShowRing()) return;
				hit.collider.GetComponent<AudioSource>().Play();
				S.SwitchCamera();
				return;
			}
			IronMaiden maiden = target.GetComponent<IronMaiden>();
			if (maiden && !maiden.Noisy.isPlaying)
			{
				if (!ShowRing()) return;
				maiden.SwitchIt();
				return;
			}
			Interactive interactive = hit.collider.GetComponent<Interactive>();
			AudioSource sound = hit.collider.GetComponent<AudioSource>();
			if (interactive && interactive.enabled && sound && !sound.isPlaying)
			{
				if (!ShowRing()) return;
				interactive.Interacted();
				// Noisy interactions call the enemies.
				if (target.name == "MicroDoor") Instantiate(NoiseGranny, target.transform.position, Quaternion.identity);
				if (target.name == "NoisyToilet")
				{
					Instantiate(NoiseGranny, ToiletNoiseSpawn.position, Quaternion.identity);
					Instantiate(NoiseGrandpa, ToiletNoiseSpawn.position, Quaternion.identity);
				}
				return;
			}
			DoorLockHandle lockHandle = hit.collider.GetComponent<DoorLockHandle>();
			if (lockHandle && lockHandle.doorBedroomAnim.Closed && !lockHandle.hanLockAnim.isPlaying && hit.collider.enabled
				&& !(sound && sound.isPlaying))
			{
				if (!ShowRing()) return;
				lockHandle.ChangeLockStatus();
				return;
			}
			if (interactive && interactive.enabled && !sound)
			{
				if (!ShowRing()) return;
				interactive.Interacted();
				return;
			}
			if (target.name == "PlacedHandWheel" && !(sound && sound.isPlaying))
			{
				if (!ShowRing()) return;
				int diff = PlayerPrefs.GetInt("Diff");
				if (PlayerPrefs.GetInt("EL") == 1 || diff == 2 || diff == 3 || diff == 4)
				{
					// On harder settings the main door's handwheel is screwed down until it is taken out.
					if (ScrewOutHandwheelName.name != "ScrewedOutMainDoor")
					{
						target.GetComponent<Animation>().Play("handWheelBlocked");
						hit.collider.GetComponent<AudioSource>().Play();
						PickRay.TimedTextInitiate("Something is blocking this off");
						return;
					}
				}
				target.GetComponent<Animation>().Play("handWheelSpinn");
				target.name = "SpinningHandwheel";
				StartCoroutine(OpenUpMainDoorGrid());
				return;
			}
			Ring.SetActive(false);
		}
		private void HandleButtonClick()
		{
			buttonClicked = true;
		}
		private IEnumerator OpenUpMainDoorGrid()
		{
			yield return new WaitForSeconds(2f);
			GridClose.SetActive(false);
			GridOpen.SetActive(true);
			ERC.GridUp = true;
			Instantiate(NoiseGranny, SpawnGridNoises.position, Quaternion.identity);
			Instantiate(NoiseGrandpa, SpawnGridNoises.position, Quaternion.identity);
		}
}
