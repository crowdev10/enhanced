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
using UnityEngine.Rendering.PostProcessing;

// Ported from Annotated-Pseudocode/MainMenu.c (Granny 2 Enhanced, IL2CPP x64).
public partial class MainMenu
{
		public MainMenu() { normalCGSaturation = 15f; normalCGContrast = -15f; grittyCGSaturation = -35f; grittyCGContrast = -30f; }
		private bool preferencesDirty;
		private bool loading;
		private int appliedQuality = -1;
		private (Toggle control, string key)[] savedToggles;
		private (Slider control, string key)[] savedSliders;
		private void Start()
		{
			// The game quits if the input manager was stripped from the menu.
			LoadGame();
			if (BlackFade)
			{
				BlackFade.canvasRenderer.SetAlpha(1f);
				BlackFade.CrossFadeAlpha(0f, .4f, false);
			}
#if !UNITY_ANDROID
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
#endif
			SetObject(Cam, true);
			if (Profile)
			{
				Profile.TryGetSettings(out AO); Profile.TryGetSettings(out MB); Profile.TryGetSettings(out CA);
				Profile.TryGetSettings(out V); Profile.TryGetSettings(out B); Profile.TryGetSettings(out DOF);
				Profile.TryGetSettings(out CG);
			}
			if (Profile2) Profile2.TryGetSettings(out CG2);
			if (Profile3) Profile3.TryGetSettings(out CG3);
			if (V) V.intensity.value = 0;
			if (CA) CA.intensity.value = 0;
			if (string.IsNullOrEmpty(PlayerPrefsTest)) PlayerPrefsTest = "Volume";
			float volume = PlayerPrefs.GetFloat(PlayerPrefsTest, 1f);
			if (Volume) { Volume.SetValueWithoutNotify(volume); Volume.onValueChanged.AddListener(SetVolume); }
			SetVolume(volume);
			UpdateDifficultyLimit();
			// First launch defaults.
			if (PlayerPrefs.GetInt("NewPlayerJoin") == 0)
			{
				foreach (string key in new[] { "NewPlayerJoin", "Diff", "Granny", "Grandpa", "Music", "FOV", "Limping", "RandomSeed" }) Store(key, 1);
				Store("FlashL", 0); Store("Quality", 3); Store("SlendrinaEnemy", 0); Store("Extras", 0);
				PlayerPrefs.SetString("PrimaryInt_KEY", "E"); PlayerPrefs.SetString("SecondaryInt_KEY", "F");
				PlayerPrefs.SetString("Dropping_KEY", "Space"); PlayerPrefs.SetString("Crouch_KEY", "C"); PlayerPrefs.SetString("WP_KEY", "Mouse0");
			}
			if (PlayerPrefs.GetInt("NewPlayerJoinVC") == 0) { Store("NewPlayerJoinVC", 1); Store("CURVERSION", 2); }
			if (B) B.enabled.value = false;
			// Slendrina can only be picked once she has been unlocked.
			if (Slendrina && PlayerPrefs.GetInt("SlendrinaUnlock") == 1) Slendrina.gameObject.SetActive(true);
			savedToggles = new (Toggle, string)[] {
				(NM, "Textures"), (Smooth, "SmoothM"), (Limping, "Limping"), (Slendrina, "SlendrinaEnemy"),
				(Vsync, "V"), (Music, "Music"), (ExTraps, "MoreTraps"), (Extras, "Extras"), (MotionBlur, "EFFECT_MB"),
				(DepthOfField, "EFFECT_DOF"), (ChaseEffect, "EFFECT_CC"), (AmbientOcclusion, "EFFECT_AMB"),
				(FlashLight, "FlashLightIsOn"), (Occlus, "OcclusionCullingOP"), (ColorGrading, "ColorGrade"),
				(Seed, "FlashL"), (GrannyWP, "GrannyWP"), (GrandpaWP, "GrandpaWP"),
				(Granny, "Granny"), (Grandpa, "Grandpa"), (Dark, "Dark"), (ExtraLocks, "EL") };
			savedSliders = new (Slider, string)[] {
				(Difficulty, "Diff"), (PresetS, "PresetChoosin"), (FOV, "FOV"), (Outlines, "Outlines"),
				(Quality, "Quality"), (VersionControl, "CURVERSION") };
			foreach (var setting in savedToggles) if (setting.control) setting.control.SetIsOnWithoutNotify(PlayerPrefs.GetInt(setting.key) == 1);
			foreach (var setting in savedSliders) if (setting.control) setting.control.SetValueWithoutNotify(PlayerPrefs.GetInt(setting.key));
			UpdateMenuSettings();
			FlushPreferences();
		}
		private static void SetObject(GameObject obj, bool active) { if (obj && obj.activeSelf != active) obj.SetActive(active); }
		private void Store(string key, int value)
		{ if (!PlayerPrefs.HasKey(key) || PlayerPrefs.GetInt(key) != value) { PlayerPrefs.SetInt(key, value); preferencesDirty = true; } }
		private void FlushPreferences() { if (preferencesDirty) { PlayerPrefs.Save(); preferencesDirty = false; } }
		private static int Value(Slider slider, int fallback = 0) { return slider ? Mathf.RoundToInt(slider.value) : fallback; }
		private static bool On(Toggle toggle) { return toggle && toggle.isOn; }
		// Impossible mode is unlocked by buying it.
		private void UpdateDifficultyLimit()
		{ if (Difficulty && PlayerPrefs.GetInt("IM_BOUGHT") == 1 && Difficulty.maxValue == 3) Difficulty.maxValue = 4; }
		private void Update()
		{
			if (savedToggles == null) return;
			UpdateDifficultyLimit();
			UpdateMenuSettings();
			FlushPreferences();
			// Keyboard Escape and developer shortcut disabled for Touch Controls.
			if (TOCC)
			{
				Toggle toggle = TOCC.GetComponent<Toggle>();
				if (toggle) TOCC.IsRainbow = toggle.isOn;
			}
		}
		private void UpdateMenuSettings()
		{
			if (CoinAmount) CoinAmount.text = PlayerPrefs.GetFloat("Coins").ToString();
			// Extreme and Impossible force both enemies, extra locks and darkness.
			int difficulty = Value(Difficulty);
			bool forced = difficulty == 3 || difficulty == 4;
			foreach (Toggle t in new[] { Granny, Grandpa, ExtraLocks, Dark })
			{
				if (!t) continue;
				t.interactable = !forced;
				if (forced) t.SetIsOnWithoutNotify(true);
			}
			int version = Value(VersionControl);
			if (Extras)
			{
				// Extras only exist in the latest version.
				Extras.interactable = version == 2;
				if (version != 2) Extras.SetIsOnWithoutNotify(false);
			}
			foreach (var setting in savedToggles) if (setting.control) Store(setting.key, setting.control.isOn ? 1 : 0);
			foreach (var setting in savedSliders) if (setting.control) Store(setting.key, Value(setting.control));
			int outline = Value(Outlines);
			string[] colors = { "off", "yellow", "orange", "red", "magenta", "purple", "blue", "cyan", "green", "lime", "black" };
			if (Outine_Text && outline >= 0 && outline < colors.Length) Outine_Text.text = "Outlines (" + colors[outline] + ")";
			if (OutlineImageUI && OutlineExampleCount != null && outline >= 0 && outline < OutlineExampleCount.Length)
				OutlineImageUI.sprite = OutlineExampleCount[outline];
			int preset = Value(PresetS);
			if (Preset_Text) Preset_Text.text = preset == 0 ? "Item Preset Chooser (in order)" : preset == 1 ? "Item Preset Chooser (random)" : "Item Preset Chooser (" + (preset - 1) + ")";
			int fov = Value(FOV);
			if (FOV_Text) FOV_Text.text = fov == 1 ? "Field of view (65f - Default)" : "Field of view (" + (60 + fov * 5) + "f)";
			bool seeded = On(Seed);
			SetObject(SeedButton, seeded); SetObject(SliderPreset, !seeded);
			SetObject(SlendrinaMenu, On(Slendrina));
			bool nightmare = On(NM);
			RenderSettings.skybox = nightmare ? NMSky : NormalSky;
			SetObject(MenuMusicNM, nightmare); SetObject(MenuMusic, !nightmare); SetObject(NMFeatures, nightmare);
			string[] names = { "Easy", "Normal", "Hard", "Extreme", "Impossible" };
			if (Diff_Text && difficulty >= 0 && difficulty < names.Length) Diff_Text.text = "Difficulty - " + names[difficulty];
			GameObject[] boxes = { Box_Diff1, Box_Diff2, Box_Diff3, Box_Diff4, Box_Diff5 };
			for (int i = 0; i < boxes.Length; i++) SetObject(boxes[i], i == difficulty);
			SetObject(GrannyP, On(Granny)); SetObject(GrandpaP, On(Grandpa));
			RenderSettings.fog = On(Dark);
			int quality = Mathf.Clamp(Value(Quality, 3), 0, Mathf.Max(0, QualitySettings.names.Length - 1));
			string[] qualityNames = { "very low", "low", "medium", "high" };
			if (Quality_Text && quality < qualityNames.Length) Quality_Text.text = "Texture quality (" + qualityNames[quality] + ")";
			if (quality != appliedQuality) { QualitySettings.SetQualityLevel(quality); appliedQuality = quality; }
#if !UNITY_ANDROID
			QualitySettings.vSyncCount = On(Vsync) ? 1 : 0;
#else
			Application.targetFrameRate = 60;
#endif
			if (PlayerPrefs.GetInt("VerControlUNLOCKED") == 1) SetObject(textNoticeVERControl, true);
			// Weapon previews: Granny's bat or grenade, Grandpa's cane or shotgun.
			SetObject(Bat, !On(GrannyWP)); SetObject(Grenade, On(GrannyWP));
			SetObject(Came, !On(GrandpaWP)); SetObject(Shooty, On(GrandpaWP));
			SetObject(MusicG, On(Music));
			SetObject(FlashLightObject, On(FlashLight));
			if (DOF) DOF.enabled.value = On(DepthOfField);
			if (CA) CA.enabled.value = On(ChaseEffect);
			if (AO) AO.enabled.value = On(AmbientOcclusion);
			if (MB) MB.enabled.value = On(MotionBlur);
			// Color grading toggles between the normal and the gritty look.
			bool gritty = On(ColorGrading);
			foreach (ColorGrading grading in new[] { CG, CG2, CG3 })
			{
				if (!grading) continue;
				grading.saturation.value = gritty ? grittyCGSaturation : normalCGSaturation;
				grading.contrast.value = gritty ? grittyCGContrast : normalCGContrast;
			}
			string[] versions = { "0.8", "1.0", "1.1" };
			if (Ver_Text && version >= 0 && version < versions.Length) Ver_Text.text = "Game Version (" + versions[version] + ")";
		}
		private void SetVolume(float volume) { AudioListener.volume = volume; PlayerPrefs.SetFloat(PlayerPrefsTest, volume); }
		public void OnClickSound() { if (Sounds) Sounds.PlayOneShot(SwitchToggle); }
		public void OnClickPlay() { SettingsSet = true; }
		public void BackToFirstPart()
		{
			SetObject(FirstP, true);
			SetObject(SecondP, false);
		}
		public void PlayLoad()
		{
			if (loading) return;
			loading = true;
#if !UNITY_ANDROID
			Cursor.visible = false;
#endif
			SettingsSet = false;
			FlushPreferences();
			StartCoroutine(Timerloading());
		}
		private IEnumerator Timerloading()
		{
			yield return new WaitForSeconds(3.5f);
			SceneManager.LoadScene("Scene");
		}
		public void OnApplicationQuit() { PlayerPrefs.Save(); Application.Quit(); }
		public void LoadGame()
		{
			if (!GINPUT || !GINPUT.gameObject.activeSelf || !GINPUT.enabled) Application.Quit();
		}
}
