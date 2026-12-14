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

// Ported from Annotated-Pseudocode/HelicopterManager.c (Granny 2 Enhanced, IL2CPP x64).
public partial class HelicopterManager
{
		// Helicopter escape: with the key and a working helicopter, interact starts it. Without the manual the player
		// is warned once and then crashes; with it the helicopter flies away (Escapes.EscapeHelicopter).
		private bool startRequested;
		private void Start()
		{
			TouchControlsManager.BindClick(UIStart, () => startRequested = true);
		}
		private bool ConsumeStartRequest()
		{
			if (!startRequested) return false;
			startRequested = false;
			return true;
		}
		private void Update()
		{
			if (!HeadCheck.activeSelf) { UIStart.SetActive(false); return; }
			UIStart.SetActive(true);
			if (!ConsumeStartRequest() || HelicopterMotion) return;
			if (!KeyHand.activeSelf) { Ray.TimedTextInitiate("I need a helicopter key"); return; }
			if (!ERC.HelicopterAvailable)
			{
				Audio.PlayOneShot(StartAttempt);
				Ray.TimedTextInitiate("I can not start the helicopter yet");
				return;
			}
			if (!ERC.TookManual && !WarnedNoManual)
			{
				WarnedNoManual = true;
				Ray.TimedTextInitiate("I can't control a helicopter. this can wind up badly");
				return;
			}
			Audio.PlayOneShot(StartAttempt);
			UIStart.GetComponent<Image>().enabled = false;
			KeyHand.SetActive(false);
			TriggerHide.InHeli = false;
			TriggerHide.Near = false;
			HeliShake.Play("helicopterShake");
			RotorBlade.CrossFade("HelicopterRotor");
			if (!ERC.TookManual)
			{
				Ray.Drop1.SetActive(false);
				HelicopterMotion = true;
				CrashSound.SetActive(true);
				StartCoroutine(TimerCrash());
				StartCoroutine(TimerSpeedUpRotorBlades());
				return;
			}
			E.MusicHelicopter.SetActive(true);
			Ray.Drop1.SetActive(false);
			HelicopterMotion = true;
			FlySound.SetActive(true);
			E.InitiateHeli();
			StartCoroutine(TimerLeaveHouse());
			StartCoroutine(TimerSpeedUpRotorBlades());
		}
		private IEnumerator TimerSpeedUpRotorBlades()
		{
			yield return new WaitForSeconds(4f);
			foreach (float speed in new[] { 1.1f, 1.3f, 1.4f, 1.6f, 1.8f, 2.1f, 2.5f })
			{
				RotorBlade["HelicopterRotor"].speed = speed;
				if (speed == 2.5f) yield break;
				yield return new WaitForSeconds(1f);
			}
		}
		private IEnumerator TimerLeaveHouse()
		{
			yield return new WaitForSeconds(12f);
			HeliAnim.Play("HelicopterFly");
			yield return new WaitForSeconds(5.1f);
			E.EscapeHelicopter();
		}
		private IEnumerator TimerCrash()
		{
			yield return new WaitForSeconds(10.8f);
			HeliAnim.Play("HelicopterCrash");
			yield return new WaitForSeconds(12f);
			RotorBlade.Stop();
			BlackScreen.CrossFadeAlpha(1f, .5f, false);
			HurtBody.volume = 0;
			HeliShake.Stop();
			yield return new WaitForSeconds(3.5f);
			AfterCrashObjs.SetActive(true);
			TriggerHide.ExitByForce();
			TriggerHide.gameObject.SetActive(false);
			Player.GetComponent<CharacterController>().enabled = false;
			Player.transform.position = OutsideHeli.position;
			Player.GetComponent<MobileFPS>().ResetRotation();
			Player.GetComponent<CharacterController>().enabled = true;
			Player.GetComponent<FallingHolder>().HandleLanding(true);
			yield return new WaitForSeconds(2f);
			BlackScreen.CrossFadeAlpha(0f, 1f, false);
			HurtBody.volume = .7f;
		}
}
