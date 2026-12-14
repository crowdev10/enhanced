using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Picture_Checking.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Picture_Checking
{
		private void Update()
		{
			if (!P1.activeSelf || !P2.activeSelf || !P3.activeSelf || Opened) return;
			Opened = true;
			DoorLock.Play("tavelLockOpen");
			DoorLock.GetComponent<AudioSource>().Play();
			Door.GetComponent<Animated>().Locked = false;
			gameObject.name = "FinishedPlacingLogic";
		}
}
