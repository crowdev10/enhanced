using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class Security : MonoBehaviour
{
	[Header("Security Screens")]
	public GameObject Screen1;
	public GameObject Screen2;
	public GameObject Screen3;
	public GameObject Screen4;
	public GameObject Screen5;
	[Header("Cameras")]
	public GameObject Cam1;
	public GameObject Cam2;
	public GameObject Cam3;
	public GameObject Cam4;
	public GameObject Cam5;
	[Header("Coded Cameras")]
	public CameraAnimated CM1;
	public CameraAnimated CM2;
	public CameraAnimated CM3;
	public CameraAnimated CM4;
	public CameraAnimated CM5;
	[Header("Timers")]
	public float CurrentTimer;
	public bool EndProcessing;
	public bool Running;
	public bool Opened;
	public Animation ButtonSwitcher;
}
