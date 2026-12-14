using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TeddyHunt.c (Granny 2 Enhanced, IL2CPP x64).
public partial class TeddyHunt
{
		public TeddyHunt() { fadeSpeed = .5f; NeedPlay = true; }
		private void Start()
		{
			audioSource.loop = true;
			audioSource.volume = 0;
			// Extreme and Impossible use the darker normal eye colours.
			int diff = PlayerPrefs.GetInt("Diff");
			if (diff == 3 || diff == 4)
			{
				GrannyEyesNormal = GrannyEyesSetDark;
				GrandpaEyesNormal = GrandpaEyesSetDark;
			}
			GrannyEyeM.material.color = GrannyEyesNormal;
			GrandpaEyeM.material.color = GrandpaEyesNormal;
		}
		public void StopAll()
		{
			SupposedToFade = false;
		}
		public void StopEnding()
		{
			SupposedToFade = false;
			AlreadyHunted = false;
			TimerGone = 5f;
			gameObject.SetActive(false);
		}
		// While the teddy is out (or an "always angry" option is on) the enemies are angry and the hunt music plays.
		private void Update()
		{
			if (!SupposedToFade)
			{
				audioSource.volume -= fadeSpeed * Time.deltaTime;
				if (NeedPlay && audioSource.isPlaying && audioSource.volume == 0f) audioSource.Stop();
			}
			else
			{
				if (audioSource.volume < .7f) audioSource.volume += fadeSpeed * Time.deltaTime;
				if (NeedPlay && !audioSource.isPlaying) audioSource.Play();
			}
			if (!AlwaysAngry1 && !AlwaysAngry2 && !AlwaysAngryNos)
			{
				if (!TeddyH.activeSelf)
				{
					if (AlreadyHunted) TimerGone += Time.deltaTime;
					if (TimerGone < 5f) return;
					TimerGone = 0;
					Granny.IsAngry = false;
					if (!Granny.EnemyVision.Seeing) Granny.StopChase();
					Grandpa.IsAngry = false;
					if (!Grandpa.EnemyVision.Seeing) Grandpa.StopChase();
					GrannyEyeM.material.color = GrannyEyesNormal;
					GrandpaEyeM.material.color = GrandpaEyesNormal;
					SupposedToFade = false;
					AlreadyHunted = false;
					NosAngryEyes.SetActive(false);
					Nos.IsAngry = false;
					return;
				}
				SupposedToFade = true;
				AlreadyHunted = true;
				GrannyEyeM.material.color = GrannyEyesAngry;
				GrandpaEyeM.material.color = GrandpaEyesAngry;
				Granny.IsAngry = true;
				Grandpa.IsAngry = true;
				TimerGone = 0;
				return;
			}
			SupposedToFade = true;
			AlreadyHunted = true;
			if (AlwaysAngry1)
			{
				Granny.IsAngry = true;
				GrannyEyeM.material.color = GrannyEyesAngry;
			}
			if (AlwaysAngry2)
			{
				GrandpaEyeM.material.color = GrandpaEyesAngry;
				Grandpa.IsAngry = true;
			}
			if (AlwaysAngryNos)
			{
				NosAngryEyes.SetActive(true);
				Nos.IsAngry = true;
			}
			TimerGone = 0;
		}
}
