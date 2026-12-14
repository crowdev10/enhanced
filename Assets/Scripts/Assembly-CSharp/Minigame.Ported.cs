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

// Ported from Annotated-Pseudocode/Minigame.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Minigame
{
		// The shooting-gallery minigame: hit all three moving plates with the taser to unlock the door.
		private void Start()
		{
			StartCoroutine(TimerStartAll());
		}
		private void Update()
		{
			if (HitPlate1 && HitPlate2 && HitPlate3 && !BeatGame)
			{
				BeatGame = true;
				Door.GetComponent<Animated>().Locked = false;
				Handle.Play("tavelLockOpen");
				Running = false;
			}
			AudioSource music = MonkeyingAround.GetComponent<AudioSource>();
			if (!Running) music.volume -= Time.deltaTime * 1.5f;
			else music.volume += Time.deltaTime * 1.5f;
		}
		private IEnumerator TimerStartAll()
		{
			yield return new WaitForSeconds(.1f);
			Plate1.Play("Skjutplatta1");
			yield return new WaitForSeconds(.1f);
			Plate2.Play("Skjutplatta2");
			yield return new WaitForSeconds(.1f);
			Plate3.Play("Skjutplatta3");
		}
}
