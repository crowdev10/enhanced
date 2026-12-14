using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public partial class DoorEnd : MonoBehaviour
{
	public Image Black;
	public GameObject Shotgun;
	public GameObject Cane;
	public GameObject Bat;
	public GameObject Grenade;
	public Animation Cam;
	public GameObject Granny;
	public GameObject Grandpa;
	public Animation GrannyAnim;
	public Animation GrandpaAnim;
	public GameObject End;
	public GameObject Car;
	public Transform GrannySpawnHome;
	public Transform GrannySpawnCar;
	public Transform GrannySpawnAlone;
	public Transform GrandpaSpawnHome;
	public Transform GrandpaSpawnCar;
	public Transform GrandpaSpawnAlone;
	public PostProcessProfile P;
	public ChromaticAberration CA;
}
