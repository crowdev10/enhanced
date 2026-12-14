using System.Collections.Generic;
using UnityEngine;

public partial class VersionControl : MonoBehaviour
{
	public GameObject wallsOnePointZero;
	public GameObject wallsZeroPointEight;
	public GameObject baby;
	public Renderer walls10;
	public EnemyController EC;
	public AI_Granny AI;
	public AI_Grandpa AI2;
	public List<Transform> newGrannyWaypoints;
	[Header("Object Management 0.8-1.0")]
	public GameObject[] DisableOneZeroObjects;
	public GameObject[] DisableZeroEightObjects;
	public ItemPresetSetup handwheel_Setup;
	public ItemPresetSetup safeKey_Setup;
	public ItemPresetSetup wrench_Setup;
	public ItemPresetSetup gas_Setup;
	public ItemPresetSetup padlockKey_Setup;
	public ItemPresetSetup wpKey_Setup;
	public ItemPresetSetup sparkPlug_Setup;
	public ItemPresetSetup taser_Setup;
	public ItemPresetSetup taserAmmo_Setup;
	public ItemPresetSetup extremeLock_Setup;
	public ItemPresetSetup crowbar_Setup;
	public ItemPresetSetup doorHandle_Setup;
	public ItemPresetSetup boatWheel_Setup;
	public Transform handwheelPreset1_Both;
	public Transform safeKeyPreset1_First;
	public Transform wrenchPreset1_First;
	public Transform gasPreset1_Both;
	public Transform padlockKeyPreset2_First;
	public Transform weaponKeyPreset2_Both;
	public Transform taserPreset2_First;
	public Transform taserAmmoPreset2_First;
	public Transform sparkPlugPreset2_Both;
	public Transform extremeLockPreset2_Both;
	public Transform crowbarPreset3_First;
	public Transform crowbarPreset3_Second;
	public Transform crowbarPreset4_First;
	public Transform doorHandlePreset4_Both;
	public Transform weaponKeyPreset4_First;
	public Transform taserPreset4_First;
	public Transform taserAmmoPreset4_First;
	public Transform boatWheelPreset5_First;
	public Transform boatWheelPreset5_Second;
	public HandleObjects HO;
}
