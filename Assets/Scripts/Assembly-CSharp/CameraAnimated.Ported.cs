using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CameraAnimated.c (Granny 2 Enhanced, IL2CPP x64).
public partial class CameraAnimated
{
		public CameraAnimated() { MaxPoint1 = .5f; MaxPoint2 = 1f; }
		// A security camera: while active it sweeps and blinks; seeing the player raises the alarm (Grandpa noise).
		private void Update()
		{
			if (ActiveCamera && !CaughtCam)
			{
				CheckingObject.SetActive(true);
				if (!Anim.isPlaying) Anim.Play(AnimClip.name);
				Vector3 playerPos = Player.transform.position;
				SquareMagnitude = (playerPos - transform.position).sqrMagnitude;
				InThePort = Eyes_Granny.InView(Cam, playerPos);
				AudioSource audio = CheckingObject.GetComponent<AudioSource>();
				RaycastHit hit;
				if (Physics.Linecast(transform.position, Player.transform.position, out hit, LayersVision) && hit.collider.tag == "Player"
					&& SquareMagnitude < Range && InThePort)
				{
					if (CaughtCam) return;
					CaughtCam = true;
					Sec.CurrentTimer = TimerRestartCaught;
					Instantiate(NoiseGrandpa, Spawn.position, Quaternion.identity);
					audio.PlayOneShot(BipBad);
					Sec.EndProcessCaught();
					int line = UnityEngine.Random.Range(0, GrandpaLines.Length);
					if (AIGrandpa.AtCams) CameraAudioGrandpa.PlayOneShot(GrandpaLines[line]);
				}
				if (CaughtCam) return;
				MiniTimer += Time.deltaTime;
				if (MaxPoint2 <= MiniTimer && PlayedOnce)
				{
					MiniTimer = 0;
					Lamp.material.color = new Color(1f, 0f, 0f, 1f);
					PlayedOnce = false;
				}
				if (MiniTimer < MaxPoint1 || PlayedOnce) return;
				Lamp.material.color = new Color(0f, 1f, 0f, 1f);
				audio.PlayOneShot(Bip);
				PlayedOnce = true;
				return;
			}
			if (Anim.isPlaying)
			{
				Anim.Stop();
				Lamp.material.color = new Color(1f, 0f, 0f, 1f);
				MiniTimer = 0;
			}
			if (!CaughtCam)
			{
				Spot.color = new Color(.495283f, 1f, .792596f, 1f);
				CheckingObject.SetActive(false);
			}
			else Spot.color = new Color(1f, 0f, 0f, 1f);
		}
}
