using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class Minigame : MonoBehaviour
{
	[Header("Main Stuff")]
	public bool HitPlate1;
	public bool HitPlate2;
	public bool HitPlate3;
	public Animation Plate1;
	public Animation Plate2;
	public Animation Plate3;
	public GameObject MonkeyingAround;
	public Renderer L1;
	public Renderer L2;
	public Renderer L3;
	[Header("Values & Others")]
	public bool Running;
	public bool BeatGame;
	public GameObject Door;
	public Animation Handle;
}
