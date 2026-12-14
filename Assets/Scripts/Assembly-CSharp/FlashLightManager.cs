using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class FlashLightManager : MonoBehaviour
{
	[Header("Main Settings")]
	public bool FlashLightIsActive;
	public GameObject[] AllFlashLights;
	public GameObject TableFlashlight;
	public GameObject InHandFlashLight;
	[Header("Realtime Management")]
	public bool OverrideAmbient;
	public Color AmbColor;
	public float AmbIntensity;
	public bool DisReflectProbes;
	public GameObject FlashlightPrefab;
	public Transform DropPoint;
	public Renderer Carpet;
	public Material FlashCarpetTV;
}
