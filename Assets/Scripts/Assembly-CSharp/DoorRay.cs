using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class DoorRay : MonoBehaviour
{
	[Header("Main Components")]
	public float RaycastDis;
	public GameObject Ring;
	public bool buttonClicked;
	public GameObject Player;
	public PickRay PickRay;
	public PlayerStatus PlayerStatus;
	public HandleObjects OM;
	public KeyCode InteractKey;
	public ScreenEffects ScreenEffects;
	public WindowJumping WJ;
	public JumpWindowTrigger JWT;
	[Header("Noisy Points Related")]
	public GameObject NoiseGranny;
	public GameObject NoiseGrandpa;
	public Transform ToiletNoiseSpawn;
	public Transform PianoNoiseSpawn;
	[Header("Sound effects")]
	public AudioSource Audio;
	public AudioClip Radio;
	public AudioClip PickFlashlight;
	[Header("Others")]
	public Security S;
	public BGManager BG;
	public FlashLightManager FLM;
	public GameObject ScrewOutHandwheelName;
	public GameObject GridClose;
	public GameObject GridOpen;
	public Transform SpawnGridNoises;
	public EscapeRouteChecks ERC;
}
