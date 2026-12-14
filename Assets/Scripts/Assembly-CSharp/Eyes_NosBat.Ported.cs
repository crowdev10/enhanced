using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Eyes_NosBat.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Eyes_NosBat
{
		// The Nos (cavern bat creature) sees the player only in the cavern, when not hidden and while awake.
		public void FixedUpdate()
		{
			switch (PlayerPrefs.GetInt("Diff"))
			{
				case 0: ViewRange = 450f; MaxVisionConvinced = 4f; break;
				case 1: ViewRange = 550f; MaxVisionConvinced = 7f; break;
				case 2: ViewRange = 750f; MaxVisionConvinced = 9f; break;
				case 3: ViewRange = 900f; MaxVisionConvinced = 11f; break;
				case 4: ViewRange = 1100f; MaxVisionConvinced = 15f; break;
			}
			Vector3 playerPos = Player.transform.position;
			SquareMagnitude = (playerPos - transform.position).sqrMagnitude;
			bool inView = Eyes_Granny.InView(CameraView, playerPos);
			RaycastHit hit;
			if (!Physics.Linecast(transform.position, Player.transform.position, out hit, LayerIgnore) || hit.collider.tag != "Player"
				|| PlayerStatus.HidingFromMom || !AI.BG.InCavern || AI.PS.Killed || AI.IsSleeping)
				Seeing = false;
			else if (SquareMagnitude < ViewRange && inView)
			{
				AI.IsChasing = true;
				if (!IsChasing)
				{
					AI.ChaseAction();
					if (!AI.IsHit) ScreamSee.SetActive(true);
				}
				IsChasing = true;
				Seeing = true;
			}
			if (AI.IsChasing && !AI.IsAngry)
			{
				if (!AI.BG.InCavern) LoseTrack();
				else if (!Seeing)
				{
					TimerStopVision += Time.deltaTime;
					if (MaxVisionConvinced <= TimerStopVision) LoseTrack();
				}
				else TimerStopVision = 0;
			}
			EyesSleepCover.SetActive(!AI.IsAngry && AI.IsSleeping);
		}
		private void LoseTrack()
		{
			TimerStopVision = 0;
			AI.StopChase();
			IsChasing = false;
			ScreamSee.SetActive(false);
		}
}
