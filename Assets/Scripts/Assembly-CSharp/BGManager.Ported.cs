using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BGManager.c (Granny 2 Enhanced, IL2CPP x64).
public partial class BGManager
{
		public BGManager()
		{
			MaxHouse = .7f; MaxAttic = .7f; MaxOutside = .7f; MaxCellar = .5f; MaxCavernBG = .3f; MaxHouseMusic = .3f;
			MaxGranny = .8f; MaxOther = .7f; SpeedChaseFade = 2f;
		}
		private void Start()
		{
			int music = PlayerPrefs.GetInt("Music");
			if (music == 1) { Music.isOn = true; MusicG.SetActive(true); }
			else if (music == 0) { Music.isOn = false; MusicG.SetActive(false); }
		}
		private void FadeIn(AudioSource source, float max, float speed)
		{
			if (source.volume < max) source.volume += max * speed * Time.deltaTime;
		}
		private void FadeOut(AudioSource source, float speed)
		{
			if (source.volume > 0f) source.volume -= speed * .4f * Time.deltaTime;
		}
		private void FadeChase(AudioSource chase)
		{
			chase.volume -= SpeedChaseFade * Time.deltaTime;
			if (chase.isPlaying && chase.volume == 0f) chase.Stop();
		}
		// Background ambience and music: the zone the player is in (attic, house, outside, sewer/cellar, cavern) fades its
		// loop in and the others out; chase music while Granny/Grandpa (ChaseNormal) or the Nos (OtherChase) hunt.
		private void Update()
		{
			if (!GrannyHunting)
			{
				FadeChase(ChaseNormal);
				if (!InCavern)
				{
					FadeIn(HouseMusic, MaxHouseMusic, FadeBackBG);
					FadeOut(CavernMusic, FadeBackBG);
				}
				else FadeOut(HouseMusic, FadeBackBG);
			}
			else
			{
				if (ChaseNormal.volume < MaxGranny) ChaseNormal.volume += SpeedChaseFade * Time.deltaTime;
				FadeOut(HouseMusic, FadeBackBG);
				if (!ChaseNormal.isPlaying) ChaseNormal.Play();
			}
			if (CanFade)
			{
				if (!InCavern)
				{
					if (InAttic) { FadeIn(Attic, MaxAttic, Speed); FadeOut(House, Speed); FadeOut(Outside, Speed); FadeOut(Cellar, Speed); }
					else if (InHouse) { FadeIn(House, MaxHouse, Speed); FadeOut(Attic, Speed); FadeOut(Outside, Speed); FadeOut(Cellar, Speed); }
					else if (InOutside) { FadeIn(Outside, MaxOutside, Speed); FadeOut(Attic, Speed); FadeOut(House, Speed); FadeOut(Cellar, Speed); }
					else if (InCellar) { FadeIn(Cellar, MaxCellar, Speed); FadeOut(Outside, Speed); FadeOut(Attic, Speed); FadeOut(House, Speed); }
					FadeOut(CavernBG, Speed);
					FadeChase(OtherChase);
				}
				else
				{
					if (!OtherHunting)
					{
						FadeChase(OtherChase);
						if (CavernMusic.volume < MaxCavernMusic && caveAvailable) CavernMusic.volume += MaxCavernMusic * FadeBackBG * Time.deltaTime;
					}
					else
					{
						if (OtherChase.volume < MaxOther) OtherChase.volume += SpeedChaseFade * Time.deltaTime;
						FadeOut(CavernMusic, FadeBackBG);
						if (!OtherChase.isPlaying) OtherChase.Play();
					}
					FadeIn(CavernBG, MaxCavernBG, Speed);
					FadeOut(Cellar, Speed);
					FadeOut(Outside, Speed);
					FadeOut(Attic, Speed);
					FadeOut(House, Speed);
				}
			}
			if (!Music.isOn)
			{
				PlayerPrefs.SetInt("Music", 0);
				PlayerPrefs.Save();
				MusicG.SetActive(false);
			}
			else
			{
				MusicG.SetActive(true);
				PlayerPrefs.SetInt("Music", 1);
				PlayerPrefs.Save();
			}
		}
}
