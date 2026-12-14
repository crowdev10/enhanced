using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Paused.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class Paused
{
		private void Start()
		{
			float volume = PlayerPrefs.GetFloat(PlayerPrefsTest, 1f);
			Volume.value = volume;
			AudioListener.volume = volume;
			PlayerPrefs.SetFloat(PlayerPrefsTest, volume);
			Volume.onValueChanged.AddListener(SetVolume);
			pauseMenu.SetActive(false);
			SensSlider.value = PlayerPrefs.GetFloat("sensitivity", 2f);
		}
		private void SetVolume(float volume)
		{
			AudioListener.volume = volume;
			PlayerPrefs.SetFloat(PlayerPrefsTest, volume);
		}
		private void Update()
		{
			// Keyboard Escape and V disabled for Touch Controls.
			foreach (var source in AudiosAffected)
			{
				if (IsPaused) source.Pause();
				else source.UnPause();
			}
			// Keyboard V disabled for Touch Controls; use ToggleMenuData() from UI if needed.
			if (!MenuData.activeSelf) return;
			string[] difficulties = { "Difficulty : Easy", "Difficulty : Normal", "Difficulty : Hard", "Difficulty : Extreme", "Difficulty : Impossible" };
			int diff = PlayerPrefs.GetInt("Diff");
			if (diff >= 0 && diff <= 4) Data_Diff.text = difficulties[diff];
			Data_Granny.text = PlayerPrefs.GetInt("Granny") == 1 ? (PlayerPrefs.GetInt("GrannyWP") == 1 ? "Granny : On (Grenades)" : "Granny : On (Bat)") : "Granny : Off";
			Data_Grandpa.text = PlayerPrefs.GetInt("Grandpa") == 1 ? (PlayerPrefs.GetInt("GrandpaWP") == 1 ? "Grandpa : On (Shotgun)" : "Grandpa : On (Cane)") : "Grandpa : Off";
			Data_S.text = PlayerPrefs.GetInt("SlendrinaEnemy") != 0 ? "Slendrina : On" : "Slendrina : Off";
			Data_Extras.text = PlayerPrefs.GetInt("Extras") != 0 ? "Extras : On" : "Extras : Off";
			if (PlayerPrefs.GetInt("FlashL") == 1)
			{
				// Seed system: show the seed of the active layout.
				int version = PlayerPrefs.GetInt("CURVERSION");
				GameObject layout;
				if (PlayerPrefs.GetInt("Extras") == 1) layout = SeedSysExtra;
				else if (version == 2) layout = SeedSysMain;
				else if (version == 1) layout = SeedSys10;
				else if (version == 0) layout = SeedSys08;
				else return;
				var seed = layout ? layout.GetComponent<SeedManager>() : null;
				if (seed != null) Data_Preset.text = "Seed : " + seed.Seed.ToString();
			}
			else if (OM != null)
			{
				string[] presets = { "Preset : One", "Preset : Two", "Preset : Three", "Preset : Four", "Preset : Five" };
				for (int i = 0; i < presets.Length; i++)
					if (OM.PresetChoosenCurrent == i) { Data_Preset.text = presets[i]; return; }
			}
		}
		public void PauseGame()
		{
			pauseMenu.SetActive(true);
#if !UNITY_ANDROID
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.Confined;
#endif
			Time.timeScale = 0;
			IsPaused = true;
			ClickSound.volume = 1f;
		}
		public void ResumeGame()
		{
			pauseMenu.SetActive(false);
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			Time.timeScale = 1f;
			IsPaused = false;
		}
		public void GoToMainMenu()
		{
			Time.timeScale = 1f;
#if !UNITY_ANDROID
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.Confined;
#endif
			IsPaused = false;
			SceneManager.LoadScene("Menu");
		}
		public void RestartP()
		{
			Time.timeScale = 1f;
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			IsPaused = false;
			SceneManager.LoadScene("Scene");
		}
		public void SensitivitySlider()
		{
			PlayerPrefs.SetFloat("sensitivity", SensSlider.value);
			PlayerPrefs.Save();
		}
}
