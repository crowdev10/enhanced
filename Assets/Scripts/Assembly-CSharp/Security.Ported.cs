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

// Ported from Annotated-Pseudocode/Security.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Security
{
		// The security room: five cameras take 10-second turns (screens follow); after the fifth the system switches off.
		private void Update()
		{
			if (!Running)
			{
				SetCameras(-1);
				SetScreens(-1);
				return;
			}
			int active = CurrentTimer <= 10f ? 0 : CurrentTimer <= 20f ? 1 : CurrentTimer <= 30f ? 2 : CurrentTimer <= 40f ? 3 : CurrentTimer <= 50f ? 4 : -1;
			if (active >= 0)
			{
				SetCameras(active);
				SetScreens(active);
			}
			else
			{
				Running = false;
				SetCameras(-1);
				SetScreens(-1);
				ButtonSwitcher.Play("camSwitchDown");
			}
			if (Running) CurrentTimer += Time.deltaTime;
		}
		public void StartTheProcess()
		{
			if (Running) return;
			CurrentTimer = 0;
			Running = true;
			ButtonSwitcher.Play("camSwitchUp");
		}
		private void SetCameras(int active)
		{
			CM1.ActiveCamera = active == 0;
			CM2.ActiveCamera = active == 1;
			CM3.ActiveCamera = active == 2;
			CM4.ActiveCamera = active == 3;
			CM5.ActiveCamera = active == 4;
		}
		private void SetScreens(int active)
		{
			Screen1.SetActive(active == 0);
			Screen2.SetActive(active == 1);
			Screen3.SetActive(active == 2);
			Screen4.SetActive(active == 3);
			Screen5.SetActive(active == 4);
		}
		// Skip to the next camera.
		public void SwitchCamera()
		{
			if (CurrentTimer <= 10f) CurrentTimer = 10f;
			else if (CurrentTimer <= 20f) CurrentTimer = 20f;
			else if (CurrentTimer <= 30f) CurrentTimer = 30f;
			else if (CurrentTimer <= 40f) CurrentTimer = 40f;
			else if (CurrentTimer <= 50f) CurrentTimer = 0f;
		}
		public void EndProcessCaught()
		{
			EndProcessing = true;
			StartCoroutine(TimerEndCamProcess());
		}
		private IEnumerator TimerEndCamProcess()
		{
			yield return new WaitForSeconds(5f);
			CM1.CaughtCam = false;
			CM2.CaughtCam = false;
			CM3.CaughtCam = false;
			CM4.CaughtCam = false;
			CM5.CaughtCam = false;
			SetCameras(-1);
			SetScreens(-1);
			EndProcessing = false;
			Running = false;
			CurrentTimer = 0;
			ButtonSwitcher.Play("camSwitchDown");
		}
}
