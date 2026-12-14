using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BoatTrigger.c (Granny 2 Enhanced, IL2CPP x64).
public partial class BoatTrigger
{
		private bool startRequested;
		private void Start()
		{
			TouchControlsManager.BindClick(StartB, () => startRequested = true);
		}
		private bool ConsumeStartRequest()
		{
			if (!startRequested) return false;
			startRequested = false;
			return true;
		}
		private void Update()
		{
			if (PS.Killed || !FPS.isAllowedToMove) PlayerClose = false;
			if (!PlayerClose) { StartB.SetActive(false); return; }
			StartB.SetActive(true);
			if (!ConsumeStartRequest()) return;
			if (!BoatKeyHand.activeSelf) { Ray.TimedTextInitiate("I need a boat key"); return; }
			if (!ERC.BoatAvailable)
			{
				Ray.GetComponent<AudioSource>().PlayOneShot(AttemptBoat);
				Ray.TimedTextInitiate("I can not start the boat yet");
				return;
			}
			Es.EscapeBoat();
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
