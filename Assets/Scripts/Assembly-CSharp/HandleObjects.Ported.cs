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
using UnityEngine.Events;

// Ported from Annotated-Pseudocode/HandleObjects.c (Granny 2 Enhanced, IL2CPP x64).
public partial class HandleObjects
{
		private void SetPreset(int nextSaved, float current)
		{
			PlayerPrefs.SetInt("Preset", nextSaved);
			PlayerPrefs.Save();
			PresetChoosenCurrent = current;
		}
		private static void PlaceAt(GameObject go, Transform spot)
		{
			go.transform.position = spot.position;
			go.transform.rotation = spot.rotation;
		}
		// Game setup: Extras items and the mineshaft hatch, the seed layout, the item preset (cycled, random or fixed by
		// "PresetChoosin"), taser boxes and a grenade box at random spots, the Impossible number pad and wire puzzle,
		// the backyard meat and the pliers.
		private void Start()
		{
			if (PlayerPrefs.GetInt("Extras") == 1)
			{
				foreach (GameObject item in ExtrasItems) item.SetActive(true);
				MainItems.SetActive(true);
				FloorPiece.SetActive(false);
			}
			else
			{
				ExtrasPlace.SetActive(false);
				Material[] mats = HatchMineshaft.materials;
				for (int i = 0; i < mats.Length; i++) mats[i] = MineShaftCover;
				HatchMineshaft.sharedMaterials = mats;
				TriggerHatchMineshaft.Fell = true;
			}
			if (PlayerPrefs.GetInt("FlashL") == 1)
			{
				SeedStuff.SetActive(true);
				GameObject seed = null;
				if (PlayerPrefs.GetInt("Extras") == 1) seed = Seed_Extra;
				else if (PlayerPrefs.GetInt("CURVERSION") == 2) seed = Seed_Main;
				else if (PlayerPrefs.GetInt("CURVERSION") == 1) seed = Seed_10;
				else if (PlayerPrefs.GetInt("CURVERSION") == 0) seed = Seed_08;
				if (seed != null) seed.SetActive(true);
			}
			int choosing = PlayerPrefs.GetInt("PresetChoosin");
			int preset = -1;
			if (choosing == 0) preset = PlayerPrefs.GetInt("Preset");          // cycle through the presets
			else if (choosing == 1) preset = UnityEngine.Random.Range(0, 5);   // random preset
			else if (choosing >= 2 && choosing <= 6) preset = choosing - 2;    // fixed preset 1-5
			switch (preset)
			{
				case 0: SetPreset(1, 0f); break;
				case 1: SetPreset(2, 1f); break;
				case 2: SetPreset(3, 2f); break;
				case 3: SetPreset(4, 3f); break;
				case 4: SetPreset(0, 4f); break;
			}
			PlaceAt(TB1, TB1_POSES[UnityEngine.Random.Range(0, TB1_POSES.Length)]);
			PlaceAt(TB2, TB2_POSES[UnityEngine.Random.Range(0, TB2_POSES.Length)]);
			PlaceAt(TB3, TB3_POSES[UnityEngine.Random.Range(0, TB3_POSES.Length)]);
			foreach (GameObject box in GrenadeBoxes) box.SetActive(false);
			GrenadeBoxes[UnityEngine.Random.Range(0, GrenadeBoxes.Length)].SetActive(true);
			StartCoroutine(TimerDeParentArrow());
			if (PlayerPrefs.GetInt("Diff") == 4)
			{
				// Impossible: a number pad shows which of the two cables is the right one to cut.
				NumberPad.SetActive(true);
				MeshFilter pad = NumberPad.GetComponent<MeshFilter>();
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					pad.mesh = PadOne;
					RPuzzleCable1.performedEvent = EventSuccessWire1;
					RPuzzleCable2.performedEvent = EventFailedWire2;
				}
				else
				{
					pad.mesh = PadTwo;
					RPuzzleCable2.performedEvent = EventSuccessWire2;
					RPuzzleCable1.performedEvent = EventFailedWire1;
				}
				PlaceAt(NumberPad, PositionsNumberPad[UnityEngine.Random.Range(0, PositionsNumberPad.Length)]);
			}
			if (PlayerPrefs.GetInt("CURVERSION") != 0)
			{
				Transform spot = MeatSpawns[UnityEngine.Random.Range(0, MeatSpawns.Length)];
				CurrentMeat = Instantiate(Meat, spot.position, spot.rotation);
			}
			if (PlayerPrefs.GetInt("GrandpaWP") == 1 && PlayerPrefs.GetInt("Grandpa") == 1) ShotgunLocker.SetActive(false);
			if (PlayerPrefs.GetInt("FlashL") != 0) return;
			Transform pliers = null;
			if (PresetChoosenCurrent == 0f) pliers = Pliers_Preset1Spot;
			else if (PresetChoosenCurrent == 1f) pliers = PlayerPrefs.GetInt("Extras") == 1 ? Pliers_Preset2SpotEX : Pliers_Preset2Spot;
			else if (PresetChoosenCurrent == 2f) pliers = Pliers_Preset3Spot;
			else if (PresetChoosenCurrent == 3f) pliers = Pliers_Preset4Spot;
			else if (PresetChoosenCurrent == 4f) pliers = Pliers_Preset5Spot;
			if (pliers != null) PlaceAt(Pliers, pliers);
		}
		// The meat for the baby respawns 60 seconds after it is gone.
		private void Update()
		{
			if (PlayerPrefs.GetInt("CURVERSION") == 0) return;
			if (CurrentMeat == null && !MeatInProduction)
			{
				MeatInProduction = true;
				StartCoroutine(MeatSpawning());
			}
		}
		private IEnumerator MeatSpawning()
		{
			yield return new WaitForSeconds(60f);
			Transform spot = MeatSpawns[UnityEngine.Random.Range(0, MeatSpawns.Length)];
			CurrentMeat = Instantiate(Meat, spot.position, spot.rotation);
			MeatInProduction = false;
		}
		private IEnumerator TimerDeParentArrow()
		{
			yield return new WaitForSeconds(5f);
			Transform parent = TaserCartridge.transform.parent;
			if (parent == null || parent.name == "ItemContainTrigger") yield break;
			TaserCartridge.transform.parent = MainItems.transform;
		}
}
