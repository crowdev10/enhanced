using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CartHide.c (Granny 2 Enhanced, IL2CPP x64).
public partial class CartHide
{
		private bool hideRequested;
		private void Start()
		{
			if (ButtonSprite != null) TouchControlsManager.BindClick(ButtonSprite.gameObject, () => hideRequested = true);
		}
		private bool ConsumeHideRequest()
		{
			if (!hideRequested) return false;
			hideRequested = false;
			return true;
		}
		// Hiding in the mine cart (touch button to get in/out; not while it is moving). Getting out puts the player at PlayerNewPos.
		private void Update()
		{
			if (TimerAgain < MaxAgain) { TimerAgain += Time.deltaTime; ButtonSprite.enabled = false; }
			else ButtonSprite.enabled = true;
			ButtonSprite.sprite = InCart ? OutSprite : InSprite;
			if (Near && !CartShit.CartMoving && !StatusPL.IsJumpscared && !StatusPL.Killed && Player.GetComponent<CrouchHolder>().Starter
				&& !AISlendrina.PlayerCaughtAttention)
			{
				ButtonSprite.gameObject.SetActive(true);
				if (!ConsumeHideRequest() || TimerAgain <= .9f || Paused.IsPaused) return;
				if (!InCart)
				{
					RayP.T_HighlightItem.SetActive(false);
					Player.SetActive(false);
					Player.GetComponent<MobileFPS>().ResetRotation();
					Canvas.enabled = false;
					TimerAgain = 0;
					Handheld.Head = CamHand;
					CamInside.SetActive(true);
					InCart = true;
					Audio.Play();
				}
				else
				{
					Player.transform.position = PlayerNewPos.position;
					Player.transform.rotation = PlayerNewPos.rotation;
					Player.SetActive(true);
					Handheld.Head = OriginalCam;
					TimerAgain = 0;
					Canvas.enabled = true;
					Player.GetComponent<CrouchHolder>().StopCrouch();
					CamInside.SetActive(false);
					InCart = false;
				}
				return;
			}
			ButtonSprite.gameObject.SetActive(false);
		}
		public void DisableDeath()
		{
			Handheld.Head = OriginalCam;
			TimerAgain = 0;
			Canvas.enabled = true;
		}
		public void ExitByForce()
		{
			Player.SetActive(true);
			Handheld.Head = OriginalCam;
			TimerAgain = 0;
			Canvas.enabled = true;
			CamInside.SetActive(false);
		}
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag == "Player") Near = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") Near = false;
		}
}
