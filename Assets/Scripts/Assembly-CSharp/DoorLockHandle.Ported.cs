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

// Ported from Annotated-Pseudocode/DoorLockHandle.c (Granny 2 Enhanced, IL2CPP x64).
public partial class DoorLockHandle
{
		public void ChangeLockStatus()
		{
			if (!opened)
			{
				carveObstacleObject.SetActive(false);
				GetComponent<AudioSource>().Play();
				hanLockAnim.Play("litenBomOpen");
				GetComponent<BoxCollider>().enabled = false;
				doorBedroomAnim.UnlockAnimated();
				StartCoroutine(LockStatusTimer());
				opened = true;
			}
			else
			{
				carveObstacleObject.SetActive(true);
				GetComponent<AudioSource>().Play();
				hanLockAnim.Play("litenBomClose");
				GetComponent<BoxCollider>().enabled = false;
				doorBedroomAnim.Locked = true;
				StartCoroutine(LockStatusTimer());
				opened = false;
			}
		}
		private IEnumerator LockStatusTimer()
		{
			yield return new WaitForSeconds(0.2f);
			GetComponent<BoxCollider>().enabled = true;
		}
}
