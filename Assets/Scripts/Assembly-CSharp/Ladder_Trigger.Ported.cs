using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Ladder_Trigger.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Ladder_Trigger
{
		private bool climbRequested;
		private void Start()
		{
			ForwardSlipSpeed = 0;
			TouchControlsManager.BindClick(LadderInteractive, () => climbRequested = true);
		}
		private bool ConsumeClimbRequest()
		{
			if (!climbRequested) return false;
			climbRequested = false;
			return true;
		}
		// Near the ladder, looking at it and standing still on the ground: interact starts climbing (up, and onto the
		// top once ForwardTravel sets the slip speed).
		private void Update()
		{
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			MobileFPS fps = Player.GetComponent<MobileFPS>();
			if (PlayerClose && RayTraps.LadderHit && crouch.Starter && !falling.isFalling && !falling.isLanding && !Climbing
				&& fps.isAllowedToMove && !crouch.Disabled)
			{
				LadderInteractive.SetActive(true);
				if (ConsumeClimbRequest())
				{
					Climbing = true;
					fps.isAllowedToMove = false;
					crouch.Disabled = true;
					ClimbingSound.SetActive(true);
				}
			}
			else LadderInteractive.SetActive(false);
			if (!Climbing) return;
			Vector3 p = Player.transform.position;
			Player.transform.position = new Vector3(p.x, p.y + Time.deltaTime * SpeedClimb, p.z + Time.deltaTime * ForwardSlipSpeed);
		}
		public void ForwardTravel()
		{
			ForwardSlipSpeed = 3.3f;
		}
		public void StopClimbing()
		{
			Climbing = false;
			Player.GetComponent<MobileFPS>().isAllowedToMove = true;
			Player.GetComponent<CrouchHolder>().Disabled = false;
			ClimbingSound.SetActive(false);
			ForwardSlipSpeed = 0;
		}
		public void ForcedStopClimbing()
		{
			Climbing = false;
			ClimbingSound.SetActive(false);
			ForwardSlipSpeed = 0;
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
