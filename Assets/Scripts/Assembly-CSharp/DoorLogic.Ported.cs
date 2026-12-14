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

// Ported from Annotated-Pseudocode/DoorLogic.c (Granny 2 Enhanced, IL2CPP x64).
public partial class DoorLogic
{
		// How long Granny's placed padlock holds a door shut before it drops off, by difficulty.
		private void Start()
		{
			switch (PlayerPrefs.GetInt("Diff"))
			{
				case 0: case 1: MaxTimerLock = 45f; break;
				case 2: MaxTimerLock = 20f; break;
				case 3: MaxTimerLock = 8f; break;
				case 4: MaxTimerLock = 4f; break;
			}
		}
		private void Update()
		{
			if (CurrentDoorLock != null) DoorLockPlaced = true;
			else if (DoorLockPlaced)
			{
				DoorLockPlaced = false;
				Locked = false;
				DLO.Victim = false;
				DLO2.Victim = false;
			}
			if (DLO == null || DLO2 == null) return;   // the native code stops here (null reference) on doors without lock spots
			if (!DLO.Victim && !DLO2.Victim) { if (TimerLock != 0f) TimerLock = 0; return; }
			TimerLock += Time.deltaTime;
			if (TimerLock < MaxTimerLock) return;
			TimerLock = 0;
			if (DLO.Victim) { Destroy(CurrentDoorLock); DLO.EliminateItself(); Locked = false; }
			if (DLO2.Victim) { Destroy(CurrentDoorLock); DLO2.EliminateItself(); Locked = false; }
		}
		public void OpenAction()
		{
			AnimatedObject.Play(OpenAnimation.name);
			if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Door");
			Audio.PlayOneShot(OpenSound);
			Closed = false;
			StartCoroutine(OpeningAction());
		}
		public void CloseAction()
		{
			AnimatedObject.Play(CloseAnimation.name);
			if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Door");
			Audio.PlayOneShot(CloseSound);
			Closed = true;
			StartCoroutine(ClosingAction());
		}
		public void OpeningClosingAttempts()
		{
			if (Locked)
			{
				AnimatedObject.Play(LockedAnim.name);
				Audio.PlayOneShot(LockedSound);
				return;
			}
			if (!Closed) CloseAction();
			else OpenAction();
		}
		// Each new day open doors close again.
		public void AttemptCloseNewDay()
		{
			if (!Closed && !Locked) CloseAction();
		}
		private IEnumerator OpeningAction()
		{
			yield return new WaitForSeconds(OpeningTimer);
			if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Non-Ground");
		}
		private IEnumerator ClosingAction()
		{
			yield return new WaitForSeconds(ClosingTimer);
			if (CanBeLayer) gameObject.layer = LayerMask.NameToLayer("Non-Ground");
		}
		// An enemy gets through a locked door: it unlocks, then closes and locks again after 4 seconds.
		public void EnemyOpeningFromLockState()
		{
			Locked = false;
			StartCoroutine(EnemyOpeningFromLockStateTimed());
		}
		public IEnumerator EnemyOpeningFromLockStateTimed()
		{
			yield return new WaitForSeconds(4f);
			if (!Closed) CloseAction();
			Locked = true;
		}
}
