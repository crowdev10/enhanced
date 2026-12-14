using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/VersionControl.c (Granny 2 Enhanced, IL2CPP x64).
public partial class VersionControl
{
		// "CURVERSION" picks the house layout: 0 = version 0.8, 1 = version 1.0, 2 = current. Older layouts swap the walls,
		// hide the objects added later and move items to their old preset spots.
		private void Start()
		{
			int version = PlayerPrefs.GetInt("CURVERSION");
			if (version == 0)
			{
				baby.SetActive(false);
				foreach (GameObject go in DisableOneZeroObjects) go.SetActive(false);
				foreach (GameObject go in DisableZeroEightObjects) go.SetActive(false);
				walls10.materials[2].mainTextureOffset = new Vector2(0f, -.065f);
				AI.Waypoints = newGrannyWaypoints;
				handwheel_Setup.PositionMain_P1 = handwheelPreset1_Both;
				safeKey_Setup.PositionMain_P1 = safeKeyPreset1_First;
				wrench_Setup.PositionMain_P1 = wrenchPreset1_First;
				gas_Setup.PositionMain_P1 = gasPreset1_Both;
				padlockKey_Setup.PositionMain_P2 = padlockKeyPreset2_First;
				wpKey_Setup.PositionMain_P2 = weaponKeyPreset2_Both;
				taser_Setup.PositionMain_P2 = taserPreset2_First;
				taserAmmo_Setup.PositionMain_P2 = taserAmmoPreset2_First;
				sparkPlug_Setup.PositionMain_P2 = sparkPlugPreset2_Both;
				extremeLock_Setup.PositionMain_P2 = extremeLockPreset2_Both;
				crowbar_Setup.PositionMain_P3 = crowbarPreset3_First;
				crowbar_Setup.PositionMain_P4 = crowbarPreset4_First;
				wpKey_Setup.PositionMain_P4 = weaponKeyPreset4_First;
				taser_Setup.PositionMain_P4 = taserPreset4_First;
				taserAmmo_Setup.PositionMain_P4 = taserAmmoPreset4_First;
				doorHandle_Setup.PositionMain_P4 = doorHandlePreset4_Both;
				boatWheel_Setup.PositionMain_P5 = boatWheelPreset5_First;
			}
			else if (version == 1)
			{
				wallsZeroPointEight.SetActive(false);
				foreach (GameObject go in DisableOneZeroObjects) go.SetActive(false);
				walls10.materials[2].mainTextureOffset = new Vector2(0f, -.065f);
				handwheel_Setup.PositionMain_P1 = handwheelPreset1_Both;
				gas_Setup.PositionMain_P1 = gasPreset1_Both;
				wpKey_Setup.PositionMain_P2 = weaponKeyPreset2_Both;
				sparkPlug_Setup.PositionMain_P2 = sparkPlugPreset2_Both;
				extremeLock_Setup.PositionMain_P2 = extremeLockPreset2_Both;
				crowbar_Setup.PositionMain_P3 = crowbarPreset3_Second;
				doorHandle_Setup.PositionMain_P4 = doorHandlePreset4_Both;
				boatWheel_Setup.PositionMain_P5 = boatWheelPreset5_Second;
			}
			else if (version == 2)
			{
				wallsOnePointZero.SetActive(false);
				wallsZeroPointEight.SetActive(false);
			}
		}
}
