using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BedHide.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).
public partial class BedHide
{
	public BedHide() { Bed = 1; MaxAgain = 2; }
	private void SetInBed(bool value)
	{
	    if (Bed == 1) PlayerStatus.InBed1 = value;
	    else if (Bed == 2) PlayerStatus.InBed2 = value;
	    else if (Bed == 3) PlayerStatus.InBed3 = value;
	    else if (Bed == 4) PlayerStatus.InBed4 = value;
	    else if (Bed == 5) PlayerStatus.InBed5 = value;
	}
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
	private void Update()
	{
	    NearBed = HideSpot.StillNear(this, Player, NearBed, InBed);
	    if (TimerAgain < MaxAgain) { TimerAgain += Time.deltaTime; ButtonSprite.enabled = false; }
	    else ButtonSprite.enabled = true;
	    ButtonSprite.sprite = InBed ? OutSprite : InSprite;
	    if (NearBed && !StatusPL.IsJumpscared && !StatusPL.Killed
	        && Player.GetComponent<CrouchHolder>().Starter && !AISlendrina.PlayerCaughtAttention)
	    {
	        ButtonSprite.gameObject.SetActive(true);
	        if (!ConsumeHideRequest() || TimerAgain <= .9f || Paused.IsPaused) return;
	        if (!InBed)
	        {
	            HideSpot.Enter(GrannyEye, GrandpaEye);
	            RayP.T_HighlightItem.SetActive(false);
	            Player.SetActive(false);
	            var fps = Player ? Player.GetComponent<MobileFPS>() : null;
	            if (!fps) return;
	            fps.ResetRotation();
	            Player.transform.position = PlayerNewPos.position;
	            Player.transform.rotation = PlayerNewPos.rotation;
	            SetInBed(true);
	            Canvas.enabled = false;
	            TimerAgain = 0;
	            Handheld.Head = CamHand;
	            CamInside.SetActive(true);
	            InBed = true;
	            Audio.PlayOneShot(GetIn);
	        }
	        else
	        {
	            Player.SetActive(true);
	            Handheld.Head = OriginalCam;
	            TimerAgain = 0;
	            SetInBed(false);
	            Canvas.enabled = true;
	            var crouch = Player ? Player.GetComponent<CrouchHolder>() : null;
	            if (!crouch) return;
	            crouch.StopCrouch();
	            CamInside.SetActive(false);
	            InBed = false;
	            Audio.PlayOneShot(GetOut);
	            GrannyEye.PlayerSpotted = false;
	            GrandpaEye.PlayerSpotted = false;
	        }
	        return;
	    }
	    ButtonSprite.gameObject.SetActive(false);
	}
	public void DisableDeath() { Handheld.Head = OriginalCam; TimerAgain = 0; Canvas.enabled = true; }
	private void OnTriggerEnter(Collider other) { if (other.gameObject.CompareTag("Player")) NearBed = true; }
	private void OnTriggerExit(Collider other) { if (other.gameObject.CompareTag("Player")) NearBed = false; }
}
