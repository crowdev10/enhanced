using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class R_Granny : MonoBehaviour
{
	public GameObject[] ObjectsDisable;
	public Renderer Skin;
	public Renderer F1;
	public Renderer F2;
	public Color SkinC;
	public Color GrannyDarken;
	public Color FC;
	public float TimerFade;
	public float TimerGone;
	public bool Fadin;
	public Texture_Changing TC;
	public GameObject BatBloodyLight;
	public GameObject GrannyStuff;
	public GameObject RepositionBatPos;
	public Transform Hand;
	public Transform PositionBatBloody;
	public bool PositionBat;
	public GameObject PS;
}
