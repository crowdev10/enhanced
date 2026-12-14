using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public partial class HelicopterManager : MonoBehaviour
{
	public Escapes E;
	public GameObject Manual;
	public GameObject KeyHand;
	public GameObject HeadCheck;
	public Transform HeadInsideCam;
	public GameObject UIStart;
	public AudioSource Audio;
	public AudioClip StartAttempt;
	public PickRay Ray;
	public EscapeRouteChecks ERC;
	public bool HelicopterMotion;
	public bool WarnedNoManual;
	public Heliide TriggerHide;
	public Animation HeliShake;
	public Animation HeliAnim;
	public GameObject CrashSound;
	public GameObject FlySound;
	public Image BlackScreen;
	public GameObject AfterCrashObjs;
	public GameObject Player;
	public Transform OutsideHeli;
	public Animation RotorBlade;
	public GameObject LightSpot;
	public AudioSource HurtBody;
	public RayRemoveTraps RayBears;
}
